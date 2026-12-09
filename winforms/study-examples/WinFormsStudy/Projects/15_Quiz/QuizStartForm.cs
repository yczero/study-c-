using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 15. 미니 프로젝트: 시험 문제 프로그램 — 시작 화면
    //
    //   [이름 · 과목 · 문제 수 · 제한 시간]  →  [시험 시작]  →  QuizExamForm (문제 풀기)
    //                                                     →  QuizResultForm (점수, 차트, 해설)
    //                                                     →  "틀린 문제 다시 풀기"를 누르면 틀린 것만으로 다시 시험
    //   [문제 은행 관리]  →  QuestionBankForm (문제 추가·수정·삭제)
    //   아래 표: 최근 기록 (quiz-history.json)
    //
    // 채점, 문제 뽑기, 검사, 저장은 QuizModels.cs의 QuizService가 맡는다.
    public partial class QuizStartForm : Form
    {
        static readonly string DefaultFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy");

        // cboTime의 항목 순서와 같은 순서 (0 = 제한 없음)
        static readonly int[] TimeMinutes = [0, 1, 3, 5, 10];

        readonly string _bankFile;
        readonly string _historyFile;
        List<Question> _bank = [];
        List<ExamRecord> _history = [];

        public QuizStartForm() : this(DefaultFolder) { }

        public QuizStartForm(string dataFolder)
        {
            InitializeComponent();
            _bankFile = Path.Combine(dataFolder, "quiz-bank.json");
            _historyFile = Path.Combine(dataFolder, "quiz-history.json");
            dgvHistory.AutoGenerateColumns = false;
            cboTime.SelectedIndex = 3;   // 5분

            try
            {
                _bank = QuizService.Load(_bankFile, QuizService.SampleBank);
                _history = QuizService.Load<ExamRecord>(_historyFile, () => []);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장된 파일을 읽지 못했어요. 예시 문제로 시작해요.\n{ex.Message}", "불러오기 실패");
                _bank = QuizService.SampleBank();
            }
            FillSubjects();
            ShowHistory();
        }

        // 과목 콤보박스 채우기 (문제 은행을 고친 뒤에도 다시 부름)
        void FillSubjects()
        {
            string keep = cboSubject.Text;
            cboSubject.Items.Clear();
            cboSubject.Items.Add(QuizService.AllSubjects);
            cboSubject.Items.AddRange([.. QuizService.Subjects(_bank)]);
            int index = cboSubject.Items.IndexOf(keep);
            cboSubject.SelectedIndex = index >= 0 ? index : 0;
        }

        // 과목을 바꾸면 그 과목 문제 수에 맞춰 "문제 수" 최대값을 바꿈
        private void cboSubject_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int available = _bank.Count(q => cboSubject.Text == QuizService.AllSubjects || q.Subject == cboSubject.Text);
            lblAvailable.Text = $"(문제 {available}개 있음)";
            nudCount.Maximum = Math.Max(1, available);
            btnStart.Enabled = available > 0;
        }

        void ShowHistory() =>
            dgvHistory.DataSource = _history.OrderByDescending(r => r.At).Take(30).ToList();

        private void btnStart_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider1.SetError(txtName, "이름을 입력하세요.");
                txtName.Focus();
                return;
            }
            errorProvider1.SetError(txtName, "");

            var questions = QuizService.Pick(_bank, cboSubject.Text, (int)nudCount.Value, chkShuffle.Checked, Random.Shared);
            RunExam(questions);
        }

        // 시험 → 결과. 결과 화면에서 "틀린 문제 다시 풀기"를 누르면 틀린 문제로 한 번 더
        void RunExam(List<Question> questions)
        {
            while (questions.Count > 0)
            {
                ExamResult result;
                using (var exam = new QuizExamForm(txtName.Text.Trim(), cboSubject.Text, questions, TimeMinutes[cboTime.SelectedIndex]))
                {
                    if (exam.ShowDialog(this) != DialogResult.OK || exam.Result is null) return;   // 중간에 그만둠
                    result = exam.Result;
                }

                _history.Add(result.ToRecord(DateTime.Now));
                SaveHistory();
                ShowHistory();

                using var resultForm = new QuizResultForm(result);
                if (resultForm.ShowDialog(this) != DialogResult.Retry) return;
                questions = resultForm.WrongQuestions;
            }
        }

        void SaveHistory()
        {
            try { QuizService.Save(_historyFile, _history); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"기록을 저장하지 못했어요.\n{ex.Message}", "저장 실패");
            }
        }

        private void btnBank_Click(object? sender, EventArgs e)
        {
            // 같은 목록(_bank)을 넘겨서 문제 은행 창이 고치면 여기에도 바로 반영됨
            using var bank = new QuestionBankForm(_bank, _bankFile);
            bank.ShowDialog(this);
            FillSubjects();
        }
    }
}
