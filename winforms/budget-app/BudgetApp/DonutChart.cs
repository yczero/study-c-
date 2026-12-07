namespace BudgetApp;

// 분류별 지출 도넛: 파이 조각을 그리고 가운데를 카드색 원으로 덮으면 도넛이 된다.
public class DonutChart : Control
{
    static readonly Font TitleFont = new("Segoe UI Semibold", 11f);
    static readonly Font SmallFont = new("Segoe UI", 9f);
    static readonly Font CenterFont = new("Segoe UI Semibold", 10f);

    public DonutChart(Theme theme)
    {
        Theme = theme;
        Dock = DockStyle.Fill;
        Margin = new Padding(0, 0, 12, 12);
        DoubleBuffered = true;
    }

    public List<(string Category, decimal Amount)> Data { get; set; } = [];
    public Theme Theme { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Back);
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 14, Theme.Card);
        TextRenderer.DrawText(g, "분류별 지출", TitleFont, new Point(18, 14), Theme.Text);

        decimal total = Data.Sum(d => d.Amount);
        var area = new Rectangle(18, 46, Width - 36, Height - 62);
        if (total <= 0 || area.Height < 40)
        {
            TextRenderer.DrawText(g, "지출 없음", SmallFont, area, Theme.SubText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int size = Math.Min(area.Height, area.Width / 2);
        var circle = new Rectangle(area.X, area.Y + (area.Height - size) / 2, size, size);

        float start = -90; // 12시 방향부터 시계 방향
        for (int i = 0; i < Data.Count; i++)
        {
            float sweep = (float)(Data[i].Amount / total * 360);
            using var brush = new SolidBrush(Theme.Palette[i % Theme.Palette.Length]);
            g.FillPie(brush, circle, start, sweep);
            start += sweep;
        }
        int hole = (int)(size * 0.62);
        using (var cardBrush = new SolidBrush(Theme.Card))
            g.FillEllipse(cardBrush, circle.X + (size - hole) / 2, circle.Y + (size - hole) / 2, hole, hole);
        TextRenderer.DrawText(g, $"{total / 10000m:0.#}만", CenterFont, circle, Theme.Text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // 범례: 색 네모 + 분류 + 비율
        int x = circle.Right + 20, y = area.Y + 4, row = 22;
        for (int i = 0; i < Data.Count && y + row <= area.Bottom; i++, y += row)
        {
            using var brush = new SolidBrush(Theme.Palette[i % Theme.Palette.Length]);
            g.FillRectangle(brush, x, y + 6, 10, 10);
            var text = $"{Data[i].Category}  {Data[i].Amount / total:P0}";
            TextRenderer.DrawText(g, text, SmallFont, new Rectangle(x + 16, y, area.Right - x - 16, row), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
