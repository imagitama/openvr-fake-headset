using System.Text;

Console.WriteLine("Starting up...");

var hmd = new Hmd();
var leftController = new Controller();
var rightController = new Controller();

try
{
    var initialState = StateHelper.Read();
    var settings = SettingsHelper.GetSettings();

    hmd.Init(initialState.Hmd);
    leftController.Init(ControllerHand.Left, initialState.LeftController);
    rightController.Init(ControllerHand.Right, initialState.RightController);

    bool running = true;
    StringBuilder commandBuffer = new();

    while (running)
    {
        try
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                running = false;
                break;
            }

            bool isAltHead = keyInfo.Modifiers.HasFlag(ConsoleModifiers.Alt);
            bool isShiftHeld = keyInfo.Modifiers.HasFlag(ConsoleModifiers.Shift);
            bool isCtrlHeld = keyInfo.Modifiers.HasFlag(ConsoleModifiers.Control);

            Device? device = isShiftHeld ? leftController
                : isCtrlHeld ? rightController
                : isAltHead ? hmd : null;

            // Output.Send($"KeyDown key={keyInfo.Key} shift={isShiftHeld} ctrl={isCtrlHeld} alt={isAltHead}");

            if (device != null)
            {
                var keyActions = new Dictionary<ConsoleKey, Action>
                {
                    { Enum.Parse<ConsoleKey>(settings.MoveLeft),     device.MoveLeft     },
                    { Enum.Parse<ConsoleKey>(settings.MoveRight),    device.MoveRight    },
                    { Enum.Parse<ConsoleKey>(settings.MoveForward),  device.MoveForward  },
                    { Enum.Parse<ConsoleKey>(settings.MoveBackward), device.MoveBackward },
                    { Enum.Parse<ConsoleKey>(settings.MoveUp),       device.MoveUp       },
                    { Enum.Parse<ConsoleKey>(settings.MoveDown),     device.MoveDown     },
                    { Enum.Parse<ConsoleKey>(settings.LookLeft),     device.RotateLeft   },
                    { Enum.Parse<ConsoleKey>(settings.LookRight),    device.RotateRight  },
                    { Enum.Parse<ConsoleKey>(settings.LookUp),       device.RotateUp     },
                    { Enum.Parse<ConsoleKey>(settings.LookDown),     device.RotateDown   },
                    { Enum.Parse<ConsoleKey>(settings.Reset),        device.Reset        }
                };

                if (keyActions.TryGetValue(keyInfo.Key, out var action))
                {
                    action();
                    StateHelper.WriteDevices(hmd, leftController, rightController);
                }
            }
            else if (keyInfo.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();

                string input = commandBuffer.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    string[] commandArgs = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    CommandHelper.HandleCommand(commandArgs, hmd, leftController, rightController);
                }

                commandBuffer.Clear();
                Console.Write("> ");
            }
            else if (keyInfo.KeyChar != '\0')
            {
                commandBuffer.Append(keyInfo.KeyChar);
                Console.Write(keyInfo.KeyChar);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to process input: {ex.Message}");
            Console.WriteLine($"{ex.StackTrace}");
        }
    }

    hmd.Shutdown();
    leftController.Shutdown();
    rightController.Shutdown();
    StateHelper.Dispose();
    Output.Dispose();

    Console.WriteLine("Done");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    hmd.Shutdown();
    leftController.Shutdown();
    rightController.Shutdown();
    StateHelper.Dispose();
    Output.Dispose();
    Environment.Exit(0);
}