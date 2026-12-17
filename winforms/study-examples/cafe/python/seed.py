"""오늘 예시 주문 30개 넣기 (관리자 웹 차트가 비어 있지 않게).

    .venv\\Scripts\\python seed.py

주문은 진짜 키오스크와 같은 shop.place_order 로 넣고(재고도 줄어요), 시각만 오늘 아침부터 고르게 바꿔요.
대부분은 '픽업 완료', 마지막 4개는 주방 화면에서 볼 수 있게 접수 · 조리 중 · 완료로 남겨요.
"""
import datetime as dt
import random

import db
import shop


def main():
    rnd = random.Random(24)
    conn = db.connect()
    menu = [m for m in shop.list_menu(conn) if m["available"]]
    now = dt.datetime.now().replace(microsecond=0)
    start = max(now.replace(hour=8, minute=0, second=0), now - dt.timedelta(hours=8))
    span = max((now - dt.timedelta(minutes=20) - start).total_seconds(), 60)
    times = sorted(start + dt.timedelta(seconds=rnd.uniform(0, span)) for _ in range(26))
    times += [now - dt.timedelta(minutes=m) for m in (14, 6, 3, 1)]   # 14분 전 주문은 주방에서 빨간 카드
    states = ["picked"] * 26 + ["done", "cooking", "new", "new"]

    made = 0
    for when, state in zip(times, states):
        items = []
        for m in rnd.sample(menu, rnd.choice([1, 1, 2, 3])):
            item = {"menu_id": m["id"], "qty": rnd.choice([1, 1, 1, 2])}
            if m["has_options"]:
                item.update(size=rnd.choice("RRL"), shots=rnd.choice([0, 0, 1]))
            items.append(item)
        try:
            r = shop.place_order(conn, items)
        except shop.OrderError as e:
            print("건너뜀:", e)
            continue
        with conn.cursor() as cur:
            cur.execute("UPDATE orders SET created_at = %s, status = %s WHERE id = %s", (when, state, r["id"]))
        conn.commit()
        made += 1
    conn.close()
    print(f"예시 주문 {made}개를 넣었어요.")


if __name__ == "__main__":
    main()
