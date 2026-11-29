using System.Drawing.Drawing2D;

namespace WeatherApp;

public record Theme(Color Back, Color Card, Color Text, Color SubText, Color Accent)
{
    public static readonly Theme Light = new(
        Color.FromArgb(242, 245, 250), Color.White, Color.FromArgb(28, 32, 40),
        Color.FromArgb(110, 118, 130), Color.FromArgb(66, 133, 244));

    public static readonly Theme Dark = new(
        Color.FromArgb(18, 20, 26), Color.FromArgb(34, 38, 48), Color.FromArgb(236, 240, 246),
        Color.FromArgb(150, 158, 172), Color.FromArgb(255, 167, 38));

    // 둥근 사각형 채우기 (카드 모양)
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
}
