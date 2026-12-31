# 2부. 기본 컨트롤

[← 1부 시작하기](01-start.md) · [목차로](README.md) · [다음: 3부 화면 구성 →](03-layout.md)

## 0. 컨트롤 공부하는 법

컨트롤마다 속성이 수십 개씩 있지만 실제로 쓰는 건 몇 개뿐이다. 컨트롤 하나를 볼 때 세 가지만 기억한다.

1. **값이 어디에 들어 있나** → `Text`, `Checked`, `SelectedItem`, `Value` 중 하나인 경우가 대부분이다.
2. **값이 바뀌면 무슨 이벤트가 오나** → `TextChanged`, `CheckedChanged`, `SelectedIndexChanged`, `ValueChanged`
3. **모양을 바꾸는 대표 속성** 한두 개

나머지는 속성 창에서 하나 클릭하면 맨 아래에 설명이 나오니, 필요할 때 찾아본다.

![기본 컨트롤](images/controls-basic.png)

| 번호 | 컨트롤 | 먼저 볼 속성 · 이벤트 |
| --- | --- | --- |
| 1 | Label | `Text`, `AutoSize` |
| 2 | TextBox | `Text`, `TextChanged` |
| 3 | Button | `Text`, `Click` |
| 4 | TextBox (안내 글자) | `PlaceholderText` |
| 5 | TextBox (비밀번호) | `UseSystemPasswordChar` |
| 6 | TextBox (여러 줄) | `Multiline`, `ScrollBars` |
| 7 | CheckBox | `Checked`, `CheckedChanged` |
| 8 | GroupBox 안의 RadioButton | `Checked`. 같은 묶음에서 하나만 |

## 5장. 글자 보여주고 입력받기 — Label, TextBox, Button

### Label — 글자 보여주기

사용자가 고칠 수 없는 글자. 입력칸 이름표나 결과 표시에 쓴다.

| 속성 | 뜻 |
| --- | --- |
| `Text` | 보이는 글자. 코드에서 바꾸면 화면도 바로 바뀐다 |
| `AutoSize` | `true`(기본)면 글자 길이에 맞게 크기가 저절로 바뀐다. 크기를 직접 정하려면 `false` |
| `TextAlign` | 글자 정렬 (`AutoSize = false`일 때 의미 있음) |
| `BorderStyle` | `FixedSingle`이면 테두리가 생겨 결과 칸처럼 보인다 |

```csharp
lblResult.Text = "합계: " + total;
lblResult.ForeColor = Color.Red;
```

- 이름표 글자에 `&`를 넣으면(`이름(&N)`) Alt+N을 눌렀을 때 Label 다음 TabIndex 컨트롤로 커서가 간다.

### TextBox — 글자 입력받기

| 속성 | 뜻 |
| --- | --- |
| `Text` | 입력된 글자 (항상 `string`) |
| `PlaceholderText` | 비어 있을 때 흐리게 보이는 안내 글자 |
| `Multiline` | `true`면 여러 줄 입력 |
| `ScrollBars` | 여러 줄일 때 스크롤바 (`Vertical`, `Both`) |
| `WordWrap` | 여러 줄일 때 자동 줄바꿈 |
| `ReadOnly` | `true`면 읽기만 가능 (복사는 됨) |
| `MaxLength` | 최대 글자 수 |
| `PasswordChar` / `UseSystemPasswordChar` | 비밀번호처럼 `●`로 가리기 |
| `TextAlign` | 정렬. 숫자 입력칸은 `Right`가 보기 좋다 |

| 이벤트 | 언제 |
| --- | --- |
| `TextChanged` | 글자가 한 글자라도 바뀔 때마다 |
| `KeyDown` | 키를 누를 때. Enter 감지 등 |
| `Leave` | 커서가 다른 컨트롤로 떠날 때. 입력 검사에 좋다 |

```csharp
// TextBox의 값은 항상 string → 숫자로 쓰려면 변환
if (int.TryParse(txtAge.Text, out int age))
    lblInfo.Text = $"내년에 {age + 1}살";
else
    lblInfo.Text = "숫자를 입력하세요";

txtMemo.AppendText("새 줄" + Environment.NewLine);  // 여러 줄 TextBox 끝에 추가
txtName.Clear();      // 비우기
txtName.Focus();      // 커서 넣기
txtName.SelectAll();  // 전체 선택
```

```csharp
// Enter를 누르면 검색 버튼을 누른 것처럼
private void txtSearch_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
    {
        btnSearch.PerformClick();
        e.SuppressKeyPress = true;   // '띵' 소리 막기
    }
}
```

### Button — 누르기

| 속성 / 이벤트 | 뜻 |
| --- | --- |
| `Text` | 버튼 글자. `저장(&S)`이면 Alt+S로 누를 수 있다 |
| `Enabled` | 지금 누를 수 없는 상황이면 `false`로 막는다 |
| `Image`, `ImageAlign` | 버튼에 아이콘 넣기 |
| `DialogResult` | 대화상자 폼에서 이 버튼을 누르면 폼이 닫히며 이 값이 돌아간다 (13장) |
| `Click` | 눌렸을 때 |
| `PerformClick()` | 코드로 버튼 누르기 |

```csharp
// 입력칸이 비어 있으면 저장 버튼을 막는다
private void txtTitle_TextChanged(object sender, EventArgs e)
{
    btnSave.Enabled = txtTitle.Text.Trim() != "";
}
```

**연습**

1. 두 TextBox에 숫자를 넣고 `+ − × ÷` 버튼 네 개로 계산하는 계산기를 만든다. 0으로 나누면 안내 문구를 보여 준다.
2. 비밀번호 입력칸 옆에 `보기` 체크박스를 두고, 체크하면 비밀번호가 보이게 한다. (`UseSystemPasswordChar`)
3. 여러 줄 TextBox에 글을 쓰면 아래 Label에 `글자 수: 23`이 실시간으로 표시되게 한다.

## 6장. 고르기 — CheckBox, RadioButton

### CheckBox — 켜기/끄기

여러 개를 **동시에** 고를 수 있다.

| 속성 / 이벤트 | 뜻 |
| --- | --- |
| `Checked` | 체크됐는지 (`bool`) |
| `ThreeState`, `CheckState` | 체크/해제/중간 세 가지 상태가 필요할 때 |
| `CheckedChanged` | 체크 상태가 바뀔 때 |

```csharp
private void chkAgree_CheckedChanged(object sender, EventArgs e)
{
    btnJoin.Enabled = chkAgree.Checked;   // 동의해야 가입 버튼이 켜진다
}
```

### RadioButton — 여러 개 중 하나

**같은 묶음(컨테이너) 안에서는 하나만** 고를 수 있다. 다른 질문의 라디오버튼은 GroupBox나 Panel로 묶어서 분리한다. 묶지 않으면 폼 전체가 한 묶음이 되어, 성별을 고르면 배송 방법 선택이 풀리는 일이 생긴다.

| 속성 / 이벤트 | 뜻 |
| --- | --- |
| `Checked` | 선택됐는지 |
| `CheckedChanged` | 선택됐을 때 **와 선택이 풀렸을 때 둘 다** 발생한다 |

```csharp
string gender = rdoMale.Checked ? "남" : "여";

// 한 묶음 안에서 선택된 것 찾기 (LINQ)
var selected = grpDelivery.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
string delivery = selected?.Text ?? "선택 안 함";
```

- 라디오버튼 여러 개가 처리기 하나를 같이 쓰면, 선택이 풀린 쪽에서도 이벤트가 온다. 처리기 첫 줄에 `if (!((RadioButton)sender!).Checked) return;`을 넣는다.

**연습**: 피자 주문 화면을 만든다. 크기(라디오: S/M/L), 토핑(체크: 치즈/베이컨/올리브)을 고르면 가격이 바로 계산돼 Label에 나온다.

## 7장. 목록에서 고르기 — ComboBox, ListBox

![목록·숫자·날짜·그림 컨트롤](images/controls-select.png)

| 번호 | 컨트롤 | 먼저 볼 속성 |
| --- | --- | --- |
| 1 | ComboBox (닫힘) | `SelectedItem`, `DropDownStyle` |
| 2 | ComboBox (펼침) | `Items`, `SelectedIndex` |
| 3 | ListBox | `Items`, `SelectedIndex`, `SelectionMode` |
| 4 | NumericUpDown | `Value`, `Minimum`, `Maximum` |
| 5 | DateTimePicker | `Value`, `Format`, `CustomFormat` |
| 6 | PictureBox | `Image`, `SizeMode` |
| 7 | Panel | 컨트롤을 묶는 상자 (제목 없음) |
| 8 | GroupBox | 컨트롤을 묶는 상자 (제목 있음) |

### ComboBox — 펼쳐서 하나 고르기

| 속성 | 뜻 |
| --- | --- |
| `Items` | 항목 목록. 속성 창의 `Items`에서 직접 넣거나 코드로 추가 |
| `SelectedIndex` | 고른 항목 번호 (0부터). 아무것도 안 고르면 `-1` |
| `SelectedItem` | 고른 항목 자체 (`object`) |
| `Text` | 보이는 글자 |
| `DropDownStyle` | `DropDown`(기본, 직접 입력 가능) / **`DropDownList`(목록에서만 고르기)** |

| 이벤트 | 언제 |
| --- | --- |
| `SelectedIndexChanged` | 고른 항목이 바뀔 때 |

```csharp
private void Form1_Load(object sender, EventArgs e)
{
    cboCity.Items.AddRange(new[] { "서울", "부산", "대구", "인천" });
    cboCity.SelectedIndex = 0;   // 처음에 첫 항목 선택
}

private void cboCity_SelectedIndexChanged(object sender, EventArgs e)
{
    lblInfo.Text = $"{cboCity.SelectedItem} 선택";
}
```

- 사용자가 아무 글자나 쓰면 안 되는 경우가 대부분이라 `DropDownStyle = DropDownList`를 습관처럼 켠다.
- 객체를 그대로 넣을 수도 있다. 화면에는 그 객체의 `ToString()` 결과가 보인다.

```csharp
record City(string Name, int Code)
{
    public override string ToString() => Name;   // 콤보박스에 보일 글자
}

cboCity.Items.Add(new City("서울", 11));
var city = (City)cboCity.SelectedItem!;          // 꺼낼 때 원래 타입으로
```

### ListBox — 목록 보여주고 고르기

| 속성 | 뜻 |
| --- | --- |
| `Items` | 항목 목록 |
| `SelectedIndex` / `SelectedItem` | 고른 항목 |
| `SelectionMode` | `One`(기본) / `MultiExtended`(Ctrl·Shift로 여러 개) |
| `SelectedItems` | 여러 개 골랐을 때 목록 |
| `Sorted` | 자동 정렬 |

```csharp
lstTodo.Items.Add(txtTodo.Text);          // 추가
lstTodo.Items.Insert(0, "맨 위에 추가");   // 끼워 넣기
lstTodo.Items.Clear();                    // 전부 지우기
int count = lstTodo.Items.Count;          // 개수

// 선택한 항목 지우기 — 선택 안 했으면 -1이라 꼭 확인
if (lstTodo.SelectedIndex >= 0)
    lstTodo.Items.RemoveAt(lstTodo.SelectedIndex);
```

- 체크 칸이 붙은 목록이 필요하면 **CheckedListBox**를 쓴다. `CheckedItems`로 체크된 것만 꺼낸다.

**연습**: ComboBox로 `시/도`를 고르면 두 번째 ComboBox의 항목이 그 지역의 `구/군`으로 바뀌게 한다. (`Dictionary<string, string[]>` 활용)

## 8장. 숫자·날짜 — NumericUpDown, DateTimePicker

TextBox로 숫자나 날짜를 받으면 사용자가 아무 글자나 쓸 수 있어서 검사 코드가 늘어난다. 처음부터 이 컨트롤을 쓰면 잘못된 값이 들어올 수 없다.

### NumericUpDown — 숫자

| 속성 / 이벤트 | 뜻 |
| --- | --- |
| `Value` | 현재 값. **`decimal` 타입**이다 |
| `Minimum` / `Maximum` | 범위 (기본 0 ~ 100) |
| `Increment` | ▲▼ 한 번에 바뀌는 양 |
| `DecimalPlaces` | 소수 자릿수 |
| `ThousandsSeparator` | 천 단위 쉼표 |
| `ValueChanged` | 값이 바뀔 때 |

```csharp
int qty = (int)numQty.Value;          // decimal → int 변환 필요
decimal price = 12000m * numQty.Value;
lblTotal.Text = $"{price:N0}원";       // 12,000원 형식
```

### DateTimePicker — 날짜·시간

| 속성 / 이벤트 | 뜻 |
| --- | --- |
| `Value` | 고른 날짜·시간 (`DateTime`) |
| `Format` | `Long` / `Short` / `Time` / `Custom` |
| `CustomFormat` | `Format = Custom`일 때 모양. 예: `yyyy-MM-dd` |
| `MinDate` / `MaxDate` | 고를 수 있는 범위 |
| `ShowUpDown` | 달력 대신 ▲▼로 바꾸기 (시간 고를 때) |
| `ValueChanged` | 날짜가 바뀔 때 |

```csharp
dtpBirth.Format = DateTimePickerFormat.Custom;
dtpBirth.CustomFormat = "yyyy-MM-dd";
dtpBirth.MaxDate = DateTime.Today;           // 미래 날짜 못 고르게

int days = (DateTime.Today - dtpStart.Value.Date).Days;
lblDays.Text = $"시작한 지 {days}일째";
```

- `Value`에는 시간도 들어 있다. 날짜만 비교할 때는 `.Date`를 붙인다.

**연습**: 생년월일을 고르면 만 나이와 다음 생일까지 남은 날 수를 보여 준다.

## 9장. 그림과 묶음 — PictureBox, GroupBox, Panel

### PictureBox — 그림 보여주기

| 속성 | 뜻 |
| --- | --- |
| `Image` | 보여줄 그림 |
| `SizeMode` | `Normal`(원래 크기, 잘림) / `StretchImage`(늘림, 비율 깨짐) / **`Zoom`(비율 유지하며 맞춤)** / `CenterImage` / `AutoSize` |
| `BorderStyle` | 테두리 |

```csharp
// 파일에서 그림 불러오기
// Image.FromFile은 프로그램이 켜져 있는 동안 파일을 잠근다(지우기·덮어쓰기 불가).
// 복사본을 만들고 원본은 바로 닫는 방식이 안전하다.
using (var temp = Image.FromFile(path))
{
    picPhoto.Image?.Dispose();          // 전에 있던 그림 정리
    picPhoto.Image = new Bitmap(temp);
}
picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
```

- 프로그램에 그림을 넣어 두려면 속성 창 `Image` → `...` → **프로젝트 리소스 파일**로 가져온다. 코드에서는 `Properties.Resources.그림이름`으로 쓴다.

### GroupBox와 Panel — 묶기

둘 다 다른 컨트롤을 담는 **컨테이너**이다. 컨테이너를 옮기면 안에 든 컨트롤이 같이 움직이고, `Enabled = false`로 하면 안의 컨트롤이 전부 같이 꺼진다.

| | GroupBox | Panel |
| --- | --- | --- |
| 제목 | 있음 (`Text`) | 없음 |
| 테두리 | 있음 | `BorderStyle`로 선택 |
| 스크롤 | 없음 | `AutoScroll = true`면 내용이 넘칠 때 스크롤 |
| 주 용도 | 라디오버튼 묶기, 입력 항목 구역 나누기 | 화면 영역 나누기, 보였다 숨겼다 하기 |

```csharp
grpAddress.Enabled = chkDelivery.Checked;   // 배송 체크해야 주소 입력 구역이 켜진다
pnlAdvanced.Visible = !pnlAdvanced.Visible; // 고급 설정 구역 펼치기/접기
```

- 컨테이너 안에 든 컨트롤의 `Location`은 **컨테이너 왼쪽 위 기준**이다.
- 디자이너에서 컨트롤을 컨테이너 위로 끌어다 놓아야 안에 들어간다. 그냥 겹쳐 놓기만 하면 폼에 붙은 상태다. 컨테이너를 움직여 보면 확인할 수 있다.

**연습**: 버튼을 누를 때마다 PictureBox의 그림이 다음 그림으로 넘어가는 사진 넘기기를 만든다. `이전` `다음` 버튼, 첫 장·마지막 장에서는 해당 버튼이 꺼지게 한다.

## 2부 미니 프로젝트: 할 일 목록

![할 일 목록](images/todo.png)

- [ ] 할 일을 쓰고 중요도(ComboBox: 높음/보통/낮음)를 고른 뒤 `추가`(또는 Enter)를 누르면 목록에 `[높음] 과제 제출` 형식으로 들어간다.
- [ ] 빈 글자는 추가되지 않는다. 추가 후 입력칸은 비워지고 커서가 다시 들어간다.
- [ ] 항목을 고르고 `선택 삭제`, 또는 `모두 삭제`를 누를 수 있다. `모두 삭제`는 한 번 묻는다.
- [ ] 아래에 남은 개수가 항상 맞게 표시된다.
- [ ] 항목을 더블클릭하면 입력칸으로 내용을 불러와 고칠 수 있다. (도전)

**힌트**: 개수 표시는 메서드 하나(`UpdateCount()`)로 만들고, 추가·삭제 뒤에 매번 부른다.

---

[← 1부 시작하기](01-start.md) · [목차로](README.md) · [다음: 3부 화면 구성 →](03-layout.md)
