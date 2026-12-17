# 24 카페 주문 시스템 — 서버 · DB · 관리자 웹

[← 예제 모음으로](../README.md) · [키오스크 · 주방(C#) README →](../WinFormsStudy/Projects/24_Cafe/README.md)

24번의 뒤쪽 절반이에요. **파이썬 서버(FastAPI)** 가 MySQL을 혼자 맡고, 키오스크 · 주방(C# WinForms)과 **관리자 웹(React)** 은 서버에 부탁만 해요.

```
키오스크(C#) ──주문(HTTP)──▶ 파이썬 서버(FastAPI, 8100번) ──▶ MySQL (cafe DB)
                                   │
주방(C#) ◀──── 실시간 알림(SSE) ────┤
관리자 웹(React, 5174번) ◀──────────┘
```

**왜 C#이 DB에 바로 붙지 않나요?**
- 규칙(가격, 재고, 상태 순서)이 **서버 한 곳**에만 있어서, 화면이 셋이어도 계산이 어긋나지 않아요.
- DB 비밀번호가 서버에만 있어요. 키오스크 PC마다 비밀번호를 넣지 않아도 돼요.
- "주문이 들어왔다"를 서버가 알고 있으니 다른 화면에 바로 알려 줄 수 있어요.

**새로 나오는 것**
- **트랜잭션**: 주문 저장 + 재고 줄이기를 한 덩어리로. 하나라도 안 되면 전부 되돌리기
- **`SELECT … FOR UPDATE`**: 동시에 주문해도 재고가 음수가 안 되게 줄 잠그기
- **FastAPI**: 함수에 주소를 붙이면 API가 돼요. 요청 모양 검사(pydantic), 오류를 JSON으로
- **SSE(Server-Sent Events)**: 서버 → 화면으로 알림 밀어 주기. 다른 스레드에서 보낸 알림을 안전하게 넘기기
- **React**: `useEffect`로 처음 읽기 + 알림 받기, 상태(`useState`)가 바뀌면 화면이 저절로 다시 그려짐, SVG로 차트 직접 그리기

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [sql/mysql.sql](sql/mysql.sql) | DB · 계정 · 테이블 3개 · 예시 메뉴 12개 |
| [python/make_setup.py](python/make_setup.py) | 비밀번호를 만들어 `config.json`과 `sql/setup_ready.sql`에 적기 (root 비밀번호 필요 없음) |
| [python/db.py](python/db.py) | `config.json` 읽기, DB 연결 |
| [python/shop.py](python/shop.py) | **규칙 전부**: 가격, 주문(트랜잭션), 상태 순서, 메뉴 고치기, 오늘 통계 |
| [python/events.py](python/events.py) | 실시간 알림 보내기 (SSE) |
| [python/api.py](python/api.py) | FastAPI 주소 7개. `shop.py`를 부르고 알림만 보내요 |
| [python/seed.py](python/seed.py) | 오늘 예시 주문 30개 |
| [python/test_shop.py](python/test_shop.py), [python/test_events.py](python/test_events.py) | 검사 21개 |
| [web/src/App.jsx](web/src/App.jsx) | 관리자 화면 (숫자 카드, 차트, 순위, 재고 부족, 메뉴 표) |
| [web/src/api.js](web/src/api.js) | 웹에서 서버와 이야기하는 곳 (C#의 `CafeApi.cs`와 같은 역할) |
| [web/src/SalesChart.jsx](web/src/SalesChart.jsx) | 시간대별 매출 막대 차트 (SVG) |
| [web/src/MenuTable.jsx](web/src/MenuTable.jsx) | 가격 · 재고 · 품절 고치기 |
| `config.example.json` | 설정 예시. 진짜 `config.json`은 깃허브에 안 올라가요 |

## 처음 한 번 준비

필요한 것: MySQL 8, Python 3.9 이상, Node.js

**1. 파이썬 가상환경** (`cafe\python`에서)

```powershell
python -m venv .venv
.venv\Scripts\python -m pip install -r requirements.txt
```

**2. DB 만들기 — root 비밀번호를 몰라도 돼요**

```powershell
.venv\Scripts\python make_setup.py
```

- `cafe` 계정 비밀번호를 무작위로 **새로** 만들어서 `config.json`과 `sql\setup_ready.sql` 두 곳에 똑같이 적어요. (둘 다 `.gitignore`에 있어서 깃허브에 안 올라가요)
- MySQL Workbench에서 root로 들어가지는 연결(비밀번호를 저장해 둔 연결)을 열고, **File → Open SQL Script…** 로 `sql\setup_ready.sql`을 연 다음 ⚡ 실행
- 이제 파이썬은 `config.json`의 비밀번호로 `cafe` 계정에 들어가요. 사람이 비밀번호를 외울 필요가 없어요.
- 비밀번호를 직접 정하고 싶으면 `config.json`의 `"password"`에 먼저 적어 두고 `make_setup.py`를 실행하면 그 값을 써요.

**3. 예시 주문 · 검사**

```powershell
.venv\Scripts\python seed.py
.venv\Scripts\python -m unittest -v
```

**4. 관리자 웹** (`cafe\web`에서)

```powershell
npm install
```

## 실행

```powershell
cd cafe\python; .venv\Scripts\uvicorn api:app --port 8100
```

```powershell
cd cafe\web; npm run dev
```

브라우저로 `http://localhost:5174`, 프로그램 메뉴에서 **24** → 키오스크 · 주방. 따라 해 보기는 [24_Cafe README](../WinFormsStudy/Projects/24_Cafe/README.md#따라-해-보기-처음-한-번-준비--실행)에 있어요.

## 관리자 웹

> 실제로 실행해서 찍은 화면이에요.

![관리자 웹](../images/24-web.png)

| 번호 | 무엇 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | 연결 표시 | `EventSource`가 열리면 초록. 끊기면 브라우저가 알아서 다시 연결해요 | [web/src/api.js:18](web/src/api.js#L18) |
| 2 | 숫자 카드 | 오늘 매출 · 주문 수 · 평균 금액 (`GET /api/stats/today`) | [python/shop.py:190](python/shop.py#L190) |
| 3 | 시간대별 매출 | SVG 막대. 주문이 있는 시간 앞뒤만 보여 주고, 모두 0이어도 0으로 나누지 않게 | [web/src/SalesChart.jsx:10](web/src/SalesChart.jsx#L10) |
| 4 | 많이 팔린 메뉴 | 오늘 수량 순 5개 (`order_items`를 메뉴 이름으로 GROUP BY) | [python/shop.py:190](python/shop.py#L190) |
| 5 | 재고 부족 | 재고 5개 이하 | [python/shop.py:190](python/shop.py#L190) |
| 6 | 메뉴 관리 | 메뉴 12개. 품절이거나 재고 0이면 회색 글자 | [web/src/MenuTable.jsx](web/src/MenuTable.jsx) |
| 7 | 가격 · 재고 칸 | 고치면 그 줄의 **저장**이 켜지고, 옆에 원래 값이 보여요 | [web/src/MenuTable.jsx](web/src/MenuTable.jsx) |
| 8 | 품절 | 체크하면 바로 저장 → 키오스크 버튼이 바로 회색 | [python/api.py:74](python/api.py#L74) |
| 9 | 저장 | `PATCH /api/menu/{id}` → 서버가 `menu_changed` 알림 → 모든 화면이 다시 읽음 | [python/api.py:74](python/api.py#L74) |

**새로 고침 버튼이 없는 이유**: 처음 한 번 읽고([web/src/App.jsx:26](web/src/App.jsx#L26)), 그 뒤로는 알림이 올 때마다 다시 읽어요. 몇 초마다 서버에 묻지(polling) 않아요.

## 서버 API

| 주소 | 하는 일 | 실패할 때 |
| --- | --- | --- |
| `GET /api/menu` | 메뉴 전체. `available` = 지금 주문 가능 | |
| `PATCH /api/menu/{id}` | `{"price"?, "stock"?, "sold_out"?}` | 음수 400, 없는 메뉴 404 |
| `POST /api/orders` | `{"items": [{"menu_id", "qty", "size"?, "shots"?}]}` → `{"id", "order_no", "total"}` | 잘못된 값 400, 재고 · 품절 **409** |
| `GET /api/orders?status=new,cooking,done` | 주방 · 키오스크가 읽는 주문 목록 (항목 포함) | |
| `PATCH /api/orders/{id}` | `{"status": "cooking"}` | 순서를 건너뛰면 **409**, 없는 주문 404 |
| `GET /api/stats/today` | 매출 · 시간대별 · 순위 · 재고 부족 | |
| `GET /api/events` | 실시간 알림 (SSE) | |

모든 실패는 `{"detail": "화면에 그대로 보여 줄 글자"}` 모양이에요([python/api.py:42](python/api.py#L42)). DB에 못 붙으면 503 "DB에 연결할 수 없어요"([python/api.py:30](python/api.py#L30)).

## DB 테이블 ([sql/mysql.sql](sql/mysql.sql))

| 테이블 | 주요 칸 | 메모 |
| --- | --- | --- |
| `menu` | category, name, price, stock, sold_out, has_options | `stock`이 0이면 품절로 보여요. `sold_out`은 관리자가 일부러 끈 것 |
| `orders` | order_date, order_no, status, total, created_at | `(order_date, order_no)`는 겹치면 안 됨 → 주문번호는 날마다 1번부터 ([sql/mysql.sql:35](sql/mysql.sql#L35)) |
| `order_items` | order_id, menu_id, **name**, size, shots, qty, **line_total** | 이름 · 금액을 주문 때 값으로 **복사**. 나중에 가격이 바뀌어도 지난 매출은 그대로 |

## 기능 흐름 따라가기

**1. 가격은 서버가 다시 계산** ([python/shop.py:26](python/shop.py#L26))

기본가 + 큰 사이즈 500원 + 샷 1개당 500원(최대 2개), 수량 1~20. 키오스크가 `"price": 1`을 몰래 보내도 무시하고 DB 가격으로 계산해요. 케이크에 사이즈를 붙여 보내면 400 "치즈케이크은(는) 옵션을 고를 수 없어요."

**2. 주문 한 번 = 트랜잭션 하나** ([python/shop.py:90](python/shop.py#L90))

```
BEGIN
  SELECT … FROM menu WHERE id IN (…) FOR UPDATE    ← 이 메뉴 줄들 잠금
  재고 · 품절 확인 → 모자라면 ROLLBACK, 409
  SELECT MAX(order_no)+1 … FOR UPDATE              ← 오늘 주문번호
  INSERT orders, INSERT order_items
  UPDATE menu SET stock = stock - 수량
COMMIT
```

아이스티 1잔 + 치즈케이크 3개를 주문했는데 치즈케이크가 2개뿐이면, **아이스티 재고도 안 줄어요**. 주문도 안 남아요. 반쯤 된 주문이 생기지 않는 게 트랜잭션이에요. (검사: `test_not_enough_stock_rolls_back_everything` [python/test_shop.py:101](python/test_shop.py#L101))

### 재고가 음수가 안 되는 이유

키오스크 두 대가 마지막 남은 딸기라테를 동시에 주문하면?

1. A가 `FOR UPDATE`로 딸기라테 줄을 잠가요 ([python/shop.py:110](python/shop.py#L110))
2. B도 같은 줄을 잠그려다 **A가 커밋할 때까지 기다려요**
3. A: 재고 1 → 주문 저장, 재고 0, 커밋
4. B: 이제 줄을 읽으면 재고 0 → 409 "딸기라테은(는) 품절이에요."

잠그지 않으면 둘 다 "재고 1"을 읽고 둘 다 팔아서 재고가 −1이 돼요. (검사: 두 연결로 동시에 주문 `test_stock_never_negative_two_connections` [python/test_shop.py:140](python/test_shop.py#L140))

주문이 몰리면 MySQL이 교착 상태(1213)나 같은 주문번호(1062)로 하나를 거절할 수 있어서, 그때는 처음부터 3번까지 다시 해요. ([python/shop.py:99](python/shop.py#L99))

**3. 상태 순서** ([python/shop.py:44](python/shop.py#L44), [python/shop.py:173](python/shop.py#L173))

`new`(접수) → `cooking`(조리 중) → `done`(완료 = 픽업 대기) → `picked`(픽업 완료). 바로 다음 것으로만 갈 수 있어요. 주방 화면 두 개가 같은 주문을 동시에 누르면 두 번째는 409.

**4. 실시간 알림 보내기** ([python/events.py](python/events.py))

- 화면 하나가 `/api/events`를 열 때마다 큐(`asyncio.Queue`)를 하나 만들어 목록에 넣어요 ([python/events.py:27](python/events.py#L27)).
- 주문 API는 일반 `def`라서 FastAPI가 **다른 스레드**에서 돌려요. 그래서 큐에 바로 넣지 않고 `loop.call_soon_threadsafe`로 이벤트 루프에 부탁해요 ([python/events.py:25](python/events.py#L25)).
- 15초 동안 보낼 게 없으면 `: ping` (주석 줄)을 보내서 연결이 살아 있음을 알려요. 화면이 연결을 끊으면 `finally`에서 목록에서 빠져요.
- 알림에는 "무엇이 바뀌었다"만 넣고(`order_new`, `order_status`, `menu_changed`), 자세한 건 받은 쪽이 다시 읽어요. 알림 모양이 단순해서 C#과 웹이 같이 쓰기 쉬워요.

**WebSocket이 아니라 SSE인 이유**: 알림은 서버 → 화면 한 방향뿐이에요. SSE는 그냥 HTTP라서 패키지를 더 깔지 않아도 되고, 브라우저는 `EventSource` 한 줄, C#은 줄 단위로 읽으면 돼요. 화면 → 서버는 보통 HTTP 요청으로 충분해요.

## 확인한 것

- 파이썬 검사 21개 통과 (DB 11개 포함): 가격 계산 · 잘못된 값 거절, 주문 저장과 재고 감소, 모자라면 전부 되돌리기, 주문번호 1 · 2 · 3, 품절 · 재고 0, 상태 순서, **동시 주문에서 한쪽만 성공**, 빈 날 통계 0, 알림이 다른 스레드에서 와도 전달 · 끊으면 목록에서 빠짐
- curl: 가격을 조작해 보내도 4,000원으로 계산, 케이크 옵션 400, 수량 99 → 400, 없는 주문 404, 주문하면 SSE로 `order_new` + `menu_changed`
- 관리자 웹: 마카롱 재고를 3으로 바꾸고 저장 → 재고 부족 목록에 바로 나타남

## 직접 해 보기

- 하루 매출을 날짜별로 보는 화면 (`/api/stats?day=2026-12-17`, 웹에 날짜 고르기)
- 메뉴 추가 · 삭제 API와 웹 화면 (지난 주문의 `menu_id`가 있어서 삭제 대신 "판매 중지" 칸이 나을 수도)
- 관리자 웹에 간단한 비밀번호 (FastAPI `Depends`로 헤더 검사)
- 재료 재고: 아메리카노 1잔 = 원두 20g처럼 레시피 테이블을 두고 재료를 줄이기
- 서버를 다른 PC에서 켜고, 키오스크의 서버 주소를 바꿔서 두 PC로 해 보기 (`CafeApi`의 주소, 방화벽 8100번)
