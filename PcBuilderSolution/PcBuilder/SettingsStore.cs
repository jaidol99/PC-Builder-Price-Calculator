using System.Text.Json;

namespace PcBuilder;

public class AppSettings
{
    public string SerpApiKey { get; set; } = "";
    public string CountryCode { get; set; } = "ph";   // "ph" = Philippines (prices in PHP)
    public bool DarkMode { get; set; }
}

// Saves settings on the user's own PC (%AppData%\PcBuilder\settings.json),
// so the API key is never written inside the source code or the build files.
public static class SettingsStore
{
    private static readonly string Dir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PcBuilder");
    private static readonly string FilePath = Path.Combine(Dir, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch { /* corrupted file: fall back to defaults */ }
        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Dir);
        File.WriteAllText(FilePath,
            JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }
}
