"""카페 서버 (FastAPI). 키오스크 · 주방(C#)과 관리자 웹(React)이 모두 여기로 온다.

    .venv\\Scripts\\uvicorn api:app --port 8100

    GET   /api/menu                  메뉴 전체 (available = 지금 주문 가능)
    PATCH /api/menu/{id}             가격 · 재고 · 품절 바꾸기 (관리자 웹)
    POST  /api/orders                주문 → {"id", "order_no", "total"}
    GET   /api/orders?status=new,cooking   주방 화면 · 키오스크 "준비된 번호"
    PATCH /api/orders/{id}           상태 바꾸기 {"status": "cooking"}
    GET   /api/stats/today           오늘 매출 · 시간대별 · 메뉴 순위 · 재고 부족
    GET   /api/events                실시간 알림 (SSE)

규칙은 shop.py 에 있고, 여기서는 요청을 받아 넘기고 알림만 보낸다.
"""
from typing import List, Optional

import pymysql
from fastapi import Depends, FastAPI, Request
from fastapi.responses import JSONResponse, StreamingResponse
from pydantic import BaseModel

import db
import shop
from events import Broker

app = FastAPI(title="24 카페 주문 서버")
broker = Broker()


def get_conn():
    # 요청 하나에 DB 연결 하나. 끝나면 꼭 닫는다 (yield 뒤가 응답을 보낸 다음에 실행됨)
    try:
        conn = db.connect()
    except (pymysql.err.OperationalError, FileNotFoundError) as e:
        raise shop.OrderError(f"DB에 연결할 수 없어요. ({e.args[-1] if e.args else e})", 503)
    try:
        yield conn
    finally:
        conn.close()


@app.exception_handler(shop.OrderError)
def order_error(request: Request, e: shop.OrderError):
    return JSONResponse({"detail": str(e)}, status_code=e.status)


class OrderItemIn(BaseModel):
    menu_id: int
    qty: int = 1
    size: Optional[str] = None
    shots: int = 0


class OrderIn(BaseModel):
    items: List[OrderItemIn]


class StatusIn(BaseModel):
    status: str


class MenuPatch(BaseModel):
    price: Optional[int] = None
    stock: Optional[int] = None
    sold_out: Optional[bool] = None


@app.get("/api/menu")
def menu(conn=Depends(get_conn)):
    return shop.list_menu(conn)


@app.patch("/api/menu/{menu_id}")
def patch_menu(menu_id: int, body: MenuPatch, conn=Depends(get_conn)):
    row = shop.update_menu(conn, menu_id, body.price, body.stock, body.sold_out)
    broker.publish({"type": "menu_changed", "menu_id": menu_id})
    return row


@app.post("/api/orders", status_code=201)
def post_order(body: OrderIn, conn=Depends(get_conn)):
    r = shop.place_order(conn, [i.dict() for i in body.items])
    broker.publish({"type": "order_new", "order_id": r["id"], "order_no": r["order_no"]})
    broker.publish({"type": "menu_changed"})   # 재고가 줄었으니 키오스크 · 관리자 웹도 새로 읽게
    return r


@app.get("/api/orders")
def orders(status: str = "new,cooking,done", conn=Depends(get_conn)):
    return shop.list_orders(conn, [s.strip() for s in status.split(",") if s.strip()])


@app.patch("/api/orders/{order_id}")
def patch_order(order_id: int, body: StatusIn, conn=Depends(get_conn)):
    r = shop.set_status(conn, order_id, body.status)
    broker.publish({"type": "order_status", "order_id": order_id, "order_no": r["order_no"], "status": r["status"]})
    return r


@app.get("/api/stats/today")
def stats(conn=Depends(get_conn)):
    return shop.today_stats(conn)


@app.get("/api/events")
async def events():
    return StreamingResponse(broker.subscribe(), media_type="text/event-stream",
                             headers={"Cache-Control": "no-cache", "X-Accel-Buffering": "no"})
