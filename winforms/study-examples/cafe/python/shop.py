"""카페 규칙은 전부 여기. (가격 · 주문 · 상태 · 통계)

api.py 는 이 함수들을 부르기만 하고, 키오스크 · 주방(C#)과 관리자 웹(React)은 api.py 만 부른다.
→ 규칙이 한 곳에만 있어서, 화면이 셋이어도 계산이 어긋나지 않는다.
"""
import datetime as dt

import pymysql

SIZE_EXTRA = {"R": 0, "L": 500}   # 큰 사이즈 +500원
SHOT_PRICE = 500                  # 샷 추가 1개당
MAX_SHOTS = 2
MAX_QTY = 20
LOW_STOCK = 5                     # 이 개수 이하면 "재고 부족"
FLOW = {"new": "cooking", "cooking": "done", "done": "picked"}   # 다음 상태는 하나뿐


class OrderError(Exception):
    """손님(화면)에게 그대로 보여 줄 수 있는 오류. status = HTTP 상태 코드"""

    def __init__(self, message, status=400):
        super().__init__(message)
        self.status = status


def line_price(menu, size, shots, qty):
    """한 줄 금액. 키오스크가 보낸 금액은 믿지 않고 DB 가격으로 다시 계산한다."""
    if not isinstance(qty, int) or not 1 <= qty <= MAX_QTY:
        raise OrderError(f"수량은 1~{MAX_QTY}개만 돼요.")
    if not isinstance(shots, int) or not 0 <= shots <= MAX_SHOTS:
        raise OrderError(f"샷 추가는 0~{MAX_SHOTS}개만 돼요.")
    if menu["has_options"]:
        size = size or "R"
        if size not in SIZE_EXTRA:
            raise OrderError("사이즈는 R 또는 L 이에요.")
        unit = menu["price"] + SIZE_EXTRA[size] + shots * SHOT_PRICE
    else:
        if size is not None or shots:
            raise OrderError(f"{menu['name']}은(는) 옵션을 고를 수 없어요.")
        unit = menu["price"]
    return unit * qty


def can_move(old, new):
    return FLOW.get(old) == new


def _rows(conn, sql, args=()):
    with conn.cursor() as cur:
        cur.execute(sql, args)
        rows = cur.fetchall()
    conn.commit()   # 읽기도 트랜잭션을 끝내야 다음에 다른 프로그램이 바꾼 값을 본다
    return rows


# ── 메뉴 ──────────────────────────────────────────────────────────────

def list_menu(conn):
    rows = _rows(conn, "SELECT id, category, name, price, stock, sold_out, has_options FROM menu "
                       "ORDER BY FIELD(category, '커피', '음료', '디저트'), sort_no, id")
    for r in rows:
        r["sold_out"], r["has_options"] = bool(r["sold_out"]), bool(r["has_options"])
        r["available"] = not r["sold_out"] and r["stock"] > 0
    return rows


def update_menu(conn, menu_id, price=None, stock=None, sold_out=None):
    sets, args = [], []
    for col, value in (("price", price), ("stock", stock)):
        if value is not None:
            if not isinstance(value, int) or value < 0:
                raise OrderError(f"{'가격' if col == 'price' else '재고'}은(는) 0 이상인 정수여야 해요.")
            sets.append(f"{col} = %s"); args.append(value)
    if sold_out is not None:
        sets.append("sold_out = %s"); args.append(bool(sold_out))
    if not sets:
        raise OrderError("바꿀 값이 없어요.")
    with conn.cursor() as cur:
        cur.execute(f"UPDATE menu SET {', '.join(sets)} WHERE id = %s", (*args, menu_id))
        cur.execute("SELECT id FROM menu WHERE id = %s", (menu_id,))
        exists = cur.fetchone()
    conn.commit()
    if not exists:
        raise OrderError("없는 메뉴예요.", 404)
    return next(m for m in list_menu(conn) if m["id"] == menu_id)


# ── 주문 ──────────────────────────────────────────────────────────────

def place_order(conn, items, day=None):
    """주문 한 번 = 트랜잭션 하나. 재고 확인 → 주문 저장 → 재고 줄이기를 한꺼번에, 안 되면 전부 취소."""
    if not items:
        raise OrderError("장바구니가 비어 있어요.")
    for attempt in range(3):
        try:
            return _place_order_once(conn, items, day or dt.date.today())
        except (pymysql.err.OperationalError, pymysql.err.IntegrityError) as e:
            conn.rollback()
            # 1213 = 교착 상태(deadlock), 1062 = 같은 주문번호. 동시에 주문이 몰릴 때 생길 수 있어서 다시 시도
            if e.args[0] not in (1213, 1062) or attempt == 2:
                raise
        except Exception:
            conn.rollback()
            raise


def _place_order_once(conn, items, day):
    ids = sorted({_int(i.get("menu_id"), "menu_id") for i in items})
    with conn.cursor() as cur:
        # FOR UPDATE: 이 메뉴 줄들을 잠근다. 다른 키오스크는 내 커밋이 끝날 때까지 기다림 → 재고가 음수가 될 수 없다
        cur.execute(f"SELECT id, name, price, stock, sold_out, has_options FROM menu "
                    f"WHERE id IN ({', '.join(['%s'] * len(ids))}) ORDER BY id FOR UPDATE", ids)
        menu = {m["id"]: m for m in cur.fetchall()}

        lines, need = [], {}
        for i in items:
            m = menu.get(int(i["menu_id"]))
            if m is None:
                raise OrderError("없는 메뉴가 들어 있어요. 메뉴를 다시 불러오세요.")
            qty = _int(i.get("qty", 1), "qty")
            shots = _int(i.get("shots", 0), "shots")
            size = i.get("size")
            total = line_price(m, size, shots, qty)
            lines.append((m, (size or "R") if m["has_options"] else None, shots, qty, total))
            need[m["id"]] = need.get(m["id"], 0) + qty

        for mid, qty in need.items():
            m = menu[mid]
            if m["sold_out"] or m["stock"] == 0:
                raise OrderError(f"{m['name']}은(는) 품절이에요.", 409)
            if m["stock"] < qty:
                raise OrderError(f"{m['name']} 재고가 {m['stock']}개뿐이에요.", 409)

        cur.execute("SELECT COALESCE(MAX(order_no), 0) + 1 AS no FROM orders WHERE order_date = %s FOR UPDATE", (day,))
        order_no = cur.fetchone()["no"]
        total = sum(line[4] for line in lines)
        cur.execute("INSERT INTO orders (order_date, order_no, total) VALUES (%s, %s, %s)", (day, order_no, total))
        order_id = cur.lastrowid
        cur.executemany("INSERT INTO order_items (order_id, menu_id, name, size, shots, qty, line_total) "
                        "VALUES (%s, %s, %s, %s, %s, %s, %s)",
                        [(order_id, m["id"], m["name"], size, shots, qty, t) for m, size, shots, qty, t in lines])
        cur.executemany("UPDATE menu SET stock = stock - %s WHERE id = %s", [(q, mid) for mid, q in need.items()])
    conn.commit()
    return {"id": order_id, "order_no": order_no, "total": total}


def _int(value, name):
    if isinstance(value, bool) or not isinstance(value, int):
        raise OrderError(f"{name} 값이 숫자가 아니에요.")
    return value


def list_orders(conn, statuses, day=None):
    if not statuses or any(s not in ("new", "cooking", "done", "picked") for s in statuses):
        raise OrderError("상태는 new, cooking, done, picked 중에서 골라요.")
    where = f"status IN ({', '.join(['%s'] * len(statuses))})"
    args = list(statuses)
    if day:
        where += " AND order_date = %s"; args.append(day)
    orders = _rows(conn, f"SELECT id, order_no, status, total, created_at FROM orders WHERE {where} "
                         f"ORDER BY created_at, id", args)
    if not orders:
        return []
    ids = [o["id"] for o in orders]
    items = _rows(conn, f"SELECT order_id, name, size, shots, qty, line_total FROM order_items "
                        f"WHERE order_id IN ({', '.join(['%s'] * len(ids))}) ORDER BY id", ids)
    for o in orders:
        o["created_at"] = o["created_at"].isoformat()
        o["items"] = [{k: v for k, v in it.items() if k != "order_id"} for it in items if it["order_id"] == o["id"]]
    return orders


def set_status(conn, order_id, status):
    with conn.cursor() as cur:
        cur.execute("SELECT order_no, status FROM orders WHERE id = %s FOR UPDATE", (order_id,))
        row = cur.fetchone()
        if row is None:
            conn.rollback()
            raise OrderError("없는 주문이에요.", 404)
        if not can_move(row["status"], status):
            conn.rollback()
            raise OrderError(f"{row['order_no']}번 주문은 지금 '{row['status']}' 상태라서 '{status}'(으)로 바꿀 수 없어요.", 409)
        cur.execute("UPDATE orders SET status = %s WHERE id = %s", (status, order_id))
    conn.commit()
    return {"id": order_id, "order_no": row["order_no"], "status": status}


# ── 통계 (관리자 웹) ───────────────────────────────────────────────────

def today_stats(conn, day=None):
    day = day or dt.date.today()
    head = _rows(conn, "SELECT COUNT(*) AS n, COALESCE(SUM(total), 0) AS s FROM orders WHERE order_date = %s", (day,))[0]
    count, sales = int(head["n"]), int(head["s"])
    by_hour = [0] * 24
    for r in _rows(conn, "SELECT HOUR(created_at) AS h, SUM(total) AS s FROM orders WHERE order_date = %s GROUP BY h", (day,)):
        by_hour[r["h"]] = int(r["s"])
    top = _rows(conn, "SELECT i.name, SUM(i.qty) AS qty, SUM(i.line_total) AS sales FROM order_items i "
                      "JOIN orders o ON o.id = i.order_id WHERE o.order_date = %s "
                      "GROUP BY i.name ORDER BY qty DESC, sales DESC LIMIT 5", (day,))
    low = _rows(conn, "SELECT id, name, stock FROM menu WHERE stock <= %s ORDER BY stock, name", (LOW_STOCK,))
    return {
        "sales": sales,
        "count": count,
        "avg": sales // count if count else 0,   # 주문이 없는 날은 0 (0으로 나누지 않게)
        "by_hour": by_hour,
        "top": [{"name": t["name"], "qty": int(t["qty"]), "sales": int(t["sales"])} for t in top],
        "low_stock": low,
    }
