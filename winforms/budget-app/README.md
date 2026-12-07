# 💰 C# WinForms 가계부 대시보드 — 어떻게 만들었나 (공부 노트)

[← WinForms 노트로](../README.md) · [이전 프로젝트: 날씨 앱](../weather-app/README.md)

> 🎯 날씨 앱에서 안 써 본 **입력 컨트롤**, **DataGridView(표)**, **데이터 바인딩**, **차트 직접 그리기**를 공부하는 프로젝트입니다. 날씨 앱 노트를 먼저 보면 겹치는 내용(TableLayoutPanel, OnPaint, 테마)은 빠르게 넘어갈 수 있습니다.
>
> 실행 방법은 맨 아래 **11. 실행 방법**을 보세요.

## 1. 완성된 화면


처음 실행한 빈 화면입니다. 왼쪽에서 내역을 추가하면 카드·차트·표가 채워집니다.

| 라이트 테마 | 다크 테마 |
| --- | --- |
| ![라이트 테마](images/budget-empty-light.png) | ![다크 테마](images/budget-empty-dark.png) |

**할 수 있는 것**

- 지출/수입 입력 (날짜, 분류, 금액, 메모) → 표·카드·차트가 바로 갱신
- ◀ ▶ 로 달 이동, 그 달 수입·지출·잔액 요약
- 분류별 지출 도넛, 일별 지출 막대 (가장 많이 쓴 날은 빨간 막대)
- 표에서 오른쪽 클릭 → 삭제 (또는 Delete 키), 삭제 전 확인 창
- 금액 0으로 추가하면 빨간 ❗ 아이콘으로 안내 (ErrorProvider)
- 처음 실행하면 빈 가계부에서 시작, 데이터는 `%AppData%\BudgetApp\data.json`

## 2. 날씨 앱과 비교: 이번에 새로 나온 것

| 분류 | 날씨 앱 | 가계부 (새로 배움 ⭐) |
| --- | --- | --- |
| 입력 | TextBox, Button | ⭐ RadioButton, DateTimePicker, ComboBox, NumericUpDown, ErrorProvider |
| 목록 표시 | FlowLayoutPanel + 직접 만든 카드 | ⭐ **DataGridView** + **BindingSource** (데이터 바인딩) |
| 우클릭 | — | ⭐ ContextMenuStrip |
| 대화상자 | — | ⭐ MessageBox (Yes/No 확인) |
| 그리기 | 둥근 카드 | ⭐ 도넛(FillPie), 막대 차트 |
| 데이터 | 인터넷 API 읽기 | ⭐ 내 데이터 쓰기/지우기 + LINQ 집계 (GroupBy, Sum) |
| Form | KeyDown으로 Enter 처리 | ⭐ `AcceptButton` 한 줄로 Enter 처리 |

## 3. 파일 구성

```txt
BudgetApp/
├─ Program.cs        시작점
├─ MainForm.cs       화면 전체: 배치, 입력, 표, 우클릭 메뉴, 테마
├─ Models.cs         Entry(가계부 한 줄) record, 분류 목록
├─ Ledger.cs         계산 전용: 월별 목록, 합계, 분류별, 일별 (LINQ)
├─ Store.cs          data.json 저장/불러오기
├─ Theme.cs          라이트/다크 색 + 차트 팔레트 + 둥근 사각형
├─ SummaryCard.cs    요약 카드 (직접 그림)
├─ DonutChart.cs     분류별 도넛 (직접 그림)
└─ BarChart.cs       일별 막대 (직접 그림)
BudgetApp.Tests/
└─ LedgerTests.cs    합계·분류·일별 계산, 저장/불러오기, 깨진 파일 (7개)
```

```mermaid
flowchart TD
    M[MainForm<br/>화면 + 이벤트] -->|입력·삭제| D[(List‹Entry›<br/>모든 내역)]
    D --> L[Ledger<br/>LINQ로 계산]
    L -->|Summary| C[SummaryCard ×3]
    L -->|ByCategory| DN[DonutChart]
    L -->|Daily| B[BarChart]
    L -->|Month| BS[BindingSource] --> G[DataGridView]
    D <-->|Save / Load| S[Store<br/>data.json]
```

**흐름 한 줄 요약**: 입력/삭제 → `_all` 목록 변경 → 저장 → `RefreshView()`가 Ledger로 다시 계산해서 카드·차트·표에 넣기. 화면을 고치는 곳이 `RefreshView()` 하나뿐이라 헷갈리지 않습니다.

## 4. 화면 배치

```txt
┌ Form ─────────────────────────────────────────────────────────┐
│ root (TableLayoutPanel 1열: AutoSize / 96px / 100%)            │
│ ┌ header (5열) ───────────────────────────────────────────────┐ │
│ │ [◀] 2026년 12월 [▶]  (빈 칸 Percent 100)              [🌙] │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌ cards (3열 × 33.3%) ────────────────────────────────────────┐ │
│ │ [SummaryCard 수입] [SummaryCard 지출] [SummaryCard 잔액]    │ │
│ └─────────────────────────────────────────────────────────────┘ │
│ ┌ body (2열: 270px / 100%) ───────────────────────────────────┐ │
│ │ ┌ input ──────┐ ┌ right (2행: 230px / 100%) ──────────────┐ │ │
│ │ │ ◉지출 ○수입 │ │ [DonutChart 50%]   [BarChart 50%]       │ │ │
│ │ │ DateTimePicker│ ├─────────────────────────────────────────┤ │ │
│ │ │ ComboBox    │ │ DataGridView                            │ │ │
│ │ │ NumericUpDown│ │                                         │ │ │
│ │ │ TextBox     │ │                                         │ │ │
│ │ │ [추가]      │ │                                         │ │ │
│ │ └─────────────┘ └─────────────────────────────────────────┘ │ │
│ └─────────────────────────────────────────────────────────────┘ │
└────────────────────────────────────────────────────────────────┘
```

> 💡 **오른쪽 끝에 붙이는 요령**: 헤더 4번째 칸을 비워 두고 `Percent 100`을 주면, 그 빈 칸이 남는 공간을 다 먹어서 🌙 버튼이 오른쪽 끝으로 밀립니다. 웹의 `margin-left: auto`와 같은 역할입니다.

## 5. 새로 쓴 입력 컨트롤

<details>
<summary><b>🔘 RadioButton — 여러 개 중 하나만</b></summary>

**같은 부모(컨테이너) 안의 RadioButton끼리** 하나만 선택됩니다. 그래서 지출/수입 두 개를 `FlowLayoutPanel` 하나에 같이 넣었습니다. 다른 그룹이 필요하면 다른 Panel/GroupBox에 넣으면 됩니다.

| 속성 / 이벤트 | 뜻 | 이 앱 |
| --- | --- | --- |
| `Checked` | 선택됐는지 | 지출이 처음에 `true` |
| `CheckedChanged` | 선택이 바뀔 때 (켜질 때·꺼질 때 **둘 다** 발생) | 분류 목록 교체 |
| `Appearance` | `Button`으로 하면 토글 버튼 모양 | 안 씀 → 연습 과제 |

```cs
readonly RadioButton _expense = new() { Text = "지출", Checked = true, AutoSize = true };
readonly RadioButton _income  = new() { Text = "수입", AutoSize = true };

// 수입을 누르면 _expense가 꺼지면서 이벤트 발생 → 하나만 연결해도 충분
_expense.CheckedChanged += (_, _) => FillCategories();
```

</details>

<details>
<summary><b>📅 DateTimePicker — 날짜 고르기</b></summary>

| 속성 | 뜻 | 이 앱 |
| --- | --- | --- |
| `Value` | 고른 날짜 (`DateTime`) | `DateOnly.FromDateTime(_date.Value)`로 날짜만 꺼냄 |
| `Format` | `Long`(2026년 12월 7일 월요일), `Short`(2026-12-07), `Custom` | `Long` |
| `CustomFormat` | `Format = Custom`일 때 형식 (`"yyyy.MM.dd"`) | 안 씀 |
| `MinDate` / `MaxDate` | 고를 수 있는 범위 | 안 씀 |
| `ShowUpDown` | 달력 대신 ▲▼로 바꾸기 (시간 입력할 때) | 안 씀 |

> ⚠️ DateTimePicker는 Windows가 직접 그리는 컨트롤이라 `BackColor`가 먹지 않습니다. 그래서 다크 모드에서도 흰색으로 남습니다. (스크린샷 참고)

</details>

<details>
<summary><b>🔽 ComboBox — 드롭다운 목록</b></summary>

| 속성 / 메서드 | 뜻 | 이 앱 |
| --- | --- | --- |
| `DropDownStyle` | `DropDown`(직접 입력도 가능), **`DropDownList`(목록에서만 선택)**, `Simple` | `DropDownList` — 이상한 분류 입력 방지 |
| `Items.AddRange(...)` / `Items.Clear()` | 항목 넣기 / 비우기 | 지출·수입 분류 교체 |
| `SelectedIndex` | 선택한 번호 (-1이면 선택 없음) | 교체 후 `0`으로 첫 항목 선택 |
| `SelectedItem` | 선택한 항목 (object) | `(string)_category.SelectedItem!` |
| `SelectedIndexChanged` | 선택이 바뀔 때 | 안 씀 |
| `DataSource` | 목록을 통째로 연결 (바인딩) | 안 씀 |

```cs
void FillCategories()
{
    _category.Items.Clear();
    _category.Items.AddRange(_expense.Checked ? Categories.Expense : Categories.Income);
    _category.SelectedIndex = 0;
}
```

</details>

<details>
<summary><b>🔢 NumericUpDown — 숫자만 입력</b></summary>

TextBox에 숫자를 받으면 "abc"를 거르는 코드가 필요하지만, NumericUpDown은 **처음부터 숫자만** 받습니다.

| 속성 | 뜻 | 이 앱 |
| --- | --- | --- |
| `Value` | 값 (`decimal`) | 금액 |
| `Minimum` / `Maximum` | 범위 (**기본 최대값이 100!** 꼭 바꿔야 함) | 0 ~ 1,000,000,000 |
| `Increment` | ▲▼ 한 번에 바뀌는 양 | 1000 |
| `DecimalPlaces` | 소수점 자리 | 0 |
| `ThousandsSeparator` | 1,000 쉼표 | `true` |

> 💡 돈은 `double` 말고 **`decimal`** 을 씁니다. `0.1 + 0.2`가 `double`에서는 `0.30000000000000004`가 되지만 `decimal`은 정확히 `0.3`입니다. NumericUpDown의 `Value`도 `decimal`입니다.

</details>

<details>
<summary><b>❗ ErrorProvider — 입력 오류 표시</b></summary>

화면에 안 보이는 부품(Component)인데, 컨트롤 옆에 빨간 ❗ 아이콘을 띄워 줍니다. 마우스를 올리면 메시지가 보입니다. MessageBox보다 덜 귀찮은 안내 방법입니다.

```cs
readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

if (_amount.Value <= 0)
{
    _errors.SetError(_amount, "금액을 입력하세요");   // 아이콘 표시
    return;
}
_amount.ValueChanged += (_, _) => _errors.SetError(_amount, "");  // 빈 글자 = 아이콘 지우기
```

아이콘은 컨트롤 **오른쪽 바깥**에 그려져서, 금액 칸에 `Margin` 오른쪽 22px을 비워 두었습니다.

</details>

<details>
<summary><b>⏎ AcceptButton — Enter 키 = 버튼 클릭</b></summary>

날씨 앱에서는 `KeyDown`에서 Enter를 직접 잡았지만, Form의 `AcceptButton`에 버튼을 넣으면 **한 줄**로 끝납니다. (Esc 키는 `CancelButton`)

```cs
AcceptButton = _addBtn;   // 메모 칸에서 Enter → 추가
```

</details>

## 6. DataGridView + BindingSource — 표와 데이터 바인딩

### 바인딩이 뭔가

"이 목록을 표에 보여 줘"라고 **연결만** 해 두면, 행을 하나하나 `Rows.Add(...)` 하지 않아도 표가 알아서 채워지는 방식입니다.

```mermaid
flowchart LR
    L["List‹Entry›<br/>이번 달 내역"] -->|DataSource| BS[BindingSource<br/>연결고리]
    BS -->|DataSource| G[DataGridView]
    G -.->|"Current<br/>선택한 줄의 Entry"| BS
```

```cs
readonly BindingSource _source = new();
_grid.DataSource = _source;          // 한 번만 연결

// 데이터가 바뀔 때마다: 목록만 갈아 끼우면 표가 다시 그려짐
_source.DataSource = Ledger.Month(_all, year, month);

// 선택한 줄의 원래 데이터 꺼내기 (표 칸을 읽을 필요 없음!)
if (_source.Current is Entry entry) { ... }
```

### 칸(Column) 직접 정의하기

`AutoGenerateColumns = true`(기본값)면 속성 이름(Date, Kind…)이 그대로 영어 제목이 됩니다. 그래서 끄고 칸을 직접 만들었습니다.

```cs
_grid.AutoGenerateColumns = false;
_grid.Columns.Add(new DataGridViewTextBoxColumn
{
    DataPropertyName = "Date",            // Entry의 어느 속성인지 ← 바인딩의 핵심
    HeaderText = "날짜",                   // 제목
    FillWeight = 22,                      // 너비 비율
    DefaultCellStyle = { Format = "M월 d일 (ddd)" },  // 12월 7일 (월)
});
```

### 자주 쓰는 DataGridView 속성

| 속성 | 뜻 | 이 앱 |
| --- | --- | --- |
| `ReadOnly` | 셀 직접 편집 막기 | `true` (입력은 왼쪽 패널에서) |
| `AllowUserToAddRows` | 맨 아래 빈 줄(새 행) 표시 | `false` |
| `RowHeadersVisible` | 왼쪽 회색 머리 칸 | `false` (웹 표처럼) |
| `SelectionMode` | 셀 단위 / **줄 단위(`FullRowSelect`)** 선택 | `FullRowSelect` |
| `AutoSizeColumnsMode` | `Fill` = 칸들이 표 너비를 `FillWeight` 비율로 나눔 | `Fill` |
| `CellBorderStyle` | 칸 테두리 | `SingleHorizontal` (가로줄만) |
| `EnableHeadersVisualStyles` | 윈도우 기본 헤더 모양 | `false` — **꺼야 헤더 색이 바뀜** |
| `RowTemplate.Height` | 줄 높이 | 36 |
| `DefaultCellStyle` | 모든 셀 기본 색·정렬·여백 | 테마 색 |

### CellFormatting — 보여 줄 때만 값 바꾸기

데이터는 `Kind = Expense`, `Amount = 9500`이지만 표에는 `지출`, `-9,500`(빨강)으로 보여 주고 싶을 때. **데이터는 그대로** 두고 화면 글자만 바꿉니다.

```cs
_grid.CellFormatting += (_, e) =>
{
    if (e.RowIndex < 0 || _source[e.RowIndex] is not Entry entry) return;
    bool inc = entry.Kind == EntryKind.Income;
    switch (_grid.Columns[e.ColumnIndex].DataPropertyName)
    {
        case "Kind":
            e.Value = inc ? "수입" : "지출";
            e.FormattingApplied = true;    // "내가 처리했음" 표시
            break;
        case "Amount":
            e.Value = (inc ? "+" : "-") + entry.Amount.ToString("N0");
            e.CellStyle.ForeColor = inc ? _theme.Income : _theme.Expense;
            e.FormattingApplied = true;
            break;
    }
};
```

> 🧪 **직접 해보기**: `case "Memo":`를 추가해서 메모가 비어 있으면 `"-"`로 보이게 해 보세요.

## 7. ContextMenuStrip + MessageBox — 우클릭 삭제

```cs
_menu.Items.Add("삭제", null, (_, _) => DeleteSelected());
_grid.ContextMenuStrip = _menu;           // 표에서 오른쪽 클릭하면 메뉴

// ⚠️ 오른쪽 클릭은 줄을 선택하지 않음 → 직접 선택해 줘야 "그 줄"이 삭제됨
_grid.CellMouseDown += (_, e) =>
{
    if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
        _grid.CurrentCell = _grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
};
_menu.Opening += (_, e) => e.Cancel = _source.Current is null;   // 빈 표면 메뉴 안 띄움
```

```cs
void DeleteSelected()
{
    if (_source.Current is not Entry entry) return;
    var ask = $"{entry.Date:M월 d일} {entry.Category} {Theme.Won(entry.Amount)} 내역을 삭제할까요?";
    if (MessageBox.Show(this, ask, "삭제", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        return;
    _all.Remove(entry);   // record라서 값이 같은 Entry를 찾아 지움
    TrySave(_all);
    RefreshView();
}
```

| MessageBox 옵션 | 종류 |
| --- | --- |
| `MessageBoxButtons` | `OK`, `OKCancel`, `YesNo`, `YesNoCancel`, `RetryCancel` |
| `MessageBoxIcon` | `Information`, `Warning`, `Error`, `Question` |
| 반환값 `DialogResult` | `OK`, `Cancel`, `Yes`, `No` … 무엇을 눌렀는지 |

## 8. 차트 직접 그리기

### 도넛 = 파이 + 가운데 구멍

```txt
① FillPie로 조각 그리기        ② 가운데를 카드색 원으로 덮기
     ╭───╮                          ╭───╮
   ╱██│▓▓▓╲                       ╱██╭─╮▓╲
  │███│▓▓▓▓│          →          │██│   │▓│   = 도넛
   ╲███░░░╱                       ╲██╰─╯░╱
     ╰───╯                          ╰───╯
```

```cs
float start = -90;   // 0°는 3시 방향 → -90°부터 시작해야 12시에서 시작
foreach (var (category, amount) in data)
{
    float sweep = (float)(amount / total * 360);   // 비율 → 각도
    g.FillPie(brush, circle, start, sweep);
    start += sweep;                                // 다음 조각은 이어서
}
g.FillEllipse(cardBrush, hole);                    // 구멍
```

### 막대 = 최고값 기준 비율

```cs
decimal max = Values.Max();                       // 가장 많이 쓴 날
float slot = (float)area.Width / Values.Length;   // 하루치 칸 너비
int h = (int)(Values[i] / max * area.Height);     // 최고값 = 꽉 찬 높이
// 화면 y는 아래로 갈수록 커짐 → 바닥(area.Bottom)에서 h만큼 위로
g.FillRectangle(brush, x, area.Bottom - h, barW, h);
```

> ⚠️ **0으로 나누기 주의**: 지출이 없는 달은 `total`, `max`가 0입니다. 그래서 그리기 전에 `if (max <= 0) { "지출 없음" 쓰고 return; }`.

> 🧪 **직접 해보기**: 막대에 마우스를 올리면 그날 금액이 보이게 해 보세요. `OnMouseMove`에서 `e.X / slot`으로 몇 번째 날인지 계산하고, `ToolTip.SetToolTip(this, "...")`로 보여 주면 됩니다.

## 9. LINQ로 집계하기 (Ledger.cs)

| 하고 싶은 것 | LINQ | 이 앱 |
| --- | --- | --- |
| 조건으로 거르기 | `Where(e => e.Date.Month == month)` | 이번 달만 |
| 정렬 | `OrderByDescending(e => e.Date)` | 최신이 위로 |
| 합계 | `Sum(e => e.Amount)` | 수입·지출 합계 |
| 묶어서 합계 | `GroupBy(e => e.Category).Select(g => (g.Key, g.Sum(...)))` | 분류별 지출 |

```cs
public static List<(string Category, decimal Amount)> ByCategory(IEnumerable<Entry> entries) =>
    entries.Where(e => e.Kind == EntryKind.Expense)
           .GroupBy(e => e.Category)                  // 식비끼리, 카페끼리 묶기
           .Select(g => (g.Key, g.Sum(e => e.Amount))) // 묶음마다 합계
           .OrderByDescending(x => x.Item2)            // 큰 순서
           .ToList();
```

계산을 **화면과 분리**해 둬서, 아래처럼 화면 없이 테스트합니다.

```cs
[Fact]
public void ByCategory_ExpensesOnlyDesc()
{
    var c = Ledger.ByCategory(Ledger.Month(Data, 2026, 12));
    Assert.Equal([("식비", 42_000m), ("카페", 5_000m)], c);
}
```

## 10. 저장 (Store.cs) — 데이터를 잃지 않게

```json
[
  { "Date": "2026-12-01", "Kind": "Income", "Category": "월급", "Amount": 2800000, "Memo": "12월 월급" }
]
```

| 상황 | 처리 |
| --- | --- |
| 파일 없음 (첫 실행) | `null` 반환 → 빈 가계부로 시작 |
| 파일이 깨짐 | 원본을 `data.json.bak`으로 복사해 두고 빈 목록으로 시작 (다음 저장이 덮어써도 원본은 남음) |
| 저장 실패 | MessageBox로 알림 (조용히 사라지지 않게) |

```cs
Converters = { new JsonStringEnumConverter() },   // Kind를 0/1 대신 "Expense"/"Income"으로
Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  // 한글을 월 대신 "월급" 그대로
```

## 11. 실행 방법

필요한 것: Windows, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```powershell
cd winforms/budget-app
dotnet run --project BudgetApp   # 앱 실행
dotnet test                      # 테스트 7개
```

- 입력한 내역을 전부 지우고 처음부터 쓰려면 `%AppData%\BudgetApp\data.json` 파일을 지우세요.

## 12. 다음 연습 과제

- [ ] 표에서 **더블클릭하면 수정** (`CellDoubleClick` → 왼쪽 패널에 값 채우기 → "수정" 버튼)
- [ ] 분류 필터 ComboBox 추가 (전체 / 식비 / 카페…) → `Ledger.Month` 결과에 `Where` 한 번 더
- [ ] 막대에 마우스 올리면 금액 툴팁 (`OnMouseMove` + `ToolTip`)
- [ ] 이번 달 예산 설정 → 지출 카드에 `ProgressBar`로 예산 대비 % 표시
- [ ] CSV로 내보내기 (`SaveFileDialog` + `File.WriteAllLines`)
- [ ] 지출/수입 RadioButton을 `Appearance = Button`으로 바꿔 탭 버튼처럼 만들기
- [ ] 다크 모드 DateTimePicker 문제 해결해 보기 (힌트: 달력 버튼만 남기고 직접 만든 Label로 날짜 표시)
