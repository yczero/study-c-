# 25 영화관 좌석 예매 — 서버 · DB

[← 예제 모음으로](../README.md) · [예매 창(C#) README →](../WinFormsStudy/Projects/25_Cinema/README.md)

25번의 뒤쪽 절반이에요. 예매 창(C#)이 "이 좌석 잡아 주세요"라고 하면, 파이썬 서버가 MySQL에 물어보고 된다 · 안 된다를 정해요.

**24번 카페와 다른 점**
- 카페는 **재고 숫자**를 줄였지만, 영화관은 **좌석 하나가 DB 한 줄**이에요. 같은 좌석은 두 줄이 될 수 없게 `PRIMARY KEY`가 막아 줘요.
- 사기 전에 **5분 동안 잡아 두는 단계**가 있어요. 시간이 지나면 저절로 풀려야 해요.

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [sql/mysql.sql](sql/mysql.sql) | DB · 계정 · 테이블 4개 · 예시 상영 8개 |
| [python/make_setup.py](python/make_setup.py) | 비밀번호를 만들어 `config.json`과 `sql/setup_ready.sql`에 적기 |
| [python/db.py](python/db.py) | `config.json` 읽기, DB 연결 |
| [python/booking.py](python/booking.py) | **규칙 전부**: 상영표, 좌석 잡기 · 놓기, 예매 |
| [python/events.py](python/events.py) | 실시간 알림 보내기 (SSE). 24번과 같아요 |
| [python/api.py](python/api.py) | FastAPI 주소 6개 |
| [python/test_booking.py](python/test_booking.py) | 검사 10개 |
| `config.example.json` | 설정 예시. 진짜 `config.json`은 깃허브에 안 올라가요 |

## 처음 한 번 준비

필요한 것: MySQL 8, Python 3.9 이상. 모두 `cinema\python` 폴더에서 해요.

**1. 파이썬 가상환경** — 24번 카페를 이미 설치했다면 건너뛰고, 아래 명령의 `.venv`를 `..\..\cafe\python\.venv`로 바꿔 쓰면 돼요. (필요한 패키지가 같아요)

```powershell
python -m venv .venv
.venv\Scripts\python -m pip install -r requirements.txt
```

**2. DB 만들기** (root 비밀번호를 몰라도 돼요)

```powershell
.venv\Scripts\python make_setup.py
```

MySQL Workbench에서 root로 들어가지는 연결을 열고, **File → Open SQL Script…** 로 `sql\setup_ready.sql`을 연 다음 ⚡ 실행하세요. 여러 번 실행해도 예매 기록은 지워지지 않아요.

**3. 검사**

```powershell
.venv\Scripts\python -m unittest -v
```

## 실행

```powershell
.venv\Scripts\python -m uvicorn api:app --port 8200
```

그다음 프로그램 메뉴에서 **25**를 눌러요. 따라 해 보기는 [25_Cinema README](../WinFormsStudy/Projects/25_Cinema/README.md#따라-해-보기)에 있어요.

## 서버 API

| 주소 | 하는 일 | 실패할 때 |
| --- | --- | --- |
| `GET /api/shows?date=` | 그날 상영표 + 남은 좌석 수 | 오늘 ~ 6일 뒤가 아니면 400 |
| `GET /api/shows/{id}/seats?date=&client=` | 빈 좌석이 아닌 좌석들 (`mine` / `held` / `sold`, 남은 초) | |
| `POST /api/shows/{id}/hold` | 좌석 하나 5분 잡기 `{"date", "client", "seat"}` | 남이 잡음 · 8석 넘음 · 이미 시작 **409**, 없는 좌석 400 |
| `POST /api/shows/{id}/release` | 놓기. `seat`이 없으면 내 것 전부 | |
| `POST /api/shows/{id}/book` | 예매 `{"date", "client", "seats", "teens"}` | 시간이 지났으면 **409**, 청소년 수가 이상하면 400 |
| `GET /api/events` | 실시간 알림 (SSE) | |

`client`는 예매 창마다 만드는 번호(GUID)예요. 서버는 이걸로 "내가 잡은 좌석"을 구별해요. 남의 좌석은 `held`라고만 알려 주고 **누구 번호인지는 알려 주지 않아요**. 번호를 알면 남의 좌석을 놓아 버릴 수 있으니까요. ([python/booking.py:60](python/booking.py#L60))

## DB 테이블

| 테이블 | 주요 칸 | 메모 |
| --- | --- | --- |
| `halls` | name, rows_n, cols_n | 1관 8줄 × 14칸, 2관 6줄 × 10칸 |
| `shows` | title, rating, hall_id, start_time | 날마다 같은 시간에 상영해서 날짜 칸이 없어요 |
| `bookings` | show_id, show_date, adults, teens, total | 예매 한 번 = 한 줄 |
| `seats` | **(show_id, show_date, seat)**, holder, held_until, booking_id | 잡혔거나 팔린 좌석만 한 줄. 줄이 없으면 빈 좌석 ([sql/mysql.sql:48](sql/mysql.sql#L48)) |

## 기능 흐름 따라가기

**1. 좌석의 세 단계**

```
빈 좌석 ──hold──▶ 잡음 ──book──▶ 팔림
(줄 없음) ◀─release─ (holder, held_until)   (booking_id)
          ◀─5분 지남─
```

**2. 같은 좌석을 동시에 누르면** ([python/booking.py:73](python/booking.py#L73))

잡기 · 놓기 · 예매는 모두 그 상영의 줄을 `FOR UPDATE`로 잠그고 시작해요. 그래서 같은 상영을 건드리는 요청은 **한 줄로 서서** 차례대로 처리돼요.

1. A가 잠금을 얻고 E8이 비었는지 확인 → `seats`에 한 줄 넣고 커밋
2. B는 A가 끝날 때까지 기다렸다가 확인 → 이미 줄이 있음 → 409 "E8 좌석은 방금 다른 분이 골랐어요."

코드에 실수가 있어서 확인을 빠뜨려도, `PRIMARY KEY`가 같은 좌석의 두 번째 줄을 거절해요. ([sql/mysql.sql:55](sql/mysql.sql#L55)) 검사 `test_two_windows_same_seat_same_time`은 좌석 10개를 두 연결로 동시에 잡아서 항상 한쪽만 성공하는지 봐요. ([python/test_booking.py:139](python/test_booking.py#L139))

**3. 5분은 누가 재나요?**

- 시간은 항상 MySQL의 `NOW()`로 재요. 예매 창 컴퓨터의 시계는 믿지 않아요.
- 5분은 **첫 좌석부터** 세요. 좌석을 더 골라도 늘어나지 않아서, 계속 붙잡아 둘 수 없어요. ([python/booking.py:131](python/booking.py#L131))
- 시간이 끝나는 순간 지워 주는 프로그램은 따로 없어요. 읽을 때는 `held_until > NOW()`인 줄만 보고, 바꿀 때 지난 줄을 치워요. ([python/booking.py:93](python/booking.py#L93))

**4. 예매** ([python/booking.py:144](python/booking.py#L144))

예매 창이 보낸 좌석 목록과 지금 서버에 잡혀 있는 좌석이 **똑같을 때만** 팔아요. 5분이 막 지났다면 다르므로 409로 거절해요. 금액은 화면이 보낸 값을 받지 않고 서버가 계산해요. ([python/booking.py:29](python/booking.py#L29))

예매 저장과 좌석을 "팔림"으로 바꾸는 일은 트랜잭션 하나예요. 돈은 냈는데 좌석이 없는 일이 생기지 않아요.

## 확인한 것

파이썬 검사 10개를 새로 만든 MySQL 8에서 모두 통과했어요: 좌석 이름 검사, 금액, 날짜 범위, 내 것 · 남의 것 구별, 남의 좌석은 못 놓음, 시간이 지나면 풀림, 좌석을 더 골라도 시간이 안 늘어남, 예매 뒤 다시 팔리지 않음, 8석 제한, 남은 좌석 수, **두 창이 동시에 같은 좌석**.

## 직접 해 보기

- 예매 취소: 상영 시작 20분 전까지만 (`bookings`를 지우면 `ON DELETE CASCADE`로 `seats`도 같이 지워져요)
- 조조 할인: 11시 전 상영은 3,000원 싸게 (`total_price`에 시작 시간을 넘기기)
- 날짜마다 상영표가 다르게: `shows`에 `show_date` 칸을 넣으면 어디를 고쳐야 할까요?
