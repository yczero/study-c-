# 4부. 데이터 다루기

[← 3부 화면 구성](03-layout.md) · [목차로](README.md)

업무용 프로그램의 대부분은 **"목록을 표로 보여 주고, 추가·수정·삭제하고, 저장한다"** 이다. 4부가 그 뼈대이다. C# 노트 2부의 클래스, 3부의 컬렉션·LINQ·JSON을 그대로 쓴다.

## 14장. 표 — DataGridView

![DataGridView 구조](images/datagridview.svg)

엑셀처럼 행과 열로 데이터를 보여 주는 컨트롤이다. 업무용 화면에서 가장 많이 쓴다.

**구조와 용어**

| 용어 | 코드 | 뜻 |
| --- | --- | --- |
| 열 | `Columns` | 세로 한 줄. 머리글 글자는 `HeaderText` |
| 행 | `Rows` | 가로 한 줄 = 데이터 하나 |
| 셀 | `Rows[행].Cells[열]` | 칸 하나. 값은 `.Value` |
| 현재 행 | `CurrentRow` | 지금 커서(▶)가 있는 행 |
| 선택된 행 | `SelectedRows` | 파랗게 선택된 행들 |

**주요 속성** — 처음 놓으면 거의 다 바꾸게 되는 것들이다.

| 속성 | 추천 값 | 이유 |
| --- | --- | --- |
| `SelectionMode` | `FullRowSelect` | 칸이 아니라 행 단위로 선택 |
| `MultiSelect` | `false` | 한 번에 한 행만 |
| `ReadOnly` | `true` | 표에서 직접 고치지 않고 입력칸에서 고치게 |
| `AllowUserToAddRows` | `false` | 맨 아래 빈 `*` 행 없애기 |
| `AllowUserToDeleteRows` | `false` | Delete 키로 지워지는 것 막기 |
| `AutoSizeColumnsMode` | `Fill` | 열 너비를 표 너비에 맞춤 |
| `RowHeadersVisible` | `false` | 왼쪽 ▶ 칸 숨기기 |
| `Dock` / `Anchor` | `Fill` 또는 네 방향 | 창 크기에 맞게 |

**주요 이벤트**

| 이벤트 | 언제 |
| --- | --- |
| `SelectionChanged` | 선택한 행이 바뀔 때 → 아래 입력칸에 내용 채우기 |
| `CellClick` | 셀을 클릭할 때 (`e.RowIndex`, `e.ColumnIndex`) |
| `CellDoubleClick` | 셀을 더블클릭할 때 → 수정 창 띄우기 |
| `CellFormatting` | 셀을 그리기 직전 → 값에 따라 색 바꾸기 |

**직접 행 넣기 (간단한 경우)**

```csharp
dgvScores.ColumnCount = 3;
dgvScores.Columns[0].HeaderText = "이름";
dgvScores.Columns[1].HeaderText = "국어";
dgvScores.Columns[2].HeaderText = "수학";

dgvScores.Rows.Add("김민수", 90, 85);
dgvScores.Rows.Add("이서연", 78, 95);

var name = dgvScores.Rows[1].Cells[0].Value;   // "이서연"
```

이 방식은 표 자체가 데이터 창고가 되어서, 데이터가 많아지면 관리가 어렵다. 실무에서는 다음 장의 **데이터 바인딩**을 쓴다.

**연습**: 위 성적 표에 `합계` 열을 추가하고, 행을 넣을 때 합계를 계산해 넣는다. 합계가 160 미만인 행은 `CellFormatting`에서 글자를 빨간색으로 칠한다.

## 15장. 데이터 연결 — 데이터 바인딩

**바인딩**은 "데이터 목록(List)을 표에 연결해 두면, 표가 그 목록을 알아서 보여 주는" 방식이다. 데이터는 C# 클래스 목록에 두고, 표는 보여 주기만 한다.

```
List / BindingList<Contact>  ──연결(DataSource)──▶  DataGridView
   (진짜 데이터)                                      (보여 주기만)
```

**1단계: 데이터 클래스 만들기**

```csharp
using System.ComponentModel;

public class Contact
{
    [DisplayName("이름")]       // 표 머리글에 보일 글자
    public string Name { get; set; } = "";

    [DisplayName("전화번호")]
    public string Phone { get; set; } = "";

    [DisplayName("이메일")]
    public string Email { get; set; } = "";
}
```

- **속성(`{ get; set; }`)만** 열이 된다. 필드(`public string Name;`)는 표에 안 나온다.
- 표에 안 보이게 할 속성에는 `[Browsable(false)]`를 붙인다.

**2단계: BindingList로 연결**

```csharp
public partial class Form1 : Form
{
    private readonly BindingList<Contact> contacts = new();

    public Form1()
    {
        InitializeComponent();
        dgvContacts.DataSource = contacts;   // 연결은 한 번만
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        contacts.Add(new Contact { Name = txtName.Text, Phone = txtPhone.Text, Email = txtEmail.Text });
        // 표에 새 행이 저절로 생긴다
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvContacts.CurrentRow?.DataBoundItem is Contact selected)
            contacts.Remove(selected);       // 표에서도 저절로 사라진다
    }
}
```

| | `List<T>` | `BindingList<T>` |
| --- | --- | --- |
| 처음 보여 주기 | 됨 | 됨 |
| 추가·삭제가 표에 바로 반영 | **안 됨** (DataSource를 다시 넣어야 함) | **됨** |

그래서 표에 연결하는 목록은 `BindingList<T>`를 쓴다.

**선택한 행의 데이터 꺼내기**

`CurrentRow.DataBoundItem`이 그 행에 연결된 **원래 객체**이다. 몇 번째 열인지 셀 번호를 셀 필요가 없다.

```csharp
private void dgvContacts_SelectionChanged(object sender, EventArgs e)
{
    if (dgvContacts.CurrentRow?.DataBoundItem is not Contact c) return;
    txtName.Text = c.Name;
    txtPhone.Text = c.Phone;
    txtEmail.Text = c.Email;
}
```

**수정하기**

객체의 속성을 바꾸면 데이터는 바뀌지만 표는 바로 다시 그려지지 않는다. 바꾼 뒤 그 행을 새로 고치라고 알려 준다.

```csharp
private void btnUpdate_Click(object sender, EventArgs e)
{
    if (dgvContacts.CurrentRow?.DataBoundItem is not Contact c) return;
    c.Name = txtName.Text;
    c.Phone = txtPhone.Text;
    c.Email = txtEmail.Text;
    contacts.ResetItem(contacts.IndexOf(c));   // 이 행 다시 그리기
}
```

- 속성이 바뀔 때 저절로 반영되게 하려면 클래스에 `INotifyPropertyChanged`를 구현한다. 처음에는 `ResetItem`으로 충분하다.

**검색(LINQ)**

```csharp
private void txtSearch_TextChanged(object sender, EventArgs e)
{
    string keyword = txtSearch.Text.Trim();
    var result = contacts.Where(c => c.Name.Contains(keyword) || c.Phone.Contains(keyword)).ToList();
    dgvResult.DataSource = result;   // 결과는 보여 주기만 하므로 List로 충분
}
```

- 원본 `contacts`를 그대로 두고, 검색 결과는 새 목록으로 만들어 보여 준다. 검색어를 지우면 다시 `contacts`를 연결한다.

**연습**: `Book`(제목, 저자, 가격) 클래스와 `BindingList<Book>`으로 도서 목록 화면을 만든다. 추가·삭제·수정과, 가격 높은 순 정렬 버튼(`OrderByDescending`)을 넣는다.

## 16장. 시간과 오래 걸리는 작업 — Timer, async, UI 스레드

### Timer — 일정 간격으로 실행

도구 상자 **구성 요소**의 `Timer`. 폼에 놓으면 아래 트레이에 생긴다.

| 속성 / 메서드 / 이벤트 | 뜻 |
| --- | --- |
| `Interval` | 간격 (밀리초. 1000 = 1초) |
| `Enabled` / `Start()` / `Stop()` | 켜기·끄기 |
| `Tick` | 간격마다 실행 |

```csharp
private int seconds;

private void btnStart_Click(object sender, EventArgs e)
{
    seconds = 0;
    tmrClock.Interval = 1000;
    tmrClock.Start();
}

private void tmrClock_Tick(object sender, EventArgs e)
{
    seconds++;
    lblTime.Text = TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss");
}
```

- `System.Windows.Forms.Timer`는 화면과 같은 흐름(UI 스레드)에서 돌아서 `Tick` 안에서 컨트롤을 마음대로 만질 수 있다. 대신 정확한 시계는 아니다.

### 화면이 멈추는 이유 — UI 스레드

WinForms 화면은 **스레드 하나(UI 스레드)** 가 그린다. 버튼 처리기 안에서 오래 걸리는 일(파일 수천 개 읽기, 인터넷 요청, `Thread.Sleep`)을 하면, 그동안 화면을 그릴 수 없어 창이 **(응답 없음)** 이 된다.

```csharp
// 나쁜 예: 5초 동안 창이 얼어 버린다
private void btnLoad_Click(object sender, EventArgs e)
{
    Thread.Sleep(5000);
    lblStatus.Text = "끝";
}
```

### async / await로 해결

처리기에 `async`를 붙이고 오래 걸리는 부분을 `await`로 기다리면, 기다리는 동안 UI 스레드가 풀려나 화면이 계속 움직인다.

```csharp
private async void btnLoad_Click(object sender, EventArgs e)
{
    btnLoad.Enabled = false;            // 두 번 누르지 못하게
    lblStatus.Text = "불러오는 중...";

    try
    {
        string text = await File.ReadAllTextAsync(path);          // 비동기 메서드가 있으면 그대로 await
        int count = await Task.Run(() => CountWords(text));       // 계산이 무거우면 Task.Run으로 넘긴다
        lblStatus.Text = $"단어 {count}개";                        // await 다음 줄은 다시 UI 스레드 → 컨트롤 사용 가능
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    finally
    {
        btnLoad.Enabled = true;
    }
}
```

- 이벤트 처리기는 **`async void`를 써도 되는 유일한 곳**이다. 그 밖의 메서드는 `async Task`로 만든다.
- `async void` 안에서 난 예외는 밖에서 잡을 수 없어 프로그램이 꺼진다. 처리기 안에서 `try-catch`로 감싼다.
- **`Task.Run` 안에서는 컨트롤을 만지지 않는다.** 다른 스레드에서 컨트롤을 만지면 `InvalidOperationException`(크로스 스레드 오류)이 난다. 결과를 돌려받아서 `await` 다음 줄에서 화면에 넣는다.

**연습**: 1부터 2억까지 더하는 버튼을 만든다. 먼저 그냥 계산해서 창이 멈추는 것을 확인하고, `Task.Run` + `await`로 바꿔서 계산 중에도 창을 움직일 수 있는지 확인한다.

## 17장. 저장하기 — 파일에 남기기

프로그램을 껐다 켜도 데이터가 남아 있으려면 파일(또는 DB)에 저장해야 한다. 혼자 쓰는 작은 프로그램은 **JSON 파일 하나**면 충분하다.

**언제 저장하고 불러오나**

| 시점 | 이벤트 |
| --- | --- |
| 프로그램을 켤 때 불러오기 | 폼 `Load` |
| 프로그램을 끌 때 저장 | 폼 `FormClosing` |
| 바로바로 저장 | 추가·수정·삭제 버튼 처리기 끝 |

```csharp
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

public partial class Form1 : Form
{
    // 실행 파일 옆에 contacts.json으로 저장
    private readonly string dataPath = Path.Combine(AppContext.BaseDirectory, "contacts.json");

    private static readonly JsonSerializerOptions jsonOptions = new()
    {
        WriteIndented = true,                                    // 사람이 읽기 좋게 줄바꿈
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)    // 한글을 \uXXXX 대신 그대로 저장
    };

    private void Form1_Load(object sender, EventArgs e)
    {
        if (!File.Exists(dataPath)) return;   // 처음 실행이면 파일이 없다

        try
        {
            string json = File.ReadAllText(dataPath);
            var list = JsonSerializer.Deserialize<List<Contact>>(json) ?? new();
            foreach (var c in list) contacts.Add(c);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"불러오기 실패: {ex.Message}");
        }
    }

    private void SaveData()
    {
        string json = JsonSerializer.Serialize(contacts.ToList(), jsonOptions);
        File.WriteAllText(dataPath, json);
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        SaveData();
    }
}
```

- `BindingList`를 바로 직렬화하기보다 `.ToList()`로 바꿔서 저장한다. 불러올 때도 `List`로 받아서 하나씩 `Add`한다. (이미 표에 연결된 `contacts` 객체를 새로 바꾸지 않기 위해서)
- 실행 파일 옆 폴더는 설치 위치에 따라 쓰기 권한이 없을 수 있다. 제대로 배포할 프로그램은 `Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)` 아래에 자기 폴더를 만들어 저장한다.
- 데이터가 많아지고 검색·통계가 복잡해지면 JSON 대신 **SQLite 같은 DB**로 넘어간다.

**연습**: 15장 연습의 도서 목록을 JSON으로 저장·불러오기 하게 만든다. 메뉴에 `내보내기`를 넣어 SaveFileDialog로 고른 위치에 CSV(`제목,저자,가격` 줄들)로도 저장한다.

## 4부 미니 프로젝트: 주소록

```
┌ 주소록 ─────────────────────────────────────────── ✕ ┐
│ 파일(F)                                               │
│ 검색 [            ]                                   │
│ ┌ 이름 ──────┬ 전화번호 ──────┬ 이메일 ───────────┐ │
│ │ 김민수     │ 010-1234-5678  │ minsu@mail.com    │ │
│ │ 이서연     │ 010-2222-3333  │ seoyeon@mail.com  │ │
│ └────────────┴────────────────┴───────────────────┘ │
│ 이름 [        ]  전화 [            ]  이메일 [       ] │
│                         [추가] [수정] [삭제] [비우기] │
│ 2명                                                   │
└───────────────────────────────────────────────────────┘
```

- [ ] `Contact` 클래스 + `BindingList<Contact>` + DataGridView 바인딩
- [ ] 표에서 행을 고르면 아래 입력칸에 내용이 채워진다
- [ ] 추가·수정·삭제. 이름이 비어 있으면 추가·수정되지 않는다. 삭제는 한 번 묻는다
- [ ] 같은 전화번호가 이미 있으면 추가하지 않고 알린다 (LINQ `Any`)
- [ ] 검색칸에 글자를 치면 이름·전화번호로 바로 걸러진다
- [ ] 켤 때 JSON에서 불러오고, 바뀔 때마다 저장한다
- [ ] 상태 표시줄에 전체 인원 수
- [ ] 창 크기를 바꾸면 표만 커지고 입력칸·버튼은 아래에 붙어 있다 (Dock/Anchor 또는 TableLayoutPanel)
- [ ] (도전) 행을 더블클릭하면 13장 방식의 수정 창(모달)이 뜬다

**구조 힌트**: 버튼 처리기마다 코드를 길게 쓰지 말고, 반복되는 일은 메서드로 뺀다.

```csharp
private Contact? ReadInputs() { /* 입력칸 검사 후 Contact 만들기. 잘못되면 null */ }
private void ClearInputs() { /* 입력칸 비우기 */ }
private void UpdateStatus() { /* "N명" 표시 */ }
private void SaveData() { /* JSON 저장 */ }
```

**다음 단계**

여기까지 하면 "화면 + 데이터 목록 + 저장"이라는 업무 프로그램의 기본 틀을 만들 수 있다. 다음으로 볼 주제는 이렇다.

- **DB 연결**: JSON 대신 SQLite(`Microsoft.Data.Sqlite`)에 저장하고 SQL로 조회·통계 내기
- **화면과 로직 나누기**: 폼 코드에서 데이터 처리 부분을 별도 클래스로 빼기 (테스트하기 쉬워진다)
- **이미지 처리**: `Bitmap`으로 픽셀을 읽고 바꿔서 필터 만들기
- **WPF**: 더 자유로운 디자인과 데이터 바인딩이 필요할 때 넘어가는 다음 단계 UI 기술

---

[← 3부 화면 구성](03-layout.md) · [목차로](README.md)
