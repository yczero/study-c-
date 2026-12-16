using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 22. 최근 7일 집중 시간 막대 차트. RingView처럼 Control + OnPaint로 직접 그린다.
    //
    //   막대 높이 = 그날 분 / 가장 많은 날 분.  오늘 막대만 진한 색, 막대 위에 분, 아래에 요일.
    //   데이터는 속성 대신 SetData 메서드로 받는다 (리스트는 디자이너가 저장할 필요가 없음).
    public class WeekChartView : Control
    {
        List<(DateTime Day, int Minutes)> _days = new();
        Color _barColor = Color.FromArgb(252, 165, 165);
        Color _todayColor = Color.FromArgb(231, 76, 60);

        public WeekChartView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        public void SetData(IEnumerable<(DateTime Day, int Minutes)> days)
        {
            _days = days.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_days.Count == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int top = 22, bottom = 24;                  // 위: 분 글자 자리, 아래: 요일 자리
            int chartHeight = Height - top - bottom;
            if (chartHeight < 10) return;

            int max = Math.Max(30, _days.Max(d => d.Minutes));  // 다 0이어도 0으로 나누지 않게, 최소 30분 눈금
            float slot = Width / (float)_days.Count;
            float barWidth = Math.Min(36, slot * 0.55f);
            DateTime today = DateTime.Today;

            using var small = new Font("맑은 고딕", 8.5F);
            using var bold = new Font("맑은 고딕", 8.5F, FontStyle.Bold);
            using var center = new StringFormat { Alignment = StringAlignment.Center };
            using var gray = new SolidBrush(Color.DimGray);
            using var baseLine = new Pen(Color.FromArgb(210, 210, 210));

            g.DrawLine(baseLine, 0, top + chartHeight, Width, top + chartHeight);

            for (int i = 0; i < _days.Count; i++)
            {
                var (day, minutes) = _days[i];
                bool isToday = day.Date == today;
                float cx = slot * i + slot / 2;
                float h = chartHeight * minutes / (float)max;
                var bar = new RectangleF(cx - barWidth / 2, top + chartHeight - h, barWidth, h);

                if (minutes > 0)
                {
                    using var brush = new SolidBrush(isToday ? _todayColor : _barColor);
                    using var path = RoundedTop(bar, Math.Min(6, barWidth / 2));
                    g.FillPath(brush, path);
                    g.DrawString($"{minutes}분", small, gray, cx, bar.Top - 17, center);
                }

                // 요일: 월 화 수 … (오늘은 굵게)
                string label = isToday ? "오늘" : day.ToString("ddd");
                g.DrawString(label, isToday ? bold : small, isToday ? Brushes.Black : gray, cx, top + chartHeight + 4, center);
            }
        }

        // 위쪽 두 모서리만 둥근 사각형
        static GraphicsPath RoundedTop(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            if (r.Height < radius * 2) { path.AddRectangle(r); return path; }
            float d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddLine(r.Right, r.Bottom, r.Left, r.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}
