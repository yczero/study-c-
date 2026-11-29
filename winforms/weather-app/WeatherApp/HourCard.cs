namespace WeatherApp;

// 시간별 날씨 카드: OnPaint로 직접 그린다.
public class HourCard : Control
{
    static readonly Font TimeFont = new("Segoe UI", 9f);
    static readonly Font IconFont = new("Segoe UI Emoji", 18f);
    static readonly Font TempFont = new("Segoe UI Semibold", 12f);

    public HourCard(HourWeather data, Theme theme)
    {
        Data = data;
        Theme = theme;
        Size = new Size(72, 112);
        Margin = new Padding(0, 0, 10, 0);
        DoubleBuffered = true;
    }

    public HourWeather Data { get; }
    public Theme Theme { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Back);
        Theme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 16, Theme.Card);

        var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        TextRenderer.DrawText(g, $"{Data.Time.Hour}시", TimeFont, new Rectangle(0, 8, Width, 22), Theme.SubText, flags);
        TextRenderer.DrawText(g, WeatherCodes.Describe(Data.Code).Icon, IconFont, new Rectangle(0, 32, Width, 40), Theme.Text, flags);
        TextRenderer.DrawText(g, $"{WeatherCodes.Deg(Data.Temp)}", TempFont, new Rectangle(0, 76, Width, 26), Theme.Text, flags);
    }
}
