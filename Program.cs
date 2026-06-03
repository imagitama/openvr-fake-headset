using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

Console.WriteLine("Starting up...");

var headset = new FakeHeadset();

try
{
    using IApplication app = Application.Create();
    app.Init();

    using Window window = new() { Title = "OpenVR Fake Headset (esc to quit)" };
    Label label = new()
    {
        Text = "Use WASD to walk around, R/F to move up and down, arrow keys to look around",
        X = Pos.Center(),
        Y = Pos.Center()
    };
    window.Add(label);

    var settings = SettingsHelper.GetSettings();

    if (!headset.Init()) throw new Exception("Failed to init fake headset");

    var keyActions = new Dictionary<string, Action>
    {
        { settings.MoveLeft,     headset.MoveLeft     },
        { settings.MoveRight,    headset.MoveRight    },
        { settings.MoveForward,  headset.MoveForward  },
        { settings.MoveBackward, headset.MoveBackward },
        { settings.MoveUp,       headset.MoveUp       },
        { settings.MoveDown,     headset.MoveDown     },
        { settings.LookLeft,     headset.LookLeft     },
        { settings.LookRight,    headset.LookRight    },
        { settings.LookUp,       headset.LookUp       },
        { settings.LookDown,     headset.LookDown     },
        { settings.Reset,        headset.Reset        }
    };

    window.KeyDown += (sender, e) =>
    {
        // Console.WriteLine(e.KeyCode);

        if (keyActions.TryGetValue(e.KeyCode.ToString(), out var action))
            headset.Enqueue(action);
    };

    var vrThread = new Thread(() => headset.Start())
    {
        IsBackground = true,
        Name = "Fake Headset Loop"
    };
    vrThread.Start();

    app.Run(window);

    headset.Stop();
    headset.Dispose();
    StateHelper.Dispose();

    Console.WriteLine("Done");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    headset.Dispose();
    StateHelper.Dispose();
    Environment.Exit(0);
}