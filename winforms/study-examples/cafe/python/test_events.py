import asyncio
import threading
import unittest

from events import Broker


class BrokerTest(unittest.TestCase):
    def test_publish_from_other_thread_reaches_subscriber(self):
        async def run():
            b = Broker(ping_seconds=5)
            gen = b.subscribe()
            self.assertEqual(await gen.__anext__(), ": connected\n\n")
            threading.Thread(target=b.publish, args=({"type": "order_new", "order_no": 7},)).start()
            got = await asyncio.wait_for(gen.__anext__(), 2)
            await gen.aclose()
            return got, b.count
        got, left = asyncio.run(run())
        self.assertEqual(got, 'data: {"type": "order_new", "order_no": 7}\n\n')
        self.assertEqual(left, 0)   # 끊으면 목록에서 빠짐

    def test_ping_when_quiet(self):
        async def run():
            gen = Broker(ping_seconds=0.05).subscribe()
            await gen.__anext__()
            got = await gen.__anext__()
            await gen.aclose()
            return got
        self.assertEqual(asyncio.run(run()), ": ping\n\n")

    def test_two_subscribers_both_get_it(self):
        async def run():
            b = Broker(ping_seconds=5)
            g1, g2 = b.subscribe(), b.subscribe()
            await g1.__anext__(); await g2.__anext__()
            b.publish({"type": "menu_changed"})
            r = [await asyncio.wait_for(g.__anext__(), 2) for g in (g1, g2)]
            await g1.aclose(); await g2.aclose()
            return r
        self.assertEqual(len(set(asyncio.run(run()))), 1)


if __name__ == "__main__":
    unittest.main()
