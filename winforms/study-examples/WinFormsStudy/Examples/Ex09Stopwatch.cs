using System.Diagnostics;

namespace WinFormsStudy.Examples
{
    // 09. Timer: Interval(ms)마다 Tick 이벤트 → 화면 갱신
    // 시간 재기는 Stopwatch(정확한 시계)가 하고, Timer는 "30ms마다 화면 다시 쓰기"만 한다.
    // (Tick 횟수 × 30ms로 시간을 세면 Windows가 바쁠 때 Tick이 밀려서 시간이 틀어짐)
    // 디자이너에서 볼 것: 폼 아래 회색 칸의 timer1 → Interval = 30, Enabled = False
    public partial class Ex09Stopwatch : Form
    {
        readonly Stopwatch _watch = new();
        TimeSpan _lastLap;

        public Ex09Stopwatch()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            if (_watch.IsRunning)
            {
                _watch.Stop();
                timer1.Stop();
                btnStart.Text = "계속";
                btnStart.BackColor = Color.PaleGreen;
            }
            else
            {
                _watch.Start();
                timer1.Start();
                btnStart.Text = "정지";
                btnStart.BackColor = Color.LightSalmon;
            }
            btnLap.Enabled = _watch.IsRunning;
            timer1_Tick(null, EventArgs.Empty);   // 정지 순간의 정확한 시간으로 한 번 더 표시
        }

        private void timer1_Tick(object? sender, EventArgs e)
        {
            lblTime.Text = Format(_watch.Elapsed);
        }

        private void btnLap_Click(object? sender, EventArgs e)
        {
            TimeSpan now = _watch.Elapsed;
            int lapNo = lstLaps.Items.Count + 1;
            // 최신 랩이 맨 위로 오게 0번 자리에 넣기
            lstLaps.Items.Insert(0, $"랩 {lapNo,2}   {Format(now)}   (+{Format(now - _lastLap)})");
            _lastLap = now;
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            _watch.Reset();
            timer1.Stop();
            _lastLap = TimeSpan.Zero;
            lstLaps.Items.Clear();
            lblTime.Text = Format(TimeSpan.Zero);
            btnStart.Text = "시작";
            btnStart.BackColor = Color.PaleGreen;
            btnLap.Enabled = false;
        }

        // 01:23.45 (분:초.1/100초)
        static string Format(TimeSpan t) => $"{(int)t.TotalMinutes:00}:{t.Seconds:00}.{t.Milliseconds / 10:00}";
    }
}
