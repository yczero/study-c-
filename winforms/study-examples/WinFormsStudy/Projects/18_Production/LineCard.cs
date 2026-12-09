namespace WinFormsStudy.Projects
{
    // 라인 하나의 현황 카드 (자식 컨트롤 없이 OnPaint로 그림)
    //   테두리 색 = 경고 단계, 큰 글자 = 달성률, 막대 = 달성률 (100%까지)
    //   누르면 Click 이벤트 (Control에 원래 있는 이벤트) → 폼이 차트를 이 라인으로 바꿈
    public class LineCard : Control
    {
        ProductionLine? _line;
        int _minutes;
        bool _selected;

        public LineCard()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Cursor = Cursors.Hand;
        }

        public void SetData(ProductionLine line, int minutes, bool selected)
        {
            _line = line;
            _minutes = minutes;
            _selected = selected;
            Invalidate();
        }

        public static Color LevelColor(AlertLevel level) => level switch
        {
            AlertLevel.Danger => Color.FromArgb(210, 50, 50),
            AlertLevel.Warning => Color.FromArgb(230, 150, 20),
            _ => Color.FromArgb(40, 150, 90),
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.Clear(_selected ? Color.FromArgb(232, 241, 252) : Color.White);
            if (_line is null) return;

            AlertLevel level = ProductionService.Level(_line, _minutes);
            Color color = LevelColor(level);
            using (var border = new Pen(color, _selected ? 5 : 3))
                g.DrawRectangle(border, 1, 1, Width - 3, Height - 3);

            using var nameFont = new Font(Font.FontFamily, 12F, FontStyle.Bold);
            using var bigFont = new Font(Font.FontFamily, 22F, FontStyle.Bold);
            using var smallFont = new Font(Font.FontFamily, 8.5F);

            // 1줄: 이름 + 오른쪽에 상태
            TextRenderer.DrawText(g, _line.Name, nameFont, new Point(10, 8), Color.Black);
            TextRenderer.DrawText(g, _line.Product, smallFont, new Point(76, 13), Color.Gray);
            string state = _line.State == LineState.Stopped ? "■ 정지" : $"● {ProductionService.LevelText(level)}";
            TextRenderer.DrawText(g, state, nameFont, new Rectangle(0, 8, Width - 10, 24), color, TextFormatFlags.Right);

            // 2줄: 달성률 큰 글자
            double rate = _line.Achievement(_minutes);
            TextRenderer.DrawText(g, $"{rate:0.0}%", bigFont, new Point(8, 34), color);
            TextRenderer.DrawText(g, "달성률", smallFont, new Point(Width - 54, 50), Color.Gray);

            // 3줄: 달성률 막대 (100%까지만 채움)
            var bar = new Rectangle(12, 78, Width - 24, 8);
            g.FillRectangle(Brushes.Gainsboro, bar);
            using (var fill = new SolidBrush(color))
                g.FillRectangle(fill, bar with { Width = (int)(bar.Width * Math.Min(100, rate) / 100) });

            // 4줄: 숫자
            TextRenderer.DrawText(g, $"생산 {_line.Produced:N0} / 목표 {_line.TargetUntil(_minutes):N0}", smallFont, new Point(10, 94), Color.DimGray);
            TextRenderer.DrawText(g, $"불량 {_line.Defects}개 ({_line.DefectRate:0.0}%)", smallFont,
                new Rectangle(0, 94, Width - 10, 20), _line.DefectRate >= 1.5 ? color : Color.DimGray, TextFormatFlags.Right);
        }
    }
}
