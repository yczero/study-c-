# 25 영화관 좌석 예매 (심화 프로젝트)

[← 예제 모음으로](../../../README.md) · [서버 · DB README →](../../../cinema/README.md)

좌석표를 눌러서 영화를 예매하는 프로그램이에요. 창을 두 개 띄워서, **같은 좌석을 두 사람이 동시에 고르면 어떻게 되는지** 볼 수 있어요.

```
예매 창 A(C#) ──"E7 잡아 주세요"──▶ 파이썬 서버(FastAPI) ──▶ MySQL
                                          │
예매 창 B(C#) ◀── "좌석이 바뀌었어요"(SSE) ─┘   → B의 E7이 바로 회색
```

서버와 이야기하는 방법(HttpClient, async/await, 실시간 알림)은 [24 카페 주문 시스템](../24_Cafe/README.md)과 같아요. 24번을 먼저 보고 오면 쉬워요.

**새로 나오는 것**
- **컨트롤 직접 만들기(`Control` 상속)**: 좌석 112개를 버튼 112개가 아니라 컨트롤 하나에 전부 그리기
- **좌표 계산 두 방향**: 좌석 번호 → 네모 위치(그리기), 마우스 위치 → 좌석 번호(클릭)
- **키보드로도 쓰기**: 화살표로 이동, 스페이스로 고르기 (`IsInputKey`)
- **5분 잡아 두기**: 남은 시간 표시, 시간이 끝나면 저절로 풀기
- **늦게 온 대답 버리기**: `await`하는 사이 다른 상영을 골랐으면 옛날 대답은 쓰지 않기
- **예매표 인쇄**: `PrintDocument` 상속 + `PrintPreviewDialog`

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [CinemaForm.cs](CinemaForm.cs) | 예매 창: 상영표, 좌석 누르기, 남은 시간, 예매 |
| [CinemaForm.Designer.cs](CinemaForm.Designer.cs) | 배치 |
| [SeatMap.cs](SeatMap.cs) | 좌석표 컨트롤 (그리기 · 마우스 · 키보드). 서버는 몰라요 |
| [CinemaApi.cs](CinemaApi.cs) | 서버와 이야기하는 곳. 데이터 모양(record) |
| [TicketDocument.cs](TicketDocument.cs) | 예매표 한 장 그리기 |

메인 메뉴의 **25** 버튼을 누르면 예매 창 두 개가 나란히 떠요 ([Form1.cs](../../Form1.cs)의 `OpenCinema`).

## 따라 해 보기

준비(DB 만들기)와 서버 켜는 법은 [cinema/README.md](../../../cinema/README.md#처음-한-번-준비)에 있어요.

1. 서버를 켜고 메뉴에서 **25**를 눌러요. 두 창 아래에 **● 서버 연결됨**이 보이면 준비 끝.
2. 두 창 모두 날짜를 **내일**로 바꾸고 같은 상영을 골라요. (오늘 이미 시작한 상영은 예매할 수 없어요)
3. 왼쪽 창에서 좌석 세 개를 눌러요 → 노란색 ✓. 오른쪽 창에서는 바로 회색 …으로 바뀌어요.
4. 오른쪽 창에서 그 회색 좌석을 눌러 보세요 → "E8 좌석은 방금 다른 분이 골랐어요."
5. 왼쪽 창에서 노란 좌석을 다시 누르면 놓아져요. 오른쪽에서 바로 파란색으로 돌아와요.
6. 청소년을 1로 바꾸면 금액이 바뀌어요. **예매하기 → 확인 → 예**를 누르면 예매표가 보여요. 두 창 모두 그 좌석이 ×로 바뀌어요.
7. 좌석을 하나 고르고 창을 닫아 보세요. 다른 창에서 바로 풀려요. 5분 동안 그냥 둬도 풀려요.
8. 좌석표를 한 번 누른 다음 **화살표**와 **스페이스**로도 골라 보세요.

> 아래 그림은 모두 **실제로 실행해서 찍은 화면**이에요. 빨간 번호는 표의 번호와 같아요.

## 두 창으로 동시에 고르기

![창 두 개](../../../images/25-two.png)

| 번호 | 무엇 |
| --- | --- |
| 1 · 2 | 왼쪽 창이 고른 E7~E9(노랑)가 오른쪽 창에는 "다른 분이 고르는 중"(회색)으로 보여요 |
| 3 · 4 | 반대로 오른쪽 창이 고른 D5 · D6은 왼쪽 창에서 회색이에요 |
| 5 | 오른쪽 창에서 E8을 눌렀을 때 서버가 거절한 이유 |

## 예매 창

![예매 창](../../../images/25-main.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `dtpDate` | DateTimePicker | 오늘 ~ 6일 뒤 (`MinDate`, `MaxDate`). 바꾸면 잡은 좌석을 놓고 상영표를 다시 읽어요 | [CinemaForm.cs:68](CinemaForm.cs#L68) |
| 2 | `lvShows` | ListView | 상영표. 남은 좌석 수가 실시간으로 바뀌어요 | [CinemaForm.cs:75](CinemaForm.cs#L75) |
| 3 | 내 좌석 | `seatMap1` (SeatMap) | 노랑 ✓. 다시 누르면 놓기 | [CinemaForm.cs:155](CinemaForm.cs#L155) |
| 4 | 남이 고르는 중 | 〃 | 회색 … | [SeatMap.cs:113](SeatMap.cs#L113) |
| 5 | 예매된 좌석 | 〃 | 어두운 색 ×. 색을 구별하기 어려워도 알 수 있게 글자도 달라요 | [SeatMap.cs:93](SeatMap.cs#L93) |
| 6 | `pnlFree` ~ `lblSold` | Panel + Label | 색 설명. 좌석표와 같은 `ColorOf`를 써서 색이 어긋나지 않아요 | [CinemaForm.cs:33](CinemaForm.cs#L33) |
| 7 | `lblSeats` | Label | 고른 좌석 (A1 → A2 → A10 순서) | [CinemaForm.cs:182](CinemaForm.cs#L182) |
| 8 | `numTeens` | NumericUpDown | 청소년 수. `Maximum`을 고른 좌석 수로 바꿔서 더 많이 못 고르게 | [CinemaForm.cs:148](CinemaForm.cs#L148) |
| 9 | `lblTime` | Label | 남은 시간. 1분 아래면 빨간색 | [CinemaForm.cs:191](CinemaForm.cs#L191) |
| 10 | `lblTotal` | Label | 금액. **보여 주기만** 하고, 진짜 금액은 서버가 계산해요 | [CinemaForm.cs:182](CinemaForm.cs#L182) |
| 11 | `btnBook` | Button | 확인 창 → 예매 → 예매표 | [CinemaForm.cs:212](CinemaForm.cs#L212) |
| 12 | `lblConn` | ToolStripStatusLabel | 실시간 알림 연결 상태 | [CinemaForm.cs:56](CinemaForm.cs#L56) |

## 예매 완료와 예매표

![예매 완료](../../../images/25-done.png)

![예매표](../../../images/25-ticket.png)

- `TicketDocument`는 `PrintDocument`를 상속해서 `OnPrintPage`에 한 번만 그려요. 미리 보기와 진짜 인쇄가 **같은 코드**를 써요. → [TicketDocument.cs:16](TicketDocument.cs#L16)
- 좌석을 많이 골라 글자가 길어지면 줄이 바뀌므로, `MeasureString`으로 높이를 재서 다음 줄 위치를 정해요. → [TicketDocument.cs:28](TicketDocument.cs#L28)
- 프린터가 하나도 없는 컴퓨터에서는 오류 대신 안내 창이 떠요. → [CinemaForm.cs:240](CinemaForm.cs#L240)

## 기능 흐름 따라가기

**1. 좌석표 그리기** ([SeatMap.cs:69](SeatMap.cs#L69))

`Control`을 상속하면 빈 네모 하나가 생겨요. 무엇을 그릴지는 `OnPaint`에 전부 직접 써요.

1. `SeatRect(칸, 줄)`이 그 좌석의 네모 위치를 계산해요. 양쪽 통로는 반 칸씩 띄워요. ([SeatMap.cs:48](SeatMap.cs#L48))
2. 한 칸 크기(`Cell`)는 창 크기로 정해요. 창을 키우면 좌석도 커져요. ([SeatMap.cs:46](SeatMap.cs#L46))
3. 좌석이 바뀌면 직접 그리지 않고 `Invalidate()`로 "다시 그려 주세요"라고 부탁해요. ([SeatMap.cs:34](SeatMap.cs#L34))
4. `OptimizedDoubleBuffer`: 안 보이는 곳에 다 그린 다음 한 번에 보여 줘서 깜박이지 않아요. ([SeatMap.cs:20](SeatMap.cs#L20))

**2. 어느 좌석을 눌렀나** ([SeatMap.cs:59](SeatMap.cs#L59))

버튼이 아니라서 "E7이 눌렸다"는 이벤트가 없어요. 마우스 위치가 들어 있는 네모를 찾아요. **그릴 때 쓴 `SeatRect`를 그대로** 쓰기 때문에 그림과 클릭 위치가 어긋나지 않아요. 찾으면 직접 만든 이벤트 `SeatClicked`로 폼에 알려요.

화살표 키는 원래 "다음 컨트롤로 이동"에 쓰여요. `IsInputKey`에서 "이 키는 내가 쓸게요"라고 해야 `OnKeyDown`으로 와요. ([SeatMap.cs:152](SeatMap.cs#L152))

**3. 좌석을 누르면** ([CinemaForm.cs:155](CinemaForm.cs#L155))

```csharp
var seats = _mine.Contains(seat) ? await _api.ReleaseAsync(show.Id, date, seat)   // 내 좌석이면 놓기
                                 : await _api.HoldAsync(show.Id, date, seat);     // 아니면 5분 잡기
```

화면은 먼저 노랗게 칠하지 않아요. 서버가 잡아 준 **다음에** 서버가 준 좌석표를 그대로 그려요. 그래서 화면은 노란데 사실은 남이 산 좌석인 일이 없어요. `_busy`는 대답을 기다리는 동안 또 누르는 것을 막아요.

**4. 늦게 온 대답 버리기** ([CinemaForm.cs:129](CinemaForm.cs#L129))

상영 A의 좌석표를 기다리는 동안 상영 B를 고르면, A의 대답이 나중에 도착해서 B 화면을 덮을 수 있어요. 그래서 물어볼 때의 상영 번호와 날짜를 적어 두고, 대답이 왔을 때 지금과 같은지 확인해요.

**5. 남은 시간** ([CinemaForm.cs:201](CinemaForm.cs#L201))

서버는 끝나는 시각이 아니라 **"298초 남음"** 을 알려 줘요. 내 컴퓨터 시계가 틀려도 상관없어요. 1초마다 화면을 고치고, 0이 되면 서버에서 좌석표를 다시 읽어요. 남이 잡은 좌석이 끝나는 시각도 같이 봐서, 그 좌석도 저절로 파란색으로 돌아와요.

**6. 창 닫기** ([CinemaForm.cs:256](CinemaForm.cs#L256))

잡은 좌석을 놓고 나가요. 프로그램이 갑자기 꺼져서 못 놓아도 5분 뒤에는 서버가 풀어 줘요.

## 확인한 것

프로그램으로 창 두 개를 띄워 아래를 확인했어요. (모두 통과)

- 서버가 꺼져 있으면 안내만 뜨고, 서버를 켜면 저절로 연결. 쓰는 중에 껐다 켜도 두 창 모두 다시 연결
- 한 창에서 고르면 다른 창에서 회색, 남은 좌석 수도 바뀜. 그 좌석을 누르면 거절 이유가 보임
- 다시 누르면 놓기, 키보드(→ ↓ 스페이스)로 고르기
- 3석 중 청소년 1명 = 39,000원 → 예매 → 예매표 미리 보기 → 두 창 모두 ×
- 시간이 끝나면 두 창에서 풀리고 안내가 뜸 (5분을 4초로 줄여서 확인)
- 다른 상영으로 옮기거나 창을 닫으면 잡은 좌석이 풀림

종이에 진짜로 인쇄하는 것은 확인하지 않았어요. (미리 보기까지)

## 직접 해 보기

- 마우스를 끌어서 옆 좌석 여러 개를 한 번에 고르기 (`OnMouseMove`에서 왼쪽 버튼이 눌려 있는지)
- 가운데 줄은 "프라임석"으로 1,000원 비싸게: 좌석표에 테두리 색, 서버의 `total_price` 고치기
- 예매 번호로 찾아서 **예매 취소**하기 (서버에 `DELETE /api/bookings/{번호}` 추가)
- 예매표에 QR 코드 모양 네모 그려 넣기 (`FillRectangle` 반복)
