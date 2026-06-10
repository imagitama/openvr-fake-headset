using System.Text.Json;

static class SettingsHelper
{
    const string jsonPath = "settings.json";
    private static SettingsObj? _settings;
    public static SettingsObj Settings
    {
        get
        {
            if (_settings == null)
            {
                return GetSettings();
            }
            return _settings;
        }
    }
    private static JsonSerializerOptions _options = new() { WriteIndented = true };

    public static SettingsObj GetSettings()
    {
        if (_settings != null) return _settings;

        if (File.Exists(jsonPath))
        {
            var json = File.ReadAllText(jsonPath);
            var settings = JsonSerializer.Deserialize<SettingsObj>(json) ?? throw new Exception("Failed to parse JSON");
            _settings = settings;
        }
        else
        {
            var settings = new SettingsObj();
            var json = JsonSerializer.Serialize(settings, _options);
            File.WriteAllText(jsonPath, json);
            _settings = settings;
        }

        if (Enum.Parse<ConsoleKey>(_settings.MoveBackward) == ConsoleKey.S) throw new Exception("Cannot set move backward to 's' key because it is a reserved keyboard shortcut");

        return _settings;
    }
}

public class SettingsObj
{
    public string MoveLeft { get; set; } = ConsoleKey.A.ToString();
    public string MoveRight { get; set; } = ConsoleKey.D.ToString();
    public string MoveForward { get; set; } = ConsoleKey.W.ToString();
    public string MoveBackward { get; set; } = ConsoleKey.X.ToString(); // ctrl+s reserved
    public string MoveUp { get; set; } = ConsoleKey.R.ToString();
    public string MoveDown { get; set; } = ConsoleKey.F.ToString();
    public string LookLeft { get; set; } = ConsoleKey.LeftArrow.ToString();
    public string LookRight { get; set; } = ConsoleKey.RightArrow.ToString();
    public string LookUp { get; set; } = ConsoleKey.UpArrow.ToString();
    public string LookDown { get; set; } = ConsoleKey.DownArrow.ToString();
    public string Reset { get; set; } = ConsoleKey.Delete.ToString();
    public float MoveHorizontalMeters { get; set; } = 0.05f;
    public float MoveVerticalMeters { get; set; } = 0.01f;
    public float LookDegrees { get; set; } = 2.0f;
}