namespace WinFormsStudy.Examples
{
    // 창 사이에 주고받을 데이터. ListBox에는 ToString() 결과가 보인다.
    public record Friend(string Name, int Age, string Memo)
    {
        public override string ToString() =>
            string.IsNullOrEmpty(Memo) ? $"{Name} ({Age}살)" : $"{Name} ({Age}살) — {Memo}";
    }

    // 07. 입력용 대화상자 (ShowDialog로 띄우는 창)
    // 디자이너에서 볼 것: 폼의 AcceptButton = btnOk (Enter), CancelButton = btnCancel (Esc)
    //                     btnCancel의 DialogResult = Cancel → 누르면 저절로 창이 닫힘
    //                     FormBorderStyle = FixedDialog, MinimizeBox/MaximizeBox = False
    public partial class Ex07FriendDialog : Form
    {
        // 디자이너가 쓰는 기본 생성자 (매개변수 없는 생성자가 꼭 있어야 디자이너가 열림)
        public Ex07FriendDialog()
        {
            InitializeComponent();
        }

        // 수정할 때: 기존 값을 채워서 열기
        public Ex07FriendDialog(Friend existing) : this()
        {
            Text = "친구 수정";
            txtName.Text = existing.Name;
            nudAge.Value = existing.Age;
            txtMemo.Text = existing.Memo;
        }

        // 부모 창이 "확인"을 누른 뒤 읽어 가는 결과
        public Friend Result => new(txtName.Text.Trim(), (int)nudAge.Value, txtMemo.Text.Trim());

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (txtName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(txtName, "이름을 입력하세요");
                txtName.Focus();
                return;   // DialogResult를 안 정했으니 창이 그대로 열려 있음
            }
            DialogResult = DialogResult.OK;   // 이 값을 정하는 순간 창이 닫히고, ShowDialog()가 OK를 돌려줌
        }
    }
}
