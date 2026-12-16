namespace WinFormsStudy.Projects
{
    // 22. 설정 창. 받은 설정을 복사해서 고치고, 저장을 누르면 Result로 돌려준다 (취소하면 원래 설정은 그대로).
    public partial class PomodoroSettingsDialog : Form
    {
        public PomodoroSettingsDialog(PomodoroSettings settings)
        {
            InitializeComponent();
            Result = settings.Copy();

            nudFocus.Value = Result.FocusMinutes;
            nudShort.Value = Result.ShortBreakMinutes;
            nudLong.Value = Result.LongBreakMinutes;
            nudEvery.Value = Result.LongBreakEvery;
            chkAutoStart.Checked = Result.AutoStartNext;
            chkSound.Checked = Result.PlaySound;
            chkTray.Checked = Result.MinimizeToTray;
        }

        public PomodoroSettings Result { get; }

        // 표준 25 / 5 / 15 / 4로
        private void btnDefault_Click(object? sender, EventArgs e)
        {
            var d = new PomodoroSettings();
            nudFocus.Value = d.FocusMinutes;
            nudShort.Value = d.ShortBreakMinutes;
            nudLong.Value = d.LongBreakMinutes;
            nudEvery.Value = d.LongBreakEvery;
        }

        // btnOk.DialogResult = OK라서 이 이벤트 뒤에 창이 저절로 닫힌다
        private void btnOk_Click(object? sender, EventArgs e)
        {
            Result.FocusMinutes = (int)nudFocus.Value;
            Result.ShortBreakMinutes = (int)nudShort.Value;
            Result.LongBreakMinutes = (int)nudLong.Value;
            Result.LongBreakEvery = (int)nudEvery.Value;
            Result.AutoStartNext = chkAutoStart.Checked;
            Result.PlaySound = chkSound.Checked;
            Result.MinimizeToTray = chkTray.Checked;
        }
    }
}
