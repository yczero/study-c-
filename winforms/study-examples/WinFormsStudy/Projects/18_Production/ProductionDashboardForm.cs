using System.Drawing.Printing;

namespace WinFormsStudy.Projects
{
    // 생산 현황 대시보드
    //
    //   timer (Tick마다 10분 진행) → Advance → ProductionService.Step → RefreshAll (카드·차트·표·상태줄)
    //   카드 클릭 / cboLine → 차트를 그 라인으로 (같은 카드를 다시 누르면 전체)
    //   [인쇄 미리보기] / [인쇄] → DailyReportDocument
    public partial class ProductionDashboardForm : Form
    {
        static readonly int[] SpeedIntervals = [1000, 300, 100];   // cboSpeed 순서대로 (밀리초)

        readonly LineCard[] _cards;
        readonly Font _boldCellFont;
        readonly List<string> _alerts = [];                         // 보고서용 (오래된 것부터)
        readonly Dictionary<string, AlertLevel> _lastLevel = [];    // 라인별 직전 경고 단계 (올라갈 때만 알림)
        List<ProductionLine> _lines = [];
        Random _random = new();
        int _minutes;          // 08:00부터 지난 분
        int _selected = -1;    // 차트에 보일 라인 (-1 = 전체)

        public ProductionDashboardForm()
        {
            InitializeComponent();
            _cards = [card1, card2, card3, card4];
            foreach (var card in _cards) card.Click += Card_Click;
            _boldCellFont = new Font(grid.Font, FontStyle.Bold);

            cboLine.Items.Add("전체 라인");
            foreach (var line in ProductionService.NewLines()) cboLine.Items.Add(line.Name);
            cboLine.SelectedIndex = 0;
            cboSpeed.SelectedIndex = 1;
            ResetDay(Environment.TickCount);
        }

        // ---- 진행 ----

        // seed: 같은 숫자면 같은 하루가 나옴 (점검·사진 찍을 때 씀)
        void ResetDay(int seed)
        {
            timer.Stop();
            _random = new Random(seed);
            _lines = ProductionService.NewLines();
            _minutes = 0;
            _alerts.Clear();
            _lastLevel.Clear();
            lstAlerts.Items.Clear();
            UpdateRunButton();
            RefreshAll();
            lblStatus.Text = "근무 시작 전이에요. [▶ 시작]을 누르세요.";
        }

        // 10분 진행
        void Advance()
        {
            if (_minutes >= ProductionService.DayMinutes) return;
            string clock = ProductionService.ClockText(_minutes);
            foreach (string text in ProductionService.Step(_lines, _minutes, _random))
                AddAlert(clock, text);
            _minutes += ProductionService.TickMinutes;

            // 경고 단계가 올라간 라인만 알림 (정지는 위에서 이미 알렸으니 빼고)
            foreach (var line in _lines)
            {
                AlertLevel level = ProductionService.Level(line, _minutes);
                if (level > _lastLevel.GetValueOrDefault(line.Name) && line.State == LineState.Running)
                    AddAlert(ProductionService.ClockText(_minutes),
                        $"{line.Name} {ProductionService.LevelText(level)} — 달성률 {line.Achievement(_minutes):0}%, 불량률 {line.DefectRate:0.0}%");
                _lastLevel[line.Name] = level;
            }

            if (_minutes >= ProductionService.DayMinutes)
            {
                timer.Stop();
                UpdateRunButton();
                AddAlert(ProductionService.ClockText(_minutes), "근무 종료");
            }
            RefreshAll();
            lblStatus.Text = _minutes >= ProductionService.DayMinutes
                ? "근무가 끝났어요. [🔍 인쇄 미리보기]로 보고서를 확인하세요."
                : $"{ProductionService.ClockText(_minutes)} 갱신";
        }

        void AddAlert(string clock, string text)
        {
            string item = $"{clock}  {text}";
            _alerts.Add(item);
            lstAlerts.Items.Insert(0, item);   // 화면에는 새것이 위로
        }

        private void timer_Tick(object? sender, EventArgs e) => Advance();

        private void btnRun_Click(object? sender, EventArgs e)
        {
            if (timer.Enabled) timer.Stop();
            else if (_minutes >= ProductionService.DayMinutes) lblStatus.Text = "오늘 근무는 끝났어요. [처음부터]를 누르세요.";
            else timer.Start();
            UpdateRunButton();
        }

        private void btnReset_Click(object? sender, EventArgs e) => ResetDay(Environment.TickCount);

        private void cboSpeed_SelectedIndexChanged(object? sender, EventArgs e) =>
            timer.Interval = SpeedIntervals[cboSpeed.SelectedIndex];

        void UpdateRunButton() => btnRun.Text = timer.Enabled ? "⏸ 멈춤" : "▶ 시작";

        // ---- 차트에 보일 라인 고르기 (카드 ↔ 콤보) ----

        private void Card_Click(object? sender, EventArgs e)
        {
            int index = Array.IndexOf(_cards, sender);
            cboLine.SelectedIndex = _selected == index ? 0 : index + 1;   // 같은 카드를 또 누르면 전체로
        }

        private void cboLine_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _selected = cboLine.SelectedIndex - 1;
            RefreshAll();
        }

        // ---- 화면 갱신 ----

        void RefreshAll()
        {
            if (_lines.Count == 0) return;
            lblClock.Text = $"🕒 {ProductionService.ClockText(_minutes)}";

            for (int i = 0; i < _cards.Length; i++)
                _cards[i].SetData(_lines[i], _minutes, i == _selected);

            if (_selected < 0)
            {
                int[] hourly = Enumerable.Range(0, ProductionService.Hours).Select(h => _lines.Sum(l => l.Hourly[h])).ToArray();
                chart.SetData("시간대별 생산 — 전체 라인", hourly, _lines.Sum(l => l.TargetPerHour), _minutes);
            }
            else
            {
                var line = _lines[_selected];
                chart.SetData($"시간대별 생산 — {line.Name} ({line.Product})", line.Hourly, line.TargetPerHour, _minutes);
            }

            // 표: 줄은 한 번만 만들고 값만 바꿈 (매번 지우고 다시 만들면 깜빡이고 선택이 풀림)
            if (grid.Rows.Count != _lines.Count)
            {
                grid.Rows.Clear();
                grid.Rows.Add(_lines.Count);
            }
            for (int i = 0; i < _lines.Count; i++)
            {
                var l = _lines[i];
                grid.Rows[i].SetValues(l.Name, l.Product, l.TargetUntil(_minutes).ToString("N0"), l.Produced.ToString("N0"),
                    $"{l.Achievement(_minutes):0.0}%", l.Defects, $"{l.DefectRate:0.0}%",
                    l.State == LineState.Stopped ? "정지" : ProductionService.LevelText(ProductionService.Level(l, _minutes)));
            }

            int target = _lines.Sum(l => l.TargetUntil(_minutes)), made = _lines.Sum(l => l.Produced);
            int warn = _lines.Count(l => ProductionService.Level(l, _minutes) == AlertLevel.Warning);
            int danger = _lines.Count(l => ProductionService.Level(l, _minutes) == AlertLevel.Danger);
            lblSummary.Text = $"전체 생산 {made:N0} / 목표 {target:N0} ({(target == 0 ? 0 : made * 100.0 / target):0.0}%)   주의 {warn} · 위험 {danger}";
        }

        // 달성률·상태 칸 글자색 = 경고 단계 색 (값은 그대로, 보이는 모양만 바꿈)
        private void grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _lines.Count) return;
            if (e.ColumnIndex != colRate.Index && e.ColumnIndex != colState.Index) return;
            Color color = LineCard.LevelColor(ProductionService.Level(_lines[e.RowIndex], _minutes));
            e.CellStyle!.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;   // 선택된 줄은 SelectionForeColor로 그려져서 따로 넣어야 해요
            e.CellStyle.Font = _boldCellFont;
        }

        // ---- 인쇄 ----

        DailyReportDocument CreateReport() => new(_lines, _minutes, [.. _alerts], DateTime.Today);

        // 미리보기·인쇄하는 동안은 멈춤 (보는 중에 숫자가 바뀌면 쪽마다 내용이 달라져요)
        void WithTimerPaused(Action action)
        {
            bool wasRunning = timer.Enabled;
            timer.Stop();
            try { action(); }
            catch (InvalidPrinterException)
            {
                MessageBox.Show(this, "설치된 프린터가 없어요.\n'Microsoft Print to PDF' 같은 프린터를 하나 추가해 보세요.", "인쇄");
            }
            finally
            {
                if (wasRunning) timer.Start();
                UpdateRunButton();
            }
        }

        private void btnPreview_Click(object? sender, EventArgs e) => WithTimerPaused(() =>
        {
            using var doc = CreateReport();
            using var dialog = new PrintPreviewDialog
            {
                Document = doc,
                UseAntiAlias = true,
                ClientSize = new Size(800, 780),
                Text = "인쇄 미리보기 — 생산 일일 보고서",
            };
            dialog.ShowDialog(this);
        });

        private void btnPrint_Click(object? sender, EventArgs e) => WithTimerPaused(() =>
        {
            using var doc = CreateReport();
            using var dialog = new PrintDialog { Document = doc, UseEXDialog = true };   // 프린터·쪽 수 고르기
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                doc.Print();
                lblStatus.Text = $"'{doc.PrinterSettings.PrinterName}'(으)로 보냈어요.";
            }
        });

        private void ProductionDashboardForm_FormClosed(object? sender, FormClosedEventArgs e) => _boldCellFont.Dispose();
    }
}
