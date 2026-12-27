# 컨트롤 사전

[← 26 README](README.md) · [UI를 만드는 생각법](GUIDE.md)

26번에 나오는 컨트롤을 모두 모았어요. 하나마다 **무엇인지 → 언제 쓰는지 → 자주 쓰는 속성과 이벤트 → 여기서는 어디에 → 조심할 것** 순서예요. 코드 줄 링크를 누르면 실제로 쓴 자리로 가요.

처음부터 다 외울 필요는 없어요. "이런 게 있구나" 하고 훑어본 다음, 필요할 때 찾아오세요.

## 찾아보기

| 하고 싶은 일 | 컨트롤 |
| --- | --- |
| 글자 보여 주기 | [Label](#label) · [LinkLabel](#linklabel) |
| 글자 받기 | [TextBox](#textbox) · [MaskedTextBox](#maskedtextbox) · [RichTextBox](#richtextbox) |
| 숫자 받기 | [NumericUpDown](#numericupdown) · [TrackBar](#trackbar) · [HScrollBar](#hscrollbar) |
| 고르기 | [CheckBox](#checkbox) · [RadioButton](#radiobutton) · [CheckedListBox](#checkedlistbox) · [ComboBox](#combobox) · [DomainUpDown](#domainupdown) |
| 날짜와 시각 | [MonthCalendar](#monthcalendar) · [DateTimePicker](#datetimepicker) |
| 목록과 표 | [ListBox](#listbox) · [ListView](#listview) · [TreeView](#treeview) · [DataGridView](#datagridview) |
| 누르기 | [Button](#button) |
| 그림 | [PictureBox](#picturebox) · [직접 만든 컨트롤](#직접-만든-컨트롤-barchart) |
| 자리 나누기 | [Panel](#panel) · [GroupBox](#groupbox) · [TableLayoutPanel](#tablelayoutpanel) · [FlowLayoutPanel](#flowlayoutpanel) · [SplitContainer](#splitcontainer) · [TabControl](#tabcontrol) · [UserControl](#usercontrol) |
| 메뉴와 막대 | [MenuStrip](#menustrip) · [ToolStrip](#toolstrip) · [StatusStrip](#statusstrip) · [ContextMenuStrip](#contextmenustrip) |
| 화면에 안 보이는 도우미 | [Timer](#timer) · [ToolTip](#tooltip) · [ErrorProvider](#errorprovider) · [ImageList](#imagelist) · [NotifyIcon](#notifyicon) |
| 저절로 만들어지는 설정 화면 | [PropertyGrid](#propertygrid) |
| 묻는 창 | [ColorDialog](#colordialog) · [FontDialog](#fontdialog) · [OpenFileDialog](#openfiledialog) · [SaveFileDialog](#savefiledialog) · [PrintDialog](#printdialog) |
| 인쇄 | [PrintDocument](#printdocument) · [PrintPreviewControl](#printpreviewcontrol) |

## 어느 컨트롤에나 있는 것

| 속성 · 이벤트 | 뜻 |
| --- | --- |
| `Name` | 코드에서 부르는 이름. `btn`, `txt`, `lv`처럼 앞에 종류를 붙이면 찾기 쉬워요 |
| `Text` | 보이는 글자 |
| `Enabled` | `false`면 회색이 되고 못 눌러요. 상자를 끄면 안에 든 것도 모두 꺼져요 |
| `Visible` | 보일지 말지 |
| `Dock` · `Anchor` | 창 크기가 바뀔 때 어떻게 할지 → [생각법 2번](GUIDE.md#2-배치-창-크기가-바뀌어도-안-무너지게) |
| `TabIndex` | Tab 키를 눌렀을 때 가는 순서 |
| `Tag` | 아무거나 매달아 두는 주머니. 26번은 목록의 줄마다 원래 데이터를 매달아 뒀어요 |
| `Invalidate()` | "다시 그려 주세요"라고 부탁하기. 그 자리에서 바로 그리지는 않아요 |
| `Click` · `KeyDown` · `Resize` | 눌렀을 때, 키를 눌렀을 때, 크기가 바뀌었을 때 |

`Tag`는 꼭 익혀 두세요. 목록에서 고른 줄의 **글자**를 읽어 다시 데이터를 찾으면, 이름이 같은 두 사람을 구별하지 못해요. `Tag`에 객체를 넣어 두면 바로 꺼내 쓸 수 있어요. → [ReceptionView.cs:66](ReceptionView.cs#L66)

---

## 글자

### Label

글자를 보여 주기만 해요. 가장 많이 쓰는 컨트롤이고, 26번에도 서른 개가 넘어요.

- **속성**: `AutoSize`(글자 길이에 맞추기), `TextAlign`(정렬), `AutoEllipsis`(길면 …으로 줄이기), `ForeColor`
- **여기서**: 전광판의 흘러가는 글자도 Label이에요. 위치(`Left`)를 조금씩 바꿀 뿐이에요. → [BoardForm.cs:80](BoardForm.cs#L80)
- **조심**: 글자에 `&`가 있으면 사라지고 다음 글자에 밑줄이 생겨요. 바로 가기 키 표시로 알아듣거든요. `&`를 그대로 보여 주려면 `UseMnemonic = false`로 하세요.

### LinkLabel

파란 밑줄이 있는, 누를 수 있는 글자예요.

- **언제**: 주된 일이 아니라 "더 보고 싶으면 보세요" 할 때. 중요한 일은 버튼이 맞아요.
- **이벤트**: `LinkClicked`
- **여기서**: 지난 진료 보기 → [ExamView.cs:262](ExamView.cs#L262)
- **조심**: 이름은 링크지만 인터넷 주소를 저절로 열어 주지는 않아요. 웹을 열려면 `Process.Start(new ProcessStartInfo(주소) { UseShellExecute = true })`를 직접 써야 해요.

### TextBox

글자를 받는 기본 칸이에요.

- **속성**: `PlaceholderText`(비었을 때 흐린 안내), `MaxLength`(최대 글자 수), `Multiline`(여러 줄), `ReadOnly`, `ScrollBars`
- **이벤트**: `TextChanged`는 한 글자마다 와요
- **여기서**: 이름(한 줄) → [ReceptionView.Designer.cs:177](ReceptionView.Designer.cs#L177), 메모(여러 줄) → [ReceptionView.Designer.cs:227](ReceptionView.Designer.cs#L227)
- **조심**: 앞뒤 빈칸은 눈에 안 보여요. `"홍길동 "`과 `"홍길동"`은 다른 글자라서 `Trim()`으로 잘라 내고 저장해요.

### MaskedTextBox

정해진 모양대로만 칠 수 있는 칸이에요.

- **속성**: `Mask`. `0`은 꼭 있어야 하는 숫자, `9`는 없어도 되는 숫자, `L`은 글자
- **확인**: `MaskCompleted`가 `true`면 빈자리 없이 다 채운 거예요
- **여기서**: 생년월일 `0000-00-00`, 전화번호 `000-0000-0000` → [ReceptionView.Designer.cs:186](ReceptionView.Designer.cs#L186)
- **조심 1**: 마스크는 **모양만** 봐요. `1990-02-30`도 숫자 여덟 개라서 통과해요. 진짜 있는 날짜인지는 코드로 확인해야 해요. → [ReceptionView.cs:132](ReceptionView.cs#L132)
- **조심 2**: `Text`에는 `-`도 들어 있어요. 숫자만 필요하면 빼고 쓰세요.

### RichTextBox

글자마다 굵기, 색, 글꼴이 다를 수 있는 글 상자예요. 작은 워드라고 생각하면 돼요.

- **속성**: `Rtf`(모양까지 들어 있는 글), `Text`(글자만), `SelectionFont`, `SelectionColor`(고른 부분의 모양), `SelectedText`(고른 부분 바꾸기, 고른 게 없으면 커서 자리에 넣기)
- **여기서**: 진료 기록. 저장할 때는 `Rtf`를 통째로 저장해요. `Text`를 저장하면 굵기와 색이 사라져요. → [ExamView.cs:115](ExamView.cs#L115)
- **재미있는 줄**: `font.Style ^ style`. `^`는 "있으면 빼고 없으면 넣기"예요. 그래서 굵게 버튼을 두 번 누르면 원래대로 돌아와요. → [ExamView.cs:233](ExamView.cs#L233)
- **조심**: 고른 부분에 글꼴이 섞여 있으면 `SelectionFont`가 `null`이에요. 그대로 쓰면 오류가 나요.

---

## 숫자

### NumericUpDown

숫자만 받는 칸. 옆의 화살표나 키보드 ↑↓로도 바꿔요.

- **속성**: `Minimum`, `Maximum`, `Increment`(한 번에 얼마씩), `DecimalPlaces`(소수점 자리), `Value`
- **여기서**: 체온은 34~43도, 0.1씩 → [ExamView.Designer.cs:241](ExamView.Designer.cs#L241)
- **조심 1**: `Value`는 `decimal`이에요. `int`에 넣으려면 `(int)numHigh.Value`처럼 바꿔야 해요.
- **조심 2**: 코드로 범위 밖의 값을 넣으면 오류가 나요. 파일에서 읽은 값은 `Math.Clamp`로 범위에 맞춰서 넣어요. → [ExamView.cs:65](ExamView.cs#L65)
- **궁금해요**: Designer.cs에 있는 `new decimal(new int[] { 365, 0, 0, 65536 })`는 뭘까요? 디자이너가 36.5를 적는 방식이에요. 365를 10으로 한 번 나눈다는 뜻이에요. 사람이 읽으라고 만든 게 아니니 속성 창에서 고치세요.

### TrackBar

끄는 막대. 정확한 숫자보다 "대충 이만큼"에 어울려요.

- **속성**: `Minimum`, `Maximum`, `TickFrequency`(눈금 간격), `LargeChange`(막대 옆을 눌렀을 때 움직이는 양)
- **이벤트**: `ValueChanged`. 끄는 동안 계속 와요
- **여기서**: 통증 0~10 → [ExamView.cs:169](ExamView.cs#L169), 처방전 크기 → [PrescriptionDialog.cs:65](PrescriptionDialog.cs#L65)
- **조심**: 막대만 있으면 지금 값이 얼마인지 몰라요. 옆에 Label로 숫자를 꼭 보여 주세요. 그리고 끄는 동안 무거운 일(파일 저장 같은 것)을 하면 버벅여요.

### HScrollBar

가로 스크롤 막대. 보통은 컨트롤에 저절로 생기지만, 이렇게 따로 놓을 수도 있어요. 세로는 `VScrollBar`예요.

- **여기서**: 막대 굵기 → [StatsView.cs:47](StatsView.cs#L47)
- **조심**: `Maximum`까지 **못 가요.** 사람이 끌 수 있는 끝은 `Maximum - LargeChange + 1`이에요. 그래서 90까지 가게 하려고 `Maximum = 99`, `LargeChange = 10`으로 했어요. → [StatsView.Designer.cs:110](StatsView.Designer.cs#L110)
- **솔직히**: 값을 고르는 데는 TrackBar가 더 알맞아요. 여기서는 어떻게 생겼나 보려고 써 봤어요.

---

## 고르기

### CheckBox

예 / 아니요 하나.

- **속성**: `Checked`, `ThreeState`(중간 상태까지 세 가지)
- **여기서**: 처음 오신 분 → [ReceptionView.Designer.cs:331](ReceptionView.Designer.cs#L331)
- **조심**: 글자를 "초진 안 함"처럼 부정으로 쓰면 체크했을 때 무슨 뜻인지 헷갈려요. 긍정으로 쓰세요.

### RadioButton

여러 개 중 하나. 하나를 켜면 나머지가 저절로 꺼져요.

- **누구끼리 묶이나**: **같은 상자(부모) 안에 있는 것끼리**예요. 한 화면에 두 묶음이 필요하면 Panel이나 GroupBox로 나누세요.
- **속성**: `Appearance = Button`으로 하면 버튼처럼 생겨요. 통계의 의사별 · 시간대별 · 증상별이 이거예요. → [StatsView.Designer.cs:37](StatsView.Designer.cs#L37)
- **조심**: 바꿀 때 `CheckedChanged`가 두 번 와요. 꺼지는 것 한 번, 켜지는 것 한 번. → [StatsView.cs:27](StatsView.cs#L27)

### CheckedListBox

체크박스가 붙은 목록. 여러 개를 고를 때 써요.

- **속성**: `CheckOnClick`(한 번 눌러 체크), `MultiColumn`과 `ColumnWidth`(여러 열로), `CheckedItems`(체크한 것들)
- **여기서**: 증상 → [ReceptionView.Designer.cs:300](ReceptionView.Designer.cs#L300), 고른 것 꺼내기 → [ReceptionView.cs:151](ReceptionView.cs#L151)
- **조심**: `ItemCheck` 이벤트는 체크가 바뀌기 **직전에** 와요. 그 안에서 `CheckedItems`를 세면 하나 틀려요. 새 상태는 `e.NewValue`에 있어요. 26번은 접수할 때 한꺼번에 읽으니 이 문제가 없어요.

### ComboBox

펼쳐서 하나 고르기.

- **속성**: `DropDownStyle`. `DropDownList`는 고르기만, `DropDown`은 직접 쓰기도 돼요
- **객체를 통째로 넣기**: 글자 대신 `Doctor` 객체를 넣으면 화면에는 `ToString()`이 보이고, 고른 것은 `SelectedItem`에서 객체로 꺼내요. → [HospitalModels.cs:10](HospitalModels.cs#L10)
- **자동 완성**: `AutoCompleteMode`와 `AutoCompleteSource`를 켜면 이름을 칠 때 찾아 줘요. → [ReservationView.Designer.cs:93](ReservationView.Designer.cs#L93)
- **조심**: `DropDown`은 목록에 없는 글자도 쓸 수 있어요. 그러면 `SelectedItem`이 `null`이라서 꼭 확인해야 해요. → [ReservationView.cs:68](ReservationView.cs#L68)

### DomainUpDown

정해진 글자를 위아래 화살표로 하나씩 넘기는 칸.

- **언제**: 순서가 있고 몇 개 안 되는 것. 10분 · 20분 · 30분 · 60분
- **여기서**: 예약 길이 → [ReservationView.Designer.cs:147](ReservationView.Designer.cs#L147)
- **조심**: ▲를 누르면 목록의 **앞쪽**으로 가요. 그래서 큰 것부터 넣어야 ▲를 눌렀을 때 시간이 늘어나요. `ReadOnly = true`가 아니면 아무 글자나 쓸 수 있어요.

---

## 날짜와 시각

### MonthCalendar

늘 펼쳐져 있는 달력.

- **속성**: `SelectionStart`(고른 날), `MaxSelectionCount`(며칠까지 고를 수 있나, 기본은 7), `BoldedDates`(굵게 보일 날들)
- **이벤트**: `DateChanged`
- **여기서**: 예약이 있는 날을 굵게 → [ReservationView.cs:27](ReservationView.cs#L27)
- **조심**: 크기를 마음대로 못 바꿔요. 글꼴 크기와 "몇 달을 보일까"로 정해져요.

### DateTimePicker

펼치는 달력 또는 시각 고르기. 자리를 적게 차지해요.

- **속성**: `Format = Custom`과 `CustomFormat`으로 모양을 정해요. `HH`는 24시간, `hh`는 12시간, `mm`은 분, `MM`은 달이에요
- **여기서**: `HH:mm`에 `ShowUpDown = true`로 시각만 → [ReservationView.Designer.cs:128](ReservationView.Designer.cs#L128)
- **조심**: 시각만 보여도 `Value` 안에는 **날짜도** 들어 있어요. 그래서 달력에서 고른 날에 시와 분만 더해서 써요. → [ReservationView.cs:74](ReservationView.cs#L74)

---

## 목록과 표

### ListBox

한 줄씩 있는 가장 단순한 목록.

- **속성**: `Items`, `SelectedItem`, `IntegralHeight`(줄이 잘리지 않게 높이를 스스로 줄이기, 자리를 꽉 채우려면 `false`)
- **글자 정하기**: `Format` 이벤트에서 객체를 글자로 바꿔요. → [HistoryDialog.cs:14](HistoryDialog.cs#L14)
- **직접 그리기**: `DrawMode = OwnerDrawFixed`로 하고 `DrawItem`에서 한 줄을 그려요. 대기 번호 네모와 두 줄 글자가 이거예요. → [ExamView.cs:151](ExamView.cs#L151)
- **조심 1**: `Format`은 `FormattingEnabled = true`일 때만 와요. 이걸 빠뜨리면 목록에 `WinFormsStudy.Projects.Visit`라고 나와요. 만들 때 실제로 겪은 일이에요. 속성 창에서 이벤트를 연결하기 전에 이 값부터 보세요. → [HistoryDialog.Designer.cs:44](HistoryDialog.Designer.cs#L44)
- **조심 2**: 목록이 비어 있어도 `DrawItem`이 올 수 있어요. 그때 `e.Index`는 -1이에요.

### ListView

여러 열이 있는 목록. 탐색기의 "자세히" 보기를 떠올리면 돼요.

- **속성**: `View`(Details · Tile · LargeIcon · List), `Columns`, `FullRowSelect`(줄 전체 고르기), `Groups`(묶기), `MultiSelect`
- **정렬**: 저절로 되지 않아요. `ColumnClick`에서 직접 정렬해서 다시 채워요. → [ReceptionView.cs:72](ReceptionView.cs#L72)
- **묶기**: 줄을 만들 때 그룹을 넘겨요. → [ReceptionView.cs:165](ReceptionView.cs#L165)
- **보기 바꾸기**: 같은 데이터로 `View`만 바꿔요. → [ReservationView.cs:53](ReservationView.cs#L53)
- **조심 1**: 다른 줄을 고르면 `SelectedIndexChanged`가 **두 번** 올 수 있어요. 먼저 고른 줄이 풀리면서 한 번. 그래서 `SelectedItems.Count > 0`인지 꼭 봐요. → [ReceptionView.cs:81](ReceptionView.cs#L81)
- **조심 2**: 많이 넣을 때는 `BeginUpdate()`와 `EndUpdate()`로 감싸세요. 안 그러면 깜박여요.
- **조심 3**: 정렬할 때 화면의 **글자**로 비교하면 나이 `9`가 `10`보다 뒤로 가요. 26번은 원래 데이터(숫자, 날짜)로 정렬해요.

### TreeView

나뭇가지처럼 펼쳐지는 목록.

- **구조**: `Nodes` 안에 `TreeNode`, 그 안에 또 `Nodes`
- **속성**: `ImageList`(아이콘), `HideSelection`(다른 곳을 눌러도 고른 줄이 보이게 하려면 `false`), `ShowLines`, `ItemHeight`
- **이벤트**: `AfterSelect`
- **여기서**: 진료과 → 의사 → [HospitalForm.cs:66](HospitalForm.cs#L66)
- **조심 1**: `ImageIndex`만 바꾸면 고른 순간 그림이 바뀌어요. 고른 줄의 그림은 `SelectedImageIndex`가 따로 정하거든요. 둘을 같이 넣으세요. → [HospitalForm.cs:98](HospitalForm.cs#L98)
- **조심 2**: 코드로 `SelectedNode`를 바꿔도 `AfterSelect`가 와요.

### DataGridView

엑셀 같은 표. 가장 힘이 세고, 가장 까다로워요.

**쓰는 방법 두 가지**

| | 직접 줄 넣기 | `DataSource`에 목록 넣기 |
| --- | --- | --- |
| 어울리는 곳 | 사람이 고치는 표 | 보여 주기만 하는 표 |
| 여기서 | 처방 → [ExamView.cs:73](ExamView.cs#L73) | 통계 → [StatsView.cs:39](StatsView.cs#L39) |

**칸의 종류** — 열마다 정해요.
- `DataGridViewTextBoxColumn` 글자
- `DataGridViewComboBoxColumn` 펼쳐서 고르기
- `DataGridViewButtonColumn` 버튼. `UseColumnTextForButtonValue = true`여야 "빼기" 글자가 보여요
- 이 밖에 체크박스, 링크, 그림도 있어요

**처방 표의 이벤트를 순서대로**

| 언제 | 이벤트 | 하는 일 |
| --- | --- | --- |
| 새 줄에 들어갈 때 | `DefaultValuesNeeded` | 1알 · 3번 · 3일을 미리 채우기 → [ExamView.cs:286](ExamView.cs#L286) |
| 약을 고르는 순간 | `CurrentCellDirtyStateChanged` | 바로 정하기 → [ExamView.cs:303](ExamView.cs#L303) |
| 칸을 떠나기 직전 | `CellValidating` | 틀리면 못 떠나게 → [ExamView.cs:291](ExamView.cs#L291) |
| 값이 정해진 다음 | `CellValueChanged` | 합계 다시 → [ExamView.cs:308](ExamView.cs#L308) |
| 고치기가 끝났을 때 | `CellEndEdit` | 오류 표시 지우기 → [ExamView.cs:300](ExamView.cs#L300) |
| 버튼을 눌렀을 때 | `CellContentClick` | 줄 빼기 → [ExamView.cs:316](ExamView.cs#L316) |
| 줄이 없어졌을 때 | `RowsRemoved` | 합계 다시 |
| 값이 이상할 때 | `DataError` | 오류 창 대신 넘어가기 → [ExamView.cs:322](ExamView.cs#L322) |

- **조심 1**: 맨 아래의 빈 줄(`*` 표시)도 `Rows`에 들어 있어요. 셀 때마다 `IsNewRow`를 빼야 해요. → [ExamView.cs:278](ExamView.cs#L278)
- **조심 2**: `RowIndex`가 -1인 이벤트도 와요. 제목 줄이에요. 모르고 `Rows[-1]`을 쓰면 오류가 나요.
- **조심 3**: 콤보박스 칸에 목록에 없는 값을 넣으면 `DataError`가 나요. 약 이름이 바뀌어도 옛 기록이 열리게, 없는 이름은 목록에 더해 줘요. → [ExamView.cs:72](ExamView.cs#L72)

---

## 누르기와 그림

### Button

- **속성**: `FlatStyle`과 `BackColor`(색 버튼을 만들 때), `DialogResult`(누르면 창을 닫고 답을 돌려주기)
- **폼 쪽 속성**: `AcceptButton`은 Enter, `CancelButton`은 Esc를 누르면 대신 눌리는 버튼이에요. → [SettingsDialog.Designer.cs:64](SettingsDialog.Designer.cs#L64)
- **코드로 만들기**: 개수가 데이터에 따라 달라지면 `new Button`으로 만들어요. → [ExamView.cs:22](ExamView.cs#L22)
- **조심**: 한 화면에 진한 색 버튼은 하나만 두세요. 둘이면 무엇이 중요한지 알 수 없어요.

### PictureBox

그림을 보여 주는 칸. 그림을 넣지 않고 `Paint`에서 직접 그려도 돼요.

- **속성**: `Image`, `SizeMode`(Zoom은 비율을 지키며 맞추기), `Cursor`
- **여기서**: 몸 그림을 네모와 동그라미로 그리고, 누른 자리에 점을 찍어요. → [ExamView.cs:192](ExamView.cs#L192)
- **조심**: PictureBox는 크기가 바뀔 때 전체를 다시 그리지 않을 수 있어요. 그래서 `Resize`에서 `Invalidate()`를 불러요. → [ExamView.cs:226](ExamView.cs#L226)

### 직접 만든 컨트롤 (BarChart)

`Control`을 물려받고 `OnPaint`를 채우면 나만의 컨트롤이 돼요.

- **여기서**: 막대 차트 → [BarChart.cs:4](BarChart.cs#L4)
- **깜박임 없애기**: `OptimizedDoubleBuffer`는 안 보이는 곳에 다 그린 다음 한 번에 보여 줘요. `ResizeRedraw`는 크기가 바뀌면 전부 다시 그려요. → [BarChart.cs:10](BarChart.cs#L10)
- **눈금 정하기**: 최댓값 19를 그대로 다섯으로 나누면 3.8, 7.6…이 돼요. 사람 수에 소수는 이상하니 올림해서 4씩 했어요. → [BarChart.cs:26](BarChart.cs#L26)
- **조심**: 빌드하기 전에는 디자이너 도구 상자에 안 나와요. 한 번 빌드하면 맨 위에 생겨요.

---

## 자리 나누기

### Panel

테두리 없는 상자. 여러 컨트롤을 한꺼번에 옮기거나 숨기거나 색을 칠할 때 써요.

- **속성**: `AutoScroll`(안의 것이 넘치면 스크롤)
- **여기서**: 진료 탭 위쪽의 연한 초록 띠 → [ExamView.Designer.cs:83](ExamView.Designer.cs#L83)

### GroupBox

제목이 있는 테두리 상자.

- **좋은 점**: `grpRx.Enabled = false` 한 줄이면 안에 든 표와 버튼이 모두 꺼져요. 환자가 없을 때 이렇게 해요. → [ExamView.cs:61](ExamView.cs#L61)
- **조심**: 상자 안에 상자를 또 넣으면 선이 많아져서 답답해요.

### TableLayoutPanel

줄과 칸으로 나누는 상자.

- **크기 정하기**: `Absolute`(몇 픽셀), `Percent`(남은 자리를 나눠 갖기), `AutoSize`(내용만큼)
- **여기서**: 환자 정보 → [ReceptionView.Designer.cs:87](ReceptionView.Designer.cs#L87), 전광판은 의사 수만큼 코드로 → [BoardForm.cs:24](BoardForm.cs#L24)
- **조심**: 한 칸에는 컨트롤이 **하나만** 들어가요. 둘을 넣고 싶으면 그 칸에 FlowLayoutPanel을 넣고 그 안에 둘을 넣어요. 성별 칸이 그래요.

### FlowLayoutPanel

글자를 쓰듯 왼쪽부터 놓고, 자리가 모자라면 다음 줄로 넘겨요.

- **속성**: `FlowDirection`(방향), `WrapContents`(줄을 넘길지)
- **여기서**: 자주 쓰는 말 버튼 → [ExamView.Designer.cs:387](ExamView.Designer.cs#L387)
- **조심**: 자리를 상자가 정하기 때문에 `Location`을 바꿔도 소용없어요. 간격은 `Margin`으로 조절해요.

### SplitContainer

끌어서 나누는 두 칸.

- **속성**: `SplitterDistance`(경계 위치), `FixedPanel`(창을 키워도 그대로 있을 쪽), `Panel1MinSize`, `Panel1Collapsed`(한쪽 접기)
- **여기서**: 의사 목록과 탭 → [HospitalForm.Designer.cs:81](HospitalForm.Designer.cs#L81), 목록 접기 → [HospitalForm.cs:135](HospitalForm.cs#L135)
- **조심**: 크기가 정해지기 **전에** `SplitterDistance`를 넣으면 다른 값이 돼요. 만들 때 200으로 정했는데 150으로 나와서 `(대기 2)` 글자가 잘렸어요. Designer.cs에서 `Size` 다음에 오게 했더니 고쳐졌어요.

### TabControl

탭으로 화면 바꾸기.

- **속성**: `SelectedIndex`, `SelectedTab`, `TabPages`
- **이벤트**: `SelectedIndexChanged`. 여기서 쓰던 진료 기록을 저장해요. → [HospitalForm.cs:133](HospitalForm.cs#L133)
- **조심**: 숨은 탭에 꼭 봐야 할 것을 두면 아무도 몰라요. 그래서 대기 숫자는 늘 보이는 왼쪽 목록에 뒀어요.

### UserControl

여러 컨트롤을 묶어 하나처럼 쓰는 것. 디자이너에서 폼처럼 그릴 수 있어요.

- **언제**: 같은 묶음을 여러 번 쓸 때, 또는 한 화면이 너무 커서 나누고 싶을 때
- **여기서**: 탭 네 개 → [HospitalForm.cs:30](HospitalForm.cs#L30)
- **밖에 알려 주기**: 자기를 담은 폼을 직접 부르지 않고 이벤트를 울려요. 그래야 다른 곳에서도 쓸 수 있어요. → [ReceptionView.cs:17](ReceptionView.cs#L17)
- **조심**: 폼과 달리 `FormClosed`가 없어요. 이벤트를 떼는 일은 `Disposed`에서 해요. → [ReceptionView.cs:29](ReceptionView.cs#L29)

---

## 메뉴와 막대

### MenuStrip

창 맨 위의 메뉴.

- **항목**: `ToolStripMenuItem`. `ShortcutKeys`에 단축키를 넣으면 메뉴를 열지 않아도 눌려요. → [HospitalForm.Designer.cs:224](HospitalForm.Designer.cs#L224)
- **이벤트 같이 쓰기**: 메뉴의 "새 환자"와 도구 모음의 "＋ 새 환자"는 같은 메서드를 불러요. 같은 일을 두 번 쓰지 않아요.
- **조심**: 글자 칸에서 원래 쓰는 단축키(Ctrl+C, Ctrl+V, Ctrl+Z)는 메뉴에 새로 달지 마세요. 글을 쓰는 중에 메뉴가 먼저 가져가요.

### ToolStrip

버튼이 늘어선 막대.

- **항목**: `ToolStripButton`, `ToolStripLabel`, `ToolStripTextBox`, `ToolStripDropDownButton`(펼치는 단추), `ToolStripSeparator`(구분선)
- **속성**: 버튼의 `Checked`는 눌린 모양이에요. 커서가 굵은 글자 위에 있으면 **가** 버튼이 눌려 보여요. → [ExamView.cs:242](ExamView.cs#L242)
- **조심 1**: ToolStrip의 버튼을 눌러도 **커서가 옮겨 가지 않아요.** 그래서 글을 고른 채로 굵게를 누를 수 있어요. 대신, 칸을 떠날 때 오는 이벤트(`Leave`, `Validating`)도 안 와요.
- **조심 2**: 안에 든 것은 진짜 `Control`이 아니라 `ToolStripItem`이에요. 그래서 `Controls`로는 못 찾고 `Items`에 있어요.

### StatusStrip

창 맨 아래의 상태 줄.

- **항목**: `ToolStripStatusLabel`(글자), `ToolStripProgressBar`(진행 막대)
- **속성**: 글자에 `Spring = true`를 주면 남는 자리를 다 차지해서, 뒤의 것들이 오른쪽 끝으로 가요. → [HospitalForm.Designer.cs:330](HospitalForm.Designer.cs#L330)
- **조심**: 진행 막대의 `Value`가 `Maximum`보다 크면 오류가 나요. 그래서 `Maximum`을 **먼저** 넣어요. → [HospitalForm.cs:103](HospitalForm.cs#L103)

### ContextMenuStrip

오른쪽 클릭 메뉴.

- **연결**: 컨트롤의 `ContextMenuStrip` 속성에 넣으면 끝이에요. → [ReceptionView.Designer.cs:434](ReceptionView.Designer.cs#L434)
- **이벤트**: `Opening`은 열리기 직전이에요. `e.Cancel = true`면 안 열려요. 지금 못 하는 항목은 여기서 꺼요. → [ReceptionView.cs:171](ReceptionView.cs#L171)
- **조심**: 오른쪽 클릭 메뉴는 있는지조차 모르는 사람이 많아요. 여기에**만** 있는 기능은 만들지 말고, 만들었다면 화면에 적어 주세요. 목록 제목의 "(오른쪽 클릭: 접수 취소)"가 그래서 있어요.

---

## 화면에 안 보이는 도우미

디자이너에서 창 아래쪽 회색 칸에 놓이는 것들이에요.

### Timer

정해진 간격마다 `Tick`을 울려요.

- **속성**: `Interval`(1000이 1초), `Enabled`
- **여기서**: 시계 1초 → [HospitalForm.cs:200](HospitalForm.cs#L200), 흐르는 글자 0.03초 → [BoardForm.cs:80](BoardForm.cs#L80)
- **조심 1**: 정확한 시계가 아니에요. 프로그램이 바쁘면 늦어요. 시간을 잴 때는 횟수를 세지 말고 끝나는 시각과 비교하세요. → [BoardForm.cs:75](BoardForm.cs#L75)
- **조심 2**: 이름이 같은 `System.Threading.Timer`와 `System.Timers.Timer`가 따로 있어요. 화면에는 `System.Windows.Forms.Timer`를 쓰세요. 화면 일꾼이 부르기 때문에 컨트롤을 바로 바꿔도 안전해요.

### ToolTip

마우스를 올리면 나오는 설명.

- **쓰는 법**: 하나만 놓고 여러 컨트롤에 `SetToolTip(컨트롤, "설명")` → [ReceptionView.Designer.cs:193](ReceptionView.Designer.cs#L193)
- **디자이너에서**: ToolTip을 하나 놓으면 다른 컨트롤의 속성 창에 "toolTip1의 ToolTip" 칸이 생겨요.
- **조심**: **꺼진** 컨트롤에는 안 나와요. "왜 꺼져 있는지"를 여기에 적으면 아무도 못 봐요. ToolStrip의 버튼은 ToolTip이 아니라 자기 `ToolTipText`를 써요.

### ErrorProvider

틀린 칸 옆에 빨간 표시.

- **쓰는 법**: `SetError(칸, "이유")`. 지울 때는 빈 글자를 넣거나 `Clear()` → [ReceptionView.cs:131](ReceptionView.cs#L131)
- **속성**: `BlinkStyle = NeverBlink`로 깜박임을 껐어요. 세 개가 같이 깜박이면 정신없어요.
- **조심**: 표시는 칸의 **오른쪽 바깥**에 그려져요. 칸이 상자 끝까지 차 있으면 안 보여요. 그래서 이름 칸 오른쪽에 26픽셀을 비워 뒀어요. → [ReceptionView.Designer.cs:180](ReceptionView.Designer.cs#L180)

### ImageList

작은 그림 모음. TreeView, ListView, TabControl이 번호로 꺼내 써요.

- **여기서**: 그림 파일 없이 동그라미 네 개를 코드로 그려 넣었어요. → [HospitalForm.cs:56](HospitalForm.cs#L56)
- **조심**: 모든 그림이 `ImageSize` 하나로 맞춰져요. `ColorDepth`를 32비트로 해야 가장자리가 깨끗해요.

### NotifyIcon

작업 표시줄 오른쪽 끝(트레이)의 아이콘과 알림.

- **쓰는 법**: `Icon`과 `Visible = true`가 있어야 보여요. 알림은 `ShowBalloonTip` → [HospitalForm.cs:207](HospitalForm.cs#L207)
- **여기서**: 예약 10분 전에 알려 주고, 알림을 누르면 예약 탭이 열려요. → [HospitalForm.cs:210](HospitalForm.cs#L210)
- **조심**: 윈도우 설정에서 알림을 꺼 두었거나 집중 모드면 안 나와요. 꼭 알아야 하는 일은 알림에만 맡기면 안 돼요.

---

## 저절로 만들어지는 설정 화면

### PropertyGrid

Visual Studio의 속성 창이 바로 이거예요. 객체를 넣으면 속성마다 칸을 만들어 줘요.

```csharp
gridSettings.SelectedObject = _draft;   // 이 한 줄이 전부
```

- **칸 모양은 형식이 정해요**: `bool`이면 True/False, `Color`면 색 고르기, `enum`이면 펼쳐서 고르기, `int`면 숫자만
- **글자는 속성 위의 표시가 정해요**: `[Category]` 묶음, `[DisplayName]` 이름, `[Description]` 설명, `[Browsable(false)]` 숨기기 → [HospitalModels.cs:74](HospitalModels.cs#L74)
- **언제**: 설정이 많고 쓰는 사람이 컴퓨터에 익숙할 때. 처음 보는 사람에게는 칸을 직접 만든 화면이 더 친절해요.
- **조심**: 숫자의 **범위**는 봐 주지 않아요. 여는 시각에 99를 쓸 수 있어서 저장할 때 따로 확인해요. → [HospitalStore.cs:184](HospitalStore.cs#L184)

---

## 묻는 창

모두 쓰는 법이 같아요. `ShowDialog`를 부르고, `OK`인지 보고, 값을 꺼내요.

```csharp
if (dlgColor.ShowDialog(this) == DialogResult.OK) rtbNote.SelectionColor = dlgColor.Color;
```

### ColorDialog

색 고르기. 열기 전에 지금 색을 `Color`에 넣어 두면 그 색부터 시작해요. → [ExamView.cs:248](ExamView.cs#L248)

### FontDialog

글꼴, 크기, 굵기 고르기. → [ExamView.cs:254](ExamView.cs#L254)

### OpenFileDialog

열 파일 고르기. **파일을 열어 주지는 않아요.** `FileName`에 경로만 알려 줘요. → [HospitalForm.cs:145](HospitalForm.cs#L145)

- **속성**: `Filter = "병원 백업 (*.json)|*.json"`. `|` 앞은 보이는 글자, 뒤는 진짜 조건이에요
- **조심**: 고른 파일이 우리 파일이라는 보장이 없어요. 확장자만 맞는 엉뚱한 파일일 수 있어서 읽을 때 확인해요. → [HospitalStore.cs:69](HospitalStore.cs#L69)

### SaveFileDialog

저장할 곳 고르기. 같은 이름이 있으면 덮어쓸지 저절로 물어봐요. → [HospitalForm.cs:137](HospitalForm.cs#L137)

- **팁**: `FileName`에 날짜가 든 이름을 미리 넣어 두면 그냥 Enter만 눌러도 돼요.

### PrintDialog

프린터와 매수 고르기. `Document`를 먼저 넣고 열어요. → [PrescriptionDialog.cs:67](PrescriptionDialog.cs#L67)

- **조심**: 프린터가 없거나 꺼져 있을 수 있어요. 인쇄는 꼭 `try`로 감싸세요.

---

## 인쇄

### PrintDocument

종이 한 장을 그리는 것. 화면의 `OnPaint`와 거의 같고, 그리는 곳이 종이일 뿐이에요.

- **어디에**: `OnPrintPage`(또는 `PrintPage` 이벤트) → [PrescriptionDialog.cs:9](PrescriptionDialog.cs#L9)
- **단위**: 1/100 인치예요. `MarginBounds`가 여백 안쪽이에요
- **여러 장**: 더 있으면 `e.HasMorePages = true`. 그러면 한 번 더 불러 줘요. 26번 처방전은 한 장만 찍어요
- **조심**: 화면에서는 `TextRenderer`, 종이에서는 `g.DrawString`을 쓰세요. `TextRenderer`는 화면용이라 종이에서는 크기가 안 맞을 수 있어요.

### PrintPreviewControl

미리 보기 화면만 있는 컨트롤. 크기 막대나 단추는 직접 붙여요.

- **속성**: `Document`, `AutoZoom`(창에 맞추기), `Zoom`(1.0이 100%), `Columns`(가로로 몇 장)
- **비슷한 것**: `PrintPreviewDialog`는 단추까지 다 있는 창이에요. 빨리 만들 때는 그쪽, 내 화면에 끼울 때는 이쪽이에요. → [PrescriptionDialog.cs:61](PrescriptionDialog.cs#L61)
- **조심**: `Zoom`에 값을 넣으면 `AutoZoom`은 저절로 꺼져요.

---

## 여기에 없는 것

| 컨트롤 | 하는 일 | 다른 예제에서 |
| --- | --- | --- |
| ProgressBar | 진행 막대 (StatusStrip 밖에서) | 21 칸반 보드 |
| FolderBrowserDialog | 폴더 고르기 | |
| BindingSource | 데이터와 화면을 묶어 주는 다리 | |
| VScrollBar | 세로 스크롤 막대 | |
| WebBrowser | 창 안에 웹 페이지. 오래된 방식이라 지금은 WebView2(따로 설치)를 써요 | |
