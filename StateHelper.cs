using System.Text.Json;

static class StateHelper
{
    const string jsonPath = "state.json";
    public static State? LastState;
    private static StreamWriter? _writer;
    private static JsonSerializerOptions _options = new() { WriteIndented = true };

    public static State Read()
    {
        if (LastState != null) return LastState;

        // Console.WriteLine("Loading state...");

        if (File.Exists(jsonPath))
        {
            var json = File.ReadAllText(jsonPath);
            var state = JsonSerializer.Deserialize<State>(json) ?? throw new Exception("Failed to parse JSON");
            LastState = state;
        }
        else
        {
            var state = new State();
            Write(state);
            LastState = state;
        }

        return LastState;
    }

    public static void Write(State newState)
    {
        var json = JsonSerializer.Serialize(newState, _options);

        _writer ??= new(jsonPath, append: false);
        _writer.BaseStream.SetLength(0);
        _writer.Write(json);
        _writer.Flush();

        LastState = newState;
    }

    public static void Dispose()
    {
        _writer?.Dispose();
    }
}

class State
{
    public float X { get; set; } = 0; // meters
    public float Y { get; set; } = 0; // meters
    public float Z { get; set; } = 0; // meters
    public float Yaw { get; set; } = 0; // radians
    public float Pitch { get; set; } = 0; // radians
}