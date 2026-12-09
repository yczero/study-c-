namespace WinFormsStudy.Projects
{
    // 문제 은행 관리
    //
    //   왼쪽 TreeView: "전체" 아래에 과목들 (괄호 안 = 문제 수). 고르면 오른쪽 표가 그 과목만 보여 줌
    //   오른쪽 DataGridView: 문제 목록. 더블클릭 = 수정
    //   아래: 추가 · 수정 · 삭제 → QuestionEditDialog → 바뀔 때마다 JSON 저장
    public partial class QuestionBankForm : Form
    {
        readonly List<Question> _bank;   // 시작 화면과 같은 목록 (여기서 고치면 시작 화면에도 반영됨)
        readonly string _file;

        public QuestionBankForm(List<Question> bank, string file)
        {
            InitializeComponent();
            _bank = bank;
            _file = file;
            dgvQuestions.AutoGenerateColumns = false;
            BuildTree(null);
        }

        // 트리에서 고른 과목 (null = 전체). 노드의 Tag에 과목 이름을 붙여 둠
        string? SelectedSubject => tvSubjects.SelectedNode?.Tag as string;

        Question? SelectedQuestion => dgvQuestions.CurrentRow?.DataBoundItem as Question;

        // 트리 다시 만들기. 고쳐도 같은 과목이 선택돼 있게 selectSubject를 받음
        void BuildTree(string? selectSubject)
        {
            tvSubjects.BeginUpdate();
            tvSubjects.Nodes.Clear();
            var root = tvSubjects.Nodes.Add($"전체 ({_bank.Count})");
            TreeNode select = root;
            foreach (string subject in QuizService.Subjects(_bank))
            {
                var node = root.Nodes.Add($"{subject} ({_bank.Count(q => q.Subject == subject)})");
                node.Tag = subject;
                if (subject == selectSubject) select = node;
            }
            root.Expand();
            tvSubjects.EndUpdate();
            tvSubjects.SelectedNode = select;   // → AfterSelect 이벤트 → ShowQuestions
        }

        private void tvSubjects_AfterSelect(object? sender, TreeViewEventArgs e) => ShowQuestions();

        void ShowQuestions()
        {
            string? subject = SelectedSubject;
            var list = _bank.Where(q => subject is null || q.Subject == subject).OrderBy(q => q.Id).ToList();
            dgvQuestions.DataSource = list;
            lblCount.Text = $"{(subject ?? "전체")}: {list.Count}문제";
            btnEdit.Enabled = btnDelete.Enabled = list.Count > 0;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using var dialog = new QuestionEditDialog(null, QuizService.Subjects(_bank), SelectedSubject);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Question q = dialog.Result!;
            q.Id = QuizService.NextId(_bank);
            _bank.Add(q);
            SaveAndShow(q.Subject, $"{q.Id}번 문제를 추가했어요.");
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (SelectedQuestion is not { } original) return;
            using var dialog = new QuestionEditDialog(original, QuizService.Subjects(_bank), null);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Question edited = dialog.Result!;
            edited.Id = original.Id;
            _bank[_bank.IndexOf(original)] = edited;   // 같은 자리에 바꿔 끼우기
            SaveAndShow(SelectedSubject, $"{edited.Id}번 문제를 고쳤어요.");
        }

        // 표에서 줄을 더블클릭 = 수정 (머리글 줄은 RowIndex가 -1)
        private void dgvQuestions_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (SelectedQuestion is not { } q) return;
            if (MessageBox.Show(this, $"{q.Id}번 문제를 지울까요?\n\n{q.Text}", "삭제",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            _bank.Remove(q);
            SaveAndShow(SelectedSubject, $"{q.Id}번 문제를 지웠어요.");
        }

        void SaveAndShow(string? subject, string message)
        {
            try
            {
                QuizService.Save(_file, _bank);
                lblStatus.Text = message;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패");
            }
            BuildTree(subject);
        }
    }
}
