using System.Drawing.Drawing2D;

namespace BudgetApp;

// 날씨 앱 Theme + 수입/지출 색
public record Theme(Color Back, Color Card, Color Text, Color SubText, Color Accent, Color Income, Color Expense)
{
    public static readonly Theme Light = new(
        Color.FromArgb(242, 245, 250), Color.White, Color.FromArgb(28, 32, 40),
        Color.FromArgb(110, 118, 130), Color.FromArgb(66, 133, 244),
        Color.FromArgb(34, 150, 90), Color.FromArgb(224, 72, 72));

    public static readonly Theme Dark = new(
        Color.FromArgb(18, 20, 26), Color.FromArgb(34, 38, 48), Color.FromArgb(236, 240, 246),
        Color.FromArgb(150, 158, 172), Color.FromArgb(255, 167, 38),
        Color.FromArgb(102, 204, 140), Color.FromArgb(255, 112, 112));

    // 도넛 조각 색 (분류 순서대로)
    public static readonly Color[] Palette =
    [
        Color.FromArgb(66, 133, 244), Color.FromArgb(251, 140, 0), Color.FromArgb(52, 168, 83),
        Color.FromArgb(171, 71, 188), Color.FromArgb(236, 64, 122), Color.FromArgb(0, 172, 193),
        Color.FromArgb(253, 216, 53), Color.FromArgb(141, 110, 99),
    ];

    public static void FillRound(Graphics g, Rectangle r, int radius, Color color)
    {
        using var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(color);
        g.FillPath(brush, path);
    }

    public static string Won(decimal v) => $"{v:N0}원";
}
