using System.Media;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 22. 미니 프로젝트: 뽀모도로 타이머
    //
    //   toolStrip1 : 설정 · 항상 위
    //   pnlTimer   : 모드 표시(lblMode) · 원형 진행 링(ringView) · 시작/일시정지 · 처음부터 · 건너뛰기
    //                · 지금 하는 일(txtTask) · 이번 묶음 진행(lblCycle) · 다음 모드(lblNext)
    //   pnlStats   : 오늘 합계(lblToday) · 오늘 기록(lvHistory) · 최근 7일 막대(weekChart)
    //   notifyIcon1: 트레이 아이콘. 남은 분을 숫자로 그린 아이콘을 코드로 만든다 (MakeTrayIcon).
    //
    // 시간 계산과 모드 넘기기는 PomodoroEngine(PomodoroModels.cs)이 하고, 이 파일은 보여 주기와 알림만 한다.
    public partial class PomodoroForm : Form
    {
        static readonly Color FocusColor = Color.FromArgb(231, 76, 60);
        static readonly Color ShortBreakColor = Color.FromArgb(39, 174, 96);
        static readonly Color LongBreakColor = Color.FromArgb(41, 128, 185);

        readonly string _file;
        PomodoroData _data = new();
        readonly PomodoroEngine _engine;
        Icon? _trayIcon;          // 지금 트레이에 걸린 아이콘 (바꿀 때 전 것을 Dispose)
        string _trayKey = "";     // 아이콘을 마지막으로 만든 상태. 같으면 다시 안 만듦
        bool _trayTipShown;       // "트레이로 숨겼어요" 풍선은 한 번만
        DateTime _shownDay = DateTime.Today;

        public PomodoroForm() : this(PomodoroStore.DefaultFile) { }

        public PomodoroForm(string file)
        {
            InitializeComponent();
            _file = file;

            try
            {
                _data = PomodoroStore.Load(_file);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"기록을 읽지 못했어요. 새로 시작해요.\n{ex.Message}", "불러오기 실패");
            }

            _engine = new PomodoroEngine(_data.Settings);
            btnTopMost.Checked = _data.Settings.TopMost;   // → btnTopMost_CheckedChanged → TopMost
            RefreshHistory();
            UpdateUi(DateTime.Now);
            timer1.Start();   // 0.25초마다. 숫자는 1초마다 바뀌지만 틱이 늦게 와도 금방 따라잡게 자주.
        }

        static string ModeName(PomodoroMode mode) => mode switch
        {
            PomodoroMode.Focus => "집중",
            PomodoroMode.ShortBreak => "짧은 휴식",
            _ => "긴 휴식",
        };

        static Color ModeColor(PomodoroMode mode) => mode switch
        {
            PomodoroMode.Focus => FocusColor,
            PomodoroMode.ShortBreak => ShortBreakColor,
            _ => LongBreakColor,
        };

        // 남은 시간 → "24:59". 올림을 해야 시작할 때 25:00, 끝나기 직전에 00:01로 보인다.
        static string FormatTime(TimeSpan t)
        {
            int seconds = (int)Math.Ceiling(t.TotalSeconds);
            return $"{seconds / 60:00}:{seconds % 60:00}";
        }

        // ---- 시간 흐름 ----

        private void timer1_Tick(object? sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            if (_engine.Tick(now) is PomodoroFinished finished) OnFinished(finished, now);
            if (_shownDay != DateTime.Today) RefreshHistory();   // 자정이 지나면 "오늘"을 새로
            UpdateUi(now);
        }

        void OnFinished(PomodoroFinished finished, DateTime now)
        {
            if (finished.Mode == PomodoroMode.Focus)
            {
                string task = txtTask.Text.Trim();
                _data.History.Add(new PomodoroSession(finished.StartedAt, now, task.Length > 0 ? task : "(할 일 안 적음)", _data.Settings.FocusMinutes));
                SaveData();
                RefreshHistory();
            }

            if (_data.Settings.PlaySound) SystemSounds.Asterisk.Play();   // 윈도우 알림 소리

            string next = $"{ModeName(_engine.Mode)} {(int)_engine.Total.TotalMinutes}분";
            string message = finished.Mode == PomodoroMode.Focus ? $"집중 끝! 이제 {next}" : $"휴식 끝! 이제 {next}";
            notifyIcon1.ShowBalloonTip(4000, "뽀모도로", message, ToolTipIcon.Info);   // 창을 숨겨도 보이게 트레이 풍선
            lblStatus.Text = message;

            if (_data.Settings.AutoStartNext) _engine.Start(now);
        }

        void UpdateUi(DateTime now)
        {
            TimeSpan remaining = _engine.Remaining(now);
            string time = FormatTime(remaining);
            Color color = ModeColor(_engine.Mode);
            string mode = ModeName(_engine.Mode);

            ringView.Progress = _engine.Progress(now);
            ringView.RingColor = color;
            ringView.CenterText = time;
            ringView.SubText = _engine.Running ? mode : _engine.IsFresh ? "시작을 눌러요" : "일시정지";

            lblMode.Text = mode;
            lblMode.BackColor = color;
            btnStart.Text = _engine.Running ? "⏸ 일시정지" : _engine.IsFresh ? "▶ 시작" : "▶ 계속";
            btnStart.BackColor = color;

            // ●●○○  이번 묶음 2/4
            int done = _engine.FocusDoneInCycle, total = _engine.CycleLength;
            string dots = string.Concat(Enumerable.Range(0, total).Select(i => i < done ? "●" : "○"));
            lblCycle.Text = $"{dots}   이번 묶음 {done}/{total}";
            lblNext.Text = _engine.Mode != PomodoroMode.Focus ? $"다음: 집중 {_data.Settings.FocusMinutes}분"
                : done + 1 >= total ? $"다음: 긴 휴식 {_data.Settings.LongBreakMinutes}분"
                : $"다음: 짧은 휴식 {_data.Settings.ShortBreakMinutes}분";

            string title = _engine.Running ? $"{time} {mode} - 22 뽀모도로" : "22 뽀모도로 타이머";
            if (Text != title) Text = title;   // 작업 표시줄에서도 남은 시간이 보이게

            UpdateTray(remaining, time, mode, color);
        }

        // ---- 트레이 ----

        void UpdateTray(TimeSpan remaining, string time, string mode, Color color)
        {
            int minutes = (int)Math.Ceiling(remaining.TotalMinutes);
            string key = $"{_engine.Mode}/{minutes}/{_engine.Running}";
            if (key != _trayKey)   // 분이 바뀌거나 모드 · 상태가 바뀔 때만 아이콘을 새로 만든다
            {
                _trayKey = key;
                Icon? old = _trayIcon;
                _trayIcon = MakeTrayIcon(minutes, _engine.Running ? color : Color.Gray);
                notifyIcon1.Icon = _trayIcon;
                old?.Dispose();
            }
            notifyIcon1.Text = _engine.Running ? $"{mode} {time} 남음" : $"{mode} 멈춤 ({time})";   // 마우스를 올리면 보이는 글자 (63자까지)
            mnuTrayToggle.Text = _engine.Running ? "⏸ 일시정지" : "▶ 시작";
        }

        // GetHicon으로 만든 아이콘 핸들은 .NET이 정리해 주지 않아서 직접 지워야 한다 (윈도우 API 부르기)
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool DestroyIcon(IntPtr hIcon);

        // 색 동그라미 + 남은 분 숫자를 그린 32×32 아이콘
        static Icon MakeTrayIcon(int minutes, Color color)
        {
            using var bitmap = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using var brush = new SolidBrush(color);
                g.FillEllipse(brush, 1, 1, 30, 30);

                string text = Math.Min(minutes, 99).ToString();
                using var font = new Font("Segoe UI", text.Length > 1 ? 16f : 19f, FontStyle.Bold, GraphicsUnit.Pixel);
                using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(text, font, Brushes.White, new RectangleF(0, 1, 32, 32), center);
            }

            IntPtr handle = bitmap.GetHicon();
            try
            {
                using var temp = Icon.FromHandle(handle);
                return (Icon)temp.Clone();   // 복사본은 자기 핸들을 따로 가져서, 원래 핸들을 지워도 괜찮다
            }
            finally
            {
                DestroyIcon(handle);
            }
        }

        // 최소화하면 작업 표시줄에서 빼고 트레이에만 (설정에서 끌 수 있음)
        private void PomodoroForm_Resize(object? sender, EventArgs e)
        {
            if (WindowState != FormWindowState.Minimized || !_data.Settings.MinimizeToTray) return;
            Hide();
            if (!_trayTipShown)
            {
                notifyIcon1.ShowBalloonTip(3000, "뽀모도로", "트레이에서 계속 돌아가요. 아이콘을 두 번 누르면 다시 열려요.", ToolTipIcon.None);
                _trayTipShown = true;
            }
        }

        void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void notifyIcon1_DoubleClick(object? sender, EventArgs e) => RestoreFromTray();
        private void mnuTrayOpen_Click(object? sender, EventArgs e) => RestoreFromTray();
        private void mnuTrayToggle_Click(object? sender, EventArgs e) => ToggleStartPause();
        private void mnuTrayExit_Click(object? sender, EventArgs e) => Close();

        // ---- 버튼 ----

        void ToggleStartPause()
        {
            DateTime now = DateTime.Now;
            if (_engine.Running)
            {
                _engine.Pause(now);
                lblStatus.Text = "일시정지. 다시 누르면 이어서 해요.";
            }
            else
            {
                _engine.Start(now);
                lblStatus.Text = $"{ModeName(_engine.Mode)} 시작!";
            }
            UpdateUi(now);
        }

        private void btnStart_Click(object? sender, EventArgs e) => ToggleStartPause();

        private void btnReset_Click(object? sender, EventArgs e)
        {
            _engine.Reset();
            lblStatus.Text = "처음부터 다시.";
            UpdateUi(DateTime.Now);
        }

        private void btnSkip_Click(object? sender, EventArgs e)
        {
            bool wasFocus = _engine.Mode == PomodoroMode.Focus;
            _engine.Skip();
            lblStatus.Text = wasFocus ? "집중을 건너뛰었어요. 기록에는 안 남아요." : "휴식을 건너뛰었어요.";
            UpdateUi(DateTime.Now);
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var dialog = new PomodoroSettingsDialog(_data.Settings);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            dialog.Result.TopMost = _data.Settings.TopMost;   // 항상 위는 도구 막대에서 따로 정함
            _data.Settings = dialog.Result;
            _engine.ApplySettings(_data.Settings);
            SaveData();
            lblStatus.Text = _engine.IsFresh ? "설정을 바꿨어요." : "설정을 바꿨어요. 지금 것은 그대로, 다음부터 새 시간으로 해요.";
            UpdateUi(DateTime.Now);
        }

        private void btnTopMost_CheckedChanged(object? sender, EventArgs e)
        {
            TopMost = btnTopMost.Checked;   // 다른 창 위에 늘 떠 있기
            if (_data.Settings.TopMost == TopMost) return;
            _data.Settings.TopMost = TopMost;
            SaveData();
        }

        // 스페이스 = 시작/일시정지. 할 일 칸에 글자를 치는 중이면 스페이스는 띄어쓰기로.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space && !txtTask.Focused)
            {
                ToggleStartPause();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---- 기록 ----

        void RefreshHistory()
        {
            _shownDay = DateTime.Today;
            var today = _data.History.Where(s => s.Start.Date == _shownDay).OrderByDescending(s => s.Start).ToList();

            lvHistory.BeginUpdate();   // 다 넣을 때까지 다시 그리지 않기
            lvHistory.Items.Clear();
            foreach (var s in today)
            {
                var item = new ListViewItem(s.Start.ToString("HH:mm")) { Tag = s };
                item.SubItems.Add(s.End.ToString("HH:mm"));
                item.SubItems.Add(s.Task);
                item.SubItems.Add(s.Minutes.ToString());
                lvHistory.Items.Add(item);
            }
            lvHistory.EndUpdate();

            int minutes = today.Sum(s => s.Minutes);
            lblToday.Text = $"집중 {PomodoroStore.FormatMinutes(minutes)} · {today.Count}번";
            weekChart.SetData(PomodoroStore.LastWeek(_data.History, _shownDay));
        }

        // 잘못 남은 기록은 골라서 Delete
        private void lvHistory_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || lvHistory.SelectedItems.Count == 0) return;
            foreach (ListViewItem item in lvHistory.SelectedItems)
                if (item.Tag is PomodoroSession s) _data.History.Remove(s);
            SaveData();
            RefreshHistory();
            lblStatus.Text = "고른 기록을 지웠어요.";
        }

        void SaveData()
        {
            try
            {
                PomodoroStore.Save(_file, _data);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                lblStatus.Text = $"저장하지 못했어요: {ex.Message}";
            }
        }

        // 트레이 아이콘을 안 숨기면 프로그램이 끝나도 마우스를 올릴 때까지 아이콘이 남아 있다
        private void PomodoroForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            timer1.Stop();
            notifyIcon1.Visible = false;
            _trayIcon?.Dispose();
            SaveData();
        }
    }
}
