namespace WinFormsStudy.Examples
{
    // 01. 가장 기본: Label, TextBox, Button과 Click / TextChanged 이벤트
    // 디자이너에서 볼 것: btnHello의 Enabled = False, 폼의 AcceptButton = btnHello
    public partial class Ex01Hello : Form
    {
        public Ex01Hello()
        {
            InitializeComponent();   // Designer.cs에 있는 화면 만들기 코드 실행
        }

        // 글자가 한 글자 바뀔 때마다 실행 → 이름이 비어 있으면 버튼을 끈다
        private void txtName_TextChanged(object? sender, EventArgs e)
        {
            btnHello.Enabled = txtName.Text.Trim().Length > 0;
        }

        // 버튼 클릭 (또는 AcceptButton이라서 Enter 키)
        private void btnHello_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            lblResult.Text = $"안녕하세요, {name}님!";
        }

        private void btnColor_Click(object? sender, EventArgs e)
        {
            // 밝은 색만 나오게 150~255 사이에서 고르기
            lblResult.BackColor = Color.FromArgb(
                Random.Shared.Next(150, 256),
                Random.Shared.Next(150, 256),
                Random.Shared.Next(150, 256));
        }
    }
}
