namespace WinFormsStudy.Projects
{
    // 대여할 회원 이름을 받는 창.
    // 디자이너에서 볼 것: cboMember의 AutoCompleteMode = SuggestAppend, AutoCompleteSource = ListItems
    //                     → 목록에 있는 이름을 앞 글자만 쳐도 자동완성 (없는 이름도 직접 입력 가능: DropDownStyle = DropDown)
    public partial class BorrowDialog : Form
    {
        public BorrowDialog()
        {
            InitializeComponent();
        }

        public BorrowDialog(Book book, string[] members) : this()
        {
            lblBook.Text = $"「{book.Title}」 {book.Author}";
            lblDueValue.Text = $"{DateTime.Today.AddDays(LibraryService.LoanDays):yyyy년 M월 d일 (ddd)}  ·  {LibraryService.LoanDays}일";
            cboMember.Items.AddRange(members);
        }

        public string MemberName => cboMember.Text.Trim();

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (MemberName.Length == 0)
            {
                errorProvider1.SetError(cboMember, "회원 이름을 입력하세요");
                cboMember.Focus();
                return;
            }
            DialogResult = DialogResult.OK;   // 이 줄에서 창이 닫힘
        }
    }
}
