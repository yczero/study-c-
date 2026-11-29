namespace WeatherApp;

public record Place(string Name, string Country, double Lat, double Lon);
public record CurrentWeather(double Temp, double Feels, int Humidity, int Code, bool IsDay);
public record HourWeather(DateTime Time, double Temp, int Code);
public record DayWeather(DateOnly Date, double Max, double Min, int Code);
public record Forecast(CurrentWeather Now, IReadOnlyList<HourWeather> Hours, IReadOnlyList<DayWeather> Days);
