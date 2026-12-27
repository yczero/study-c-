"""영화관 규칙은 전부 여기. (상영표 · 좌석 잡기 · 예매)

좌석은 세 단계예요:  빈 좌석(줄 없음) → 5분 동안 잡음(holder) → 팔림(booking_id)
시간은 항상 MySQL의 NOW()로 잰다. 화면 컴퓨터마다 시계가 달라도 상관없게.
"""
import datetime as dt
import re

ADULT, TEEN = 14000, 11000
HOLD_MINUTES = 5
MAX_SEATS = 8        # 한 번에 고를 수 있는 좌석
DAYS_AHEAD = 6       # 오늘부터 6일 뒤까지 예매


class BookingError(Exception):
    """화면에 그대로 보여 줄 수 있는 오류. status = HTTP 상태 코드"""

    def __init__(self, message, status=400):
        super().__init__(message)
        self.status = status


def seat_exists(seat, rows, cols):
    """'C7' 이 rows줄 × cols칸 상영관에 있는 좌석인가"""
    m = re.fullmatch(r"([A-Z])([1-9][0-9]?)", seat, re.ASCII)
    return bool(m) and ord(m[1]) - ord("A") < rows and int(m[2]) <= cols


def total_price(count, teens):
    if not 0 <= teens <= count:
        raise BookingError("청소년 수가 고른 좌석보다 많아요.")
    return (count - teens) * ADULT + teens * TEEN


def check_date(day):
    today = dt.date.today()
    if not today <= day <= today + dt.timedelta(days=DAYS_AHEAD):
        raise BookingError(f"오늘부터 {DAYS_AHEAD}일 뒤까지만 예매할 수 있어요.")


def list_shows(conn, day):
    check_date(day)
    with conn.cursor() as cur:
        cur.execute("""
            SELECT s.id, s.title, s.rating, s.minutes, h.name AS hall, h.rows_n, h.cols_n,
                   TIMESTAMP(%s, s.start_time) AS starts_at,
                   TIMESTAMP(%s, s.start_time) <= NOW() AS closed,
                   h.rows_n * h.cols_n - (SELECT COUNT(*) FROM seats t
                       WHERE t.show_id = s.id AND t.show_date = %s
                         AND (t.booking_id IS NOT NULL OR t.held_until > NOW())) AS seats_left
            FROM shows s JOIN halls h ON h.id = s.hall_id
            ORDER BY s.start_time, s.id""", (day, day, day))
        rows = cur.fetchall()
    conn.commit()
    for r in rows:
        r["closed"] = bool(r["closed"])
    return rows


def seat_map(conn, show_id, day, client):
    """빈 좌석이 아닌 것만. 남이 잡은 좌석은 'held'라고만 알려 주고 누구인지(GUID)는 알려 주지 않는다."""
    with conn.cursor() as cur:
        cur.execute("""
            SELECT seat, CASE WHEN booking_id IS NOT NULL THEN 'sold' WHEN holder = %s THEN 'mine' ELSE 'held' END AS state,
                   TIMESTAMPDIFF(SECOND, NOW(), held_until) AS seconds_left
            FROM seats WHERE show_id = %s AND show_date = %s AND (booking_id IS NOT NULL OR held_until > NOW())
            ORDER BY seat""", (client, show_id, day))
        rows = cur.fetchall()
    conn.commit()
    return rows


class _locked_show:
    """상영 한 줄을 잠그고 시작하는 트랜잭션. 같은 상영을 건드리는 요청은 한 줄로 서서 차례대로 처리된다.

    with _locked_show(conn, 3, day) as (cur, show):  → 문제없이 끝나면 commit, 예외가 나면 rollback
    """

    def __init__(self, conn, show_id, day):
        self.conn, self.show_id, self.day = conn, show_id, day

    def __enter__(self):
        self.cur = self.conn.cursor()
        try:
            self.cur.execute("SELECT s.*, h.name AS hall, h.rows_n, h.cols_n, TIMESTAMP(%s, s.start_time) AS starts_at, "
                             "TIMESTAMP(%s, s.start_time) <= NOW() AS closed "
                             "FROM shows s JOIN halls h ON h.id = s.hall_id WHERE s.id = %s FOR UPDATE OF s",
                             (self.day, self.day, self.show_id))
            show = self.cur.fetchone()
            if show is None:
                raise BookingError("없는 상영이에요.", 404)
            # 5분이 지난 좌석은 여기서 치운다 → 아래 코드는 남은 줄이 전부 유효하다고 믿어도 된다
            self.cur.execute("DELETE FROM seats WHERE show_id = %s AND show_date = %s AND booking_id IS NULL AND held_until <= NOW()",
                             (self.show_id, self.day))
        except Exception:
            self.conn.rollback()
            self.cur.close()
            raise
        return self.cur, show

    def __exit__(self, exc_type, exc, tb):
        self.cur.close()
        if exc_type:
            self.conn.rollback()
        else:
            self.conn.commit()


def _my_holds(cur, show_id, day, client):
    cur.execute("SELECT seat, held_until FROM seats WHERE show_id = %s AND show_date = %s AND holder = %s", (show_id, day, client))
    return cur.fetchall()


def hold(conn, show_id, day, seat, client):
    check_date(day)
    with _locked_show(conn, show_id, day) as (cur, show):
        if show["closed"]:
            raise BookingError("이미 시작한 상영이에요.", 409)
        if not seat_exists(seat, show["rows_n"], show["cols_n"]):
            raise BookingError("없는 좌석이에요.")
        cur.execute("SELECT holder FROM seats WHERE show_id = %s AND show_date = %s AND seat = %s", (show_id, day, seat))
        taken = cur.fetchone()
        if taken:
            if taken["holder"] == client:
                return                       # 이미 내가 잡은 좌석
            raise BookingError(f"{seat} 좌석은 방금 다른 분이 골랐어요.", 409)
        mine = _my_holds(cur, show_id, day, client)
        if len(mine) >= MAX_SEATS:
            raise BookingError(f"한 번에 {MAX_SEATS}석까지 고를 수 있어요.", 409)
        # 5분은 첫 좌석부터 센다. 좌석을 더 골라도 시간이 늘어나지 않음 (계속 붙잡아 두는 것 방지)
        until = mine[0]["held_until"] if mine else None
        cur.execute("INSERT INTO seats (show_id, show_date, seat, holder, held_until) "
                    "VALUES (%s, %s, %s, %s, COALESCE(%s, NOW() + INTERVAL %s MINUTE))",
                    (show_id, day, seat, client, until, HOLD_MINUTES))


def release(conn, show_id, day, client, seat=None):
    """내가 잡은 좌석 놓기. seat이 없으면 전부. 팔린 좌석은 holder가 NULL이라 지워지지 않는다."""
    with _locked_show(conn, show_id, day) as (cur, _):
        cur.execute("DELETE FROM seats WHERE show_id = %s AND show_date = %s AND holder = %s AND (%s IS NULL OR seat = %s)",
                    (show_id, day, client, seat, seat))


def book(conn, show_id, day, client, seats, teens):
    """잡아 둔 좌석을 산다. 화면이 보여 준 좌석(seats)과 지금 잡힌 좌석이 다르면 사지 않는다."""
    with _locked_show(conn, show_id, day) as (cur, show):
        mine = sorted((r["seat"] for r in _my_holds(cur, show_id, day, client)), key=lambda s: (s[0], int(s[1:])))
        if not mine or set(mine) != set(seats):
            raise BookingError("좌석을 잡아 둔 시간이 지났어요. 다시 골라 주세요.", 409)
        total = total_price(len(mine), teens)   # 금액은 화면이 보낸 값이 아니라 서버가 계산
        cur.execute("INSERT INTO bookings (show_id, show_date, adults, teens, total) VALUES (%s, %s, %s, %s, %s)",
                    (show_id, day, len(mine) - teens, teens, total))
        booking_id = cur.lastrowid
        cur.execute("UPDATE seats SET booking_id = %s, holder = NULL, held_until = NULL "
                    "WHERE show_id = %s AND show_date = %s AND holder = %s", (booking_id, show_id, day, client))
    return {"booking_no": f"{day:%m%d}-{booking_id:04}", "title": show["title"], "hall": show["hall"], "rating": show["rating"],
            "starts_at": show["starts_at"], "seats": mine, "adults": len(mine) - teens, "teens": teens, "total": total}
