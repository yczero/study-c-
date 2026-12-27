"""영화관 서버 (FastAPI). C# 예매 창이 모두 여기로 온다.

    ..\\..\\cafe\\python\\.venv\\Scripts\\uvicorn api:app --port 8200     (24 카페의 가상환경을 같이 써요)

    GET  /api/shows?date=2026-12-27              그날 상영표 + 남은 좌석 수
    GET  /api/shows/{id}/seats?date=&client=     빈 좌석이 아닌 좌석들 (mine / held / sold)
    POST /api/shows/{id}/hold                    좌석 하나 5분 잡기  {"date", "client", "seat"}
    POST /api/shows/{id}/release                 놓기 (seat 없으면 전부)
    POST /api/shows/{id}/book                    예매  {"date", "client", "seats": ["C7"], "teens": 0}
    GET  /api/events                             실시간 알림 (SSE)

client = 예매 창마다 하나씩 만드는 번호(GUID). 규칙은 booking.py 에 있다.
"""
import datetime as dt
from typing import List, Optional
from uuid import UUID

import pymysql
from fastapi import Depends, FastAPI, Request
from fastapi.responses import JSONResponse, StreamingResponse
from pydantic import BaseModel

import booking
import db
from events import Broker

app = FastAPI(title="25 영화관 예매 서버")
broker = Broker()


def get_conn():
    try:
        conn = db.connect()
    except (pymysql.err.OperationalError, FileNotFoundError) as e:
        raise booking.BookingError(f"DB에 연결할 수 없어요. ({e.args[-1] if e.args else e})", 503)
    try:
        yield conn
    finally:
        conn.close()


@app.exception_handler(booking.BookingError)
def booking_error(request: Request, e: booking.BookingError):
    return JSONResponse({"detail": str(e)}, status_code=e.status)


class SeatIn(BaseModel):
    date: dt.date
    client: UUID
    seat: Optional[str] = None


class BookIn(BaseModel):
    date: dt.date
    client: UUID
    seats: List[str]
    teens: int = 0


def changed(show_id, day):
    broker.publish({"type": "seats", "show_id": show_id, "date": day.isoformat()})


@app.get("/api/shows")
def shows(date: dt.date, conn=Depends(get_conn)):
    return booking.list_shows(conn, date)


@app.get("/api/shows/{show_id}/seats")
def seats(show_id: int, date: dt.date, client: UUID, conn=Depends(get_conn)):
    return booking.seat_map(conn, show_id, date, str(client))


@app.post("/api/shows/{show_id}/hold")
def hold(show_id: int, body: SeatIn, conn=Depends(get_conn)):
    booking.hold(conn, show_id, body.date, body.seat or "", str(body.client))
    changed(show_id, body.date)
    return booking.seat_map(conn, show_id, body.date, str(body.client))


@app.post("/api/shows/{show_id}/release")
def release(show_id: int, body: SeatIn, conn=Depends(get_conn)):
    booking.release(conn, show_id, body.date, str(body.client), body.seat)
    changed(show_id, body.date)
    return booking.seat_map(conn, show_id, body.date, str(body.client))


@app.post("/api/shows/{show_id}/book", status_code=201)
def book(show_id: int, body: BookIn, conn=Depends(get_conn)):
    r = booking.book(conn, show_id, body.date, str(body.client), body.seats, body.teens)
    changed(show_id, body.date)
    return r


@app.get("/api/events")
async def events():
    return StreamingResponse(broker.subscribe(), media_type="text/event-stream",
                             headers={"Cache-Control": "no-cache", "X-Accel-Buffering": "no"})
