namespace WeatherApp;

// WMO 날씨 코드 → 아이콘/설명 (https://open-meteo.com/en/docs 의 표)
public static class WeatherCodes
{
    // int로 바꿔서 "-0°" 방지
    public static string Deg(double t) => $"{(int)Math.Round(t, MidpointRounding.AwayFromZero)}°";

    public static (string Icon, string Text) Describe(int code, bool isDay = true) => code switch
    {
        0 => (isDay ? "☀️" : "🌙", "맑음"),
        1 or 2 => (isDay ? "⛅" : "☁️", "구름 조금"),
        3 => ("☁️", "흐림"),
        45 or 48 => ("🌫️", "안개"),
        >= 51 and <= 67 or >= 80 and <= 82 => ("🌧️", "비"),
        >= 71 and <= 77 or 85 or 86 => ("❄️", "눈"),
        >= 95 and <= 99 => ("⛈️", "뇌우"),
        _ => ("❔", "알 수 없음"),
    };
}
