
# LenovoPlayPause

A tiny Windows utility that simulates a **Play/Pause media key** press. Designed for Lenovo devices that lack a dedicated media key, mapped via Lenovo Vantage Keyboard Manager.

## How it works

`Launcher.cs` is a self-contained C# program that calls the Win32 `SendMessageW` API, sending a `WM_APPCOMMAND / APPCOMMAND_MEDIA_PLAY_PAUSE` message directly to the foreground window. No Python, no subprocesses, no admin rights required.

## Usage

Point **Lenovo Vantage → Keyboard Manager** to:

```
dist\release\LenovoPlayPause.exe
```

## Compiling

Requires no extra tools — uses the .NET Framework compiler built into Windows.

Run in PowerShell (no admin needed):

```powershell
# Create output folder
New-Item -ItemType Directory -Force "dist\release"

# Compile
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe `
  /target:winexe /platform:x64 /optimize `
  /out:"dist\release\LenovoPlayPause.exe" `
  Launcher.cs
```

The output is a single `LenovoPlayPause.exe` (~3.5 KB) with no dependencies.
