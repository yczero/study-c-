namespace WinFormsStudy.Examples
{
    // 07. 여러 폼: 이 창(부모)이 입력 창(Ex07FriendDialog)을 ShowDialog로 열고 결과를 받아 온다.
    //
    //   부모 ──new + ShowDialog()──▶ 입력 창
    //   부모 ◀──DialogResult.OK + Result 속성── 입력 창
    //
    // Show()      : 창을 띄우고 바로 다음 줄 실행 (두 창을 같이 씀, 예: 01~10 예제 창)
    // ShowDialog(): 창이 닫힐 때까지 여기서 멈춤 (부모 창 클릭 불가, 예: 이 입력 창)
    public partial class Ex07Friends : Form
    {
        public Ex07Friends()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using var dialog = new Ex07FriendDialog();   // using: 다 쓰면 창 자원 정리
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                lstFriends.Items.Add(dialog.Result);
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            int index = lstFriends.SelectedIndex;
            if (index < 0) return;

            using var dialog = new Ex07FriendDialog((Friend)lstFriends.Items[index]);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                lstFriends.Items[index] = dialog.Result;   // 같은 자리 바꾸기
            }
        }

        private void lstFriends_DoubleClick(object? sender, EventArgs e) => btnEdit_Click(sender, e);

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (lstFriends.SelectedItem is Friend friend &&
                MessageBox.Show(this, $"{friend.Name}을(를) 삭제할까요?", "삭제", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                lstFriends.Items.Remove(friend);
            }
        }

        private void lstFriends_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool selected = lstFriends.SelectedIndex >= 0;
            btnEdit.Enabled = selected;
            btnRemove.Enabled = selected;
        }
    }
}
