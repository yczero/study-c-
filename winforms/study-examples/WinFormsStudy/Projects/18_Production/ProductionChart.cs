using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 시간대별 생산 차트 (16번 BookingGrid처럼 Control을 물려받아 직접 그림)
    //
    //   막대   = 그 시간에 만든 개수 (목표의 90% 이상 파랑, 70% 미만 빨강, 그 사이 주황, 진행 중인 시간은 연한 색)
    //   점선   = 시간당 목표
    //   꺾은선 = 누적 달성률 (오른쪽 눈금, %)
    //
    // ★ 그리는 코드는 static Draw 하나뿐이고, 화면(OnPaint)과 종이(DailyReportDocument)가 같이 씀.
    //   그래서 글자는 TextRenderer가 아니라 Graphics.DrawString으로 써요.
    //   TextRenderer는 화면 전용이라 인쇄 미리보기에서 크기·위치가 틀어져요.
    public class ProductionChart : Control
    {
        int[] _hourly = new int[ProductionService.Hours];
        int _target, _minutes;
        string _title = "";

        public ProductionChart()
        {
            DoubleBuffered = true;   // 깜빡임 없이
            ResizeRedraw = true;     // 크기가 바뀌면 다시 그림
            BackColor = Color.White;
        }

        public void SetData(string title, int[] hourly, int targetPerHour, int minutes)
        {
            _title = title;
            _hourly = hourly;
            _target = targetPerHour;
            _minutes = minutes;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var titleFont = new Font(Font, FontStyle.Bold);
            e.Graphics.DrawString(_title, titleFont, Brushes.Black, 8, 6);
            Draw(e.Graphics, new RectangleF(0, 26, Width, Height - 26), _hourly, _target, _minutes, Font);
        }

        static readonly Color Good = Color.FromArgb(60, 120, 200), Low = Color.FromArgb(235, 150, 40),
                              Bad = Color.FromArgb(210, 60, 60), Running = Color.FromArgb(170, 195, 225),
                              RateLine = Color.FromArgb(30, 140, 90);

        public static void Draw(Graphics g, RectangleF area, int[] hourly, int targetPerHour, int minutes, Font font)
        {
            // 눈금 글자가 들어갈 여백을 빼고 남은 곳이 그림 영역
            var plot = RectangleF.FromLTRB(area.Left + 44, area.Top + 26, area.Right - 46, area.Bottom - 24);
            if (plot.Width < 50 || plot.Height < 30 || targetPerHour <= 0) return;
            int hours = hourly.Length;
            int doneHours = minutes / 60;

            // 세로 눈금: 목표의 1.3배 또는 가장 큰 막대까지. 눈금 4칸이 10 단위로 떨어지게 올림 (예: 448 → 120씩 → 480)
            int max = Math.Max((int)(targetPerHour * 1.3), hourly.DefaultIfEmpty(0).Max());
            int step = (int)Math.Ceiling(max / 4.0 / 10) * 10;
            max = step * 4;
            float Y(double value) => plot.Bottom - (float)(value / max * plot.Height);
            float Y2(double percent) => plot.Bottom - (float)(percent / 150 * plot.Height);   // 오른쪽 눈금 0~150%
            float slot = plot.Width / hours;
            float X(int hour) => plot.Left + slot * hour + slot / 2;   // 그 시간 칸의 가운데

            using var gridPen = new Pen(Color.FromArgb(225, 228, 232));
            using var smallFont = new Font(font.FontFamily, font.Size * 0.85f);
            using var rateText = new SolidBrush(RateLine);
            var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            var center = new StringFormat { Alignment = StringAlignment.Center };

            // 1) 가로 눈금선 + 왼쪽 숫자
            for (int v = 0; v <= max; v += step)
            {
                g.DrawLine(gridPen, plot.Left, Y(v), plot.Right, Y(v));
                g.DrawString(v.ToString(), smallFont, Brushes.Gray, new RectangleF(area.Left, Y(v) - 10, 40, 20), right);
            }
            // 오른쪽 % 눈금
            for (int p = 0; p <= 150; p += 50)
                g.DrawString($"{p}%", smallFont, rateText, plot.Right + 4, Y2(p) - 8);

            // 2) 막대
            for (int h = 0; h < hours; h++)
            {
                bool done = h < doneHours;
                bool now = h == doneHours && minutes % 60 != 0;
                if (!done && !now) continue;
                double ratio = hourly[h] / (double)targetPerHour;
                Color color = now ? Running : ratio >= 0.9 ? Good : ratio < 0.7 ? Bad : Low;
                float w = slot * 0.6f;
                var bar = RectangleF.FromLTRB(X(h) - w / 2, Y(hourly[h]), X(h) + w / 2, plot.Bottom);
                using (var brush = new SolidBrush(color)) g.FillRectangle(brush, bar);
            }

            // 3) 시간당 목표 점선
            using (var targetPen = new Pen(Color.FromArgb(90, 90, 90), 1.5f) { DashStyle = DashStyle.Dash })
                g.DrawLine(targetPen, plot.Left, Y(targetPerHour), plot.Right, Y(targetPerHour));

            // 4) 누적 달성률 꺾은선: 그 시간이 끝날 때까지 만든 것 ÷ 그때까지 목표
            var points = new List<PointF>();
            int sum = 0;
            for (int h = 0; h < hours && h * 60 < minutes; h++)
            {
                sum += hourly[h];
                int until = Math.Min(minutes, (h + 1) * 60);
                points.Add(new PointF(X(h), Y2(Math.Min(150, sum * 100.0 / (targetPerHour * until / 60.0)))));
            }
            using (var ratePen = new Pen(RateLine, 2f))
            using (var rateBrush = new SolidBrush(RateLine))
            {
                if (points.Count > 1) g.DrawLines(ratePen, points.ToArray());
                foreach (var p in points) g.FillEllipse(rateBrush, p.X - 3, p.Y - 3, 6, 6);
            }

            // 5) 막대 위 숫자: 꺾은선에 가리지 않게 맨 나중에, 흰 바탕을 깔고 씀
            for (int h = 0; h < hours && h * 60 < minutes; h++)
            {
                string text = hourly[h].ToString();
                SizeF size = g.MeasureString(text, smallFont);
                var box = new RectangleF(X(h) - size.Width / 2, Y(hourly[h]) - size.Height - 1, size.Width, size.Height);
                g.FillRectangle(Brushes.White, box);
                g.DrawString(text, smallFont, Brushes.DimGray, box.Location);
            }

            // 6) 아래 시간 글자 + 테두리
            for (int h = 0; h < hours; h++)
                g.DrawString($"{ProductionService.StartHour + h:00}시", smallFont, Brushes.Gray, new RectangleF(X(h) - slot / 2, plot.Bottom + 4, slot, 18), center);
            g.DrawRectangle(Pens.Silver, plot.X, plot.Y, plot.Width, plot.Height);

            // 7) 범례 (오른쪽 위)
            float lx = plot.Right - 300, ly = area.Top + 4;
            using (var b = new SolidBrush(Good)) g.FillRectangle(b, lx, ly + 4, 12, 10);
            g.DrawString("시간당 생산", smallFont, Brushes.DimGray, lx + 16, ly);
            using (var p = new Pen(Color.FromArgb(90, 90, 90), 1.5f) { DashStyle = DashStyle.Dash }) g.DrawLine(p, lx + 100, ly + 9, lx + 124, ly + 9);
            g.DrawString($"목표 {targetPerHour}", smallFont, Brushes.DimGray, lx + 128, ly);
            using (var p = new Pen(RateLine, 2f)) g.DrawLine(p, lx + 200, ly + 9, lx + 224, ly + 9);
            g.DrawString("누적 달성률", smallFont, rateText, lx + 228, ly);
        }
    }
}
