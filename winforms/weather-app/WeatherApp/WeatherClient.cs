using System.Globalization;
using System.Text.Json;

namespace WeatherApp;

// Open-Meteo에서 날씨를 받아온다. 파싱은 static 함수라 네트워크 없이 테스트 가능.
public class WeatherClient(HttpClient http)
{
    // shortcut: Open-Meteo의 한글 지명 검색이 불완전("서울"은 없고 "서울특별시"는 있음) → 접미사 붙여 재시도. 더 정확히 하려면 국내 지명 API로 교체.
    public async Task<Place?> FindPlaceAsync(string name)
    {
        foreach (var q in new[] { name, name + "시", name + "특별시" })
        {
            var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(q)}&count=10&language=ko";
            if (ParsePlace(await http.GetStringAsync(url)) is { } place) return place;
        }
        return null;
    }

    public async Task<Forecast> GetForecastAsync(Place place)
    {
        var inv = CultureInfo.InvariantCulture;
        var url = "https://api.open-meteo.com/v1/forecast" +
                  $"?latitude={place.Lat.ToString(inv)}&longitude={place.Lon.ToString(inv)}" +
                  "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,is_day" +
                  "&hourly=temperature_2m,weather_code" +
                  "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                  "&timezone=auto&forecast_days=7";
        return ParseForecast(await http.GetStringAsync(url));
    }

    public static Place? ParsePlace(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            return null;
        // 같은 이름이 여러 나라에 있으면 한국 결과를 먼저 (예: "대구"는 북한 결과가 1순위로 옴)
        var r = results.EnumerateArray()
            .FirstOrDefault(x => x.TryGetProperty("country_code", out var cc) && cc.GetString() == "KR", results[0]);
        var country = r.TryGetProperty("country", out var c) ? c.GetString() ?? "" : "";
        return new Place(r.GetProperty("name").GetString()!, country,
            r.GetProperty("latitude").GetDouble(), r.GetProperty("longitude").GetDouble());
    }

    public static Forecast ParseForecast(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var cur = root.GetProperty("current");
        var nowTime = ParseTime(cur.GetProperty("time").GetString()!);
        var now = new CurrentWeather(
            cur.GetProperty("temperature_2m").GetDouble(),
            cur.GetProperty("apparent_temperature").GetDouble(),
            cur.GetProperty("relative_humidity_2m").GetInt32(),
            cur.GetProperty("weather_code").GetInt32(),
            cur.GetProperty("is_day").GetInt32() == 1);

        var h = root.GetProperty("hourly");
        var hTimes = h.GetProperty("time");
        var hTemps = h.GetProperty("temperature_2m");
        var hCodes = h.GetProperty("weather_code");
        var hours = Enumerable.Range(0, hTimes.GetArrayLength())
            .Select(i => new HourWeather(ParseTime(hTimes[i].GetString()!), hTemps[i].GetDouble(), hCodes[i].GetInt32()))
            .Where(x => x.Time > nowTime)
            .Take(24)
            .ToList();

        var d = root.GetProperty("daily");
        var dTimes = d.GetProperty("time");
        var dMax = d.GetProperty("temperature_2m_max");
        var dMin = d.GetProperty("temperature_2m_min");
        var dCodes = d.GetProperty("weather_code");
        var days = Enumerable.Range(0, dTimes.GetArrayLength())
            .Select(i => new DayWeather(
                DateOnly.ParseExact(dTimes[i].GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                dMax[i].GetDouble(), dMin[i].GetDouble(), dCodes[i].GetInt32()))
            .ToList();

        return new Forecast(now, hours, days);
    }

    static DateTime ParseTime(string s) => DateTime.ParseExact(s, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
}
