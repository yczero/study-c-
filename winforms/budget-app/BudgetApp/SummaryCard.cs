namespace BudgetApp;

// 요약 카드: 제목 + 큰 금액
public class SummaryCard : Control
{
    static readonly Font TitleFont = new("Segoe UI", 10f);
    static readonly Font AmountFont = new("Segoe UI Semibold", 18f);

    public SummaryCard(string title, Theme theme)
    {
        Title = title;
        Theme = theme;
        Dock = DockStyle.Fill;
        Margin = new Padding(0, 0, 12, 0);
        DoubleBuffered = true;
    }

    public string Title { get; }
    public decimal Amount { get; set; }
    public Color AmountColor { get; set; }
    public Theme Theme { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Back);
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 14, Theme.Card);
        var left = TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
        TextRenderer.DrawText(g, Title, TitleFont, new Rectangle(18, 10, Width - 36, 24), Theme.SubText, left);
        TextRenderer.DrawText(g, Theme.Won(Amount), AmountFont, new Rectangle(18, 34, Width - 36, 40), AmountColor, left | TextFormatFlags.EndEllipsis);
    }
}
