using System.Text.Json;

namespace WeatherApp;

public record AppSettings(string City = "서울", bool Dark = false);

public static class SettingsStore
{
    public static string DefaultPath { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WeatherApp", "settings.json");

    public static AppSettings Load(string path)
    {
        try
        {
            var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path));
            return s is null || string.IsNullOrWhiteSpace(s.City) ? new AppSettings() : s;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return new AppSettings(); // 없거나 깨진 파일 → 기본값
        }
    }

    public static void Save(string path, AppSettings s)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(s));
    }
}
