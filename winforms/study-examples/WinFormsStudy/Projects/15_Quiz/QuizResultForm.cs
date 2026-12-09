using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 결과 화면
    //
    //   위: 점수, 걸린 시간
    //   왼쪽: 유형별 정답률 막대 차트 — 차트 컨트롤 없이 Paint 이벤트에서 Graphics로 직접 그림
    //   오른쪽: 문제별 ○/× 목록(ListView) → 고르면 아래에 내 답 · 정답 · 해설
    //   아래: [틀린 문제 다시 풀기] → DialogResult.Retry로 닫음 → 시작 화면이 틀린 문제로 다시 시험
    public partial class QuizResultForm : Form
    {
        readonly ExamResult _result;
        readonly List<(string Name, int Correct, int Total)> _byType;

        // "틀린 문제 다시 풀기"를 눌렀을 때 시작 화면이 가져갈 문제들
        public List<Question> WrongQuestions { get; }

        public QuizResultForm(ExamResult result)
        {
            InitializeComponent();
            _result = result;

            var indexes = Enumerable.Range(0, result.Questions.Count).ToList();
            WrongQuestions = indexes.Where(i => !result.IsCorrect(i)).Select(i => result.Questions[i]).ToList();

            // 유형별로 묶어서 (이름, 맞은 수, 전체 수) 만들기 → 차트가 씀
            _byType = indexes.GroupBy(i => result.Questions[i].Type)
                             .OrderBy(g => g.Key)
                             .Select(g => (QuizService.TypeName(g.Key), g.Count(result.IsCorrect), g.Count()))
                             .ToList();

            int score = result.Questions.Count == 0 ? 0 : result.Correct * 100 / result.Questions.Count;
            lblScore.Text = $"{score}점";
            lblScore.ForeColor = score >= 80 ? Color.FromArgb(40, 150, 90) : score >= 50 ? Color.FromArgb(220, 140, 30) : Color.FromArgb(210, 70, 70);
            lblDetail.Text = $"{result.Name}  ·  {result.Subject}  ·  {result.Correct} / {result.Questions.Count} 맞음  ·  걸린 시간 {(int)result.Elapsed.TotalMinutes}분 {result.Elapsed.Seconds}초";
            btnRetryWrong.Enabled = WrongQuestions.Count > 0;

            ShowReview();
        }

        // 문제별 목록 채우기 (틀린 문제만 보기 체크박스가 바뀔 때도)
        void ShowReview()
        {
            lvReview.BeginUpdate();
            lvReview.Items.Clear();
            for (int i = 0; i < _result.Questions.Count; i++)
            {
                bool ok = _result.IsCorrect(i);
                if (chkWrongOnly.Checked && ok) continue;

                var item = new ListViewItem((i + 1).ToString()) { Tag = i };   // Tag = 문제 번호(0부터)
                item.SubItems.Add(ok ? "○" : "×");
                item.SubItems.Add(_result.Questions[i].Text);
                item.ForeColor = ok ? Color.Black : Color.FromArgb(200, 50, 50);
                lvReview.Items.Add(item);
            }
            lvReview.EndUpdate();
            if (lvReview.Items.Count > 0) lvReview.Items[0].Selected = true;
            else txtReview.Text = "틀린 문제가 없어요! 🎉";
        }

        private void chkWrongOnly_CheckedChanged(object? sender, EventArgs e) => ShowReview();

        private void lvReview_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvReview.SelectedItems.Count == 0) return;
            int i = (int)lvReview.SelectedItems[0].Tag!;
            Question q = _result.Questions[i];
            List<string> given = _result.Given[i];

            string nl = Environment.NewLine;   // TextBox 줄바꿈은 "\r\n"이어야 함
            txtReview.Text =
                $"[{i + 1}번 · {q.TypeText}] {q.Text}{nl}{nl}" +
                $"내 답:  {(given.Count == 0 ? "(안 풂)" : string.Join(", ", given))}{nl}" +
                $"정답:   {q.AnswerText}{nl}{nl}" +
                (q.Explain == "" ? "" : $"해설:  {q.Explain}");
        }

        // 유형별 정답률 막대 그리기
        private void picChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var titleFont = new Font(Font, FontStyle.Bold);
            g.DrawString("유형별 정답률", titleFont, Brushes.Black, 12, 12);

            const int left = 120, barHeight = 24, gap = 48;
            int width = picChart.ClientSize.Width - left - 56;   // 막대 최대 길이 (오른쪽에 % 글자 자리)
            int y = 52;
            foreach (var (name, correct, total) in _byType)
            {
                float rate = total == 0 ? 0 : (float)correct / total;
                Color color = rate >= 0.8f ? Color.FromArgb(40, 150, 90) : rate >= 0.5f ? Color.FromArgb(230, 150, 40) : Color.FromArgb(210, 70, 70);

                g.DrawString(name, Font, Brushes.Black, 12, y + 2);
                g.DrawString($"{correct}/{total}", Font, Brushes.Gray, 12, y + 22);
                g.FillRectangle(Brushes.Gainsboro, left, y, width, barHeight);                 // 배경 (100%)
                using (var brush = new SolidBrush(color))
                    g.FillRectangle(brush, left, y, width * rate, barHeight);                 // 정답률만큼
                g.DrawString($"{rate:P0}", Font, Brushes.Black, left + width + 6, y + 2);
                y += barHeight + gap;
            }
        }

        // 창 크기가 바뀌면 다시 그리기 (막대 길이가 창 너비에 맞춰짐)
        private void picChart_Resize(object? sender, EventArgs e) => picChart.Invalidate();

        private void btnRetryWrong_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Retry;
    }
}
