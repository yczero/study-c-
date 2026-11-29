using System.Globalization;
using System.Text;
using WeatherApp;

namespace WeatherApp.Tests;

public class WeatherClientTests
{
    [Fact]
    public void ParsePlace_Seoul()
    {
        var json = """{"results":[{"name":"서울","country":"대한민국","latitude":37.566,"longitude":126.9784}]}""";
        var p = WeatherClient.ParsePlace(json);
        Assert.NotNull(p);
        Assert.Equal("서울", p!.Name);
        Assert.Equal("대한민국", p.Country);
        Assert.Equal(37.566, p.Lat);
        Assert.Equal(126.9784, p.Lon);
    }

    [Fact]
    public void ParsePlace_PrefersKorea()
    {
        var json = """{"results":[{"name":"대구","country":"조선민주주의인민공화국","country_code":"KP","latitude":40,"longitude":127},{"name":"대구","country":"대한민국","country_code":"KR","latitude":35.87,"longitude":128.59}]}""";
        Assert.Equal("대한민국", WeatherClient.ParsePlace(json)!.Country);
    }

    [Fact]
    public void ParsePlace_Empty_ReturnsNull()
    {
        Assert.Null(WeatherClient.ParsePlace("""{"generationtime_ms":0.5}"""));
    }

    [Fact]
    public void ParseForecast_ReadsCurrentHoursDays()
    {
        // hourly: 30 hours starting 13:00; current is 14:00 → first hour after is 15:00
        var start = new DateTime(2026, 11, 29, 13, 0, 0);
        var times = string.Join(",", Enumerable.Range(0, 30).Select(i => $"\"{start.AddHours(i):yyyy-MM-ddTHH:mm}\""));
        var temps = string.Join(",", Enumerable.Range(0, 30).Select(i => (10 + i * 0.5).ToString(CultureInfo.InvariantCulture)));
        var codes = string.Join(",", Enumerable.Range(0, 30).Select(_ => "1"));
        var days = string.Join(",", Enumerable.Range(0, 7).Select(i => $"\"{new DateOnly(2026, 11, 29).AddDays(i):yyyy-MM-dd}\""));
        var json = new StringBuilder()
            .Append("""{"current":{"time":"2026-11-29T14:00","temperature_2m":12.3,"apparent_temperature":10.1,"relative_humidity_2m":45,"weather_code":0,"is_day":1},""")
            .Append($$$"""
                "hourly":{"time":[{{{times}}}],"temperature_2m":[{{{temps}}}],"weather_code":[{{{codes}}}]},
                "daily":{"time":[{{{days}}}],"weather_code":[0,1,2,3,61,71,95],
                         "temperature_2m_max":[13.5,9,8,7,6,5,4],"temperature_2m_min":[4,3,2,1,0,-1,-2]}}
                """)
            .ToString();

        var f = WeatherClient.ParseForecast(json);

        Assert.Equal(12.3, f.Now.Temp);
        Assert.Equal(10.1, f.Now.Feels);
        Assert.Equal(45, f.Now.Humidity);
        Assert.True(f.Now.IsDay);
        Assert.Equal(24, f.Hours.Count);
        Assert.Equal(15, f.Hours[0].Time.Hour);
        Assert.Equal(11.0, f.Hours[0].Temp);
        Assert.Equal(7, f.Days.Count);
        Assert.Equal(13.5, f.Days[0].Max);
        Assert.Equal(-2, f.Days[6].Min);
        Assert.Equal(new DateOnly(2026, 11, 29), f.Days[0].Date);
    }

    [Fact]
    public void Deg_NoNegativeZero()
    {
        Assert.Equal("0°", WeatherCodes.Deg(-0.3));
        Assert.Equal("-1°", WeatherCodes.Deg(-0.6));
        Assert.Equal("13°", WeatherCodes.Deg(12.5));
    }

    [Fact]
    public void Describe_Codes()
    {
        Assert.Equal(("☀️", "맑음"), WeatherCodes.Describe(0));
        Assert.Equal("🌙", WeatherCodes.Describe(0, false).Icon);
        Assert.Equal("비", WeatherCodes.Describe(63).Text);
        Assert.Equal("알 수 없음", WeatherCodes.Describe(1234).Text);
    }
}
