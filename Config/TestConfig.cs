using System.Text.Json;

namespace PlaywrightPom.Config;

/// <summary>
/// Single place that reads appsettings.json. Nothing else in the project
/// knows the URL or any other setting. Override the URL per run with the
/// BASE_URL environment variable (handy for CI / other environments).
/// </summary>
public static class TestConfig
{
    private sealed class Settings
    {
        public string BaseUrl { get; set; } = "";
        public string TestDataFile { get; set; } = "TestData/TestData.xlsx";
        public bool RecordVideo { get; set; } = true;
        public bool ScreenshotOnPass { get; set; } = true;
        public int DefaultTimeoutMs { get; set; } = 30000;
        public int NavigationTimeoutMs { get; set; } = 90000;
    }

    private static readonly Lazy<Settings> Current = new(Load);

    private static Settings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var s = JsonSerializer.Deserialize<Settings>(
                    File.ReadAllText(path),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException("appsettings.json is empty or invalid");

        var envUrl = Environment.GetEnvironmentVariable("BASE_URL");
        if (!string.IsNullOrWhiteSpace(envUrl)) s.BaseUrl = envUrl;

        if (string.IsNullOrWhiteSpace(s.BaseUrl))
            throw new InvalidOperationException("BaseUrl is missing in appsettings.json");
        return s;
    }

    public static string BaseUrl => Current.Value.BaseUrl;
    public static bool RecordVideo => Current.Value.RecordVideo;
    public static bool ScreenshotOnPass => Current.Value.ScreenshotOnPass;
    public static int DefaultTimeoutMs => Current.Value.DefaultTimeoutMs;
    public static int NavigationTimeoutMs => Current.Value.NavigationTimeoutMs;
    public static string TestDataPath => Path.Combine(AppContext.BaseDirectory, Current.Value.TestDataFile);

    // Output folders (inside bin/Debug/net8.0)
    public static string ScreenshotDir => Path.Combine(AppContext.BaseDirectory, "screenshots");
    public static string VideoDir => Path.Combine(AppContext.BaseDirectory, "videos");
    public static string VideoTempDir => Path.Combine(AppContext.BaseDirectory, "videos", "_tmp");
}
