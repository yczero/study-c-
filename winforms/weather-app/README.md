# 🌤️ C# WinForms 날씨 앱 — 어떻게 만들었나 (공부 노트)

[← WinForms 노트로](../README.md)

> 🎯 이 문서는 직접 만든 **날씨 앱**을 뜯어보며 C#과 WinForms를 공부하기 위한 노트입니다. 위에서부터 순서대로 읽고, 각 섹션의 **직접 해보기**를 따라 코드를 바꿔 보세요.
>
> 코드는 이 폴더에 그대로 있습니다. 실행 방법은 맨 아래 **13. 실행 방법**을 보세요. (목차는 GitHub 파일 화면 오른쪽 위 ☰ 버튼)

## 1. 완성된 화면

| 라이트 테마 | 다크 테마 |
| --- | --- |
| ![라이트 테마](images/weather-light.png) | ![다크 테마](images/weather-dark.png) |

**할 수 있는 것**

- 도시 이름으로 검색 → 지금 날씨, 시간별 24시간, 7일 예보 표시
- 🌙/☀️ 버튼으로 다크·라이트 테마 전환
- 마지막으로 본 도시와 테마를 기억 (다음 실행 때 그대로)
- 10분마다 자동 새로고침
- 없는 도시·인터넷 끊김 → 앱이 죽지 않고 상태줄에 안내 문구

## 2. 사용한 기술 한눈에 보기

| 분류 | 사용한 것 | 한 줄 설명 |
| --- | --- | --- |
| 언어 / 런타임 | C# 12, .NET 8 | 최신 C# 문법 (record, switch 식, 원시 문자열 등) |
| 화면 | Windows Forms (WinForms) | 윈도우 데스크톱 프로그램 UI 프레임워크 |
| 인터넷 | `HttpClient` | 웹 주소에 요청 보내고 결과 받기 |
| 데이터 형식 | `System.Text.Json` | 받은 JSON 글자를 읽고, 설정을 JSON으로 저장 |
| 날씨 데이터 | Open-Meteo API | 무료, 회원가입·키 없이 사용 가능 |
| 테스트 | xUnit | 코드가 맞게 동작하는지 자동 확인 |
| 편집기 | VS Code + C# Dev Kit | 디자이너 없이 코드로 화면 작성 |

## 3. 프로젝트를 처음 만든 방법

터미널에서 아래 명령으로 뼈대를 만들었습니다. (Visual Studio에서 "새 프로젝트 → Windows Forms 앱"을 고르는 것과 같습니다.)

```powershell
dotnet new sln -n WeatherApp                  # 솔루션(프로젝트 묶음) 만들기
dotnet new winforms -n WeatherApp -f net8.0   # WinForms 앱 프로젝트
dotnet new xunit -n WeatherApp.Tests          # 테스트 프로젝트
dotnet sln add WeatherApp WeatherApp.Tests    # 솔루션에 둘 다 등록
dotnet add WeatherApp.Tests reference WeatherApp  # 테스트가 앱 코드를 쓸 수 있게 연결
```

그다음 템플릿이 만들어 준 `Form1.cs`, `Form1.Designer.cs`는 지우고, 화면을 전부 **코드로** 작성했습니다.

> 💡 `WeatherApp.csproj` 안의 `<UseWindowsForms>true</UseWindowsForms>`와 `<TargetFramework>net8.0-windows</TargetFramework>` 두 줄이 "이건 WinForms 프로그램이다"라고 알려주는 핵심입니다.

## 4. 파일 구성 (코드 구조)

```txt
WeatherApp/                 ← 앱
├─ Program.cs               프로그램 시작점. MainForm 창을 띄움
├─ MainForm.cs              화면 전체: 배치, 버튼 이벤트, 검색, 테마, 자동 새로고침
├─ HourCard.cs              시간별 카드 1장 (직접 그린 컨트롤)
├─ DayRow.cs                주간 예보 1줄 + 온도 막대 (직접 그린 컨트롤)
├─ Theme.cs                 라이트/다크 색상표 + 둥근 사각형 그리기 함수
├─ WeatherClient.cs         인터넷에서 날씨 받아오기 + JSON 해석
├─ WeatherCodes.cs          날씨 코드 → 아이콘/한글 설명, 온도 표시 형식
├─ Models.cs                데이터 모양 정의 (record)
└─ Settings.cs              설정 파일 저장/불러오기
WeatherApp.Tests/           ← 테스트
├─ WeatherClientTests.cs    JSON 해석, 날씨 코드, 온도 표시 테스트
└─ SettingsTests.cs         설정 저장/불러오기, 깨진 파일 처리 테스트
```

### 파일끼리 어떻게 연결되나

```mermaid
flowchart TD
    P[Program.cs<br/>시작점] --> M[MainForm.cs<br/>화면 + 이벤트]
    M --> WC[WeatherClient.cs<br/>날씨 받아오기]
    M --> S[Settings.cs<br/>설정 저장]
    M --> HC[HourCard.cs<br/>시간별 카드]
    M --> DR[DayRow.cs<br/>주간 한 줄]
    HC --> T[Theme.cs<br/>색상 + 둥근 그리기]
    DR --> T
    HC --> CODE[WeatherCodes.cs<br/>아이콘/설명]
    DR --> CODE
    WC --> API[(Open-Meteo<br/>인터넷)]
    WC --> MD[Models.cs<br/>데이터 모양]
```

**원칙**: 화면(MainForm, HourCard, DayRow)과 데이터(WeatherClient, Settings)를 **파일을 나눠** 두었습니다. 그래서 데이터 쪽은 화면 없이도 테스트할 수 있습니다.

## 5. 화면은 어떻게 배치했나

### 화면 구조 그림

```txt
┌ Form (MainForm) ─────────────────────────────────┐
│ ┌ TableLayoutPanel (root, 1열 9행) ─────────────┐ │
│ │ 0행 ┌ TableLayoutPanel (top, 3열) ─────────┐ │ │
│ │     │ [TextBox 검색창 100%][Button 검색][🌙] │ │ │
│ │     └──────────────────────────────────────┘ │ │
│ │ 1행 Label  _status   "업데이트 14:00 · ..."   │ │
│ │ 2행 Label  _city     "서울특별시, 대한민국"   │ │
│ │ 3행 Label  _big      "☀️ 5°" (큰 글씨)        │ │
│ │ 4행 Label  _desc     "맑음 · 체감 1° · ..."   │ │
│ │ 5행 Label  "시간별"                            │ │
│ │ 6행 FlowLayoutPanel _hours (가로 스크롤)      │ │
│ │     [HourCard][HourCard][HourCard] →          │ │
│ │ 7행 Label  "주간"                              │ │
│ │ 8행 FlowLayoutPanel _days (세로, 남은 공간)    │ │
│ │     [DayRow ─────────────────────────]        │ │
│ │     [DayRow ─────────────────────────]        │ │
│ └───────────────────────────────────────────────┘ │
└───────────────────────────────────────────────────┘
```

### 디자이너였다면 도구상자에서 무엇을 골랐을까

이번에는 VS Code라서 디자이너를 쓰지 않았지만, Visual Studio 디자이너에서 같은 화면을 만든다면 **도구 상자**에서 아래 컨트롤을 끌어다 놓고 **속성 창**에서 값을 바꾸는 것과 똑같습니다. 코드의 `new() { 속성 = 값 }`이 바로 속성 창에서 하는 일입니다.

| 컨트롤 (도구 상자) | 어디에 썼나 | 바꾼 속성 | 속성이 하는 일 |
| --- | --- | --- | --- |
| `Form` | 창 자체 | `Text`, `Size`, `MinimumSize`, `Font`, `StartPosition` | 제목, 크기, 최소 크기, 기본 글꼴, 화면 가운데에서 시작 |
| `TableLayoutPanel` | 전체 세로 배치, 상단 검색줄 | `ColumnCount`, `RowStyles`, `ColumnStyles`, `Dock`, `Padding`, `AutoSize` | 표처럼 칸을 나눠 배치. 행 높이를 `AutoSize`(내용만큼) / `Absolute`(고정) / `Percent`(남는 공간)로 지정 |
| `FlowLayoutPanel` | 시간별 카드 줄, 주간 목록 | `FlowDirection`, `WrapContents`, `AutoScroll` | 안에 넣은 컨트롤을 차례로 흘려 배치. 줄바꿈 끄고 넘치면 스크롤 |
| `TextBox` | 도시 검색창 | `PlaceholderText`, `BorderStyle`, `Dock` | 비어 있을 때 회색 안내 문구, 테두리 모양, 칸 꽉 채우기 |
| `Button` | 검색, 테마 버튼 | `Text`, `FlatStyle`, `FlatAppearance.BorderSize`, `BackColor` | 평평한 모양 + 테두리 없애서 웹 버튼처럼 |
| `Label` | 도시명, 온도, 설명, 상태줄 | `AutoSize`, `Font`, `ForeColor`, `Margin` | 글자 길이에 맞춰 크기 자동, 글꼴/색 |
| `Timer` | 자동 새로고침 | `Interval`, `Tick` 이벤트 | 정해진 시간(ms)마다 Tick 이벤트 발생 |
| `Control` 상속 (사용자 정의) | HourCard, DayRow | `DoubleBuffered`, `OnPaint` 재정의 | 도구 상자에 없는 모양을 직접 그림. 깜빡임 방지 |

### 코드 예: 컨트롤 만들고 속성 지정하기

```cs
// 디자이너 속성 창에서 하는 일을 코드로 한 줄에
readonly TextBox _search = new()
{
    PlaceholderText = "도시 검색 (예: 서울, 부산, Tokyo)",
    BorderStyle = BorderStyle.FixedSingle,
    Dock = DockStyle.Fill,
    Font = new Font("Segoe UI", 11f)
};

// 시간별 카드를 담는 가로 줄: 줄바꿈 X, 넘치면 스크롤
readonly FlowLayoutPanel _hours = new()
{
    Dock = DockStyle.Fill,
    WrapContents = false,
    AutoScroll = true
};
```

### 코드 예: TableLayoutPanel 행 높이 정하기

```cs
var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(16) };
root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 검색줄: 내용만큼
root.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));  // 시간별 카드: 136px 고정
root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 주간 목록: 남는 공간 전부
root.Controls.Add(top);   // 추가한 순서대로 0행, 1행, 2행... 에 들어감
```

> 🧪 **직접 해보기**: `Absolute, 136`을 `200`으로 바꾸고 실행해 보세요. 시간별 영역만 커지고, 주간 목록(Percent)이 그만큼 줄어듭니다.

## 5-1. 폼과 컨트롤 자세히 보기 (컨트롤 사전)

> 📚 WinForms의 모든 화면 요소는 **`Control` 클래스를 물려받은(상속한)** 것입니다. 그래서 공통 속성(크기, 위치, 색, 글꼴…)을 먼저 알면, 새 컨트롤을 만나도 절반은 이미 아는 셈입니다. 아래 ▶ 항목을 하나씩 열어 보세요.

### 컨트롤 족보 (상속 구조)

```mermaid
flowchart TD
    C[Control<br/>모든 컨트롤의 조상] --> SC[ScrollableControl<br/>스크롤 기능]
    SC --> CC[ContainerControl]
    CC --> F[Form<br/>창]
    SC --> PN[Panel<br/>칸막이 상자]
    PN --> TLP[TableLayoutPanel<br/>표 배치]
    PN --> FLP[FlowLayoutPanel<br/>흐름 배치]
    C --> TBB[TextBoxBase] --> TB[TextBox]
    C --> BB[ButtonBase] --> B[Button]
    C --> L[Label]
    C --> HC[HourCard ⭐ 직접 만듦]
    C --> DR[DayRow ⭐ 직접 만듦]
    CMP[Component<br/>화면에 안 보이는 부품] --> T[Timer]
```

- 위에 있을수록 **부모(조상)**, 아래로 갈수록 기능이 더해진 **자식**입니다.
- `Timer`는 화면에 보이지 않아서 `Control`이 아니라 `Component`입니다. (디자이너에서도 폼 아래쪽 회색 칸에 따로 놓입니다.)
- `HourCard`, `DayRow`는 우리가 `Control`을 직접 상속해서 만든 컨트롤입니다.

### 모든 컨트롤 공통 속성

| 속성 | 뜻 | 예시 값 | 이 앱에서 |
| --- | --- | --- | --- |
| `Name` | 코드에서 부를 이름 (디자이너용) | `"searchButton"` | 코드로 만들어서 변수명(`_searchBtn`)이 대신함 |
| `Text` | 표시할 글자 | `"검색"` | 버튼 글자, 라벨 글자, 창 제목 |
| `Location` | 부모 안에서의 위치 (x, y) | `new Point(10, 20)` | 안 씀 — 레이아웃 패널이 자동 배치 |
| `Size` / `Width` / `Height` | 크기 | `new Size(72, 112)` | 카드 크기, 버튼 크기 |
| `Dock` | 부모의 어느 쪽에 붙어서 늘어날지 | `DockStyle.Fill` | 패널·검색창을 칸 가득 채우기 |
| `Anchor` | 창 크기가 바뀔 때 어느 변에 고정될지 | `AnchorStyles.Top \| AnchorStyles.Right` | 안 씀 (아래 그림 참고) |
| `Margin` | 컨트롤 **바깥** 여백 | `new Padding(0, 0, 10, 0)` | 카드 사이 간격 10px |
| `Padding` | 컨트롤 **안쪽** 여백 | `new Padding(16)` | 창 가장자리 여백 16px |
| `AutoSize` | 내용에 맞춰 크기 자동 조절 | `true` | 라벨, 상단 줄 |
| `BackColor` / `ForeColor` | 배경색 / 글자색 | `Color.FromArgb(18, 20, 26)` | 테마 적용 |
| `Font` | 글꼴 | `new Font("Segoe UI", 11f)` | 크기별 글꼴 |
| `Enabled` | 사용 가능 여부 (false면 회색, 클릭 불가) | `false` | 불러오는 중 검색창·버튼 잠금 |
| `Visible` | 보이기 / 숨기기 | `false` | 안 씀 |
| `Tag` | 아무 값이나 붙여 두는 메모 칸 | `"sub"` | "보조 글자색 쓸 라벨" 표시용 |
| `Controls` | 안에 들어 있는 자식 컨트롤 목록 | `panel.Controls.Add(x)` | 패널에 카드 넣기 |
| `Parent` | 나를 담고 있는 부모 컨트롤 | — | 안 씀 |

### Dock vs Anchor — 창 크기가 바뀌면 어떻게 되나

```txt
Dock = Top                 Dock = Fill                Anchor = Top | Right
┌────────────────┐        ┌────────────────┐         ┌────────────────┐
│████████████████│ ←위에   │████████████████│         │          [버튼]│ ←오른쪽 위
│                │  딱붙고 │████████████████│ 남은     │                │   에서 거리
│                │  가로로 │████████████████│ 공간을   │                │   유지
│                │  늘어남 │████████████████│ 다 채움  │                │
└────────────────┘        └────────────────┘         └────────────────┘
```

- **Dock**: 부모의 한쪽 변(Top/Bottom/Left/Right)에 붙거나 전체(Fill)를 채웁니다. 크기가 자동으로 정해짐.
- **Anchor**: 원래 크기를 유지하면서, 지정한 변과의 **거리**를 유지합니다. 좌우 둘 다 고정하면 가로로 늘어남.
- 이 앱은 대부분 `TableLayoutPanel` 칸 안에서 `Dock = Fill`을 썼습니다.

### Margin vs Padding

```txt
          Margin (바깥 여백: 다른 컨트롤과의 거리)
   ┌ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ┐
     ┌─────────────────────────┐
   │ │   Padding (안쪽 여백)    │   │
     │   ┌─────────────────┐   │
   │ │   │   내용 / 자식    │   │   │
     │   └─────────────────┘   │
   │ └─────────────────────────┘   │
   └ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ┘
```

`new Padding(16)`은 네 방향 모두 16, `new Padding(좌, 위, 우, 아래)`는 각각 지정입니다.

### 공통 이벤트와 메서드

| 종류 | 이름 | 언제 / 무엇 |
| --- | --- | --- |
| 이벤트 | `Click` | 클릭했을 때 |
| 이벤트 | `MouseEnter` / `MouseLeave` | 마우스가 올라왔을 때 / 나갔을 때 (호버 효과) |
| 이벤트 | `KeyDown` / `KeyPress` | 키를 눌렀을 때 (`KeyDown`은 Enter·화살표 같은 특수키도 잡음) |
| 이벤트 | `SizeChanged` / `Resize` | 크기가 바뀌었을 때 |
| 이벤트 | `Paint` | 다시 그려야 할 때 (`OnPaint`와 같은 시점) |
| 메서드 | `Invalidate()` | "다시 그려 주세요" 요청 → 곧 `OnPaint` 호출됨 |
| 메서드 | `Focus()` | 키보드 입력 받을 컨트롤로 지정 (커서 이동) |
| 메서드 | `SuspendLayout()` / `ResumeLayout()` | 여러 개 추가하는 동안 배치 계산 멈췄다가 한 번에 |
| 메서드 | `Dispose()` | 다 쓴 컨트롤의 자원 정리 |

<details>
<summary><b>🪟 Form — 창 자체</b></summary>

**무엇?** 프로그램의 창 하나입니다. 이 앱의 `MainForm`은 `Form`을 상속(`class MainForm : Form`)해서 만든 우리만의 창입니다.

**주요 속성**

| 속성 | 뜻 | 이 앱 값 |
| --- | --- | --- |
| `Text` | 제목 표시줄 글자 | `"날씨"` |
| `Size` | 처음 창 크기 | `480 × 800` |
| `MinimumSize` / `MaximumSize` | 줄이거나 늘릴 수 있는 한계 | 최소 `380 × 600` |
| `StartPosition` | 처음 뜨는 위치 | `CenterScreen` (화면 가운데) |
| `FormBorderStyle` | 테두리 종류 (`FixedSingle`이면 크기 조절 불가) | 기본값 `Sizable` |
| `MaximizeBox` / `MinimizeBox` | 최대화·최소화 버튼 표시 | 기본값 `true` |
| `TopMost` | 항상 다른 창 위에 | 안 씀 |
| `Opacity` | 투명도 (0.0 ~ 1.0) | 안 씀 |
| `AcceptButton` | Enter 키를 누르면 눌릴 버튼 | 안 씀 (대신 `KeyDown`으로 처리) |
| `KeyPreview` | 자식보다 폼이 키 입력을 먼저 받기 | 안 씀 |
| `Icon` | 창 아이콘 | 기본 아이콘 |

**창의 일생 (이벤트 순서)**

```mermaid
flowchart LR
    A[생성자<br/>new MainForm] --> B[Load<br/>보이기 직전]
    B --> C[Shown<br/>처음 화면에 보임]
    C --> D[사용 중<br/>Click, KeyDown...]
    D --> E[FormClosing<br/>닫기 직전 · 취소 가능]
    E --> F[FormClosed<br/>닫힘]
```

- 이 앱은 **생성자**에서 화면을 만들고, **`Shown`** 에서 날씨를 처음 불러오고, **`FormClosed`** 에서 타이머를 정리합니다.
- `FormClosing`에서 `e.Cancel = true`를 하면 닫기를 취소할 수 있습니다. ("저장하지 않고 닫을까요?" 같은 확인 창에 사용)

```cs
public class MainForm : Form
{
    public MainForm()
    {
        Text = "날씨";
        Size = new Size(480, 800);
        MinimumSize = new Size(380, 600);
        Font = new Font("Segoe UI", 10f);   // 폼 글꼴 = 자식 컨트롤의 기본 글꼴
        StartPosition = FormStartPosition.CenterScreen;
        // ... 컨트롤 만들고 Controls.Add(...)
        Shown += async (_, _) => await SearchAsync(_settings.City);
        FormClosed += (_, _) => _refresh.Dispose();
    }
}
```

> 🧪 **직접 해보기**: 생성자에 `TopMost = true;`와 `Opacity = 0.9;`를 넣어 보세요. 항상 위에 떠 있는 반투명 날씨 위젯이 됩니다. 또 `KeyDown` 대신 `AcceptButton = _searchBtn;` 한 줄로 Enter 검색을 바꿔 보세요.

</details>

<details>
<summary><b>🔲 TableLayoutPanel — 표처럼 칸 나눠 배치</b></summary>

**무엇?** 엑셀 표처럼 행(Row)과 열(Column)로 칸을 나누고, 칸마다 컨트롤을 하나씩 넣습니다. 창 크기가 바뀌어도 비율대로 자동 재배치돼서 가장 많이 쓰는 레이아웃 도구입니다.

**주요 속성 / 메서드**

| 이름 | 뜻 |
| --- | --- |
| `ColumnCount` / `RowCount` | 열 / 행 개수 |
| `ColumnStyles` / `RowStyles` | 각 열 너비 / 행 높이 규칙 |
| `Controls.Add(컨트롤, 열, 행)` | 특정 칸에 넣기 (열·행 생략하면 빈칸 순서대로) |
| `SetColumnSpan(컨트롤, n)` / `SetRowSpan` | 여러 칸 합치기 (엑셀 셀 병합) |
| `CellBorderStyle` | 칸 경계선 표시 (`Single`) — **배치 디버깅할 때 최고** |
| `GrowStyle` | 칸이 모자랄 때 행을 늘릴지 열을 늘릴지 |

**크기 규칙 (SizeType)**

| SizeType | 뜻 | 이 앱에서 |
| --- | --- | --- |
| `AutoSize` | 안에 든 컨트롤 크기만큼 | 검색줄, 라벨 줄들 |
| `Absolute` | 픽셀로 고정 | 시간별 카드 줄 `136px` |
| `Percent` | 남은 공간을 비율로 나눔 | 주간 목록 `100%` (남은 전부) |

**이 앱에서 2번 썼습니다**

```txt
root (1열 × 9행)                 top (3열 × 1행)
┌──────────────────┐           ┌─────────────────┬──────┬────┐
│ top  (AutoSize)  │  ──────▶  │ TextBox (100%)  │ 검색 │ 🌙 │
│ _status          │           └─────────────────┴──────┴────┘
│ ...              │             Percent 100      AutoSize AutoSize
│ _hours (136px)   │
│ _days  (100%)    │
└──────────────────┘
```

```cs
var top = new TableLayoutPanel { ColumnCount = 3, Dock = DockStyle.Fill, AutoSize = true };
top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // 검색창: 남는 너비 전부
top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));     // 검색 버튼: 버튼 크기만큼
top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));     // 테마 버튼
top.Controls.Add(_search, 0, 0);     // 0열 0행
top.Controls.Add(_searchBtn, 1, 0);  // 1열 0행
top.Controls.Add(_themeBtn, 2, 0);   // 2열 0행
```

> 🧪 **직접 해보기**: `root`를 만든 줄에 `CellBorderStyle = TableLayoutPanelCellBorderStyle.Single`을 추가하고 실행해 보세요. 칸 경계선이 보여서 어떤 컨트롤이 어느 칸에 있는지 한눈에 보입니다.

</details>

<details>
<summary><b>➡️ FlowLayoutPanel — 순서대로 흘려서 배치</b></summary>

**무엇?** 넣은 컨트롤을 글자 쓰듯 **차례대로** 배치합니다. 개수가 바뀌는 목록(카드 24장, 7일치 줄)에 딱 맞습니다.

| 속성 | 뜻 | 이 앱 값 |
| --- | --- | --- |
| `FlowDirection` | 흐르는 방향: `LeftToRight`, `TopDown`, `RightToLeft`, `BottomUp` | 시간별 `LeftToRight`(기본), 주간 `TopDown` |
| `WrapContents` | 끝에 닿으면 다음 줄로 넘길지 | 둘 다 `false` (한 줄로 쭉) |
| `AutoScroll` | 넘치면 스크롤바 표시 | `true` |
| 자식의 `Margin` | 항목 사이 간격 | 카드 오른쪽 10px, 줄 아래 8px |
| `SetFlowBreak(컨트롤, true)` | 이 컨트롤 다음에서 강제 줄바꿈 | 안 씀 |

```txt
WrapContents = true            WrapContents = false + AutoScroll
┌──────────────────┐           ┌──────────────────┐
│ [1] [2] [3] [4]  │           │ [1] [2] [3] [4] [│5] [6] ...
│ [5] [6] [7]      │           │◀━━━━━━━━━━━▷     │  ← 스크롤
└──────────────────┘           └──────────────────┘
```

```cs
readonly FlowLayoutPanel _hours = new() { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
readonly FlowLayoutPanel _days  = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
                                          WrapContents = false, AutoScroll = true };

// 카드 갈아끼우기: 옛 카드는 Dispose로 정리하고 새 카드 넣기
panel.SuspendLayout();
var old = panel.Controls.Cast<Control>().ToList();
panel.Controls.Clear();              // ⚠️ Clear()는 목록에서 빼기만 함 — 정리는 안 함
old.ForEach(c => c.Dispose());       // 그래서 직접 Dispose
panel.Controls.AddRange(newCards);
panel.ResumeLayout();
```

> 🧪 **직접 해보기**: `_hours`의 `WrapContents`를 `true`로 바꾸고 시간별 줄 높이(`136`)를 `400`으로 늘려 보세요. 카드가 여러 줄 격자로 바뀝니다.

</details>

<details>
<summary><b>⌨️ TextBox — 글자 입력칸</b></summary>

| 속성 / 메서드 / 이벤트 | 뜻 | 이 앱에서 |
| --- | --- | --- |
| `Text` | 입력된 글자 | 검색어 읽기, 저장된 도시 채우기 |
| `PlaceholderText` | 비어 있을 때 회색 안내 문구 | `"도시 검색 (예: 서울, 부산, Tokyo)"` |
| `BorderStyle` | `None` / `FixedSingle` / `Fixed3D` | `FixedSingle` (얇은 선) |
| `Multiline` | 여러 줄 입력 | 안 씀 |
| `ReadOnly` | 읽기 전용 | 안 씀 |
| `MaxLength` | 최대 글자 수 | 안 씀 |
| `UseSystemPasswordChar` | 비밀번호처럼 ●●● 표시 | 안 씀 |
| `TextAlign` | 글자 정렬 | 안 씀 |
| `SelectAll()` | 전체 선택 | — |
| `TextChanged` 이벤트 | 글자가 바뀔 때마다 | 안 씀 (자동완성 만들 때 사용) |
| `KeyDown` 이벤트 | 키를 눌렀을 때 | Enter면 검색 |

```cs
_search.KeyDown += async (_, e) =>
{
    if (e.KeyCode != Keys.Enter) return;
    e.SuppressKeyPress = true;   // 한 줄 TextBox에서 Enter 치면 나는 "띵" 소리 막기
    await SearchAsync(_search.Text);
};
```

> 🧪 **직접 해보기**: `_search.TextChanged += (_, _) => Text = $"날씨 - {_search.Text}";` 를 추가해 보세요. 입력할 때마다 창 제목이 따라 바뀝니다. `TextChanged`가 얼마나 자주 불리는지 느껴 보세요.

</details>

<details>
<summary><b>🔘 Button — 버튼</b></summary>

| 속성 | 뜻 | 이 앱 값 |
| --- | --- | --- |
| `Text` | 버튼 글자 | `"검색"`, `"🌙"` / `"☀️"` |
| `FlatStyle` | 모양: `Standard`(기본 입체), `Flat`(평평), `Popup`(올리면 튀어나옴), `System`(윈도우 기본) | `Flat` |
| `FlatAppearance.BorderSize` | Flat일 때 테두리 두께 | `0` (테두리 없음) |
| `FlatAppearance.MouseOverBackColor` | 마우스 올렸을 때 배경색 | 안 씀 → 연습 과제 |
| `FlatAppearance.MouseDownBackColor` | 누르고 있을 때 배경색 | 안 씀 |
| `BackColor` | 배경색 | 테마의 `Card` 색 |
| `Cursor` | 마우스 모양 | 안 씀 (`Cursors.Hand`면 손가락 모양) |
| `Image` | 버튼 그림 | 안 씀 |
| `Enabled` | 누를 수 있는지 | 불러오는 중 `false` |

```txt
Standard        Flat (BorderSize=1)   Flat (BorderSize=0)  ← 이 앱
╔═══════╗       ┌───────┐
║ 검색  ║       │ 검색  │               검색   (배경색만)
╚═══════╝       └───────┘
```

```cs
readonly Button _searchBtn = new() { Text = "검색", Width = 64, Height = 30, FlatStyle = FlatStyle.Flat };
// 테마 적용할 때:
b.BackColor = _theme.Card;
b.FlatAppearance.BorderSize = 0;
```

> 🧪 **직접 해보기**: `ApplyTo`의 `case Button b:` 안에 `b.FlatAppearance.MouseOverBackColor = _theme.Accent;`와 `b.Cursor = Cursors.Hand;`를 추가해 보세요. 웹 버튼 같은 호버 효과가 생깁니다.

</details>

<details>
<summary><b>🏷️ Label — 글자 표시</b></summary>

| 속성 | 뜻 | 이 앱에서 |
| --- | --- | --- |
| `Text` | 표시할 글자 | 도시명, 온도, 설명, 상태 |
| `AutoSize` | 글자 길이에 맞게 크기 자동 | `true` (모든 라벨) |
| `TextAlign` | 글자 정렬 (`AutoSize = false`일 때 의미 있음) | 안 씀 |
| `Font` | 글꼴·크기·굵기 | 온도는 `Segoe UI Emoji 40` (아이콘 때문에 이모지 글꼴) |
| `ForeColor` | 글자색 | 상태·소제목은 흐린 `SubText` 색 |
| `UseMnemonic` | `&`를 단축키 밑줄로 바꿀지 | 기본 `true` — 글자에 `&` 쓰려면 `&&` |

```cs
readonly Label _big = new() { AutoSize = true, Font = new Font("Segoe UI Emoji", 40f) };
_big.Text = $"{icon} {WeatherCodes.Deg(f.Now.Temp)}";   // "☀️ 5°"

// 글꼴 만들기: 이름, 크기, (선택) 스타일
new Font("Segoe UI", 14f, FontStyle.Bold | FontStyle.Italic);
```

</details>

<details>
<summary><b>⏱️ Timer — 일정 시간마다 실행</b></summary>

| 이름 | 뜻 | 이 앱 값 |
| --- | --- | --- |
| `Interval` | 간격 (밀리초, 1000 = 1초) | `10 * 60 * 1000` (10분) |
| `Start()` / `Stop()` | 시작 / 멈춤 | 생성자에서 `Start()` |
| `Enabled` | `true` = 동작 중 | — |
| `Tick` 이벤트 | 간격마다 발생 | 자동 새로고침 |

**C#에는 타이머가 3종류** — WinForms에서는 왜 `System.Windows.Forms.Timer`?

| 타이머 | 어디서 실행? | 화면 컨트롤 바로 만져도 됨? |
| --- | --- | --- |
| `System.Windows.Forms.Timer` ✅ | 화면(UI) 스레드 | **예** — 그래서 이걸 씀 |
| `System.Timers.Timer` | 다른 스레드 | 아니오 (`Invoke` 필요) |
| `System.Threading.Timer` | 다른 스레드 | 아니오 |

```cs
readonly System.Windows.Forms.Timer _refresh = new() { Interval = 10 * 60 * 1000 };

_refresh.Tick += async (_, _) =>
{
    if (_place is not null) await SearchAsync(_place.Name, _place);
};
_refresh.Start();
FormClosed += (_, _) => _refresh.Dispose();
```

> 💡 `using System.Windows.Forms;`와 `using System.Threading;`이 같이 있으면 `Timer`라는 이름이 겹칩니다. 그래서 코드에서 `System.Windows.Forms.Timer`라고 전체 이름을 썼습니다.

</details>

<details>
<summary><b>🎨 직접 만든 컨트롤 (Control 상속 + OnPaint)</b></summary>

**언제 만드나?** 도구 상자에 원하는 모양이 없을 때. 이 앱의 둥근 카드(`HourCard`)와 온도 막대 줄(`DayRow`)이 그 예입니다.

**Control 상속 vs UserControl**

|  | `Control` 상속 (이 앱) | `UserControl` |
| --- | --- | --- |
| 만드는 법 | `OnPaint`에서 전부 직접 그림 | 기존 컨트롤(Label, Button...)을 조립 |
| 장점 | 모양 자유, 가벼움 | 디자이너로 끌어다 만들기 쉬움 |
| 어울리는 것 | 카드, 그래프, 게이지 | 로그인 박스, 입력 폼 묶음 |

**다시 그려지는 흐름**

```mermaid
flowchart LR
    A[테마 변경 등<br/>데이터 바뀜] --> B["Invalidate()<br/>다시 그려 주세요"]
    B --> C[Windows가<br/>그리기 예약]
    C --> D["OnPaint(e)<br/>e.Graphics로 그림"]
    W[창 크기 변경<br/>가려졌다 보임] --> C
```

- `OnPaint`를 **직접 부르지 않습니다.** 항상 `Invalidate()`로 요청하면 Windows가 알맞은 때 불러 줍니다.
- `DoubleBuffered = true`: 보이지 않는 곳에 다 그린 뒤 한 번에 보여줘서 **깜빡임**을 없앱니다.

**Graphics 그리기 도구**

| 메서드 | 하는 일 |
| --- | --- |
| `Clear(색)` | 전체를 한 색으로 지우기 |
| `FillRectangle(붓, 사각형)` / `DrawRectangle(펜, 사각형)` | 사각형 채우기 / 테두리 |
| `FillEllipse` / `DrawEllipse` | 원, 타원 |
| `DrawLine(펜, 점1, 점2)` | 선 |
| `FillPath(붓, 경로)` | 자유 모양 채우기 (둥근 사각형에 사용) |
| `TextRenderer.DrawText(...)` | 글자 그리기 (WinForms 컨트롤과 같은 방식이라 선명) |
| `SmoothingMode = AntiAlias` | 곡선 가장자리를 부드럽게 |

```cs
public class HourCard : Control
{
    public HourCard(HourWeather data, Theme theme)
    {
        Size = new Size(72, 112);
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Back);   // 둥근 모서리 바깥은 배경색으로
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 16, Theme.Card);
        TextRenderer.DrawText(g, "15시", TimeFont, new Rectangle(0, 8, Width, 22), Theme.SubText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
```

> 💡 `SolidBrush`, `Pen`, `GraphicsPath`는 Windows 자원을 씁니다. `using var brush = new SolidBrush(color);`처럼 **`using`** 을 붙이면 다 쓴 뒤 자동으로 정리됩니다. (`Theme.FillRound` 참고)

</details>

### 디자이너를 쓰면 어떤 코드가 생기나

Visual Studio에서 버튼을 끌어다 놓고 속성 창을 바꾸면, `Form1.Designer.cs` 안의 `InitializeComponent()`에 **이런 코드가 자동으로** 써집니다. 우리가 손으로 쓴 코드와 본질이 같습니다.

```cs
// Form1.Designer.cs (디자이너가 자동 생성 — 직접 고치지 않는 파일)
private void InitializeComponent()
{
    this.searchButton = new System.Windows.Forms.Button();
    this.SuspendLayout();
    //
    // searchButton
    //
    this.searchButton.Location = new System.Drawing.Point(380, 12);  // 끌어다 놓은 위치
    this.searchButton.Name = "searchButton";                         // 속성 창 (Name)
    this.searchButton.Size = new System.Drawing.Size(64, 30);
    this.searchButton.Text = "검색";
    this.searchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
    this.searchButton.Click += new System.EventHandler(this.searchButton_Click); // ⚡ 이벤트 탭에서 더블클릭
    //
    // Form1
    //
    this.Controls.Add(this.searchButton);
    this.Text = "날씨";
    this.ResumeLayout(false);
}
```

| 디자이너에서 한 일 | 생기는 코드 | 이 앱에서 쓴 코드 |
| --- | --- | --- |
| 도구 상자에서 Button 끌어다 놓기 | `new Button()` + `Controls.Add` | `readonly Button _searchBtn = new() {...}` |
| 속성 창에서 Text 입력 | `.Text = "검색"` | `Text = "검색"` |
| 속성 창 ⚡(이벤트)에서 Click 더블클릭 | `.Click += searchButton_Click` + 빈 메서드 | `_searchBtn.Click += async (_, _) => ...` |
| 마우스로 위치 조정 | `.Location = new Point(...)` | 레이아웃 패널이 자동 배치 |

### 이 앱엔 없지만 자주 쓰는 컨트롤

| 컨트롤 | 하는 일 | 날씨 앱에 쓴다면? |
| --- | --- | --- |
| `CheckBox` | 켜기/끄기 체크 | "자동 새로고침 사용" 켜고 끄기 |
| `RadioButton` | 여러 개 중 하나 선택 | 섭씨 / 화씨 선택 |
| `ComboBox` | 드롭다운 목록 | 즐겨찾는 도시 목록 |
| `ListBox` / `ListView` | 항목 목록 | 검색 기록 |
| `DataGridView` | 엑셀 같은 표 | 시간별 날씨를 표로 보기 |
| `PictureBox` | 이미지 표시 | 날씨 아이콘을 PNG로 |
| `ProgressBar` | 진행 막대 | 불러오는 중 표시 |
| `NumericUpDown` | 숫자 ▲▼ 입력 | 새로고침 간격(분) 설정 |
| `MenuStrip` / `StatusStrip` | 상단 메뉴 / 하단 상태줄 | 파일·설정 메뉴, 상태 표시 |
| `ToolTip` | 마우스 올리면 설명 풍선 | 카드에 상세 정보 |
| `NotifyIcon` | 작업 표시줄 트레이 아이콘 | 최소화하면 트레이로 |
| `MessageBox.Show()` | 알림 대화상자 | 오류 알림 |

### 자주 하는 실수

| 실수 | 증상 | 해결 |
| --- | --- | --- |
| 오래 걸리는 작업을 `await` 없이 실행 | 창이 "응답 없음" | `async` / `await` 사용 |
| 다른 스레드에서 컨트롤 수정 | `InvalidOperationException` (크로스 스레드) | `Control.Invoke(...)` 또는 `await`로 UI 스레드에서 처리 |
| 같은 이벤트에 `+=`를 여러 번 | 클릭 한 번에 두세 번 실행 | 생성자에서 한 번만 연결 |
| `Controls.Clear()`만 하고 끝 | 메모리·핸들 누수 | 지운 컨트롤 `Dispose()` |
| `OnPaint`를 직접 호출 | 이상하게 그려짐 | `Invalidate()`로 요청 |
| `Brush`, `Pen`, `Font`를 매번 새로 만들고 안 정리 | 오래 켜두면 느려짐 | `using` 또는 `static readonly`로 재사용 |

## 6. 핵심 개념 ① 이벤트 — 버튼을 누르면 무슨 일이?

WinForms는 **이벤트** 방식입니다. "버튼이 눌리면(Click) 이 함수를 실행해"라고 미리 연결해 둡니다. `+=`가 연결하는 기호입니다.

```cs
_searchBtn.Click += async (_, _) => await SearchAsync(_search.Text);

_search.KeyDown += async (_, e) =>
{
    if (e.KeyCode != Keys.Enter) return;  // Enter 키일 때만
    e.SuppressKeyPress = true;            // "띵" 소리 막기
    await SearchAsync(_search.Text);
};

Shown += async (_, _) => await SearchAsync(_settings.City);  // 창이 처음 보일 때
```

| 이벤트 | 언제 발생 | 이 앱에서 한 일 |
| --- | --- | --- |
| `Button.Click` | 버튼 클릭 | 검색 / 테마 전환 |
| `TextBox.KeyDown` | 키를 누름 | Enter면 검색 |
| `Form.Shown` | 창이 처음 화면에 보임 | 저장된 도시 날씨 불러오기 |
| `Control.SizeChanged` | 크기 바뀜 | 주간 줄 너비를 패널에 맞춤 |
| `Timer.Tick` | Interval마다 | 자동 새로고침 |
| `Form.FormClosed` | 창 닫힘 | 타이머 정리 |

## 7. 핵심 개념 ② async / await — 화면이 멈추지 않게

인터넷 요청은 1~2초 걸립니다. 그동안 그냥 기다리면 창이 **"응답 없음"** 으로 굳어 버립니다. `await`을 쓰면 "결과가 올 때까지 다른 일(화면 그리기, 클릭 처리)을 하다가, 오면 이어서 실행"합니다.

### 검색 버튼을 누르면 일어나는 일

```mermaid
sequenceDiagram
    participant U as 사용자
    participant F as MainForm
    participant C as WeatherClient
    participant G as Open-Meteo 지오코딩
    participant W as Open-Meteo 예보
    U->>F: "부산" 입력 후 Enter
    F->>F: 검색창·버튼 잠금, "불러오는 중…"
    F->>C: await FindPlaceAsync("부산")
    C->>G: GET /v1/search?name=부산
    G-->>C: JSON (위도 35.1, 경도 129.0)
    C-->>F: Place
    F->>C: await GetForecastAsync(place)
    C->>W: GET /v1/forecast?latitude=...
    W-->>C: JSON (현재/시간별/일별)
    C-->>F: Forecast
    F->>F: ShowForecast() 화면 갱신, 설정 저장
    F->>F: finally: 잠금 해제
```

```cs
async Task SearchAsync(string query, Place? known = null)
{
    if (_busy || query.Length == 0) return; // 불러오는 중 연타 무시
    _busy = true;
    try
    {
        var place = known ?? await _client.FindPlaceAsync(query);
        if (place is null) { _status.Text = "도시를 찾을 수 없어요"; return; }
        var forecast = await _client.GetForecastAsync(place);
        ShowForecast(place, forecast);
    }
    catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
    {
        _status.Text = "인터넷 연결을 확인해 주세요";  // 앱이 죽지 않고 안내
    }
    finally
    {
        _busy = false;  // 성공이든 실패든 반드시 실행
    }
}
```

**포인트**

- `async Task` 함수 안에서만 `await`을 쓸 수 있습니다.
- `try / catch / finally`: 실패해도 앱이 꺼지지 않게 잡고, `finally`는 항상 실행됩니다.
- `catch (...) when (...)`: 특정 종류의 오류만 골라서 잡습니다.
- `??`: 왼쪽이 null이면 오른쪽을 사용 (자동 새로고침 땐 도시 검색 건너뛰기).

## 8. 핵심 개념 ③ OnPaint — 컨트롤을 직접 그리기

도구 상자에는 "둥근 카드" 컨트롤이 없습니다. 그래서 `Control`을 **상속**해서 새 컨트롤을 만들고, `OnPaint`에서 붓(Graphics)으로 직접 그렸습니다.

```cs
public class HourCard : Control          // Control을 물려받은 새 컨트롤
{
    public HourCard(HourWeather data, Theme theme)
    {
        Size = new Size(72, 112);
        DoubleBuffered = true;           // 깜빡임 방지
    }

    protected override void OnPaint(PaintEventArgs e)  // 화면을 그릴 때마다 호출됨
    {
        var g = e.Graphics;              // 그림 도구
        g.Clear(Theme.Back);
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 16, Theme.Card); // 둥근 카드
        TextRenderer.DrawText(g, $"{Data.Time.Hour}시", TimeFont, new Rectangle(0, 8, Width, 22), Theme.SubText, flags);
        // ... 아이콘, 온도도 같은 방식
    }
}
```

**둥근 사각형 그리는 원리** (`Theme.FillRound`): 네 모서리에 원호(`AddArc`) 4개를 이어 붙여 경로(`GraphicsPath`)를 만들고, 안을 칠합니다.

```txt
  ╭──────────╮   ← 왼쪽 위 원호(180°부터) → 오른쪽 위 원호(270°)
  │          │
  │   카드   │
  │          │
  ╰──────────╯   ← 오른쪽 아래(0°) → 왼쪽 아래(90°) → CloseFigure
```

**주간 온도 막대 계산** (`DayRow`): 일주일 전체 최저~최고를 막대 길이 100%로 보고, 그날의 최저~최고 위치만 색칠합니다.

```txt
이번 주 범위: -8° ━━━━━━━━━━━━━━━━━━━━━━━━━ 14°
월요일 4°~14°:            ███████████████
```

```cs
double range = Math.Max(1, WeekMax - WeekMin);
int x1 = barX + (int)((Data.Min - WeekMin) / range * barW);
int x2 = barX + (int)((Data.Max - WeekMin) / range * barW);
```

> 🧪 **직접 해보기**: `HourCard`의 반지름 `16`을 `36`으로 바꿔 보세요. 카드가 알약 모양이 됩니다.

## 9. 핵심 개념 ④ HttpClient + JSON — 인터넷 데이터 읽기

Open-Meteo는 주소(URL)에 요청하면 이런 **JSON** 글자를 돌려줍니다.

```json
{
  "current": { "time": "2026-11-29T14:00", "temperature_2m": 5.2, "weather_code": 0, "is_day": 1 },
  "hourly":  { "time": ["2026-11-29T15:00", ...], "temperature_2m": [5.0, ...] },
  "daily":   { "time": ["2026-11-29", ...], "temperature_2m_max": [6.0, ...] }
}
```

```cs
string json = await http.GetStringAsync(url);     // 1. 글자로 받기
using var doc = JsonDocument.Parse(json);          // 2. JSON으로 해석
var cur = doc.RootElement.GetProperty("current");  // 3. 원하는 칸 꺼내기
double temp = cur.GetProperty("temperature_2m").GetDouble();
```

> ⚠️ **만들면서 겪은 문제**: Open-Meteo는 한글 지명 검색이 불완전했습니다. "서울"은 결과가 없고 "서울특별시"는 있음, "대구"는 북한 결과가 1순위. 그래서 ① 결과 10개 중 한국(KR)을 우선 선택, ② 결과가 없으면 "시", "특별시"를 붙여 다시 검색하도록 고쳤습니다. 실제 데이터는 늘 예상과 다르다는 좋은 예입니다.

## 10. C# 문법 노트 (이 프로젝트에 나온 것)

| 문법 | 예시 (실제 코드) | 의미 |
| --- | --- | --- |
| `record` | `record Place(string Name, string Country, double Lat, double Lon);` | 데이터 담는 상자를 한 줄로 정의. 값이 같으면 같은 것으로 취급 |
| `with` | `_settings with { Dark = !_settings.Dark }` | record를 복사하면서 일부 값만 바꾸기 |
| switch 식 + 패턴 | `>= 51 and <= 67 => ("🌧️", "비")` | 값의 범위에 따라 결과 고르기 |
| 튜플 | `(string Icon, string Text)` / `var (icon, text) = ...` | 값 여러 개를 한 번에 반환·분해 |
| 람다 | `(_, _) => FitDayRows()` | 이름 없는 짧은 함수. `_`는 "안 쓰는 값" |
| 문자열 보간 | `$"{Data.Time.Hour}시"` | 문자열 안에 값 끼워 넣기 |
| null 처리 | `Place?`, `??`, `is null`, `is { } place` | null일 수 있음 표시, 기본값, null 검사 |
| LINQ | `.Where(x => x.Time > now).Take(24)` | 목록 걸러내고 잘라내기 |
| 기본 생성자 | `class WeatherClient(HttpClient http)` | 클래스 이름 옆에 바로 생성자 매개변수 |
| 원시 문자열 | `"""{"results":[...]}"""` | 따옴표를 이스케이프 없이 그대로 (테스트에서 JSON 작성) |

## 11. 설정 저장 (Settings.cs)

마지막 도시·테마를 `%AppData%\WeatherApp\settings.json`에 저장합니다.

```json
{"City":"부산","Dark":true}
```

```cs
public static AppSettings Load(string path)
{
    try { return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path)) ?? new AppSettings(); }
    catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
    {
        return new AppSettings(); // 파일이 없거나 깨졌으면 기본값(서울, 라이트)
    }
}
```

## 12. 테스트 — 코드가 맞는지 자동으로 확인

`dotnet test`를 실행하면 9개 테스트가 돌아갑니다. 인터넷 없이, 미리 써 둔 JSON 글자로 해석 함수를 검사합니다.

```cs
[Fact]
public void Deg_NoNegativeZero()
{
    Assert.Equal("0°", WeatherCodes.Deg(-0.3));   // "-0°"로 나오던 버그를 잡은 테스트
    Assert.Equal("-1°", WeatherCodes.Deg(-0.6));
}
```

| 테스트 | 확인하는 것 |
| --- | --- |
| `ParsePlace_Seoul` | 도시 검색 결과 JSON 해석 |
| `ParsePlace_PrefersKorea` | 같은 이름이면 한국 결과 우선 |
| `ParsePlace_Empty_ReturnsNull` | 결과 없으면 null |
| `ParseForecast_ReadsCurrentHoursDays` | 현재/24시간/7일 해석 |
| `Describe_Codes` | 날씨 코드 → 아이콘·한글 |
| `Deg_NoNegativeZero` | "-0°" 안 나오게 |
| `SaveThenLoad_RoundTrips` 외 2개 | 설정 저장/불러오기, 깨진 파일 |

## 13. 실행 방법

필요한 것: Windows, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```powershell
cd winforms/weather-app
dotnet run --project WeatherApp   # 앱 실행
dotnet test                       # 테스트 실행
```

- VS Code에서는 이 폴더를 열고 `F5` → **C#** → **WeatherApp** 선택 (디버그 실행, 중단점 사용 가능)
- Visual Studio에서는 `WeatherApp.sln`을 열고 `F5`

## 14. 다음 연습 과제

- [ ] 테마 색 바꿔 보기 (`Theme.cs`의 `Color.FromArgb` 숫자)
- [ ] 시간별 카드에 **강수 확률** 추가 (API 주소에 `precipitation_probability` 추가 → `HourWeather`에 필드 추가 → `HourCard`에 그리기)
- [ ] 트레이 아이콘으로 최소화 (`NotifyIcon` 컨트롤)
- [ ] 다크 모드용 스크롤바 직접 그리기
- [ ] 즐겨찾는 도시 목록 (`ListBox` 또는 `ComboBox` + 설정에 저장)
- [ ] Visual Studio를 설치해서 **디자이너**로 같은 화면 만들어 보고 비교하기
