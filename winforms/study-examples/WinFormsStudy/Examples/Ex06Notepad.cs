namespace WinFormsStudy.Examples
{
    // 06. 메뉴·대화상자: MenuStrip(단축키), StatusStrip, OpenFileDialog, SaveFileDialog, FontDialog, MessageBox
    //     + FormClosing에서 "저장할까요?" 묻고 닫기 취소하기
    // 디자이너에서 볼 것: 메뉴를 클릭하면 디자이너에서 바로 항목을 추가/수정할 수 있음
    //                     폼 아래 회색 칸 = 화면에 안 보이는 부품(대화상자 3개)
    public partial class Ex06Notepad : Form
    {
        string? _path;    // 지금 열려 있는 파일 경로 (null = 아직 저장 안 한 새 문서)
        bool _changed;    // 저장한 뒤로 고친 게 있는지

        public Ex06Notepad()
        {
            InitializeComponent();
            UpdateTitle();
        }

        private void txtBody_TextChanged(object? sender, EventArgs e)
        {
            _changed = true;
            lblCount.Text = $"{txtBody.TextLength:N0}자";
            UpdateTitle();
        }

        private void mnuNew_Click(object? sender, EventArgs e)
        {
            if (!AskSaveIfChanged()) return;
            txtBody.Clear();
            _path = null;
            _changed = false;
            lblStatus.Text = "새 문서";
            UpdateTitle();
        }

        private void mnuOpen_Click(object? sender, EventArgs e)
        {
            if (!AskSaveIfChanged()) return;
            if (openFileDialog1.ShowDialog(this) != DialogResult.OK) return;   // 취소 누르면 그만

            try
            {
                txtBody.Text = File.ReadAllText(openFileDialog1.FileName);
                _path = openFileDialog1.FileName;
                _changed = false;
                lblStatus.Text = $"열었음: {_path}";
                UpdateTitle();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"파일을 열 수 없어요.\n{ex.Message}", "열기 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuSave_Click(object? sender, EventArgs e) => Save();

        private void mnuSaveAs_Click(object? sender, EventArgs e) => SaveAs();

        private void mnuExit_Click(object? sender, EventArgs e) => Close();   // FormClosing이 저장 여부를 물어봄

        private void mnuFont_Click(object? sender, EventArgs e)
        {
            fontDialog1.Font = txtBody.Font;   // 지금 글꼴을 미리 선택해 두기
            if (fontDialog1.ShowDialog(this) == DialogResult.OK)
                txtBody.Font = fontDialog1.Font;
        }

        // CheckOnClick = True라서 누를 때마다 Checked가 저절로 바뀜
        private void mnuWordWrap_CheckedChanged(object? sender, EventArgs e)
        {
            txtBody.WordWrap = mnuWordWrap.Checked;
            txtBody.ScrollBars = mnuWordWrap.Checked ? ScrollBars.Vertical : ScrollBars.Both;
        }

        // 창 닫기 직전 (X 버튼, Alt+F4, Close() 전부)
        private void Ex06Notepad_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!AskSaveIfChanged()) e.Cancel = true;   // 취소 → 창 안 닫힘
        }

        // 고친 게 있으면 저장할지 묻기. false = 사용자가 취소함 (하던 일 멈추기)
        bool AskSaveIfChanged()
        {
            if (!_changed) return true;
            var answer = MessageBox.Show(this, "바뀐 내용을 저장할까요?", "미니 메모장",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer switch
            {
                DialogResult.Yes => Save(),
                DialogResult.No => true,
                _ => false,
            };
        }

        bool Save() => _path == null ? SaveAs() : WriteTo(_path);

        bool SaveAs()
        {
            saveFileDialog1.FileName = _path == null ? "제목 없음.txt" : Path.GetFileName(_path);
            return saveFileDialog1.ShowDialog(this) == DialogResult.OK && WriteTo(saveFileDialog1.FileName);
        }

        bool WriteTo(string path)
        {
            try
            {
                File.WriteAllText(path, txtBody.Text);
                _path = path;
                _changed = false;
                lblStatus.Text = $"저장함: {path}  ({DateTime.Now:HH:mm:ss})";
                UpdateTitle();
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // 제목: "메모.txt* - 06 미니 메모장"  (* = 저장 안 한 변경 있음)
        void UpdateTitle()
        {
            string name = _path == null ? "제목 없음" : Path.GetFileName(_path);
            Text = $"{name}{(_changed ? "*" : "")} - 06 미니 메모장";
        }
    }
}
