using System.Diagnostics;

namespace WinFormsStudy.Projects
{
    // 시험 화면
    //
    //   위: 번호 버튼 (코드로 만듦. 흰색 = 안 풂, 파랑 = 풂, 노랑 = 나중에 보기, 굵은 테두리 = 지금 문제)
    //   가운데: 문제 글 + 문제 유형에 맞는 UserControl (QuestionView.Create가 골라서 만들어 줌)
    //   아래: 이전 · 다음 · 나중에 보기 · 제출
    //   오른쪽 위: 남은 시간 (Timer가 1초마다 갱신, 0이 되면 자동 제출)
    public partial class QuizExamForm : Form
    {
        static readonly Color Answered = Color.FromArgb(52, 120, 200);
        static readonly Color Marked = Color.FromArgb(255, 214, 90);

        readonly List<Question> _questions;
        readonly List<string>[] _given;     // 문제마다 고른 답
        readonly bool[] _marked;            // 문제마다 "나중에 보기" 표시
        readonly Button[] _numberButtons;
        readonly TimeSpan _limit;           // TimeSpan.Zero = 제한 없음
        readonly Stopwatch _watch = new();
        readonly string _name;
        readonly string _subject;

        QuestionView? _view;                // 지금 패널에 들어 있는 문제 컨트롤
        int _current = -1;
        bool _submitted;

        // 제출하면 채워짐 (시작 화면이 읽어 감)
        public ExamResult? Result { get; private set; }

        public QuizExamForm(string name, string subject, List<Question> questions, int limitMinutes)
        {
            InitializeComponent();
            _name = name;
            _subject = subject;
            _questions = questions;
            _given = [.. questions.Select(_ => new List<string>())];
            _marked = new bool[questions.Count];
            _limit = TimeSpan.FromMinutes(limitMinutes);

            lblInfo.Text = $"{name}  ·  {subject}  ·  {questions.Count}문제";

            // 번호 버튼은 문제 수만큼 코드로 만든다 (디자이너에서는 몇 개일지 모르니까)
            _numberButtons = new Button[questions.Count];
            for (int i = 0; i < questions.Count; i++)
            {
                var button = new Button
                {
                    Text = (i + 1).ToString(),
                    Tag = i,                          // 몇 번 문제인지 붙여 둠
                    Size = new Size(38, 34),
                    Margin = new Padding(3),
                    FlatStyle = FlatStyle.Flat,
                    TabStop = false,
                };
                button.Click += Number_Click;
                _numberButtons[i] = button;
                flpNumbers.Controls.Add(button);
            }

            ShowQuestion(0);
            _watch.Start();
            timer1.Start();
            UpdateTimer();
        }

        void ShowQuestion(int index)
        {
            SaveCurrentAnswer();
            _current = index;
            Question q = _questions[index];

            lblQuestionNo.Text = $"문제 {index + 1} / {_questions.Count}   ·   {QuizService.TypeName(q.Type)}";
            lblQuestionText.Text = q.Text;

            // 전 문제 컨트롤을 치우고(Dispose하면 패널에서도 빠짐) 새 컨트롤을 넣는다
            _view?.Dispose();
            _view = QuestionView.Create(q);
            _view.Dock = DockStyle.Fill;
            _view.Answer = _given[index];                  // 전에 골라 둔 답 되살리기
            _view.AnswerChanged += View_AnswerChanged;     // 되살린 "다음에" 연결 (되살릴 때는 알림이 필요 없어서)
            pnlAnswer.Controls.Add(_view);

            chkMark.Checked = _marked[index];
            btnPrev.Enabled = index > 0;
            btnNext.Enabled = index < _questions.Count - 1;
            PaintNumbers();
        }

        void SaveCurrentAnswer()
        {
            if (_view is not null && _current >= 0) _given[_current] = _view.Answer;
        }

        // UserControl이 보낸 "답이 바뀌었어요" 알림 (QuestionView.AnswerChanged)
        private void View_AnswerChanged(object? sender, EventArgs e)
        {
            SaveCurrentAnswer();
            PaintNumbers();
        }

        // 번호 버튼 색 칠하기
        void PaintNumbers()
        {
            for (int i = 0; i < _numberButtons.Length; i++)
            {
                Button b = _numberButtons[i];
                bool answered = _given[i].Count > 0;
                b.BackColor = _marked[i] ? Marked : answered ? Answered : Color.White;
                b.ForeColor = answered && !_marked[i] ? Color.White : Color.Black;
                b.FlatAppearance.BorderSize = i == _current ? 3 : 1;
                b.FlatAppearance.BorderColor = i == _current ? Color.FromArgb(30, 40, 60) : Color.Silver;
            }
        }

        private void Number_Click(object? sender, EventArgs e) => ShowQuestion((int)((Button)sender!).Tag!);
        private void btnPrev_Click(object? sender, EventArgs e) => ShowQuestion(_current - 1);
        private void btnNext_Click(object? sender, EventArgs e) => ShowQuestion(_current + 1);

        private void chkMark_CheckedChanged(object? sender, EventArgs e)
        {
            _marked[_current] = chkMark.Checked;
            chkMark.Text = chkMark.Checked ? "★ 나중에 보기" : "☆ 나중에 보기";
            PaintNumbers();
        }

        private void timer1_Tick(object? sender, EventArgs e) => UpdateTimer();

        void UpdateTimer()
        {
            if (_limit == TimeSpan.Zero)
            {
                lblTimer.Text = $"⏱ {_watch.Elapsed:mm\\:ss}";   // 제한 없음: 걸린 시간을 셈
                return;
            }

            TimeSpan left = _limit - _watch.Elapsed;
            if (left <= TimeSpan.Zero)
            {
                lblTimer.Text = "⏱ 00:00";
                Submit(timeUp: true);
                return;
            }
            lblTimer.Text = $"⏱ {left:mm\\:ss}";
            lblTimer.ForeColor = left < TimeSpan.FromSeconds(30) ? Marked : Color.White;   // 30초 남으면 노란 글씨
        }

        private void btnSubmit_Click(object? sender, EventArgs e)
        {
            SaveCurrentAnswer();
            int empty = _given.Count(a => a.Count == 0);
            int marked = _marked.Count(m => m);
            if (empty > 0 || marked > 0)
            {
                string message = $"안 푼 문제 {empty}개, 나중에 보기 {marked}개가 있어요.\n그래도 제출할까요?";
                if (MessageBox.Show(this, message, "제출", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }
            Submit(timeUp: false);
        }

        void Submit(bool timeUp)
        {
            if (_submitted) return;
            timer1.Stop();   // 먼저 멈춤: 안내 창이 떠 있는 동안 Tick이 또 오지 않게
            _watch.Stop();
            SaveCurrentAnswer();
            if (timeUp) MessageBox.Show(this, "시간이 다 됐어요. 지금까지 고른 답으로 제출해요.", "시간 끝");

            Result = new ExamResult
            {
                Name = _name, Subject = _subject, Questions = _questions, Given = _given, Elapsed = _watch.Elapsed,
            };
            _submitted = true;
            DialogResult = DialogResult.OK;   // ShowDialog로 연 창은 DialogResult를 정하면 닫힘
        }

        // 제출 전에 X를 누르면 한 번 묻기
        private void QuizExamForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_submitted || e.CloseReason != CloseReason.UserClosing) return;
            if (MessageBox.Show(this, "시험을 그만둘까요? 기록이 남지 않아요.", "그만두기",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
