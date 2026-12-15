# PanelPilotUSB

[简体中文](README.zh-CN.md) · [Protocol notes](docs/protocol.md) · [Widget ideas](docs/widgets.md) · [Contributing](CONTRIBUTING.md)

A Windows test utility for USB serial displays. Send a fixed color chart and measure write errors, reconnects and frame counts without a sensor service or virtual display driver.

**Experimental · v0.2.0 · MIT**
The prototype was tested on one Jungle Leopard D215 panel. The modular build includes offline tests. Other models require separate validation.

| Model | Firmware | Image | USB |
| --- | --- | --- | --- |
| D215-NOR-FL7707N-9.16inch-hor | 3.2 | 1920 × 462 | 33C3:7792, MI_00 |

## Quick start

Use Windows 10 or 11 with .NET Framework 4.8. Clone the repository and run the following in PowerShell from its root.

```powershell
.\build.cmd
.\artifacts\PanelPilotUSB.exe --help
```

Build runs 41 offline checks. For a hardware test, close the vendor app in the system tray, connect one supported panel and run one command at a time.

```powershell
.\artifacts\PanelPilotUSB.exe probe
.\artifacts\PanelPilotUSB.exe 2
```

Use 2, 10 or 20 as the target FPS. For a panel mounted clockwise, use `2 --portrait`. Add `--flip` for a counterclockwise mount or use it alone with the frame rate for inverted landscape. Portrait uses a dedicated 462 × 1920 layout and has only been tested offline. Press Q to stop early. Each run lasts up to 15 minutes. Logs stay in `%LOCALAPPDATA%\PanelPilotUSB`. Exit codes are 0 for clean completion, 1 for failure and 2 for a completed run with transport errors.

The panel may go blank after exit. The app sends no firmware updates or reboot commands. Reopen the vendor software to resume normal use.

## Development

Open `src/PanelPilotUSB.csproj` in Visual Studio with the .NET Framework 4.8 targeting pack, or use the bundled build script. No external NuGet packages are needed for the script. GitHub Actions builds a Windows artifact on pushes and pull requests.

This independent project includes no vendor binaries. It currently displays a diagnostic image. Dashboard widgets and additional device families are future work.
