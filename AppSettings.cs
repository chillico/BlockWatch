using System.Text.Json;

namespace BlockWatch;

/// <summary>What the window is counting down to.</summary>
public enum AppMode
{
    /// <summary>The repeating block selection windows.</summary>
    Selection,

    /// <summary>The time to leave for one scheduled block.</summary>
    Leave,
}

/// <summary>
/// The choices remembered between runs, so the window comes back the way it was left.
/// Each mode keeps its own pair of alert options. For selection windows both default off:
/// the window filling with green is the alert that works on its own, and these two exist
/// for the times it needs backing up. Leaving happens once rather than every 15 minutes,
/// so there the chime starts on.
/// </summary>
public class AppSettings
{
    /// <summary>Play the chime when a selection window opens.</summary>
    public bool ChimeEnabled { get; set; }

    /// <summary>Flash the taskbar button when a selection window opens.</summary>
    public bool FlashTaskbarEnabled { get; set; }

    /// <summary>The mode the window was last in.</summary>
    public AppMode Mode { get; set; }

    /// <summary>The block start time last entered, always on a quarter hour.</summary>
    public TimeOnly BlockStart { get; set; } = new(14, 30);

    /// <summary>How many minutes before the block starts to leave.</summary>
    public int LeadMinutes { get; set; } = 30;

    /// <summary>Play the chime when it is time to leave.</summary>
    public bool LeaveChimeEnabled { get; set; } = true;

    /// <summary>Flash the taskbar button when it is time to leave.</summary>
    public bool LeaveFlashTaskbarEnabled { get; set; }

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
