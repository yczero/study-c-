using System.Drawing.Printing;

namespace WinFormsStudy.Projects
{
    // 생산 일일 보고서 (인쇄할 내용)
    //
    // PrintDocument 흐름:
    //   Print() 또는 미리보기 → OnBeginPrint (한 번) → OnPrintPage (쪽마다 한 번씩) → …
    //   OnPrintPage 안에서 e.HasMorePages = true 로 두면 "한 쪽 더" → OnPrintPage가 또 불림
    //   → 그래서 "지금 몇 쪽째인지", "알림을 어디까지 썼는지"를 필드에 기억해 둬야 해요.
    //
    // 좌표 단위: 1/100 인치 (A4 너비 ≈ 827). e.MarginBounds = 여백을 뺀 쓸 수 있는 곳.
    // 화면과 달리 TextRenderer는 쓰지 않고 Graphics.DrawString만 써요.
    public class DailyReportDocument : PrintDocument
    {
        readonly List<ProductionLine> _lines;
        readonly int _minutes;
        readonly List<string> _alerts;
        readonly DateTime _date;

        int _page;         // 지금 그리는 쪽 (0부터)
        int _alertIndex;   // 알림을 몇 번째까지 썼는지 (쪽을 넘어 이어 쓰기)

        readonly Font _titleFont = new("맑은 고딕", 18F, FontStyle.Bold);
        readonly Font _headFont = new("맑은 고딕", 11F, FontStyle.Bold);
        readonly Font _bodyFont = new("맑은 고딕", 9.5F);
        readonly Font _boldFont = new("맑은 고딕", 9.5F, FontStyle.Bold);
        readonly Font _smallFont = new("맑은 고딕", 8F);

        public DailyReportDocument(List<ProductionLine> lines, int minutes, List<string> alerts, DateTime date)
        {
            _lines = lines;
            _minutes = minutes;
            _alerts = alerts;
            _date = date;
            DocumentName = $"생산 일일 보고서 {date:yyyy-MM-dd}";   // 인쇄 대기열에 보이는 이름
            DefaultPageSettings.Margins = new Margins(60, 60, 60, 70);   // 1/100 인치 → 약 1.5cm
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            _page = 0;          // 미리보기 → 인쇄처럼 두 번 불려도 처음부터 다시
            _alertIndex = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            Graphics g = e.Graphics!;
            RectangleF area = e.MarginBounds;

            if (_page == 0)
            {
                DrawSummaryPage(g, area);
                e.HasMorePages = true;   // 2쪽(시간대별 표 + 알림)은 항상 있음
            }
            else
            {
                e.HasMorePages = DrawDetailPage(g, area);
            }

            // 쪽 아래: 문서 이름 + 쪽 번호
            float footY = area.Bottom + 20;
            g.DrawString(DocumentName, _smallFont, Brushes.Gray, area.Left, footY);
            g.DrawString($"- {_page + 1} -", _smallFont, Brushes.Gray,
                new RectangleF(area.Left, footY, area.Width, 20), new StringFormat { Alignment = StringAlignment.Center });
            _page++;
        }

        // ---- 1쪽: 제목, 결재란, 요약표, 차트 ----

        void DrawSummaryPage(Graphics g, RectangleF area)
        {
            float y = area.Top;
            g.DrawString("생산 일일 보고서", _titleFont, Brushes.Black, area.Left, y + 10);

            // 결재란 (오른쪽 위): 회사 서류에 흔한 칸
            string[] signers = ["담당", "팀장", "공장장"];
            float boxW = 70, x0 = area.Right - boxW * signers.Length;
            for (int i = 0; i < signers.Length; i++)
            {
                var head = new RectangleF(x0 + boxW * i, y, boxW, 22);
                g.FillRectangle(Brushes.WhiteSmoke, head);
                g.DrawRectangle(Pens.Black, head.X, head.Y, head.Width, head.Height);
                g.DrawRectangle(Pens.Black, head.X, head.Bottom, boxW, 50);
                g.DrawString(signers[i], _bodyFont, Brushes.Black, head, Center);
            }
            y += 84;

            g.DrawString($"생산일 {_date:yyyy-MM-dd (ddd)}    기준 시각 {ProductionService.ClockText(_minutes)}    출력 {DateTime.Now:yyyy-MM-dd HH:mm}",
                _bodyFont, Brushes.DimGray, area.Left, y);
            y += 30;

            // 라인별 요약표
            g.DrawString("1. 라인별 실적", _headFont, Brushes.Black, area.Left, y);
            y += 26;
            string[] head2 = ["라인", "제품", "목표", "생산", "달성률", "불량", "불량률", "상태"];
            float[] widths = Widths(area.Width, [1, 1.4f, 1, 1, 1, 0.8f, 1, 0.9f]);
            var rows = _lines.Select(l => new[]
            {
                l.Name, l.Product, $"{l.TargetUntil(_minutes):N0}", $"{l.Produced:N0}", $"{l.Achievement(_minutes):0.0}%",
                $"{l.Defects}", $"{l.DefectRate:0.0}%", l.State == LineState.Stopped ? "정지" : ProductionService.LevelText(ProductionService.Level(l, _minutes)),
            }).ToList();
            int target = _lines.Sum(l => l.TargetUntil(_minutes)), made = _lines.Sum(l => l.Produced), bad = _lines.Sum(l => l.Defects);
            rows.Add(["합계", "", $"{target:N0}", $"{made:N0}", target == 0 ? "-" : $"{made * 100.0 / target:0.0}%",
                $"{bad}", made == 0 ? "-" : $"{bad * 100.0 / made:0.0}%", ""]);

            y = DrawTable(g, area.Left, y, widths, head2, rows, (row, col) =>
            {
                if (row >= _lines.Count) return Color.FromArgb(240, 240, 240);   // 합계 줄
                if (col != 7) return null;
                return ProductionService.Level(_lines[row], _minutes) switch
                {
                    AlertLevel.Danger => Color.FromArgb(250, 215, 215),
                    AlertLevel.Warning => Color.FromArgb(253, 236, 200),
                    _ => null,
                };
            });
            y += 24;

            // 전체 라인 차트 (화면 차트와 같은 코드)
            g.DrawString("2. 시간대별 생산 (전체 라인)", _headFont, Brushes.Black, area.Left, y);
            y += 24;
            int[] hourly = Enumerable.Range(0, ProductionService.Hours).Select(h => _lines.Sum(l => l.Hourly[h])).ToArray();
            var chartArea = new RectangleF(area.Left, y, area.Width, 300);
            g.DrawRectangle(Pens.Silver, chartArea.X, chartArea.Y, chartArea.Width, chartArea.Height);
            ProductionChart.Draw(g, RectangleF.Inflate(chartArea, -6, -6), hourly, _lines.Sum(l => l.TargetPerHour), _minutes, _bodyFont);
            y = chartArea.Bottom + 20;

            g.DrawString($"특이사항: 알림 {_alerts.Count}건 (2쪽 참고)", _bodyFont, Brushes.Black, area.Left, y);
        }

        // ---- 2쪽부터: 시간대별 표, 알림 기록 (넘치면 다음 쪽) ----
        // 돌려주는 값 = 한 쪽 더 필요한지

        bool DrawDetailPage(Graphics g, RectangleF area)
        {
            float y = area.Top;
            if (_page == 1)
            {
                g.DrawString("3. 시간대별 생산 (개)", _headFont, Brushes.Black, area.Left, y);
                y += 26;
                string[] head = ["시간", .. _lines.Select(l => l.Name), "합계", "불량"];
                float[] widths = Widths(area.Width, [1.2f, .. _lines.Select(_ => 1f), 1f, 0.8f]);
                var rows = new List<string[]>();
                for (int h = 0; h < ProductionService.Hours && h * 60 < _minutes; h++)
                    rows.Add([$"{ProductionService.StartHour + h:00}:00~", .. _lines.Select(l => $"{l.Hourly[h]:N0}"),
                              $"{_lines.Sum(l => l.Hourly[h]):N0}", $"{_lines.Sum(l => l.HourlyDefects[h])}"]);
                y = DrawTable(g, area.Left, y, widths, head, rows, null) + 28;
            }

            g.DrawString(_page == 1 ? "4. 알림 기록" : "4. 알림 기록 (이어서)", _headFont, Brushes.Black, area.Left, y);
            y += 26;
            if (_alerts.Count == 0) g.DrawString("알림이 없어요.", _bodyFont, Brushes.Gray, area.Left, y);

            float lineH = _bodyFont.GetHeight(g) + 6;
            while (_alertIndex < _alerts.Count)
            {
                if (y + lineH > area.Bottom) return true;   // 이 쪽이 꽉 참 → 다음 쪽에 이어서
                g.DrawString(_alerts[_alertIndex], _bodyFont, Brushes.Black, area.Left + 8, y);
                y += lineH;
                _alertIndex++;
            }
            return false;
        }

        // ---- 표 그리기 도우미 ----

        static readonly StringFormat Center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        static float[] Widths(float total, float[] parts) => parts.Select(p => total * p / parts.Sum()).ToArray();

        // 칸마다 테두리와 글자. fill(줄, 칸)이 색을 주면 그 칸 배경을 칠함. 표 아래 Y를 돌려줌
        float DrawTable(Graphics g, float x, float y, float[] widths, string[] head, List<string[]> rows, Func<int, int, Color?>? fill)
        {
            float rowH = _bodyFont.GetHeight(g) + 10;
            for (int r = -1; r < rows.Count; r++)   // -1 = 머리글 줄
            {
                float cx = x;
                for (int c = 0; c < widths.Length; c++)
                {
                    var cell = new RectangleF(cx, y, widths[c], rowH);
                    Color? back = r < 0 ? Color.FromArgb(225, 232, 242) : fill?.Invoke(r, c);
                    if (back is { } color) using (var b = new SolidBrush(color)) g.FillRectangle(b, cell);
                    g.DrawRectangle(Pens.Gray, cell.X, cell.Y, cell.Width, cell.Height);
                    g.DrawString(r < 0 ? head[c] : rows[r][c], r < 0 ? _boldFont : _bodyFont, Brushes.Black, cell, Center);
                    cx += widths[c];
                }
                y += rowH;
            }
            return y;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                foreach (var f in new[] { _titleFont, _headFont, _bodyFont, _boldFont, _smallFont }) f.Dispose();
            base.Dispose(disposing);
        }
    }
}
