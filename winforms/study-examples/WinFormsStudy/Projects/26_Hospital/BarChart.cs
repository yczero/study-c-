namespace WinFormsStudy.Projects
{
    // 막대 차트 컨트롤. 값만 넣어 주면 OnPaint에서 그린다.
    public class BarChart : Control
    {
        List<(string Name, int Count)> _data = [];
        bool _showValues = true;
        float _width = 0.6f;

        public BarChart() => SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        public void Show(List<(string Name, int Count)> data, bool showValues, float width)
        {
            (_data, _showValues, _width) = (data, showValues, width);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            var plot = new Rectangle(44, 24, Width - 60, Height - 64);
            if (_data.Count == 0 || plot.Width <= 0 || plot.Height <= 0) return;

            int max = _data.Max(d => d.Count);
            int step = Math.Max(1, (int)Math.Ceiling(max / 5.0));   // 눈금은 다섯 줄쯤, 사람 수라서 정수로
            int top = step * Math.Max(1, (int)Math.Ceiling(max / (double)step));
            using var grid = new Pen(Color.Gainsboro);
            for (int v = 0; v <= top; v += step)
            {
                int y = plot.Bottom - plot.Height * v / top;
                g.DrawLine(grid, plot.Left, y, plot.Right, y);
                TextRenderer.DrawText(g, v.ToString(), Font, new Rectangle(0, y - 10, plot.Left - 6, 20), Color.Gray, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            float slot = plot.Width / (float)_data.Count;
            using var bar = new SolidBrush(Color.FromArgb(0, 121, 107));
            for (int i = 0; i < _data.Count; i++)
            {
                float h = plot.Height * _data[i].Count / (float)top, x = plot.Left + slot * i;
                g.FillRectangle(bar, x + slot * (1 - _width) / 2, plot.Bottom - h, slot * _width, h);
                if (_showValues) TextRenderer.DrawText(g, _data[i].Count.ToString(), Font, new Rectangle((int)x, (int)(plot.Bottom - h) - 22, (int)slot, 20), ForeColor, TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, _data[i].Name, Font, new Rectangle((int)x, plot.Bottom + 6, (int)slot, 24), ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }
}
