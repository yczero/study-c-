namespace BudgetApp;

// 일별 지출 막대: 가장 많이 쓴 날 = 막대 최대 높이
public class BarChart : Control
{
    static readonly Font TitleFont = new("Segoe UI Semibold", 11f);
    static readonly Font SmallFont = new("Segoe UI", 8.5f);

    public BarChart(Theme theme)
    {
        Theme = theme;
        Dock = DockStyle.Fill;
        Margin = new Padding(0, 0, 0, 12);
        DoubleBuffered = true;
    }

    public decimal[] Values { get; set; } = [];
    public Theme Theme { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Back);
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 14, Theme.Card);
        TextRenderer.DrawText(g, "일별 지출", TitleFont, new Point(18, 14), Theme.Text);

        decimal max = Values.Length > 0 ? Values.Max() : 0;
        var area = new Rectangle(18, 50, Width - 36, Height - 86); // 아래 22px는 날짜 글자
        if (max <= 0 || area.Height < 20)
        {
            TextRenderer.DrawText(g, "지출 없음", SmallFont, area, Theme.SubText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        int maxDay = Array.IndexOf(Values, max);
        TextRenderer.DrawText(g, $"최고 {maxDay + 1}일 {Theme.Won(max)}", SmallFont,
            new Rectangle(0, 16, Width - 18, 20), Theme.SubText, TextFormatFlags.Right);

        float slot = (float)area.Width / Values.Length;
        float barW = Math.Max(2, slot * 0.6f);
        for (int i = 0; i < Values.Length; i++)
        {
            float x = area.X + i * slot + (slot - barW) / 2;
            int h = (int)(Values[i] / max * area.Height);
            if (h > 0)
                Theme.FillRound(g, new Rectangle((int)x, area.Bottom - h, (int)barW, h), Math.Min(3, h / 2 + 1),
                    i == maxDay ? Theme.Expense : Theme.Accent);

            int day = i + 1;
            if (day == 1 || day % 5 == 0)
                TextRenderer.DrawText(g, day.ToString(), SmallFont,
                    new Rectangle((int)(area.X + i * slot) - 10, area.Bottom + 4, (int)slot + 20, 18), Theme.SubText,
                    TextFormatFlags.HorizontalCenter);
        }
    }
}
