"""실시간 알림 (SSE: Server-Sent Events).

화면들이 GET /api/events 를 열어 두면, 서버가 일이 생길 때마다 한 줄씩 밀어 준다.
    data: {"type": "seats", "show_id": 3, "date": "2026-12-27"}
    (빈 줄)
알림은 서버 → 화면 한 방향뿐이라 WebSocket 대신 SSE로 충분해요. 브라우저는 EventSource, C#은 줄 단위로 읽기.
"""
import asyncio
import json
import threading


class Broker:
    def __init__(self, ping_seconds=15.0):
        self.ping_seconds = ping_seconds
        self._subs = []               # (이벤트 루프, 큐) 목록. 연결 하나에 큐 하나
        self._lock = threading.Lock()

    def publish(self, event):
        """어느 스레드에서 불러도 된다. (FastAPI의 일반 def 함수는 다른 스레드에서 돌아요)"""
        text = f"data: {json.dumps(event, ensure_ascii=False)}\n\n"
        with self._lock:
            subs = list(self._subs)
        for loop, queue in subs:
            loop.call_soon_threadsafe(queue.put_nowait, text)

    async def subscribe(self):
        """연결 하나가 받을 글자들. 15초 동안 일이 없으면 ': ping' 을 보내 연결이 살아 있음을 알린다."""
        sub = (asyncio.get_running_loop(), asyncio.Queue())
        with self._lock:
            self._subs.append(sub)
        try:
            yield ": connected\n\n"
            while True:
                try:
                    yield await asyncio.wait_for(sub[1].get(), self.ping_seconds)
                except asyncio.TimeoutError:
                    yield ": ping\n\n"
        finally:   # 화면이 연결을 끊으면 여기로 와서 목록에서 빠진다
            with self._lock:
                self._subs.remove(sub)

    @property
    def count(self):
        return len(self._subs)
