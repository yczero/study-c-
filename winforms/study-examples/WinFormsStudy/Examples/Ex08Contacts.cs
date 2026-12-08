using System.ComponentModel;
using System.Text.Json;

namespace WinFormsStudy.Examples
{
    // 표 한 줄. 표에서 고칠 수 있게 { get; set; } 속성 + 매개변수 없는 생성자(새 줄 추가용)
    public class Contact
    {
        public bool Favorite { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // 08. DataGridView + BindingSource + BindingList = 양방향 데이터 바인딩
    //
    //   BindingList<Contact>  ◀──▶  BindingSource  ◀──▶  DataGridView
    //   (데이터)                     (연결고리)             (화면)
    //
    // 표에서 고치면 → _contacts 목록이 바로 바뀌고, 목록을 바꾸면 → 표가 바로 바뀐다.
    // 디자이너에서 볼 것: dgvContacts → Columns (...) → 칸마다 DataPropertyName (Contact의 속성 이름)
    //                     폼 아래 회색 칸의 bindingSource1, dgvContacts의 DataSource = bindingSource1
    public partial class Ex08Contacts : Form
    {
        static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "contacts.json");

        BindingList<Contact> _contacts = [];
        bool _changed;
        bool _loading;

        public Ex08Contacts()
        {
            InitializeComponent();
            dgvContacts.AutoGenerateColumns = false;   // 위에서 정한 칸만 쓰기 (속성 창에는 없는 속성이라 코드로)
            LoadContacts();
        }

        void LoadContacts()
        {
            _loading = true;
            try
            {
                var list = File.Exists(FilePath)
                    ? JsonSerializer.Deserialize<List<Contact>>(File.ReadAllText(FilePath)) ?? []
                    : [];
                _contacts = new BindingList<Contact>(list);
                lblStatus.Text = File.Exists(FilePath) ? $"{list.Count}명 불러옴" : "맨 아래 빈 줄에 바로 입력하세요";
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"주소록 파일을 읽지 못했어요. 빈 주소록으로 시작해요.\n{ex.Message}", "불러오기 실패");
                _contacts = [];
            }
            bindingSource1.DataSource = _contacts;   // 이 한 줄로 표가 채워짐
            _loading = false;
            _changed = false;
        }

        bool SaveContacts()
        {
            dgvContacts.EndEdit();        // 지금 입력 중인 칸까지 확정
            bindingSource1.EndEdit();
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // 한글 그대로
                };
                File.WriteAllText(FilePath, JsonSerializer.Serialize(_contacts, options));
                _changed = false;
                lblStatus.Text = $"{_contacts.Count}명 저장함 ({DateTime.Now:HH:mm:ss})";
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // 추가·삭제·수정 어떤 변화든 BindingSource가 알려 준다
        private void bindingSource1_ListChanged(object? sender, ListChangedEventArgs e)
        {
            if (_loading) return;
            _changed = true;
            lblStatus.Text = $"{_contacts.Count}명 · 저장 안 됨";
        }

        private void btnSave_Click(object? sender, EventArgs e) => SaveContacts();

        private void btnReload_Click(object? sender, EventArgs e)
        {
            if (_changed && MessageBox.Show(this, "저장 안 한 내용이 사라져요. 다시 불러올까요?", "다시 불러오기",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            LoadContacts();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            // 맨 아래 "새 줄"은 아직 데이터가 아니라서 지울 게 없음
            if (dgvContacts.CurrentRow == null || dgvContacts.CurrentRow.IsNewRow) return;
            bindingSource1.RemoveCurrent();   // 목록에서 빠지면 표에서도 빠짐
        }

        private void Ex08Contacts_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_changed) return;
            var answer = MessageBox.Show(this, "바뀐 주소록을 저장할까요?", "주소록", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !SaveContacts()))
                e.Cancel = true;
        }
    }
}
