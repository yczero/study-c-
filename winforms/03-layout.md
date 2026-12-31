# 3부. 화면 구성

[← 2부 기본 컨트롤](02-controls.md) · [목차로](README.md) · [다음: 4부 데이터 다루기 →](04-data.md)

## 10장. 창 크기에 맞추기 — Dock, Anchor

컨트롤을 그냥 놓으면 창을 키워도 컨트롤은 제자리에 그대로 있다. 오른쪽 아래가 휑하게 빈다. 창 크기를 따라가게 하는 속성이 `Dock`과 `Anchor`이다.

### Dock — 가장자리에 붙이기

![Dock](images/dock.png)

| 값 | 동작 | 대표 용도 |
| --- | --- | --- |
| `None` | 붙지 않음 (기본) | |
| `Top` / `Bottom` | 위/아래에 붙고 **가로로 꽉 찬다** | 메뉴, 툴바, 상태 표시줄, 버튼 줄 |
| `Left` / `Right` | 왼쪽/오른쪽에 붙고 **세로로 꽉 찬다** | 왼쪽 메뉴 목록 |
| `Fill` | 남은 공간을 **전부** 채운다 | 메모장의 글 쓰는 칸, 표 |

- 여러 컨트롤을 Dock할 때 **순서**가 중요하다. `Fill` 컨트롤이 다른 컨트롤 밑으로 들어가 가려지면, `Fill` 컨트롤을 오른쪽 클릭 → **맨 앞으로 가져오기**를 누른다.
- `Padding`(컨테이너 안쪽 여백)을 주면 붙은 컨트롤이 가장자리에서 조금 떨어진다.

### Anchor — 어느 변을 따라갈지

`Anchor`는 "창이 커질 때 이 컨트롤이 **어느 변과의 거리를 유지할지**"를 정한다. 아래는 같은 창을 늘리기 전과 늘린 뒤이다. 컨트롤에 적힌 글자가 그 컨트롤의 `Anchor` 값이다.

![Anchor: 작은 창과 늘린 창](images/anchor.png)

| 값 | 창이 커지면 |
| --- | --- |
| `Top, Left` (기본) | 제자리에 그대로 |
| `Top, Right` | 오른쪽 위를 따라 옮겨간다 |
| `Bottom, Right` | 오른쪽 아래를 따라 옮겨간다 → **확인/취소 버튼** |
| `Top, Left, Right` | 가로로 늘어난다 → **한 줄 입력칸** |
| `Top, Bottom, Left, Right` | 가로·세로로 늘어난다 → **여러 줄 입력칸, 목록, 표** |

- 같은 컨트롤에 `Dock`과 `Anchor`를 같이 쓰지 않는다. Dock을 정하면 Anchor는 무시된다.
- 창을 너무 작게 줄이면 컨트롤이 겹친다. 폼의 `MinimumSize`를 정해 둔다.

**연습**: 메모 입력칸(여러 줄)이 창 크기에 맞게 늘어나고, `저장` `닫기` 버튼은 항상 오른쪽 아래에 붙어 있는 창을 만든다.

## 11장. 배치 도우미 — TableLayoutPanel, FlowLayoutPanel, SplitContainer

좌표를 하나하나 맞추는 대신 **칸을 나누고 컨트롤을 칸에 넣는** 방식이다. 창 크기가 바뀌어도 칸 비율대로 다시 배치된다.

### TableLayoutPanel — 표처럼 칸 나누기

입력 양식(이름표 + 입력칸이 여러 줄)에 가장 많이 쓴다.

| 속성 | 뜻 |
| --- | --- |
| `ColumnCount` / `RowCount` | 열·행 개수 |
| `ColumnStyles` / `RowStyles` | 칸 크기 방식: `Absolute`(고정 픽셀), `Percent`(비율), `AutoSize`(내용에 맞춤) |
| `CellBorderStyle` | 칸 테두리 (배치 확인용으로 잠깐 켜 두면 편하다) |

```
┌──────────┬──────────────────────────┐   1열: AutoSize   (이름표 길이만큼)
│ 이름     │ [                      ] │   2열: Percent 100 (나머지 전부)
├──────────┼──────────────────────────┤
│ 전화번호 │ [                      ] │   입력칸은 Dock = Fill 또는
├──────────┼──────────────────────────┤   Anchor = Left, Right
│ 메모     │ [                      ] │
└──────────┴──────────────────────────┘
```

- 칸 하나에는 컨트롤 하나만 들어간다. 여러 개를 넣고 싶으면 칸에 Panel이나 FlowLayoutPanel을 넣는다.
- 컨트롤이 칸 두 개에 걸치게 하려면 그 컨트롤 속성의 `ColumnSpan`/`RowSpan`을 쓴다.

### FlowLayoutPanel — 차례대로 흘려 놓기

넣은 순서대로 한 줄로 늘어놓고, 자리가 없으면 다음 줄로 넘긴다. **버튼 줄**이나 **개수가 바뀌는 컨트롤**을 코드로 넣을 때 좋다.

| 속성 | 뜻 |
| --- | --- |
| `FlowDirection` | `LeftToRight`(기본), `TopDown`, `RightToLeft`(오른쪽 정렬 버튼 줄) |
| `WrapContents` | 자리가 없으면 다음 줄로 넘길지 |
| `AutoScroll` | 넘치면 스크롤 |

```csharp
// 태그 버튼을 코드로 만들어 넣기
foreach (var tag in new[] { "C#", "WinForms", "SQL" })
{
    var btn = new Button { Text = tag, AutoSize = true };
    btn.Click += (s, e) => MessageBox.Show(tag);
    flpTags.Controls.Add(btn);   // 위치는 FlowLayoutPanel이 알아서 정한다
}
```

### SplitContainer — 둘로 나누고 경계 끌기

탐색기처럼 왼쪽 목록 + 오른쪽 내용 화면을 만들고, 가운데 경계선을 마우스로 끌어 크기를 바꿀 수 있다.

| 속성 | 뜻 |
| --- | --- |
| `Panel1` / `Panel2` | 나뉜 두 영역 |
| `Orientation` | `Vertical`(좌우, 기본) / `Horizontal`(위아래) |
| `SplitterDistance` | 경계선 위치 |
| `FixedPanel` | 창 크기가 바뀔 때 크기를 유지할 쪽 |

**연습**: TableLayoutPanel로 회원 가입 양식(이름, 이메일, 비밀번호, 비밀번호 확인)을 만든다. 창을 늘리면 입력칸만 가로로 늘어나게 한다.

## 12장. 메뉴와 상태 표시줄 — MenuStrip, ToolStrip, StatusStrip, ContextMenuStrip

![메뉴와 상태 표시줄](images/menu-status.png)

| 번호 | 이름 | 볼 것 |
| --- | --- | --- |
| 1 | MenuStrip | 창 맨 위의 메뉴 줄 |
| 2 | ToolStripMenuItem | 펼친 메뉴의 항목. 오른쪽 글자는 `ShortcutKeys` |
| 3 | TextBox | `Multiline = true`, `Dock = Fill` |
| 4 | StatusStrip | 안의 글자는 `ToolStripStatusLabel` |

도구 상자의 **메뉴 및 도구 모음** 묶음에 있다. 폼에 놓으면 폼 아래쪽 회색 칸(구성 요소 트레이)에 아이콘이 생기고, 폼 위에서 바로 글자를 쳐서 항목을 만든다.

| 컨트롤 | 모양 | 들어가는 항목 |
| --- | --- | --- |
| **MenuStrip** | 창 맨 위 `파일 편집 도움말` | `ToolStripMenuItem` |
| **ToolStrip** | 아이콘 버튼 줄 | `ToolStripButton` 등 |
| **StatusStrip** | 창 맨 아래 상태 표시줄 | `ToolStripStatusLabel` |
| **ContextMenuStrip** | 오른쪽 클릭 메뉴 | `ToolStripMenuItem` |

**메뉴 항목(ToolStripMenuItem) 주요 속성**

| 속성 / 이벤트 | 뜻 |
| --- | --- |
| `Text` | 메뉴 글자. `파일(&F)`이면 Alt+F로 열린다 |
| `ShortcutKeys` | 단축키 (예: `Ctrl+S`) — 메뉴 오른쪽에 자동 표시된다 |
| `Checked` / `CheckOnClick` | 메뉴 앞에 체크 표시 (예: `자동 줄 바꿈`) |
| `Enabled` | 지금 쓸 수 없는 메뉴 막기 |
| `Click` | 눌렸을 때 |

- 메뉴 사이에 구분선은 글자 칸에 `-`를 치면 생긴다.
- 메뉴 항목도 컨트롤처럼 `Name`을 바꿔 둔다. (`mnuOpen`, `mnuSave` …)

```csharp
private void mnuExit_Click(object sender, EventArgs e)
{
    Close();   // 메인 폼을 닫으면 프로그램이 끝난다 (FormClosing도 실행된다)
}

private void txtMemo_TextChanged(object sender, EventArgs e)
{
    lblStatus.Text = $"글자 수 {txtMemo.TextLength}";   // StatusStrip 안의 ToolStripStatusLabel
}
```

**오른쪽 클릭 메뉴**: ContextMenuStrip을 만든 뒤, 메뉴를 띄울 컨트롤의 `ContextMenuStrip` 속성에 연결하면 끝이다.

**연습**: 메뉴 `보기 → 상태 표시줄`을 체크 메뉴로 만들고, 체크를 풀면 StatusStrip이 숨겨지게 한다.

## 13장. 대화상자와 여러 폼

### MessageBox — 알림과 질문

![메시지 상자](images/messagebox.png)

`YesNoCancel` 버튼과 `Question` 아이콘을 쓴 상자이다. 아래 코드의 네 번째 것과 같다.

```csharp
MessageBox.Show("저장했다.");                                         // 글자만
MessageBox.Show("저장했다.", "알림");                                  // + 제목
MessageBox.Show("파일이 없다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);

var answer = MessageBox.Show("변경 내용을 저장할까요?", "메모장",
    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

if (answer == DialogResult.Yes) { /* 저장 */ }
else if (answer == DialogResult.Cancel) { /* 아무것도 안 함 */ }
```

| 버튼 (`MessageBoxButtons`) | 아이콘 (`MessageBoxIcon`) |
| --- | --- |
| `OK`, `OKCancel`, `YesNo`, `YesNoCancel`, `RetryCancel` | `Information`, `Warning`, `Error`, `Question`, `None` |

눌린 버튼은 `DialogResult` 값(`OK`, `Cancel`, `Yes`, `No` …)으로 돌아온다.

### 공용 대화상자 — 파일 열기·저장, 색, 글꼴

윈도우가 이미 만들어 둔 창을 빌려 쓴다. 도구 상자 **대화 상자** 묶음에서 폼에 놓거나, 코드에서 `using`으로 만들어 쓴다.

| 대화상자 | 결과 |
| --- | --- |
| `OpenFileDialog` | `FileName` (고른 파일 경로) |
| `SaveFileDialog` | `FileName` (저장할 경로) |
| `FolderBrowserDialog` | `SelectedPath` |
| `ColorDialog` | `Color` |
| `FontDialog` | `Font` |

```csharp
private void mnuOpen_Click(object sender, EventArgs e)
{
    using var dialog = new OpenFileDialog
    {
        Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*",   // "설명|패턴" 쌍
        Title = "열기"
    };

    if (dialog.ShowDialog() != DialogResult.OK) return;   // 취소하면 끝

    txtMemo.Text = File.ReadAllText(dialog.FileName);
    Text = $"{Path.GetFileName(dialog.FileName)} - 메모장";   // 폼 제목 바꾸기
}
```

- `ShowDialog()`는 그 창이 닫힐 때까지 **다음 줄로 넘어가지 않는다**. 그래서 바로 다음 줄에서 결과를 쓸 수 있다.
- 저장할 때는 `SaveFileDialog` + `File.WriteAllText(path, txtMemo.Text)`. 파일 작업은 `try-catch`로 감싼다. (권한 없음, 다른 프로그램이 사용 중 등)

### 폼 여러 개 — 새 창 띄우기

프로젝트 오른쪽 클릭 → **추가 → 양식(Windows Forms)** 으로 `Form2`를 만든다.

| 방법 | 동작 |
| --- | --- |
| `new Form2().Show()` | 새 창을 띄우고 **바로 다음 줄로** 넘어간다. 두 창을 같이 쓸 수 있다 |
| `new Form2().ShowDialog()` | 새 창이 **닫힐 때까지** 원래 창을 못 쓴다 (모달). 입력받는 창에 쓴다 |

### 폼끼리 값 주고받기

**보낼 때**: 생성자 매개변수로 넘긴다.
**받을 때**: 새 폼에 `public` 속성을 만들고, `ShowDialog()`가 `OK`를 돌려주면 꺼낸다.

```csharp
// EditForm.cs — 이름을 고치는 작은 창
public partial class EditForm : Form
{
    public string NameValue => txtName.Text.Trim();   // 밖에서 꺼내 갈 값

    public EditForm(string currentName)                // 들어오는 값
    {
        InitializeComponent();
        txtName.Text = currentName;
        // 디자이너에서: btnOk.DialogResult = OK, btnCancel.DialogResult = Cancel
        //              AcceptButton = btnOk, CancelButton = btnCancel
    }
}
```

```csharp
// Form1.cs — 부르는 쪽
private void btnEdit_Click(object sender, EventArgs e)
{
    using var form = new EditForm(lblName.Text);
    if (form.ShowDialog(this) == DialogResult.OK)   // this = 부모 창 위에 뜨게
        lblName.Text = form.NameValue;
}
```

- 버튼의 `DialogResult` 속성에 값을 넣어 두면, 그 버튼을 누를 때 폼이 **저절로 닫히며** 그 값이 `ShowDialog()`의 결과가 된다.
- `ShowDialog()`로 띄운 폼은 닫혀도 메모리에 남아 있어 `using`으로 정리한다. `Show()`로 띄운 폼은 닫힐 때 저절로 정리된다.
- 다른 폼의 컨트롤(`form.txtName`)을 직접 만지지 않는다. 컨트롤은 기본이 `private`이고, 속성으로 꺼내는 편이 고치기 쉽다.

**연습**: 메인 창에 `설정` 버튼을 만든다. 누르면 설정 창(모달)이 떠서 배경색(ColorDialog)과 글자 크기(NumericUpDown)를 고르고, `확인`을 누르면 메인 창에 적용된다. `취소`를 누르면 아무것도 바뀌지 않는다.

## 3부 미니 프로젝트: 메모장

12장 그림의 메모장을 그대로 만든다.

- [ ] 여러 줄 TextBox가 창을 꽉 채운다. (`Dock = Fill`, `ScrollBars = Vertical`)
- [ ] 메뉴 `파일`: 새로 만들기(Ctrl+N), 열기(Ctrl+O), 저장(Ctrl+S), 다른 이름으로 저장, 끝내기
- [ ] 메뉴 `편집`: 잘라내기·복사·붙여넣기·모두 선택 (`txtMemo.Cut()`, `Copy()`, `Paste()`, `SelectAll()`)
- [ ] 메뉴 `서식`: 자동 줄 바꿈(체크 메뉴), 글꼴(FontDialog)
- [ ] 상태 표시줄에 글자 수 표시
- [ ] 폼 제목에 파일 이름 표시. 고친 뒤 저장 안 했으면 제목 앞에 `*`
- [ ] 저장 안 한 상태로 새로 만들기·열기·끝내기를 하면 "저장할까요?"(예/아니요/취소)를 묻는다

**힌트**

- 필드 두 개로 상태를 관리한다: `string? currentPath`(지금 파일 경로, 새 파일이면 `null`), `bool isDirty`(고친 뒤 저장 안 했는지)
- "저장할까요?" 묻는 부분은 `bool ConfirmSave()` 메서드 하나로 만들어 세 군데에서 같이 쓴다. `Cancel`을 누르면 `false`를 돌려 하던 일을 멈춘다.
- `FormClosing`에서 `if (!ConfirmSave()) e.Cancel = true;`

---

[← 2부 기본 컨트롤](02-controls.md) · [목차로](README.md) · [다음: 4부 데이터 다루기 →](04-data.md)
