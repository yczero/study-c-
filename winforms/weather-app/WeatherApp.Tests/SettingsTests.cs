using WeatherApp;

namespace WeatherApp.Tests;

public class SettingsTests
{
    static string TempPath() => Path.Combine(Path.GetTempPath(), "weatherapp-test-" + Guid.NewGuid(), "settings.json");

    [Fact]
    public void SaveThenLoad_RoundTrips()
    {
        var path = TempPath();
        SettingsStore.Save(path, new AppSettings("부산", true));
        Assert.Equal(new AppSettings("부산", true), SettingsStore.Load(path));
    }

    [Fact]
    public void Load_Missing_ReturnsDefaults()
    {
        Assert.Equal(new AppSettings("서울", false), SettingsStore.Load(TempPath()));
    }

    [Fact]
    public void Load_Corrupt_ReturnsDefaults()
    {
        var path = TempPath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "{not json");
        Assert.Equal(new AppSettings("서울", false), SettingsStore.Load(path));
    }
}
