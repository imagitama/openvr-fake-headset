public static class CommandHelper
{
    public static void HandleCommand(string[] args, Hmd hmd, Controller leftController, Controller rightController)
    {
        if (args.Length < 2)
        {
            throw new Exception($"Args less than 2");
        }

        string targetDevice = args[0].ToLower();
        string action = args[1].ToLower();

        // Grab everything after the device and action as extra arguments
        string[] extraArgs = args.Skip(2).ToArray();

        Device device = targetDevice switch
        {
            "hmd" => hmd,
            "left" or "leftcontroller" => leftController,
            "right" or "rightcontroller" => rightController,
            _ => null
        };

        if (device is null)
        {
            Console.WriteLine("Need a device: hmd, left, right");
        }
        else
        {
            Console.WriteLine("End of command");
        }

        // TODO
    }
}