# **Broken as of June 3 2026 :(**

# OpenVR Fake Headset

A .NET Core console app to fake wearing a headset for easily testing overlays and dashboards. It doesn't actually create a headset - it just fakes it by moving your playspace around.

https://github.com/user-attachments/assets/9a0df459-6409-4e3a-8bd7-52b26f9660ab

I needed this to test out some OpenVR overlays without wearing a headset.

## Usage

Tested on Windows 11 with SteamVR 2.15.6 (June 2026).

**You should enable the null driver first: https://github.com/username223/SteamVRNoHeadset**

1. Launch SteamVR
2. Run the `.exe` and keep the terminal window in focus
3. Press Escape to quit

Use WASD to walk around and arrow keys to look around. Edit `settings.json` to change keybindings.

## Ideas

- actually create a headset (involves heaps of C++)

## Dev

    dotnet run .

## Build

    dotnet build .
