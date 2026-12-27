using System.Text;

namespace WinFormsStudy.Projects
{
    // 통계 탭: 고른 조건으로 차트와 표를 그리고 CSV로 저장
    public partial class StatsView : UserControl
    {
        static readonly int[] Periods = [1, 7, 14];
        readonly HospitalStore _store;
        List<(string Name, int Count)> _rows = [];
        public event Action<string>? Message;

        public StatsView(HospitalStore store)
        {
            _store = store;   // InitializeComponent 안에서 Checked = true가 되는 순간 Option_Changed가 불릴 수 있어서 먼저 넣는다
            InitializeComponent();
            cboPeriod.SelectedIndex = 1;
            store.Changed += Reload;
            Disposed += (_, _) => store.Changed -= Reload;
        }

        string Kind => rdoDoctor.Checked ? rdoDoctor.Text : rdoHour.Checked ? rdoHour.Text : rdoSymptom.Text;

        private void Option_Changed(object? sender, EventArgs e)
        {
            // 라디오버튼은 꺼지는 것과 켜지는 것이 한 번씩, 모두 두 번 불린다 → 켜진 쪽만
            if (sender is RadioButton { Checked: false }) return;
            Reload();
        }

        void Reload()
        {
            if (cboPeriod.SelectedIndex < 0) return;
            _rows = _store.Stats(Kind, Periods[cboPeriod.SelectedIndex]);
            DrawChart();

            // 표: 목록을 DataSource에 넣으면 속성 이름이 그대로 열 제목이 된다
            int sum = _rows.Sum(r => r.Count);
            dgvStats.DataSource = _rows.Select(r => new { 구분 = r.Name, 건수 = r.Count, 비율 = sum == 0 ? "-" : $"{100.0 * r.Count / sum:0.0}%" }).ToList();
            var best = _rows.MaxBy(r => r.Count);
            lblSum.Text = sum == 0 ? "자료가 없어요." : $"{cboPeriod.Text} · {Kind}\n모두 {sum}건\n가장 많음: {best.Name} ({best.Count}건)";
            btnCsv.Enabled = sum > 0;
        }

        void DrawChart() => chart1.Show(_rows, chkValues.Checked, hsbWidth.Value / 100f);

        private void hsbWidth_ValueChanged(object? sender, EventArgs e) => DrawChart();

        private void btnCsv_Click(object? sender, EventArgs e)
        {
            dlgCsv.FileName = $"통계_{Kind}_{DateTime.Today:yyyyMMdd}.csv";
            if (dlgCsv.ShowDialog(this) != DialogResult.OK) return;
            var text = "구분,건수\r\n" + string.Concat(_rows.Select(r => $"{r.Name},{r.Count}\r\n"));
            // BOM(파일 앞 표시)이 있어야 엑셀이 한글을 제대로 읽는다
            if (HospitalUi.Try(this, () => File.WriteAllText(dlgCsv.FileName, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))) Message?.Invoke($"저장했어요: {dlgCsv.FileName}");
        }
    }
}
