using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 12. 미니 프로젝트: 도서 대여 관리
    //
    //   [검색창 · 분류 · 대여 가능만]  →  조건이 바뀔 때마다 표를 다시 거르기 (Filter_Changed → ShowBooks)
    //   [대여]  →  회원 입력 창(BorrowDialog) → 대여 처리 → 저장 (btnBorrow_Click)
    //   [반납]  →  연체료 계산 → 확인 → 반납 처리 → 저장 (btnReturn_Click)
    //   [+ 책 등록] / [책 삭제]  →  BookDialog / 확인 창
    //   연체된 줄은 빨간색 (dgvBooks_CellFormatting)
    //
    // 규칙(대여 14일, 연체료 하루 100원)과 검색·저장은 LibraryModels.cs의 LibraryService가 맡는다.
    public partial class LibraryForm : Form
    {
        static readonly string DefaultFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "library.json");

        readonly string _dataFile;
        List<Book> _books = [];

        public LibraryForm() : this(DefaultFile) { }

        public LibraryForm(string dataFile)
        {
            InitializeComponent();
            _dataFile = dataFile;
            dgvBooks.AutoGenerateColumns = false;   // 디자이너에서 만든 칸만 사용

            cboCategory.Items.Add("전체");
            cboCategory.Items.AddRange(LibraryService.Categories);
            cboCategory.SelectedIndex = 0;

            try
            {
                _books = LibraryService.Load(_dataFile);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"도서 파일을 읽지 못했어요. 예시 책으로 시작해요.\n{ex.Message}", "불러오기 실패");
                _books = LibraryService.SampleBooks(DateTime.Today);
            }
            ShowBooks();
        }

        // 표에서 지금 고른 줄의 책 (줄마다 연결된 원본 객체 = DataBoundItem)
        Book? SelectedBook => dgvBooks.CurrentRow?.DataBoundItem as Book;

        // 검색창, 분류 콤보박스, 체크박스 3개가 같이 쓰는 이벤트
        private void Filter_Changed(object? sender, EventArgs e) => ShowBooks();

        void ShowBooks()
        {
            int? keepId = SelectedBook?.Id;   // 다시 그린 뒤에도 같은 책을 선택해 두려고

            var found = LibraryService.Search(_books, txtSearch.Text, cboCategory.Text, chkAvailableOnly.Checked).ToList();
            bindingSource1.DataSource = found;

            int index = found.FindIndex(b => b.Id == keepId);
            if (index >= 0) bindingSource1.Position = index;

            int borrowed = _books.Count(b => b.IsBorrowed);
            int overdue = _books.Count(b => LibraryService.OverdueDays(b, DateTime.Today) > 0);
            lblCount.Text = $"전체 {_books.Count}권 · 검색 결과 {found.Count}권 · 대여 중 {borrowed}권";
            lblOverdue.Text = overdue > 0 ? $"연체 {overdue}권" : "";
            UpdateButtons();
        }

        // 선택한 책 상태에 맞게 버튼 켜고 끄기
        void UpdateButtons()
        {
            var book = SelectedBook;
            btnBorrow.Enabled = book is { IsBorrowed: false };
            btnReturn.Enabled = book is { IsBorrowed: true };
            btnDeleteBook.Enabled = book is { IsBorrowed: false };
        }

        // 고른 줄이 바뀐 "뒤"에 불림 (SelectionChanged는 CurrentRow가 바뀌기 전에 올 때가 있어서 이걸 씀)
        private void dgvBooks_CurrentCellChanged(object? sender, EventArgs e) => UpdateButtons();

        // 칸을 그리기 직전에 불림 → 여기서 색을 바꾸면 그 칸만 색이 바뀜
        private void dgvBooks_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBooks.Rows[e.RowIndex].DataBoundItem is not Book book || e.CellStyle == null) return;

            if (LibraryService.OverdueDays(book, DateTime.Today) > 0)
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.DarkRed;
                e.CellStyle.SelectionBackColor = Color.Firebrick;   // 골랐을 때도 빨간 계열로
            }
            else if (book.IsBorrowed)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 248, 225);
            }
        }

        private void btnBorrow_Click(object? sender, EventArgs e)
        {
            if (SelectedBook is not { IsBorrowed: false } book) return;

            // 예전에 빌린 사람 이름을 자동완성 후보로 넘김
            var members = _books.Select(b => b.Borrower).OfType<string>().Distinct().Order().ToArray();
            using var dialog = new BorrowDialog(book, members);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            LibraryService.Borrow(book, dialog.MemberName, DateTime.Today);
            SaveAndShow($"'{book.Title}' 대여 완료 — {book.DueOn:M월 d일}까지 반납");
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (SelectedBook is not { IsBorrowed: true } book) return;

            int late = LibraryService.OverdueDays(book, DateTime.Today);
            string message = late > 0
                ? $"'{book.Title}'\n{late}일 연체 · 연체료 {late * LibraryService.FeePerDay:N0}원\n\n반납할까요?"
                : $"'{book.Title}'\n{book.Borrower}님이 빌린 책을 반납할까요?";
            if (MessageBox.Show(this, message, "반납", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int fee = LibraryService.Return(book, DateTime.Today);
            SaveAndShow(fee > 0 ? $"반납 완료 · 연체료 {fee:N0}원" : "반납 완료");
        }

        private void btnAddBook_Click(object? sender, EventArgs e)
        {
            using var dialog = new BookDialog();
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            var book = dialog.Result;
            book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;   // 번호는 가장 큰 번호 + 1
            _books.Add(book);
            SaveAndShow($"'{book.Title}' 등록 완료 (번호 {book.Id})");
        }

        private void btnDeleteBook_Click(object? sender, EventArgs e)
        {
            if (SelectedBook is not { IsBorrowed: false } book) return;
            if (MessageBox.Show(this, $"'{book.Title}'을(를) 목록에서 지울까요?", "책 삭제",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            _books.Remove(book);
            SaveAndShow($"'{book.Title}' 삭제 완료");
        }

        // 바뀔 때마다 바로 저장 (닫을 때 물어보는 방식은 06 메모장, 08 주소록 참고)
        void SaveAndShow(string status)
        {
            try
            {
                LibraryService.Save(_dataFile, _books);
                lblStatus.Text = status;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ShowBooks();
        }
    }
}
