# ComPortTray

A lightweight Windows system tray application that monitors COM (serial) ports in real time.

![Windows](https://img.shields.io/badge/platform-Windows-blue)
![.NET 10](https://img.shields.io/badge/.NET-10.0-purple)
![WinForms](https://img.shields.io/badge/UI-WinForms-informational)

## Features

- **System tray icon** — lives quietly in the notification area, no taskbar window.
- **Live port list** — right-click the tray icon to see all currently connected COM ports with their friendly device names (e.g. `COM3 | USB Serial Device (COM3)`).
- **Connect / disconnect notifications** — Windows balloon-tip popup whenever a COM port is added or removed, showing the port number and device name.
- **Auto-refresh** — scans for port changes every 3 seconds.
- **WMI device names** — resolves friendly names via `Win32_PnPEntity` so you see the actual device, not just `COMx`.
- **Self-contained single-file EXE** — no installer or runtime required on the target machine.

## Requirements

### To run the pre-built EXE
- Windows 10 or later (x64)
- No additional runtime needed (self-contained)

### To build from source
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- Windows (WinForms target)

## Building

### Debug build (for development)

```powershell
dotnet build
```

### Release build (standard)

```powershell
dotnet build -c Release
```

### Publish as a self-contained single-file EXE

This produces a single portable `.exe` with no external dependencies:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

The output EXE is written to:

```
bin\Release\net10.0-windows\win-x64\publish\ComPortTray.exe
```

Copy `ComPortTray.exe` to any location you prefer (e.g. `C:\Tools\ComPortTray\`).

## Usage

Double-click `ComPortTray.exe`. The COM port monitor icon appears in the system tray (notification area, bottom-right of taskbar).

- **Right-click** the icon to see the list of active COM ports and their device names.
- **Balloon notifications** appear automatically when a device is plugged in or removed.
- To stop the application, right-click the tray icon and choose **Exit**.

## Add to Windows Startup

To launch ComPortTray automatically when Windows starts, add a shortcut to the Windows Startup folder:

### Method 1 — Startup folder (recommended, per-user)

1. Press **Win + R**, type `shell:startup`, and press **Enter**.
2. The **Startup** folder opens in File Explorer.
3. Copy (or create a shortcut to) `ComPortTray.exe` into that folder.

The app will now launch silently at every login.

### Method 2 — Task Scheduler (run before login / all users)

1. Open **Task Scheduler** (`taskschd.msc`).
2. Click **Create Basic Task…**
3. Name it `ComPortTray`, click **Next**.
4. Trigger: **When I log on**, click **Next**.
5. Action: **Start a program**, click **Next**.
6. Browse to the full path of `ComPortTray.exe`, click **Next**.
7. Click **Finish**.

> **Tip:** In the task properties → *General* tab, check **"Run only when user is logged on"** and untick **"Run with highest privileges"** unless your environment requires elevated access.

### Method 3 — Registry run key

Open **Registry Editor** (`regedit`) and navigate to:

```
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
```

Create a new **String value**:
- **Name:** `ComPortTray`
- **Value:** full path to `ComPortTray.exe`, e.g. `C:\Tools\ComPortTray\ComPortTray.exe`

## Project Structure

```
ComPortTray/
├── Program.cs            # Entry point – starts TrayAppContext
├── TrayAppContext.cs     # Core logic: tray icon, port monitoring, notifications
├── Form1.cs              # Minimal WinForms form (required by the SDK template)
├── ComPortTray.csproj    # Project file (.NET 10, WinExe, WinForms)
└── com.ico               # Tray icon
```

## Dependencies

| Package | Version | Purpose |
|---|---|---|
| `System.IO.Ports` | 10.0.5 | Enumerate available COM ports |
| `System.Management` | 10.0.5 | WMI queries for friendly device names |

## License

MIT — free to use, modify, and distribute.
