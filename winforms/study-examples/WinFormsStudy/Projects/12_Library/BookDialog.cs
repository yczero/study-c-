namespace WinFormsStudy.Projects
{
    // 새 책 등록 창. 제목과 저자가 비어 있으면 ErrorProvider로 빨간 느낌표를 띄우고 창을 안 닫는다.
    public partial class BookDialog : Form
    {
        public BookDialog()
        {
            InitializeComponent();
            cboCategory.Items.AddRange(LibraryService.Categories);
            cboCategory.SelectedIndex = 0;
        }

        // 번호(Id)는 목록을 아는 LibraryForm이 정한다
        public Book Result => new()
        {
            Title = txtTitle.Text.Trim(),
            Author = txtAuthor.Text.Trim(),
            Category = cboCategory.Text,
        };

        private void btnOk_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool ok = true;
            if (txtTitle.Text.Trim().Length == 0) { errorProvider1.SetError(txtTitle, "제목을 입력하세요"); ok = false; }
            if (txtAuthor.Text.Trim().Length == 0) { errorProvider1.SetError(txtAuthor, "저자를 입력하세요"); ok = false; }
            if (ok) DialogResult = DialogResult.OK;
        }
    }
}
