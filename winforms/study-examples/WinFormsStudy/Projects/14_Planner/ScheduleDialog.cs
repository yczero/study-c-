namespace WinFormsStudy.Projects
{
    // 일정 추가·수정 창.
    // 디자이너에서 볼 것: dtpTime → Format = Custom, CustomFormat = "HH:mm", ShowUpDown = True (달력 대신 ▲▼)
    //                     cboRemind → 항목은 코드에서 PlannerService.RemindChoices로 채움
    public partial class ScheduleDialog : Form
    {
        public ScheduleDialog()
        {
            InitializeComponent();
            foreach (var (text, _) in PlannerService.RemindChoices)
                cboRemind.Items.Add(text);
            cboRemind.SelectedIndex = 3;   // 기본: 30분 전
        }

        // 새 일정: 고른 날짜 + 다음 정각
        public ScheduleDialog(DateTime day) : this()
        {
            dtpDate.Value = day.Date;
            dtpTime.Value = DateTime.Today.AddHours(Math.Min(DateTime.Now.Hour + 1, 23));
        }

        // 수정: 기존 값 채우기
        public ScheduleDialog(Schedule existing) : this()
        {
            Text = "일정 수정";
            txtTitle.Text = existing.Title;
            dtpDate.Value = existing.At.Date;
            dtpTime.Value = existing.At;
            cboRemind.SelectedIndex = Array.FindIndex(PlannerService.RemindChoices, c => c.Minutes == existing.RemindMinutes);
            txtMemo.Text = existing.Memo;
        }

        // 날짜 칸과 시간 칸을 합쳐서 하나의 DateTime으로
        public Schedule Result => new()
        {
            At = dtpDate.Value.Date + dtpTime.Value.TimeOfDay,
            Title = txtTitle.Text.Trim(),
            Memo = txtMemo.Text.Trim(),
            RemindMinutes = PlannerService.RemindChoices[cboRemind.SelectedIndex].Minutes,
        };

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (txtTitle.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(txtTitle, "제목을 입력하세요");
                txtTitle.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
