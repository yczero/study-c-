"""booking.py 검사.  python -m unittest -v

DB 검사는 cinema 계정으로 들어가질 때만 돌아요. 6일 뒤 상영으로 검사하고,
검사용 창 번호(A, B)가 잡거나 산 것만 지워요.
"""
import datetime as dt
import threading
import unittest

import booking
import db

A, B = "a" * 36, "b" * 36
DAY = dt.date.today() + dt.timedelta(days=booking.DAYS_AHEAD)
SHOW = 5   # 2관 6줄 × 10칸


class RuleTest(unittest.TestCase):
    def test_seat_exists(self):
        for ok in ("A1", "F10"):
            self.assertTrue(booking.seat_exists(ok, 6, 10), ok)
        for bad in ("", "G1", "A11", "A0", "A01", "a1", "A1 ", "1A", "A１"):
            self.assertFalse(booking.seat_exists(bad, 6, 10), bad)

    def test_price(self):
        self.assertEqual(booking.total_price(3, 1), 14000 * 2 + 11000)
        for teens in (-1, 4):
            with self.assertRaises(booking.BookingError):
                booking.total_price(3, teens)

    def test_date_range(self):
        booking.check_date(dt.date.today())
        booking.check_date(DAY)
        for bad in (dt.date.today() - dt.timedelta(days=1), DAY + dt.timedelta(days=1)):
            with self.assertRaises(booking.BookingError):
                booking.check_date(bad)


def _db_ready():
    try:
        db.connect().close()
        return True
    except Exception:
        return False


@unittest.skipUnless(_db_ready(), "DB 준비 전 (Workbench에서 setup_ready.sql 실행 후 다시)")
class DbTest(unittest.TestCase):
    def setUp(self):
        self.conn = db.connect()
        self.booked = []
        taken = {s["seat"] for s in booking.seat_map(self.conn, SHOW, DAY, A)}
        self.free = [f"{r}{c}" for r in "ABCDEF" for c in range(1, 11) if f"{r}{c}" not in taken]
        if len(self.free) < 10:
            self.skipTest("검사할 빈 좌석이 모자라요")

    def tearDown(self):
        with self.conn.cursor() as cur:
            cur.execute("DELETE FROM seats WHERE holder IN (%s, %s)", (A, B))
            for no in self.booked:
                cur.execute("DELETE FROM bookings WHERE id = %s", (int(no.split("-")[1]),))
        self.conn.commit()
        self.conn.close()

    def states(self, client):
        return {s["seat"]: s["state"] for s in booking.seat_map(self.conn, SHOW, DAY, client) if s["seat"] in self.free}

    def fails(self, status, fn, *args):
        with self.assertRaises(booking.BookingError) as e:
            fn(*args)
        self.assertEqual(e.exception.status, status, str(e.exception))

    def expire(self):
        with self.conn.cursor() as cur:
            cur.execute("UPDATE seats SET held_until = NOW() - INTERVAL 1 SECOND WHERE holder = %s", (A,))
        self.conn.commit()

    def buy(self, client, seats, teens=0):
        r = booking.book(self.conn, SHOW, DAY, client, seats, teens)
        self.booked.append(r["booking_no"])
        return r

    def test_hold_seen_as_mine_and_held(self):
        s = self.free[0]
        booking.hold(self.conn, SHOW, DAY, s, A)
        booking.hold(self.conn, SHOW, DAY, s, A)   # 두 번 눌러도 그대로
        self.assertEqual(self.states(A), {s: "mine"})
        self.assertEqual(self.states(B), {s: "held"})
        self.fails(409, booking.hold, self.conn, SHOW, DAY, s, B)
        booking.release(self.conn, SHOW, DAY, B, s)   # 남의 좌석은 못 놓음
        self.assertEqual(self.states(A), {s: "mine"})

    def test_expired_hold_is_free_again(self):
        s = self.free[0]
        booking.hold(self.conn, SHOW, DAY, s, A)
        self.expire()
        self.assertEqual(self.states(B), {})
        self.fails(409, booking.book, self.conn, SHOW, DAY, A, [s], 0)
        booking.hold(self.conn, SHOW, DAY, s, B)
        self.assertEqual(self.states(B), {s: "mine"})

    def test_second_seat_does_not_extend_time(self):
        booking.hold(self.conn, SHOW, DAY, self.free[0], A)
        with self.conn.cursor() as cur:
            cur.execute("UPDATE seats SET held_until = NOW() + INTERVAL 60 SECOND WHERE holder = %s", (A,))
        self.conn.commit()
        booking.hold(self.conn, SHOW, DAY, self.free[1], A)
        left = [s["seconds_left"] for s in booking.seat_map(self.conn, SHOW, DAY, A) if s["state"] == "mine"]
        self.assertEqual(len(left), 2)
        self.assertTrue(all(x <= 60 for x in left), left)

    def test_book(self):
        s = self.free[:3]
        for x in s:
            booking.hold(self.conn, SHOW, DAY, x, A)
        self.fails(409, booking.book, self.conn, SHOW, DAY, A, s[:2], 0)   # 화면과 다르면 안 팔림
        self.fails(400, booking.book, self.conn, SHOW, DAY, A, s, 4)
        r = self.buy(A, s, 1)
        self.assertEqual((r["total"], r["adults"], r["teens"], set(r["seats"])), (39000, 2, 1, set(s)))
        self.assertEqual(self.states(A), {x: "sold" for x in s})
        booking.release(self.conn, SHOW, DAY, A)   # 산 좌석은 놓기로 풀리지 않음
        self.assertEqual(self.states(A), {x: "sold" for x in s})
        self.fails(409, booking.hold, self.conn, SHOW, DAY, s[0], B)
        self.fails(409, booking.book, self.conn, SHOW, DAY, A, s, 0)       # 두 번 못 삼

    def test_limits(self):
        for s in self.free[:booking.MAX_SEATS]:
            booking.hold(self.conn, SHOW, DAY, s, A)
        self.fails(409, booking.hold, self.conn, SHOW, DAY, self.free[booking.MAX_SEATS], A)
        self.fails(400, booking.hold, self.conn, SHOW, DAY, "Z99", B)
        self.fails(404, booking.hold, self.conn, 9999, DAY, "A1", B)

    def test_seats_left(self):
        left = lambda: next(s for s in booking.list_shows(self.conn, DAY) if s["id"] == SHOW)["seats_left"]
        before = left()
        booking.hold(self.conn, SHOW, DAY, self.free[0], A)
        self.assertEqual(left(), before - 1)

    def test_two_windows_same_seat_same_time(self):
        for s in self.free[:10]:
            results, gate = [], threading.Barrier(2)

            def grab(client):
                conn = db.connect()
                try:
                    gate.wait()
                    booking.hold(conn, SHOW, DAY, s, client)
                    results.append("ok")
                except booking.BookingError as e:
                    results.append(e.status)
                finally:
                    conn.close()

            threads = [threading.Thread(target=grab, args=(c,)) for c in (A, B)]
            for t in threads: t.start()
            for t in threads: t.join()
            self.assertEqual(sorted(results, key=str), [409, "ok"], s)
            for c in (A, B):
                booking.release(self.conn, SHOW, DAY, c)


if __name__ == "__main__":
    unittest.main()
