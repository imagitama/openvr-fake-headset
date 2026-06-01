using System.Text.Json;
using Terminal.Gui.Drivers;

static class SettingsHelper
{
    const string jsonPath = "settings.json";
    public static Settings? LastSettings;
    private static JsonSerializerOptions _options = new() { WriteIndented = true };

    public static Settings GetSettings()
    {
        if (LastSettings != null) return LastSettings;

        // Console.WriteLine("Loading settings...");

        if (File.Exists(jsonPath))
        {
            var json = File.ReadAllText(jsonPath);
            var settings = JsonSerializer.Deserialize<Settings>(json) ?? throw new Exception("Failed to parse JSON");
            LastSettings = settings;
        }
        else
        {
            var settings = new Settings();
            var json = JsonSerializer.Serialize(settings, _options);
            File.WriteAllText(jsonPath, json);
            LastSettings = settings;
        }

        return LastSettings;
    }
}

class Settings
{
    public string MoveLeft { get; set; } = KeyCode.A.ToString();
    public string MoveRight { get; set; } = KeyCode.D.ToString();
    public string MoveForward { get; set; } = KeyCode.W.ToString();
    public string MoveBackward { get; set; } = KeyCode.S.ToString();
    public string MoveUp { get; set; } = KeyCode.R.ToString();
    public string MoveDown { get; set; } = KeyCode.F.ToString();
    public string LookLeft { get; set; } = KeyCode.CursorLeft.ToString();
    public string LookRight { get; set; } = KeyCode.CursorRight.ToString();
    public string LookUp { get; set; } = KeyCode.CursorUp.ToString();
    public string LookDown { get; set; } = KeyCode.CursorDown.ToString();
    public string Reset { get; set; } = KeyCode.Delete.ToString();
    public float MoveAmount { get; set; } = 0.05f; // meters
    public float LookAmount { get; set; } = 0.05f; // meters
}