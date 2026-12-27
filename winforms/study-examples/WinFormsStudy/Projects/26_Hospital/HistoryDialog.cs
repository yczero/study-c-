namespace WinFormsStudy.Projects
{
    // 지난 진료: 왼쪽 날짜 목록, 오른쪽 내용 (읽기 전용)
    public partial class HistoryDialog : Form
    {
        public HistoryDialog(HospitalStore store, Patient patient)
        {
            InitializeComponent();
            Text = $"지난 진료 — {patient.Name} 님";
            lstVisits.Items.AddRange(store.History(patient.Id).ToArray());
            if (lstVisits.Items.Count > 0) lstVisits.SelectedIndex = 0;
        }

        private void lstVisits_Format(object? sender, ListControlConvertEventArgs e)   // Visit 객체를 보여 줄 글자로
        {
            if (e.ListItem is Visit v) e.Value = $"{v.Time:yyyy-MM-dd}   {v.Doctor}";
        }

        private void lstVisits_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstVisits.SelectedItem is not Visit v) return;
            ExamView.LoadRtf(rtbDetail, v.NoteRtf);
            rtbDetail.AppendText($"\n\n증상  {string.Join(", ", v.Symptoms)}\n통증 {v.Pain}/10 · 체온 {v.Temp:0.0}℃ · 혈압 {v.BpHigh}/{v.BpLow}\n\n처방\n");
            foreach (var r in v.Rx) rtbDetail.AppendText($"  · {r.Drug}  {r.Dose}알 × 하루 {r.Times}번 × {r.Days}일\n");
            if (v.Rx.Count == 0) rtbDetail.AppendText("  없음\n");
            rtbDetail.Select(0, 0);   // 맨 위부터 보이게
            rtbDetail.ScrollToCaret();
        }
    }
}
