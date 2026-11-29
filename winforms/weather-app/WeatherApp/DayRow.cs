using System.Globalization;

namespace WeatherApp;

// 하루치 예보 한 줄: 요일 · 아이콘 · 최저 ━━막대━━ 최고
public class DayRow : Control
{
    static readonly Font TextFont = new("Segoe UI", 10f);
    static readonly Font IconFont = new("Segoe UI Emoji", 13f);
    static readonly CultureInfo Ko = new("ko-KR");

    public DayRow(DayWeather data, bool isToday, double weekMin, double weekMax, Theme theme)
    {
        Data = data;
        IsToday = isToday;
        WeekMin = weekMin;
        WeekMax = weekMax;
        Theme = theme;
        Height = 46;
        Margin = new Padding(0, 0, 0, 8);
        DoubleBuffered = true;
    }

    public DayWeather Data { get; }
    public bool IsToday { get; }
    public double WeekMin { get; }
    public double WeekMax { get; }
    public Theme Theme { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Back);
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, Theme.Card);

        var left = TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
        var right = TextFormatFlags.Right | TextFormatFlags.VerticalCenter;
        var day = IsToday ? "오늘" : Data.Date.ToString("ddd", Ko);
        TextRenderer.DrawText(g, day, TextFont, new Rectangle(14, 0, 44, Height), Theme.Text, left);
        TextRenderer.DrawText(g, WeatherCodes.Describe(Data.Code).Icon, IconFont, new Rectangle(58, 0, 36, Height), Theme.Text, left);
        TextRenderer.DrawText(g, $"{WeatherCodes.Deg(Data.Min)}", TextFont, new Rectangle(94, 0, 40, Height), Theme.SubText, right);
        TextRenderer.DrawText(g, $"{WeatherCodes.Deg(Data.Max)}", TextFont, new Rectangle(Width - 54, 0, 40, Height), Theme.Text, right);

        // 막대: 이번 주 전체 범위 안에서 이 날의 최저~최고 위치
        int barX = 144, barW = Math.Max(20, Width - 54 - 10 - barX), barY = Height / 2 - 3;
        Theme.FillRound(g, new Rectangle(barX, barY, barW, 6), 3, Theme.Back);
        double range = Math.Max(1, WeekMax - WeekMin);
        int x1 = barX + (int)((Data.Min - WeekMin) / range * barW);
        int x2 = barX + (int)((Data.Max - WeekMin) / range * barW);
        Theme.FillRound(g, new Rectangle(x1, barY, Math.Max(6, x2 - x1), 6), 3, Theme.Accent);
    }
}
