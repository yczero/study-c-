# WinForms 예제 모음 (공부용)

[← WinForms 노트로](../README.md)

완성된 예제 10개, **미니 프로젝트 9개**, 서버 · DB · 웹까지 합친 **심화 프로젝트 2개**(24 · 25번), 컨트롤을 40가지 넘게 쓰는 **UI 모음**(26번)이 들어 있어요. 실행해 보고, 디자이너에서 바꿔 보고, 코드를 고쳐 보면서 공부하는 용도예요.

> Visual Studio가 없는 곳에서는 GitHub에서 바로 읽을 수 있게 해 뒀어요. 미니 프로젝트는 화면 사진에 **번호 이름표**가 붙어 있고, 표에서 번호 → 컨트롤 이름 → 코드 줄로 바로 따라갈 수 있어요.

![예제 10개 실행 화면](images/screens.png)

## 여는 법

1. `WinFormsStudy.slnx`를 더블클릭해서 Visual Studio로 열어요.
2. **F5**를 누르면 실행돼요. 메뉴 창의 버튼을 누르면 예제 창이 열려요.
3. 솔루션 탐색기에서 `Examples/Ex01Hello.cs`를 **더블클릭하면 디자이너**(화면)가 열려요.
   - 디자이너에서 **F7** → 코드 보기, 코드에서 **Shift+F7** → 디자이너로 돌아가기
   - 컨트롤을 클릭하고 **F4** → 속성 창. 번개 아이콘(⚡)을 누르면 이벤트 목록이 나와요.
4. `Ex01Hello.Designer.cs`는 디자이너가 만드는 코드예요. 읽어 보는 건 좋지만, 고칠 때는 디자이너에서 고쳐요.

## 파일 구성

```
WinFormsStudy/
├─ Program.cs          시작점 (Form1을 띄움)
├─ Form1.cs            예제 메뉴 (버튼 목록)
├─ Examples/               예제 01~10 (기능 하나씩)
│  ├─ Ex01Hello.cs            ← 내가 쓰는 코드 (이벤트 처리)
│  ├─ Ex01Hello.Designer.cs   ← 디자이너가 만든 코드 (컨트롤 배치)
│  └─ ...
└─ Projects/               미니 프로젝트 11~15, 19~22, 24~26 (여러 기능을 섞은 앱)
   ├─ 11_Kiosk/              폴더마다 README.md (이름표 붙은 화면 + 코드 줄 링크)
   ├─ 12_Library/
   ├─ 13_Explorer/
   ├─ 14_Planner/
   ├─ 15_Quiz/
   ├─ 19_Minesweeper/
   ├─ 20_Paint/
   ├─ 21_Kanban/
   ├─ 22_Pomodoro/
   ├─ 24_Cafe/               ★ 심화: 키오스크 · 주방 (서버에 연결)
   ├─ 25_Cinema/             ★ 심화: 영화관 좌석 예매 (서버에 연결)
   └─ 26_Hospital/           ★ UI 모음: 동네 병원 (서버 없이 바로 실행) + 컨트롤 사전
cafe/                      24번의 서버(파이썬) · DB(MySQL) · 관리자 웹(React)
cinema/                    25번의 서버(파이썬) · DB(MySQL)
```

## 공부 순서 추천

01 → 02 → 03 → 04 (기본 컨트롤과 이벤트) → 05 (배치) → 06 · 07 (메뉴, 여러 창) → 08 (데이터 표) → 09 · 10 (타이머, 마우스) → 미니 프로젝트 11 → 12 → 13 → 14 → 15 → 19 → 20 → 21 → 22 → UI 모음 26 → 심화 24 → 25

컨트롤이 궁금할 때는 아무 때나 **[컨트롤 사전](WinFormsStudy/Projects/26_Hospital/CONTROLS.md)**을 펼쳐 보세요.

각 예제마다 **볼 것 → 디자이너에서 바꿔 볼 것 → 직접 해 보기** 순서로 해 보세요.

---

### 01 인사하기 — 버튼 · 라벨 · 텍스트박스

- **볼 것**: `txtName_TextChanged`에서 글자가 있을 때만 버튼을 켜는 부분, 폼의 `AcceptButton`(Enter 키 = 인사하기)
- **디자이너에서 바꿔 볼 것**: `lblResult`의 `Font`, `TextAlign`, `BorderStyle` / `txtName`의 `PlaceholderText`
- **직접 해 보기**
  - 이름이 10글자를 넘으면 `lblResult`에 "이름이 너무 길어요"라고 띄우기
  - 인사할 때마다 횟수를 세서 "3번째 인사예요"처럼 붙이기

### 02 계산기 — 버튼 여러 개를 이벤트 하나로

- **볼 것**: 숫자 버튼 10개가 `Number_Click` 하나를 같이 쓰는 방법 (`sender`로 어떤 버튼인지 앎), `TableLayoutPanel`의 `RowSpan`/`ColumnSpan`
- **디자이너에서 바꿔 볼 것**: `tlpKeys`의 열·행 크기(… 버튼 → Columns/Rows 편집), `btn0`의 `ColumnSpan`
- **직접 해 보기**
  - `.`(소수점) 버튼 추가하기 — 이미 `.`이 있으면 무시
  - `←`(한 글자 지우기) 버튼 추가하기

### 03 피자 주문 — 선택 컨트롤

- **볼 것**: RadioButton은 같은 `GroupBox` 안에서 하나만 선택됨, `Option_Changed` 하나로 모든 옵션의 가격 다시 계산, `ListBox`에 객체를 넣으면 `ToString()`이 보임
- **디자이너에서 바꿔 볼 것**: `cboDough`의 `Items`(… 버튼), `DropDownStyle`을 `DropDown`으로 바꿔 보고 차이 보기
- **직접 해 보기**
  - 토핑 "베이컨 +2,000" 추가하기 (디자이너에 CheckBox 추가 → 이벤트에 `Option_Changed` 연결 → 코드에 가격 추가)
  - 3판 이상 주문하면 합계에서 10% 할인

### 04 날짜 · 숫자 — D-day, BMI, 투명도

- **볼 것**: `DateTimePicker.Value`로 날짜 빼기(`TimeSpan`), `NumericUpDown.Value`는 `decimal`, `ProgressBar`, `TrackBar`로 폼 `Opacity` 바꾸기
- **디자이너에서 바꿔 볼 것**: `dtpTarget`의 `Format`(Long/Short/Custom), `nudHeight`의 `Minimum`/`Maximum`/`DecimalPlaces`
- **직접 해 보기**
  - D-day가 지났으면 "D+3"처럼 표시하기
  - BMI 단계에 따라 `ProgressBar` 아래 라벨 색 바꾸기

### 05 배치 — Dock, Anchor, 패널 비교

- **볼 것**: 창 크기를 늘렸다 줄였다 하면서 탭마다 무엇이 따라 움직이는지 보기
- **디자이너에서 바꿔 볼 것**: Dock 탭 패널의 `Dock` 값, Anchor 탭 버튼의 `Anchor`(속성 창에서 막대 클릭), FlowLayoutPanel의 `WrapContents`
- **직접 해 보기**
  - Dock 탭에 `Dock = Right` 패널 하나 더 넣기 (컨트롤 **추가 순서**에 따라 결과가 달라지는 것 확인 → 우클릭 "맨 앞으로/맨 뒤로")
  - TableLayoutPanel 탭에 행 하나 더 추가하기

### 06 미니 메모장 — 메뉴 · 대화상자

- **볼 것**: `MenuStrip`과 단축키(`ShortcutKeys`), `OpenFileDialog`/`SaveFileDialog`/`FontDialog`, `FormClosing`에서 "저장할까요?" 묻고 `e.Cancel = true`로 닫기 취소
- **디자이너에서 바꿔 볼 것**: 메뉴 항목 추가(메뉴 위의 "여기에 입력"), `StatusStrip`에 라벨 추가
- **직접 해 보기**
  - "편집 → 모두 선택(Ctrl+A)" 메뉴 추가 (`txtBody.SelectAll()`)
  - 상태 표시줄에 현재 시간 표시하기

### 07 여러 폼 — 창 사이 데이터 주고받기

- **볼 것**: `ShowDialog()`는 대화상자가 닫힐 때까지 기다림, `DialogResult`로 확인/취소 구분, `Result` 속성으로 값 돌려받기, `ErrorProvider`로 입력 검사
- **디자이너에서 바꿔 볼 것**: `Ex07FriendDialog`의 `AcceptButton`/`CancelButton`, `FormBorderStyle`
- **직접 해 보기**
  - 친구에 "전화번호" 칸 추가 (`Friend` record + 대화상자 + 검사)
  - 이름이 같은 친구가 이미 있으면 추가 안 하기

### 08 주소록 — DataGridView + 바인딩 + 저장

- **볼 것**: `BindingList<Contact>` → `BindingSource` → `DataGridView` 연결, 열의 `DataPropertyName`, 표에서 고치면 목록도 바뀜(양방향), JSON 저장 위치 `%AppData%\WinFormsStudy\contacts.json`
- **디자이너에서 바꿔 볼 것**: `dgvContacts` 우클릭 → 열 편집(헤더 글자, 너비, `AutoSizeMode`), `AlternatingRowsDefaultCellStyle`
- **직접 해 보기**
  - "생일" 열 추가 (`Contact`에 속성 + 디자이너에서 열 추가 + `DataPropertyName`)
  - 위에 검색 텍스트박스를 두고 이름으로 거르기 (힌트: 걸러낸 새 `BindingList`를 `bindingSource1.DataSource`에 넣기)

### 09 스톱워치 — Timer

- **볼 것**: `Timer`는 화면 갱신만, 시간 재기는 `Stopwatch`가 함 (이유는 코드 맨 위 주석), 랩을 `Items.Insert(0, ...)`로 맨 위에 넣기
- **디자이너에서 바꿔 볼 것**: `timer1`(폼 아래 회색 칸)의 `Interval`을 500으로 → 화면이 뚝뚝 끊기는 것 보기
- **직접 해 보기**
  - 가장 빠른 랩을 초록색으로 표시 (힌트: `ListBox`의 `DrawMode = OwnerDrawFixed` + `DrawItem` 이벤트)
  - 스페이스바로 시작/정지 (폼 `KeyPreview = true` + `KeyDown`)

### 10 미니 그림판 — 마우스 · 그리기

- **볼 것**: `MouseDown → MouseMove → MouseUp` 흐름, `Bitmap`에 그리고 `PictureBox`가 보여 줌, 오른쪽 버튼 = 지우개, 창을 키우면 도화지도 커짐
- **디자이너에서 바꿔 볼 것**: `picCanvas`의 `Cursor`, `trkWidth`의 `Maximum`
- **직접 해 보기**
  - 색 버튼 5개(빨강·파랑·초록·노랑·검정)를 도구 막대에 추가해서 한 번에 색 바꾸기
  - Ctrl+Z 되돌리기 (힌트: 그리기 시작할 때 `_bitmap`을 복사해서 `Stack<Bitmap>`에 넣기)

---

## 미니 프로젝트 (11~15, 19~22) · 심화 프로젝트 (24 · 25) · UI 모음 (26)

예제 01~10에서 하나씩 본 기능을 섞어서 만든 작은 앱이에요. 폴더마다 README가 있어요.

| | 미니 프로젝트 | 새로 나오는 것 |
| --- | --- | --- |
| [![키오스크](images/11-kiosk.png)](WinFormsStudy/Projects/11_Kiosk/README.md) | **[11 카페 키오스크](WinFormsStudy/Projects/11_Kiosk/README.md)**<br>메뉴 → 옵션 → 장바구니 → 결제 → 영수증 | 버튼을 코드로 만들기, 버튼 모양 라디오버튼, 표 안의 버튼, 인쇄 미리보기 |
| [![도서 대여](images/12-library.png)](WinFormsStudy/Projects/12_Library/README.md) | **[12 도서 대여 관리](WinFormsStudy/Projects/12_Library/README.md)**<br>검색 → 대여 → 반납 → 연체료 | LINQ 검색, 줄마다 색 바꾸기, 자동완성 콤보박스, JSON 저장 |
| [![탐색기](images/13-explorer.png)](WinFormsStudy/Projects/13_Explorer/README.md) | **[13 파일 탐색기](WinFormsStudy/Projects/13_Explorer/README.md)**<br>폴더 트리 + 파일 목록 (읽기 전용) | TreeView, ListView, ImageList, SplitContainer, ToolStrip, 우클릭 메뉴 |
| [![일정](images/14-planner.png)](WinFormsStudy/Projects/14_Planner/README.md) | **[14 일정 관리 + 알림](WinFormsStudy/Projects/14_Planner/README.md)**<br>달력 → 일정 → 시간 되면 풍선 알림 | MonthCalendar, CheckedListBox, NotifyIcon(트레이), ToolTip |
| [![시험](images/15-exam.png)](WinFormsStudy/Projects/15_Quiz/README.md) | **[15 시험 문제 프로그램](WinFormsStudy/Projects/15_Quiz/README.md)**<br>시험 → 채점 → 차트 → 틀린 문제 다시 풀기 + 문제 은행 | UserControl 직접 만들기, 이벤트 직접 만들기, 컨트롤 코드로 만들기, 겹친 패널, Paint로 차트 |
| [![지뢰찾기](images/19-minesweeper.png)](WinFormsStudy/Projects/19_Minesweeper/README.md) | **[19 지뢰찾기](WinFormsStudy/Projects/19_Minesweeper/README.md)**<br>난이도 고르기 → 칸 열기 · 깃발 → 승리 · 최고 기록 | 버튼 수백 개를 코드로 만들고 지우기, 마우스 왼쪽·오른쪽 구분, Queue로 이어 열기, 규칙 클래스와 화면 나누기, Timer |
| [![그림판](images/20-paint.png)](WinFormsStudy/Projects/20_Paint/README.md) | **[20 미니 그림판](WinFormsStudy/Projects/20_Paint/README.md)**<br>도구 · 색 · 굵기 고르기 → 마우스로 그리기 → 실행 취소 → 저장 | MenuStrip과 단축키, 색 · 열기 · 저장 대화상자, Bitmap에 직접 그리기, 실행 취소 쌓기, 채우기(LockBits), 닫을 때 저장 확인 |
| [![칸반](images/21-kanban.png)](WinFormsStudy/Projects/21_Kanban/README.md) | **[21 칸반 보드](WinFormsStudy/Projects/21_Kanban/README.md)**<br>카드 만들기 → 끌어서 옮기기 → 검색 · 태그 · 마감 거르기 → 마크다운 내보내기 | UserControl 카드와 마우스 넘겨주기, 드래그 앤 드롭(놓을 자리 표시), ContextMenuStrip, CheckedListBox, ProgressBar, ProcessCmdKey 단축키, 지우기 되돌리기, BeginInvoke |
| [![뽀모도로](images/22-pomodoro.png)](WinFormsStudy/Projects/22_Pomodoro/README.md) | **[22 뽀모도로 타이머](WinFormsStudy/Projects/22_Pomodoro/README.md)**<br>집중 25분 → 휴식 5분 → … → 기록 · 최근 7일 차트 | Control을 물려받아 원형 링 · 막대 차트 직접 그리기, 끝나는 시각으로 정확한 타이머, 상태 기계, 숫자를 그린 트레이 아이콘(GetHicon + DestroyIcon), 알림 소리, 항상 위, ListView |
| [![카페 주문 시스템](images/24-kiosk.png)](WinFormsStudy/Projects/24_Cafe/README.md) | **[24 카페 주문 시스템](WinFormsStudy/Projects/24_Cafe/README.md)** ★ 심화<br>키오스크 주문 → 주방에 실시간으로 뜸 → 완료하면 키오스크에 번호 → 관리자 웹에서 매출 · 재고<br>[서버 · DB · 웹 README](cafe/README.md) | HttpClient + JSON, async/await, 실시간 알림(SSE) 받기, 서버 오류 보여 주기, record · 파이썬 FastAPI 서버, MySQL 트랜잭션과 `FOR UPDATE`, React 관리자 웹 |
| [![영화관 좌석 예매](images/25-main.png)](WinFormsStudy/Projects/25_Cinema/README.md) | **[25 영화관 좌석 예매](WinFormsStudy/Projects/25_Cinema/README.md)** ★ 심화<br>상영 고르기 → 좌석 누르기(5분 잡아 두기) → 다른 창에서 바로 회색 → 예매 → 예매표 인쇄<br>[서버 · DB README](cinema/README.md) | 좌석표 컨트롤 직접 그리기와 클릭 위치 계산, 키보드 조작, 남은 시간, 늦게 온 대답 버리기, PrintDocument · 좌석 하나 = DB 한 줄(PRIMARY KEY), 동시 예매 막기 |
| [![동네 병원 프로그램](images/26-main.png)](WinFormsStudy/Projects/26_Hospital/README.md) | **[26 동네 병원 프로그램](WinFormsStudy/Projects/26_Hospital/README.md)** ★ UI 모음<br>접수 → 전광판과 음성으로 부르기 → 진료 기록 · 처방전 → 예약 → 통계<br>읽을거리: [컨트롤 사전](WinFormsStudy/Projects/26_Hospital/CONTROLS.md) · [UI를 만드는 생각법](WinFormsStudy/Projects/26_Hospital/GUIDE.md) | 컨트롤 40가지 넘게: MaskedTextBox, ErrorProvider, RichTextBox, TrackBar, DomainUpDown, PropertyGrid, PrintPreviewControl, 고칠 수 있는 DataGridView, ListView 묶기 · 정렬, ListBox 직접 그리기, 전체 화면, 윈도우 음성 |

각 README는 이런 순서예요: **화면 사진(번호 이름표) → 번호별 컨트롤 표(이름 · 종류 · 하는 일 · 코드 줄 링크) → 기능 흐름 따라가기 → 직접 해 보기**

---

## 막혔을 때

- **디자이너가 안 열려요** → 먼저 빌드(Ctrl+Shift+B)하고 다시 열어 보기
- **이벤트를 연결했는데 안 돼요** → 속성 창 ⚡에서 그 이벤트 옆에 메서드 이름이 있는지 확인
- **이벤트 메서드를 지웠더니 오류** → `.Designer.cs`에 `+= 메서드이름;` 줄이 남아 있어요. 그 줄도 지우기
- 원래대로 돌리고 싶으면 이 폴더를 git으로 관리해 두면 편해요 (`git init` → 공부 전에 커밋)
