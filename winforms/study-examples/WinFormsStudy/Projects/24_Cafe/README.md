# 24 카페 주문 시스템 (심화 프로젝트)

[← 예제 모음으로](../../../README.md) · [서버 · DB · 관리자 웹 README →](../../../cafe/README.md)

카페 하나를 통째로 돌리는 프로그램이에요. 화면이 세 개이고, 모두 **같은 DB**를 쓰는데 DB와 직접 이야기하는 건 파이썬 서버뿐이에요.

```
키오스크(C#) ──주문(HTTP)──▶ 파이썬 서버(FastAPI) ──▶ MySQL
                                   │
주방(C#) ◀──── 실시간 알림(SSE) ────┤
관리자 웹(React) ◀──────────────────┘
```

손님이 키오스크에서 주문하면 1초 안에 주방 화면에 카드가 뜨고 "띵" 소리가 나요. 주방에서 **완료**를 누르면 키오스크 위쪽 "준비된 번호"에 번호가 떠요. 관리자가 웹에서 품절을 켜면 키오스크 버튼이 바로 회색으로 바뀌어요.

**새로 나오는 것**
- **HttpClient + JSON**: 서버에 요청 보내고 대답 받기. `System.Text.Json`으로 `menu_id` ↔ `MenuId` 이름 자동 변환(`SnakeCaseLower`)
- **async / await**: 서버를 기다리는 동안 화면이 멈추지 않게. `async void`는 이벤트 처리기에만
- **실시간 알림 받기 (SSE)**: 연결을 열어 둔 채 서버가 보내는 줄을 하나씩 읽기, 끊기면 3초 뒤 다시 연결
- **서버 오류를 화면에 보여 주기**: 서버가 보낸 `{"detail": "..."}`를 예외(`CafeApiException`)로 바꿔 MessageBox에
- **record**: 서버가 주는 JSON 모양 그대로의 데이터 클래스
- 코드로 만드는 버튼 · 카드(`Panel`), 다 쓴 컨트롤 `Dispose`, `ListView` 자세히 보기, `ListBox.Format`
- 화면 셋이 규칙을 따로 갖지 않게 **규칙은 서버 한 곳에**(가격 다시 계산, 재고 확인, 상태 순서)

> 서버 · DB 쪽 이야기(트랜잭션, 재고가 음수가 안 되는 이유, SSE 보내는 법, React 화면)는 [cafe/README.md](../../../cafe/README.md)에 있어요.

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [CafeApi.cs](CafeApi.cs) | 서버와 이야기하는 곳은 여기뿐 (요청 · 오류 · 실시간 알림). 데이터 모양(record), 장바구니 한 줄 |
| [CafeKioskForm.cs](CafeKioskForm.cs) | 키오스크: 메뉴 버튼 만들기, 장바구니, 주문, 준비된 번호 |
| [CafeKioskForm.Designer.cs](CafeKioskForm.Designer.cs) | 키오스크 배치 (위 · 탭 · 오른쪽 장바구니 · 아래 상태) |
| [CafeOptionDialog.cs](CafeOptionDialog.cs) | 커피 옵션 창 (사이즈 · 샷 · 수량, 금액 미리 보기) |
| [CafeOptionDialog.Designer.cs](CafeOptionDialog.Designer.cs) | 옵션 창 배치 |
| [CafeKitchenForm.cs](CafeKitchenForm.cs) | 주방: 주문 카드 만들기, 상태 바꾸기, 늦은 주문 빨간색, 픽업 대기 |
| [CafeKitchenForm.Designer.cs](CafeKitchenForm.Designer.cs) | 주방 배치, 30초 타이머 |

- 메인 메뉴의 **24** 버튼 하나로 키오스크와 주방 창이 나란히 떠요 ([Form1.cs](../../Form1.cs)의 `OpenCafe`).
- 서버 주소는 `http://127.0.0.1:8100` ([CafeApi.cs:38](CafeApi.cs#L38)). **서버가 꺼져 있어도 창은 열리고**, 아래에 "서버에 연결할 수 없어요"가 떠요.

## 따라 해 보기 (처음 한 번 준비 → 실행)

**준비 (한 번만)** — 자세한 건 [cafe/README.md](../../../cafe/README.md#처음-한-번-준비)

1. `cafe\python`에서 `python make_setup.py` → MySQL Workbench(root로 들어가지는 연결)에서 `cafe\sql\setup_ready.sql`을 열고 ⚡ 실행
2. `python seed.py` → 오늘 예시 주문 30개 (관리자 웹 차트가 비어 있지 않게)

**실행**

1. 서버 켜기: `cafe\python`에서 `.venv\Scripts\uvicorn api:app --port 8100`
2. 관리자 웹 켜기: `cafe\web`에서 `npm run dev` → 브라우저로 `http://localhost:5174`
3. 프로그램 메뉴에서 **24**를 누르면 왼쪽에 키오스크, 오른쪽에 주방이 떠요. 둘 다 아래에 **● 서버 연결됨**이 보이면 준비 끝.
4. 키오스크에서 **카페라테**를 누르면 옵션 창이 떠요. 큰 사이즈 · 샷 1 · 수량 2 → **담기**. 디저트 탭에서 **크루아상**도 담아 보세요.
5. **결제하고 주문** → "주문번호 31번"이 뜨는 순간 주방에서 "띵" 소리와 함께 31번 카드가 생겨요. 관리자 웹의 매출 숫자도 같이 올라가요.
6. 주방에서 31번 **조리 시작**(노란 카드) → **완료**. 키오스크 위 "준비된 번호"에 31이 떠요.
7. 주방 오른쪽 픽업 대기에서 31번을 고르고 **픽업 완료** → 키오스크에서 번호가 사라져요.
8. 관리자 웹에서 **카푸치노 품절**에 체크 → 키오스크 카푸치노 버튼이 바로 회색 "품절"로 바뀌어요.
9. 서버 창에서 Ctrl+C로 서버를 꺼 보세요. 두 창 모두 **● 서버 연결 끊김 — 다시 연결하는 중…**으로 바뀌고, 서버를 다시 켜면 몇 초 안에 저절로 돌아와요.

> 아래 그림은 모두 **실제로 실행해서 찍은 화면**이에요. 빨간 번호는 표의 번호와 같아요.

## 키오스크

![키오스크](../../../images/24-kiosk.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `lblReady` | Label | 준비된 번호 (주방에서 완료한 주문). `order_status` 알림이 오면 다시 읽어요 | [CafeKioskForm.cs:203](CafeKioskForm.cs#L203) |
| 2 | `tabMenu` | TabControl | 커피 · 음료 · 디저트. 탭마다 FlowLayoutPanel 하나 | [CafeKioskForm.Designer.cs:93](CafeKioskForm.Designer.cs#L93) |
| 3 | 메뉴 버튼 | Button (코드로 만듦) | 서버에서 받은 메뉴로 만들어요. `Tag`에 메뉴(record)를 넣어 두고 클릭 때 꺼내 써요 | [CafeKioskForm.cs:59](CafeKioskForm.cs#L59) |
| 4 | 품절 버튼 | Button | `Available`이 false(품절 체크 또는 재고 0)면 회색 + `Enabled = false` | [CafeKioskForm.cs:83](CafeKioskForm.cs#L83) |
| 5 | `lvCart` | ListView | 장바구니. 같은 메뉴 + 같은 옵션이면 줄을 늘리지 않고 수량만 올려요 | [CafeKioskForm.cs:119](CafeKioskForm.cs#L119) |
| 6 | `btnPlus` ~ `btnClear` | Button | 고른 줄 수량 ＋ · －, 빼기, 전체 취소. 줄을 안 고르면 꺼져요 | [CafeKioskForm.cs:147](CafeKioskForm.cs#L147) |
| 7 | `lblTotal` | Label | 합계. **보여 주기만** 하고, 진짜 금액은 서버가 DB 가격으로 다시 계산해요 | [CafeApi.cs:21](CafeApi.cs#L21) |
| 8 | `btnOrder` | Button | 주문 보내기. 보내는 동안 꺼 둬서 두 번 눌러도 한 번만 주문돼요 | [CafeKioskForm.cs:176](CafeKioskForm.cs#L176) |
| 9 | `lblConn` | ToolStripStatusLabel | 실시간 알림 연결 상태 (초록 = 연결됨, 빨강 = 끊김 · 다시 연결 중) | [CafeKioskForm.cs:49](CafeKioskForm.cs#L49) |
| 10 | `lblMessage` | ToolStripStatusLabel | 메뉴 개수, 또는 서버 오류 글자 | [CafeKioskForm.Designer.cs:324](CafeKioskForm.Designer.cs#L324) |

## 커피 옵션 창

![옵션 창](../../../images/24-option.png)

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `grpSize` (`rdoRegular`, `rdoLarge`) | 보통 / 큰 사이즈 +500원 | [CafeOptionDialog.Designer.cs:46](CafeOptionDialog.Designer.cs#L46) |
| 2 | `nudShots` | 샷 추가 0~2 (`Maximum = 2`) | [CafeOptionDialog.Designer.cs:88](CafeOptionDialog.Designer.cs#L88) |
| 3 | `nudQty` | 수량 1~20 | [CafeOptionDialog.Designer.cs:107](CafeOptionDialog.Designer.cs#L107) |
| 4 | `lblPrice` | 한 잔 값 × 수량. 네 컨트롤이 이벤트 하나(`Option_Changed`)를 같이 써요 | [CafeOptionDialog.cs:24](CafeOptionDialog.cs#L24) |
| 5 | `btnOk` | `DialogResult = OK` → `ShowDialog`가 OK를 돌려줘요. 고른 값은 속성으로 꺼내 가요 | [CafeOptionDialog.cs:17](CafeOptionDialog.cs#L17) |

> 알아 두기: 디자이너 코드 안에서 `rdoRegular.Checked = true`를 하는 순간 `Option_Changed`가 불려요. 그래서 생성자에서 `_menu`를 `InitializeComponent()`보다 **먼저** 넣어요. ([CafeOptionDialog.cs:10](CafeOptionDialog.cs#L10))

## 주문 완료

![주문 완료](../../../images/24-order-done.png)

서버가 돌려준 주문번호와 금액이에요(`PlacedOrder`). 재고가 모자라거나 품절이면 서버가 **409**로 거절하고, 그 이유("치즈케이크 재고가 12개뿐이에요.")를 그대로 보여 준 다음 메뉴를 다시 읽어요. → [CafeKioskForm.cs:189](CafeKioskForm.cs#L189)

## 주방

![주방](../../../images/24-kitchen.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | 접수 카드 | Panel (코드로 만듦) | 흰 카드. 번호 · 몇 분 전 · 항목 · 버튼 | [CafeKitchenForm.cs:97](CafeKitchenForm.cs#L97) |
| 2 | 조리 중 카드 | Panel | 노란 카드 | [CafeKitchenForm.cs:108](CafeKitchenForm.cs#L108) |
| 3 | 늦은 카드 | Panel | 주문한 지 10분이 넘으면 빨간 카드 (접수 · 조리 중 모두) | [CafeKitchenForm.cs:101](CafeKitchenForm.cs#L101) |
| 4 | 카드 버튼 | Button | 조리 시작 → 완료. `Tag`에 주문을 넣어 두고 다음 상태를 정해요 | [CafeKitchenForm.cs:158](CafeKitchenForm.cs#L158) |
| 5 | `lstDone` | ListBox | 픽업 대기 (완료한 주문). `Format` 이벤트로 "27번 카페라테"처럼 보이게 | [CafeKitchenForm.cs:196](CafeKitchenForm.cs#L196) |
| 6 | `btnPicked` | Button | 손님이 가져가면 픽업 완료 → 키오스크 준비된 번호에서 빠져요 | [CafeKitchenForm.cs:167](CafeKitchenForm.cs#L167) |
| 7 | `lblConn` | ToolStripStatusLabel | 실시간 알림 연결 상태 | [CafeKitchenForm.Designer.cs:116](CafeKitchenForm.Designer.cs#L116) |
| 8 | `lblCounts` | ToolStripStatusLabel | 접수 · 조리 중 · 픽업 대기 개수 | [CafeKitchenForm.cs:93](CafeKitchenForm.cs#L93) |
| 9 | `lblMessage` | ToolStripStatusLabel | 방금 한 일, 새 주문 번호 | [CafeKitchenForm.cs:177](CafeKitchenForm.cs#L177) |

- 새 주문이 오면 `SystemSounds.Asterisk` 소리 ([CafeKitchenForm.cs:37](CafeKitchenForm.cs#L37))
- `timer1`이 30초마다 서버에 묻지 않고 가진 목록으로 "몇 분 전"과 빨간 카드를 다시 그려요 ([CafeKitchenForm.cs:67](CafeKitchenForm.cs#L67))
- 다른 주방 화면에서 이미 바꾼 주문을 또 누르면 서버가 409로 거절 → 이유를 보여 주고 다시 읽어요 ([CafeKitchenForm.cs:172](CafeKitchenForm.cs#L172))

## 기능 흐름 따라가기

**1. 서버에 요청 보내기** ([CafeApi.cs:66](CafeApi.cs#L66))

```csharp
var placed = await _api.PlaceOrderAsync(_cart);   // 키오스크: 이 한 줄이 전부
```

`CafeApi` 안에서 하는 일:
1. 장바구니를 `{"items": [{"menu_id": 2, "qty": 2, "size": "L", "shots": 1}, …]}` JSON으로 바꿔 POST. 금액은 **보내지 않아요**.
2. 5초 안에 대답이 없거나 서버가 꺼져 있으면 → "서버에 연결할 수 없어요" 예외
3. 성공(2xx)이면 JSON → record로 바꿔서 돌려주기. 실패면 `{"detail": "..."}`의 글자를 꺼내 `CafeApiException`으로 ([CafeApi.cs:94](CafeApi.cs#L94))

화면은 `try { … } catch (CafeApiException ex)`만 하면 돼요. HTTP 상태 코드, JSON 모양은 몰라도 돼요.

**2. async / await — 화면이 멈추지 않는 이유**

`await`에서 메서드가 잠깐 빠져나가서, 서버를 기다리는 동안에도 창을 움직이고 버튼을 누를 수 있어요. 대답이 오면 **UI 스레드로 돌아와서** 다음 줄을 이어서 해요. 그래서 `await` 다음 줄에서 `lvCart` 같은 컨트롤을 바로 만져도 돼요.

- 이벤트 처리기(`btnOrder_Click`)만 `async void`, 나머지는 `async Task`
- 기다리는 사이에 창이 닫혔을 수 있어서 `await` 다음에 `if (IsDisposed) return;`

**3. 실시간 알림 받기 (SSE)** ([CafeApi.cs:108](CafeApi.cs#L108))

```
GET /api/events  ← 연결을 끊지 않고 열어 둠
: connected
data: {"type": "order_new", "order_id": 41, "order_no": 31}
data: {"type": "menu_changed"}
: ping                      ← 15초마다 "살아 있어요"
```

1. 시간 제한 없는 `HttpClient`로 `ResponseHeadersRead` — 다 받을 때까지 기다리지 않고 바로 읽기 시작
2. `ReadLineAsync`로 한 줄씩. `data: `로 시작하는 줄만 JSON으로 바꿔 `onEvent` 호출
3. 40초 동안 한 줄도 없으면(ping도 없으면) 끊긴 걸로 보고 다시 연결 ([CafeApi.cs:122](CafeApi.cs#L122))
4. 끊기면 `onConnection(false)` → 3초 쉬고 다시 ([CafeApi.cs:140](CafeApi.cs#L140)). 창을 닫으면 `CancellationToken`으로 멈춤 ([CafeKioskForm.cs:219](CafeKioskForm.cs#L219))

알림에는 **"무엇이 바뀌었다"만** 들어 있고, 받은 화면이 필요한 걸 다시 읽어요(`menu_changed` → 메뉴 다시 읽기). 다시 연결되면 끊긴 동안 놓친 게 있을 수 있어서 전부 다시 읽어요. ([CafeKioskForm.cs:43](CafeKioskForm.cs#L43))

**4. 코드로 만든 컨트롤 다시 만들기** ([CafeKitchenForm.cs:71](CafeKitchenForm.cs#L71))

주문이 바뀔 때마다 카드를 지우고 새로 만들어요. `Controls.Clear()`만 하면 컨트롤이 메모리에 남아서, 하나씩 `Dispose()`해요. 많이 바꿀 때는 `SuspendLayout()` → 추가 → `ResumeLayout()`으로 한 번만 다시 배치해요.

## 확인한 것

이 README의 그림을 찍으면서 프로그램으로 아래 14가지를 확인했어요. (모두 통과)

- 키오스크: 커피 버튼 5개, 품절 메뉴는 회색 · 못 누름, 준비된 번호 27
- 옵션 창: 카페라테 큰 사이즈 · 샷 1 · 2잔 = 4,500원 × 2 = 9,000원
- 장바구니 합계 15,500원 = 서버가 계산한 금액 15,500원
- 주문하면 장바구니가 비고, 주방에 그 번호 카드가 바로 뜨고, 크루아상 재고가 1 줄어듦
- 조리 시작 → 노란 카드, 10분 넘은 주문은 빨간 카드
- 완료 → 키오스크 준비된 번호에 나타남 → 픽업 완료 → 사라짐
- 관리자가 품절을 풀면 키오스크 버튼이 바로 켜짐
- 재고보다 많이 주문 → "치즈케이크 재고가 12개뿐이에요." 
- 서버가 꺼져 있을 때 / DB에 못 붙을 때: 창이 죽지 않고 이유를 아래에 보여 줌

## 직접 해 보기

- 키오스크에 **주문 취소** 버튼: 접수 상태일 때만 취소, 재고를 되돌리기 (서버에 `cancelled` 상태 추가)
- 주방 카드에 **메모**(예: "얼음 적게") 보이기 — 옵션 창에 TextBox, DB `order_items`에 `memo` 칸
- 영수증 인쇄: 11번 키오스크의 `PrintDocument`를 가져와서 주문 완료 때 인쇄 미리보기
- 주방에서 늦은 카드가 생기면 창 제목을 깜박이게 (`FlashWindowEx`)
- 키오스크를 두 대 띄워서(메뉴에서 24를 두 번) 마지막 남은 메뉴를 동시에 주문해 보기 → 한쪽만 성공해요. 왜 그런지는 [cafe/README.md](../../../cafe/README.md#재고가-음수가-안-되는-이유)
