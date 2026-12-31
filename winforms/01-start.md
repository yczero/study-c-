# 1부. 시작하기

[← 목차로](README.md) · [다음: 2부 기본 컨트롤 →](02-controls.md)

## 1장. WinForms란

WinForms는 **창(Form) 위에 버튼·입력칸 같은 컨트롤을 올리고, 사용자가 무언가를 하면(이벤트) 그때 코드가 실행되는** 방식의 윈도우 프로그램 도구이다. .NET에 들어 있어서 따로 설치할 라이브러리가 없다.

**콘솔 프로그램과 다른 점**

| | 콘솔 | WinForms |
| --- | --- | --- |
| 실행 흐름 | 위에서 아래로 순서대로 실행되고 끝난다 | 창을 띄워 놓고 **사용자 행동을 기다리다가** 반응한다 |
| 입력 | `Console.ReadLine()` | `txtName.Text` (TextBox에 적힌 글자) |
| 출력 | `Console.WriteLine()` | `lblResult.Text = ...`, `MessageBox.Show()` |
| 코드 위치 | `Program.cs` 한 곳 | 버튼 클릭 등 **이벤트 처리 메서드** 안 |

콘솔에서는 "내가 순서를 정한다", WinForms에서는 "사용자가 순서를 정하고 나는 반응만 한다"고 생각하면 된다. 이런 방식을 **이벤트 기반 프로그래밍**이라고 한다.

**핵심 용어**

- **폼(Form)**: 창 하나. 클래스 하나(`Form1`)가 창 하나이다.
- **컨트롤(Control)**: 폼 위에 올리는 부품. Button, TextBox, Label 등. 폼도 사실 컨트롤의 한 종류이다.
- **속성(Property)**: 컨트롤의 상태. 글자(`Text`), 위치(`Location`), 크기(`Size`), 색(`BackColor`) 등.
- **이벤트(Event)**: 컨트롤에 일어나는 일. 클릭(`Click`), 글자 변경(`TextChanged`), 폼 열림(`Load`) 등.
- **이벤트 처리기(Event handler)**: 이벤트가 일어났을 때 실행되는 메서드. `btnOk_Click` 같은 것.
- **디자이너(Designer)**: 컨트롤을 마우스로 끌어다 놓는 화면. 여기서 놓은 내용은 코드로 자동 저장된다.

**프로젝트 만들기**

1. Visual Studio → **새 프로젝트 만들기** → 검색창에 `winforms` 입력
2. **Windows Forms 앱** (C#) 선택. 이름 끝에 `(.NET Framework)`가 붙은 것은 옛날 버전이라 고르지 않는다.
3. 프레임워크는 가장 최신 .NET을 고른다.
4. 만들어지면 빈 `Form1`이 디자이너에 열린다. **F5**를 누르면 빈 창이 뜬다.

명령줄로 만들 때는 `dotnet new winforms -o MyApp` 후 `dotnet run`이다.

**연습**: 프로젝트를 만들고 F5로 실행한 뒤, 창을 닫아서 프로그램이 끝나는 것까지 확인한다.

## 2장. Visual Studio 화면

![Visual Studio 화면 구성](images/vs-screen.png)

| 번호 | 이름 | 하는 일 | 안 보일 때 |
| --- | --- | --- | --- |
| 1 | **도구 상자** | 컨트롤 목록. 끌어다 폼에 놓는다 | 보기 → 도구 상자 (`Ctrl+Alt+X`) |
| 2 | **디자이너** | 폼을 눈으로 보며 꾸미는 곳 | 솔루션 탐색기에서 `Form1.cs` 더블클릭 |
| 3 | **솔루션 탐색기** | 프로젝트 파일 목록 | 보기 → 솔루션 탐색기 (`Ctrl+Alt+L`) |
| 4 | **속성 창** | 선택한 컨트롤의 속성·이벤트를 바꾸는 곳 | 컨트롤 선택 후 `F4` |
| 5 | **속성 / 이벤트 전환** | 스패너 = 속성 목록, 번개 = 이벤트 목록 | |

그림에서는 `확인` 버튼(`btnOk`)을 골라 놓아서 속성 창에 그 버튼의 값이 보인다. 5번의 번개를 누르고 `Click` 칸을 더블클릭하면 처리기 메서드가 만들어진다.

**자주 쓰는 단축키**

| 키 | 동작 |
| --- | --- |
| `F5` | 디버그 실행 |
| `Ctrl+F5` | 디버그 없이 실행 |
| `Shift+F5` | 실행 중지 |
| `F7` | 디자이너 → 코드 보기 |
| `Shift+F7` | 코드 → 디자이너 보기 |
| `F4` | 속성 창 |
| `F9` | 중단점 넣기/빼기 |
| `Ctrl+.` | 빠른 수정 (using 추가 등) |

**연습**: 도구 상자에서 Button 하나를 폼에 놓고, 속성 창에서 `Text`를 `안녕`으로 바꾼다. 실행해서 버튼 글자가 바뀌었는지 확인한다.

## 3장. 파일 구조 — 어떤 코드가 어디에 있나

폼 하나는 파일 세 개로 이뤄진다. **내가 코드를 쓰는 곳은 `Form1.cs` 하나뿐**이다.

| 파일 | 내용 | 직접 고치나 |
| --- | --- | --- |
| `Program.cs` | 프로그램 시작점. 첫 폼을 띄운다 | 거의 안 고친다 |
| `Form1.cs` | **내 코드**. 이벤트 처리기를 여기 쓴다 | O |
| `Form1.Designer.cs` | 디자이너에서 놓은 컨트롤을 만드는 코드 (자동 생성) | **X** |
| `Form1.resx` | 폼에 넣은 그림 같은 리소스 | X |

**Program.cs**

```csharp
static class Program
{
    [STAThread]                         // WinForms에 필요한 설정 (그대로 둔다)
    static void Main()
    {
        ApplicationConfiguration.Initialize();  // 화면 배율(DPI), 기본 글꼴 등 설정
        Application.Run(new Form1());           // Form1을 띄우고, 닫힐 때까지 기다린다
    }
}
```

`Application.Run`에 넘긴 폼이 **메인 폼**이다. 이 폼을 닫으면 프로그램이 끝난다.

**Form1.cs — 내가 쓰는 곳**

```csharp
public partial class Form1 : Form   // Form을 상속 = Form1은 창이다
{
    public Form1()
    {
        InitializeComponent();      // Designer.cs에 있는 메서드: 컨트롤을 만들어 붙인다
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        MessageBox.Show("눌렀다");
    }
}
```

**Form1.Designer.cs — 자동으로 생기는 코드**

디자이너에서 버튼을 놓고 속성을 바꾸면, 아래 같은 코드가 자동으로 써진다. 내가 마우스로 한 일이 그대로 코드가 된 것이다.

```csharp
partial class Form1
{
    private void InitializeComponent()
    {
        btnOk = new Button();
        SuspendLayout();
        btnOk.Location = new Point(245, 54);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(80, 26);
        btnOk.Text = "확인";
        btnOk.Click += btnOk_Click;   // 이벤트 연결
        Controls.Add(btnOk);           // 폼에 붙이기
        // ...
        ResumeLayout(false);
    }

    private Button btnOk;              // 그래서 Form1.cs에서 btnOk를 바로 쓸 수 있다
}
```

- `partial class`: 클래스 하나를 파일 여러 개에 나눠 쓰는 문법이다. `Form1.cs`와 `Form1.Designer.cs`는 사실 **같은 클래스 `Form1`** 이다.
- 그래서 디자이너에서 만든 `btnOk`를 `Form1.cs`에서 `btnOk.Text = "저장";`처럼 바로 쓸 수 있다.

**자주 나는 오류: 처리기를 지웠더니 빌드가 안 된다**

`Form1.cs`에서 `btnOk_Click` 메서드를 지우면, `Designer.cs`의 `btnOk.Click += btnOk_Click;` 줄이 없는 메서드를 가리켜서 오류가 난다.

- 해결 1: 속성 창 → 이벤트(번개) → `Click` 칸의 이름을 지운다. 연결 코드도 같이 지워진다.
- 해결 2: 오류 목록을 더블클릭해 `Designer.cs`의 그 한 줄만 지운다.
- 예방: 처리기 이름을 바꾸거나 지울 때는 속성 창에서 한다.

**연습**: 버튼을 놓고 더블클릭해서 `Form1.cs`에 처리기가 생기는 것과, `Designer.cs`에 `Click +=` 줄이 생기는 것을 둘 다 확인한다.

## 4장. 폼, 공통 속성, 이벤트

![폼의 구조와 좌표](images/form-parts.png)

| 번호 | 이름 | 관련 속성 |
| --- | --- | --- |
| 1 | 타이틀 바 | 글자는 폼의 `Text`, 그림은 `Icon` |
| 2 | 최소화·최대화·닫기 버튼 | `ControlBox`, `MinimizeBox`, `MaximizeBox` |
| 3 | 클라이언트 영역 (컨트롤을 놓는 곳) | 크기는 `ClientSize`. 테두리까지 합친 전체 크기는 `Size` |
| 4 | 버튼 | `Location = (90, 70)`, `Size = (130, 36)` |

**좌표**

- 위치의 기준 `(0, 0)`은 **폼 안쪽(클라이언트 영역)의 왼쪽 위**이다.
- X는 오른쪽으로, **Y는 아래로** 갈수록 커진다. (수학 좌표와 Y 방향이 반대)
- `Location`은 컨트롤 왼쪽 위 꼭짓점의 위치, `Size`는 너비와 높이이다.

```csharp
btnJoin.Location = new Point(90, 70);
btnJoin.Size = new Size(130, 36);
btnJoin.Left += 10;          // 오른쪽으로 10 이동 (Left = Location.X)
```

**모든 컨트롤에 공통인 속성**

| 속성 | 뜻 | 예 |
| --- | --- | --- |
| `Name` | 코드에서 부르는 이름 (변수 이름) | `btnSave` |
| `Text` | 화면에 보이는 글자 | `"저장"` |
| `Location` | 위치 (X, Y) | `new Point(10, 20)` |
| `Size` | 크기 (너비, 높이) | `new Size(80, 26)` |
| `Enabled` | `false`면 회색이 되고 누를 수 없다 | `btnSave.Enabled = false;` |
| `Visible` | `false`면 숨긴다 | |
| `BackColor` / `ForeColor` | 배경색 / 글자색 | `Color.LightYellow` |
| `Font` | 글꼴과 크기 | `new Font("맑은 고딕", 12)` |
| `TabIndex` | Tab 키를 눌렀을 때 이동 순서 | 0, 1, 2 … |
| `Dock` / `Anchor` | 창 크기가 바뀔 때 따라가는 방식 (10장) | |
| `Tag` | 아무 값이나 넣어 두는 메모 칸 | 버튼마다 번호 넣기 |

**폼(Form)에만 있는 주요 속성**

| 속성 | 뜻 | 자주 쓰는 값 |
| --- | --- | --- |
| `Text` | 타이틀 바 제목 | `"회원 가입"` |
| `StartPosition` | 처음 뜨는 위치 | `CenterScreen` (화면 가운데) |
| `FormBorderStyle` | 테두리 모양, 크기 조절 가능 여부 | `FixedSingle` (크기 고정) |
| `MaximizeBox` / `MinimizeBox` | 최대화·최소화 버튼 표시 | `false` |
| `ClientSize` | 테두리 뺀 안쪽 크기 | |
| `MinimumSize` | 이보다 작게 줄일 수 없음 | |
| `AcceptButton` | **Enter**를 누르면 눌리는 버튼 | `btnOk` |
| `CancelButton` | **Esc**를 누르면 눌리는 버튼 | `btnCancel` |
| `KeyPreview` | `true`면 컨트롤보다 폼이 키 입력을 먼저 받는다 | 단축키 만들 때 |

**이벤트 연결하는 세 가지 방법**

1. **디자이너에서 더블클릭**: 그 컨트롤의 기본 이벤트(Button이면 `Click`, TextBox면 `TextChanged`, Form이면 `Load`) 처리기가 만들어진다.
2. **속성 창 → 번개 아이콘**: 원하는 이벤트 칸을 더블클릭한다. 기본 이벤트가 아닌 것(`KeyDown`, `MouseEnter` 등)은 이렇게 만든다.
3. **코드로 직접**:

```csharp
public Form1()
{
    InitializeComponent();
    btnHello.Click += BtnHello_Click;                       // 메서드 연결
    btnBye.Click += (s, e) => MessageBox.Show("잘 가");     // 람다로 바로 쓰기
}

private void BtnHello_Click(object? sender, EventArgs e)
{
    MessageBox.Show("안녕");
}
```

**처리기의 매개변수 두 개**

- `sender`: 이벤트를 일으킨 컨트롤. 버튼 여러 개가 처리기 하나를 같이 쓸 때 "누가 눌렸는지" 알 수 있다.
- `e`: 이벤트에 딸린 정보. `KeyDown`이면 어떤 키인지(`e.KeyCode`), `FormClosing`이면 닫기를 취소할지(`e.Cancel`)가 들어 있다.

```csharp
// 숫자 버튼 0~9가 모두 이 처리기 하나를 쓴다
private void NumberButton_Click(object? sender, EventArgs e)
{
    var button = (Button)sender!;
    txtDisplay.Text += button.Text;
}
```

**폼의 주요 이벤트**

| 이벤트 | 언제 | 자주 하는 일 |
| --- | --- | --- |
| `Load` | 폼이 처음 화면에 뜨기 직전 | 초기값 넣기, 파일 불러오기 |
| `Shown` | 처음 화면에 다 그려진 직후 | 안내 메시지 띄우기 |
| `FormClosing` | 닫히기 직전 (취소 가능) | "저장할까요?" 묻기 |
| `FormClosed` | 닫힌 뒤 | 정리 |
| `Resize` | 크기가 바뀔 때 | |
| `KeyDown` | 키를 누를 때 (`KeyPreview = true` 필요) | 단축키 |

```csharp
private void Form1_FormClosing(object sender, FormClosingEventArgs e)
{
    var answer = MessageBox.Show("정말 끝낼까?", "확인", MessageBoxButtons.YesNo);
    if (answer == DialogResult.No)
        e.Cancel = true;   // 닫기 취소
}
```

**이름 짓기 규칙**

`button1`, `textBox2`처럼 기본 이름을 그대로 두면 코드가 금방 읽기 어려워진다. 컨트롤을 놓자마자 `Name`부터 바꾼다. 앞에 종류를 붙이는 방식을 많이 쓴다.

| 컨트롤 | 접두어 | 예 |
| --- | --- | --- |
| Button | `btn` | `btnSave` |
| TextBox | `txt` | `txtName` |
| Label | `lbl` | `lblResult` |
| CheckBox | `chk` | `chkAgree` |
| RadioButton | `rdo` | `rdoMale` |
| ComboBox | `cbo` | `cboCity` |
| ListBox | `lst` | `lstTodo` |
| NumericUpDown | `num` | `numAge` |
| DateTimePicker | `dtp` | `dtpBirth` |
| PictureBox | `pic` | `picPhoto` |
| GroupBox / Panel | `grp` / `pnl` | `grpGender` |
| DataGridView | `dgv` | `dgvContacts` |

**코드 짜는 순서 예시**

"이름을 입력하고 버튼을 누르면 인사말을 보여 준다"를 만든다면:

```csharp
private void btnHello_Click(object sender, EventArgs e)
{
    // 1. 입력칸에서 이름을 가져온다
    // 2. 비어 있으면 안내하고 끝낸다
    // 3. 인사말을 만들어 라벨에 보여 준다
}
```

주석을 먼저 쓰고, 한 줄씩 채운다.

```csharp
private void btnHello_Click(object sender, EventArgs e)
{
    // 1. 입력칸에서 이름을 가져온다
    string name = txtName.Text.Trim();

    // 2. 비어 있으면 안내하고 끝낸다
    if (name == "")
    {
        MessageBox.Show("이름을 입력하세요.");
        txtName.Focus();   // 커서를 입력칸으로
        return;
    }

    // 3. 인사말을 만들어 라벨에 보여 준다
    lblResult.Text = $"안녕하세요, {name}님!";
}
```

**연습**

1. 버튼을 누를 때마다 숫자가 1씩 올라가는 카운터를 만든다. (`int count` 필드 + Label)
2. 위 카운터에 `초기화` 버튼을 추가한다. 0일 때는 `초기화` 버튼을 `Enabled = false`로 만든다.
3. 폼이 화면 가운데에 크기 고정으로 뜨게 하고, Enter를 누르면 `+1` 버튼이 눌리게 한다.

## 1부 미니 프로젝트: BMI 계산기

![BMI 계산기](images/bmi.png)

- [ ] 키와 몸무게를 입력하고 `계산`을 누르면 BMI와 판정을 보여 준다. (BMI = 몸무게 ÷ (키m × 키m))
- [ ] 판정: 18.5 미만 저체중, 23 미만 정상, 25 미만 과체중, 그 이상 비만
- [ ] 숫자가 아닌 값을 넣어도 프로그램이 꺼지지 않는다. (`double.TryParse`)
- [ ] Enter로도 계산된다. 창 크기는 고정이다.

**힌트**: 소수 첫째 자리까지 표시는 `bmi.ToString("F1")`.

<details>
<summary>예시 코드 (먼저 직접 만들어 보고 열기)</summary>

```csharp
private void btnCalc_Click(object sender, EventArgs e)
{
    // 1. 입력값을 숫자로 바꾼다. 실패하면 안내하고 끝낸다
    if (!double.TryParse(txtHeight.Text, out double heightCm) ||
        !double.TryParse(txtWeight.Text, out double weight) ||
        heightCm <= 0 || weight <= 0)
    {
        MessageBox.Show("키와 몸무게를 숫자로 입력하세요.");
        return;
    }

    // 2. BMI를 계산한다
    double heightM = heightCm / 100;
    double bmi = weight / (heightM * heightM);

    // 3. 판정을 정한다
    string grade = bmi < 18.5 ? "저체중"
                 : bmi < 23 ? "정상"
                 : bmi < 25 ? "과체중"
                 : "비만";

    // 4. 결과를 보여 준다
    lblResult.Text = $"BMI {bmi:F1} ({grade})";
}
```

폼 속성: `AcceptButton = btnCalc`, `FormBorderStyle = FixedSingle`, `MaximizeBox = false`, `StartPosition = CenterScreen`.

</details>

**다음 단계: 2부 기본 컨트롤**

1부에서는 Button, TextBox, Label 세 개로 프로그램의 뼈대를 잡았다. 2부에서는 체크박스, 목록, 숫자·날짜 입력, 그림 같은 컨트롤을 하나씩 익힌다.

---

[← 목차로](README.md) · [다음: 2부 기본 컨트롤 →](02-controls.md)
