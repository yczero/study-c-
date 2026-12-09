using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 14. 미니 프로젝트: 일정 관리 + 알림
    //
    //   왼쪽 MonthCalendar  : 날짜 고르기. 일정 있는 날은 굵게 (BoldedDates)
    //   오른쪽 CheckedListBox: 그날 일정. 체크 = 완료 (clbSchedules_ItemCheck)
    //   추가 / 수정 / 삭제   : ScheduleDialog 창
    //   Timer (10초마다)     : 알릴 일정이 있으면 작업 표시줄 오른쪽 아래에 풍선 알림 (NotifyIcon)
    //   "최소화하면 트레이로" : 창을 숨기고 트레이 아이콘만 남김. 아이콘 더블클릭 = 다시 열기
    //   ToolTip             : 컨트롤에 마우스를 올리면 뜨는 설명
    public partial class PlannerForm : Form
    {
        static readonly string DefaultFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "planner.json");

        readonly string _dataFile;
        List<Schedule> _schedules = [];
        bool _filling;   // 목록을 채우는 중에는 ItemCheck를 무시하려고

        public PlannerForm() : this(DefaultFile) { }

        public PlannerForm(string dataFile)
        {
            InitializeComponent();
            _dataFile = dataFile;
            notifyIcon1.Icon = SystemIcons.Information;   // 트레이 아이콘 그림 (속성 창에서는 .ico 파일을 고름)

            try
            {
                _schedules = PlannerService.Load(_dataFile);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"일정 파일을 읽지 못했어요. 빈 일정으로 시작해요.\n{ex.Message}", "불러오기 실패");
            }

            ShowDay(DateTime.Today);
            timerAlarm.Start();
        }

        DateTime SelectedDay => calMonth.SelectionStart.Date;
        Schedule? SelectedSchedule => clbSchedules.SelectedItem as Schedule;

        // ── 화면 갱신 ─────────────────────────────────────────────

        void ShowDay(DateTime day)
        {
            lblDate.Text = day == DateTime.Today ? $"{day:M월 d일 (ddd)} · 오늘" : $"{day:M월 d일 (ddd)}";

            _filling = true;
            clbSchedules.Items.Clear();
            foreach (var s in PlannerService.ForDay(_schedules, day))
                clbSchedules.Items.Add(s, s.Done);   // 두 번째 값 = 체크 여부
            _filling = false;

            // 일정 있는 날짜를 달력에 굵게
            calMonth.BoldedDates = _schedules.Select(s => s.At.Date).Distinct().ToArray();

            UpdateMonthInfo();
            ShowDetail();
        }

        void UpdateMonthInfo()
        {
            var month = _schedules.Where(s => s.At.Year == SelectedDay.Year && s.At.Month == SelectedDay.Month).ToList();
            lblMonthInfo.Text = $"{SelectedDay:M월} 일정 {month.Count}개 · 남은 일 {month.Count(s => !s.Done)}개";
        }

        void ShowDetail()
        {
            var s = SelectedSchedule;
            txtMemo.Text = s == null ? ""
                : $"{s.At:yyyy-MM-dd HH:mm}  ·  알림: {PlannerService.RemindChoices.First(c => c.Minutes == s.RemindMinutes).Text}"
                  + (s.Memo.Length > 0 ? Environment.NewLine + s.Memo.ReplaceLineEndings(Environment.NewLine) : "");
            btnEdit.Enabled = btnDelete.Enabled = s != null;
        }

        private void calMonth_DateChanged(object? sender, DateRangeEventArgs e) => ShowDay(e.Start);

        private void clbSchedules_SelectedIndexChanged(object? sender, EventArgs e) => ShowDetail();

        // 체크가 바뀌기 "직전"에 불림 → e.NewValue가 바뀔 값
        private void clbSchedules_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (_filling) return;
            var s = (Schedule)clbSchedules.Items[e.Index];
            s.Done = e.NewValue == CheckState.Checked;
            Save();
            UpdateMonthInfo();   // 목록은 다시 안 그림 (ItemCheck 안에서 Items를 바꾸면 오류)
        }

        // ── 추가 / 수정 / 삭제 ────────────────────────────────────

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using var dialog = new ScheduleDialog(SelectedDay);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            var s = dialog.Result;
            _schedules.Add(s);
            Save();
            calMonth.SetDate(s.At.Date);   // 다른 날짜로 넣었으면 그날로 이동 (DateChanged → ShowDay)
            ShowDay(s.At.Date);
            clbSchedules.SelectedItem = s;
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (SelectedSchedule is not Schedule s) return;
            using var dialog = new ScheduleDialog(s);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            var edited = dialog.Result;
            if (edited.At != s.At || edited.RemindMinutes != s.RemindMinutes) s.Notified = false;   // 시간이 바뀌면 다시 알림
            s.At = edited.At;
            s.Title = edited.Title;
            s.Memo = edited.Memo;
            s.RemindMinutes = edited.RemindMinutes;
            Save();
            calMonth.SetDate(s.At.Date);
            ShowDay(s.At.Date);
            clbSchedules.SelectedItem = s;
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (SelectedSchedule is not Schedule s) return;
            if (MessageBox.Show(this, $"'{s.Title}' 일정을 지울까요?", "삭제",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            _schedules.Remove(s);
            Save();
            ShowDay(SelectedDay);
        }

        private void btnToday_Click(object? sender, EventArgs e)
        {
            calMonth.SetDate(DateTime.Today);
            ShowDay(DateTime.Today);
        }

        void Save()
        {
            try
            {
                PlannerService.Save(_dataFile, _schedules);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── 알림 (Timer + NotifyIcon) ─────────────────────────────

        private void timerAlarm_Tick(object? sender, EventArgs e)
        {
            var due = PlannerService.DueReminders(_schedules, DateTime.Now);
            if (due.Count == 0) return;

            foreach (var s in due) s.Notified = true;
            Save();

            string text = string.Join(Environment.NewLine, due.Select(s => $"{s.At:M'/'d HH:mm}  {s.Title}"));
            notifyIcon1.ShowBalloonTip(8000, "일정 알림", text, ToolTipIcon.Info);
        }

        // 최소화 버튼을 눌렀을 때 → 트레이로 숨기기
        private void PlannerForm_Resize(object? sender, EventArgs e)
        {
            if (chkTray.Checked && WindowState == FormWindowState.Minimized)
            {
                Hide();
                notifyIcon1.ShowBalloonTip(3000, "일정 관리", "트레이로 숨겼어요. 아이콘을 더블클릭하면 다시 열려요.", ToolTipIcon.None);
            }
        }

        private void notifyIcon1_DoubleClick(object? sender, EventArgs e) => RestoreFromTray();
        private void mnuTrayOpen_Click(object? sender, EventArgs e) => RestoreFromTray();
        private void mnuTrayExit_Click(object? sender, EventArgs e) => Close();

        void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        // 창이 닫혀도 트레이 아이콘이 남아 있지 않게
        private void PlannerForm_FormClosed(object? sender, FormClosedEventArgs e) => notifyIcon1.Visible = false;
    }
}
