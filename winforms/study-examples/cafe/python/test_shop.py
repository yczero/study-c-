"""shop.py 검사.  .venv\\Scripts\\python -m unittest -v

DB 검사는 config.json 이 있고 MySQL에 cafe 계정으로 들어가질 때만 돌아요 (아니면 건너뜀).
DB 검사는 날짜를 2000-01-01 로 바꿔서 주문하고, 끝나면 그날 주문을 지우고 재고를 되돌려요.
"""
import datetime as dt
import threading
import unittest

import shop

COFFEE = {"id": 1, "name": "아메리카노", "price": 3000, "has_options": 1}
CAKE = {"id": 10, "name": "치즈케이크", "price": 5000, "has_options": 0}


class PriceTest(unittest.TestCase):
    def test_regular_no_shot(self):
        self.assertEqual(shop.line_price(COFFEE, "R", 0, 1), 3000)

    def test_large_two_shots_three_cups(self):
        self.assertEqual(shop.line_price(COFFEE, "L", 2, 3), (3000 + 500 + 1000) * 3)

    def test_plain_menu(self):
        self.assertEqual(shop.line_price(CAKE, None, 0, 2), 10000)

    def test_bad_values(self):
        for size, shots, qty in [("R", 3, 1), ("R", -1, 1), ("X", 0, 1), ("R", 0, 0), ("R", 0, 21)]:
            with self.subTest(size=size, shots=shots, qty=qty):
                with self.assertRaises(shop.OrderError) as e:
                    shop.line_price(COFFEE, size, shots, qty)
                self.assertEqual(e.exception.status, 400)

    def test_coffee_without_size_is_regular(self):
        self.assertEqual(shop.line_price(COFFEE, None, 0, 1), 3000)

    def test_options_on_plain_menu_rejected(self):
        for size, shots in [("L", 0), (None, 1)]:
            with self.assertRaises(shop.OrderError):
                shop.line_price(CAKE, size, shots, 1)

    def test_status_flow(self):
        self.assertTrue(shop.can_move("new", "cooking"))
        self.assertTrue(shop.can_move("done", "picked"))
        for a, b in [("new", "done"), ("cooking", "new"), ("done", "done"), ("picked", "new")]:
            self.assertFalse(shop.can_move(a, b), (a, b))


def _db_ready():
    try:
        import db
        db.connect().close()
        return True
    except Exception:
        return False


DAY = dt.date(2000, 1, 1)


@unittest.skipUnless(_db_ready(), "DB 준비 전 (Workbench에서 setup_ready.sql 실행 후 다시)")
class DbTest(unittest.TestCase):
    def setUp(self):
        import db
        self.db = db
        self.conn = db.connect()
        self.menu = {m["name"]: m for m in shop.list_menu(self.conn)}
        self.saved_stock = {m["id"]: (m["stock"], m["sold_out"]) for m in self.menu.values()}

    def tearDown(self):
        with self.conn.cursor() as cur:
            cur.execute("DELETE FROM orders WHERE order_date = %s", (DAY,))
            for mid, (stock, sold_out) in self.saved_stock.items():
                cur.execute("UPDATE menu SET stock = %s, sold_out = %s WHERE id = %s", (stock, sold_out, mid))
        self.conn.commit()
        self.conn.close()

    def order(self, conn, name, qty=1, **opt):
        return shop.place_order(conn, [{"menu_id": self.menu[name]["id"], "qty": qty, **opt}], day=DAY)

    def stock(self, name):
        with self.conn.cursor() as cur:
            cur.execute("SELECT stock FROM menu WHERE name = %s", (name,))
            r = cur.fetchone()["stock"]
        self.conn.commit()   # 다음 SELECT가 새 값을 보게 (REPEATABLE READ)
        return r

    def test_order_saves_and_stock_decreases(self):
        before = self.stock("아메리카노")
        r = self.order(self.conn, "아메리카노", 2, size="L", shots=1)
        self.assertEqual(r["total"], (3000 + 500 + 500) * 2)
        self.assertEqual(r["order_no"], 1)
        self.assertEqual(self.stock("아메리카노"), before - 2)
        orders = [o for o in shop.list_orders(self.conn, ["new"]) if o["id"] == r["id"]]
        self.assertEqual(orders[0]["items"][0]["name"], "아메리카노")
        self.assertEqual(orders[0]["items"][0]["size"], "L")

    def test_order_no_counts_up_per_day(self):
        nos = [self.order(self.conn, "마카롱")["order_no"] for _ in range(3)]
        self.assertEqual(nos, [1, 2, 3])

    def test_not_enough_stock_rolls_back_everything(self):
        shop.update_menu(self.conn, self.menu["치즈케이크"]["id"], stock=2)
        cake, tea = self.stock("치즈케이크"), self.stock("아이스티")
        items = [{"menu_id": self.menu["아이스티"]["id"], "qty": 1}, {"menu_id": self.menu["치즈케이크"]["id"], "qty": 3}]
        with self.assertRaises(shop.OrderError) as e:
            shop.place_order(self.conn, items, day=DAY)
        self.assertEqual(e.exception.status, 409)
        self.assertIn("치즈케이크", str(e.exception))
        self.assertEqual((self.stock("치즈케이크"), self.stock("아이스티")), (cake, tea))   # 아이스티도 안 줄었음
        self.assertEqual(len(shop.list_orders(self.conn, ["new"], day=DAY)), 0)

    def test_sold_out_rejected(self):
        shop.update_menu(self.conn, self.menu["핫초코"]["id"], sold_out=True)
        with self.assertRaises(shop.OrderError) as e:
            self.order(self.conn, "핫초코")
        self.assertEqual(e.exception.status, 409)
        self.assertFalse({m["name"]: m for m in shop.list_menu(self.conn)}["핫초코"]["available"])

    def test_stock_zero_is_not_available(self):
        shop.update_menu(self.conn, self.menu["마카롱"]["id"], stock=1)
        self.order(self.conn, "마카롱")
        self.assertFalse({m["name"]: m for m in shop.list_menu(self.conn)}["마카롱"]["available"])

    def test_unknown_menu(self):
        with self.assertRaises(shop.OrderError):
            shop.place_order(self.conn, [{"menu_id": 999999, "qty": 1}], day=DAY)
        with self.assertRaises(shop.OrderError):
            shop.place_order(self.conn, [], day=DAY)

    def test_status_change(self):
        r = self.order(self.conn, "크루아상")
        self.assertEqual(shop.set_status(self.conn, r["id"], "cooking")["status"], "cooking")
        with self.assertRaises(shop.OrderError) as e:
            shop.set_status(self.conn, r["id"], "picked")
        self.assertEqual(e.exception.status, 409)
        with self.assertRaises(shop.OrderError) as e:
            shop.set_status(self.conn, 999999, "cooking")
        self.assertEqual(e.exception.status, 404)

    def test_stock_never_negative_two_connections(self):
        # 마지막 1개를 두 키오스크가 동시에 사기
        shop.update_menu(self.conn, self.menu["딸기라테"]["id"], stock=1)
        results = []

        def buy():
            conn = self.db.connect()
            try:
                self.order(conn, "딸기라테")
                results.append("ok")
            except shop.OrderError as e:
                results.append(e.status)
            finally:
                conn.close()

        threads = [threading.Thread(target=buy) for _ in range(2)]
        for t in threads: t.start()
        for t in threads: t.join()
        self.assertEqual(sorted(results, key=str), [409, "ok"])
        self.assertEqual(self.stock("딸기라테"), 0)

    def test_update_menu_validates(self):
        mid = self.menu["아이스티"]["id"]
        self.assertEqual(shop.update_menu(self.conn, mid, price=3200)["price"], 3200)
        for bad in [{"price": -1}, {"stock": -5}]:
            with self.assertRaises(shop.OrderError):
                shop.update_menu(self.conn, mid, **bad)
        shop.update_menu(self.conn, mid, price=self.menu["아이스티"]["price"])

    def test_stats_empty_day(self):
        s = shop.today_stats(self.conn, day=DAY)
        self.assertEqual((s["sales"], s["count"], s["avg"]), (0, 0, 0))
        self.assertEqual(s["by_hour"], [0] * 24)
        self.assertEqual(s["top"], [])

    def test_stats_after_orders(self):
        self.order(self.conn, "아메리카노", 2)            # 6000
        self.order(self.conn, "치즈케이크", 1)            # 5000
        self.order(self.conn, "아메리카노", 1, size="L")  # 3500
        s = shop.today_stats(self.conn, day=DAY)
        self.assertEqual((s["sales"], s["count"], s["avg"]), (14500, 3, 4833))
        self.assertEqual(sum(s["by_hour"]), 14500)
        self.assertEqual(s["top"][0], {"name": "아메리카노", "qty": 3, "sales": 9500})


if __name__ == "__main__":
    unittest.main()
