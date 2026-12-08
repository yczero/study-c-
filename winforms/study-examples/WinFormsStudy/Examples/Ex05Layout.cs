namespace WinFormsStudy.Examples
{
    // 05. 배치: 탭 4개(TabControl)에서 Dock, Anchor, TableLayoutPanel, FlowLayoutPanel 비교
    // 이 예제는 거의 디자이너만으로 만들었다. 디자이너에서 각 컨트롤을 클릭하고
    // 속성 창의 Dock / Anchor / ColumnStyles(Columns...) / RowStyles(Rows...)를 확인해 보자.
    public partial class Ex05Layout : Form
    {
        public Ex05Layout()
        {
            InitializeComponent();

            // FlowLayoutPanel 안의 버튼 12개는 코드로 만든다 (디자이너로 12번 끌어다 놓기 귀찮으니까)
            for (int i = 1; i <= 12; i++)
            {
                flpDemo.Controls.Add(new Button
                {
                    Text = $"버튼 {i}",
                    Size = new Size(i % 3 == 0 ? 140 : 100, 40),   // 크기를 섞어서 흐름이 잘 보이게
                    BackColor = Color.White,
                });
            }
            cboDirection.SelectedIndex = 0;
        }

        private void chkWrap_CheckedChanged(object? sender, EventArgs e)
        {
            flpDemo.WrapContents = chkWrap.Checked;   // 끄면 한 줄로 쭉 → 스크롤
        }

        private void cboDirection_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // 콤보박스 글자 "TopDown" → FlowDirection.TopDown (enum으로 바꾸기)
            flpDemo.FlowDirection = Enum.Parse<FlowDirection>((string)cboDirection.SelectedItem!);
        }
    }
}
