# OpenVR Fake Headset

An OpenVR driver and console app that creates a fake headset and controllers that you can manipulate using your keyboard.

<img src="screenshot.png">

**Windows only**

Tested on Windows 11 with SteamVR 2.16.6 (June 2026).

## Status/Limitations

- [x] HMD in SteamVR
- [x] left/right controllers in SteamVR
- [x] remotely control HMD and controller position/rotation via console app
- [ ] HMD can see overlays/dashboards TODO
  - you may need to use the null driver instead until I figure this out

## Usage

There are 2 moving parts to make this work:

- OpenVR/SteamVR driver (must be installed)
- Console app (run anywhere)

### Driver

You must install the driver with SteamVR:

1. Extract ZIP somewhere
2. Add the driver to SteamVR. Powershell:
   ```powershell
    & "C:\Apps\Steam\steamapps\common\SteamVR\bin\win64\vrpathreg.exe" adddriver "C:\Downloads\openvr-fake-headset\shim"
   ```
3. Launch SteamVR

If you want to switch back to your normal VR setup you probably want to uninstall the driver:

1. Remove the driver from SteamVR. Powershell:
   ```powershell
    & "C:\Apps\Steam\steamapps\common\SteamVR\bin\win64\vrpathreg.exe" removedriver "C:\Downloads\openvr-fake-headset\shim"
   ```
2. Launch SteamVR

### Console App

1. Ensure the driver is installed
2. Launch SteamVR
3. Run the `.exe` file anywhere and with the console window open hold down either shift, ctrl or alt and press W/A/D/X or arrow keys to manipulate the HMD and controllers:

| Hold down | Press       | Result                        |
| --------- | ----------- | ----------------------------- |
| Alt       | W           | Headset moves forwards        |
| Alt       | A           | Headset moves left            |
| Alt       | D           | Headset moves right           |
| Alt       | X           | Headset moves backwards       |
| Alt       | R           | Headset moves up              |
| Alt       | F           | Headset moves down            |
| Alt       | Up Arrow    | Headset looks up              |
| Alt       | Left Arrow  | Headset looks left            |
| Alt       | Right Arrow | Headset looks right           |
| Alt       | Down Arrow  | Headset looks down            |
| Alt       | Delete      | Reset                         |
| Shift     | ...         | Same but for left controller  |
| Ctrl      | ...         | Same but for right controller |

Edit the keybindings and other settings in `settings.json` (note the "s" key cannot be bound as it conflicts with Ctrl+S).

## Development

### Shim (Driver)

I wrote it all in VSCode and build with MSBuild (`build.ps1`) assuming Visual Studio 2022 Community is installed.

1. Install Visual Studio somewhere
2. Run `build.ps1` (fix up the Visual Studio path)
3. Launch SteamVR

### Console App

Use the `dotnet` CLI to run or build:

1. Install dotnet CLI: https://learn.microsoft.com/en-us/dotnet/core/tools/
2. `dotnet run`

## Distribution

1. Build shim driver with `build.ps1`
2. Build console app with `dotnet build`
3. Package [TODO]

## Debugging

The driver writes to the SteamVR log (`C:\Apps\Steam\logs\vrserver.txt`) with prefix "shim".

The console app writes to `log.txt`.

## Ideas

- send controller inputs
