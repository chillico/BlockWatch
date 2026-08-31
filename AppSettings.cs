using System.Text.Json;

namespace BlockWatch;

/// <summary>
/// The optional alert channels, remembered between runs so the checkboxes come back the
/// way they were left. Both default off: the window filling with green is the alert that
/// works on its own, and these two exist for the times it needs backing up.
/// </summary>
public class AppSettings
{
    /// <summary>Play the chime when a selection window opens.</summary>
    public bool ChimeEnabled { get; set; }

    /// <summary>Flash the taskbar button when a selection window opens.</summary>
    public bool FlashTaskbarEnabled { get; set; }

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BlockWatch", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                string json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch { /* fall back to defaults */ }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch { /* non-critical */ }
    }
}
