
# LenovoPlayPause

Map the user-defined key to Play / Pause on Lenovo laptops, with no flashing console window.

_Note: I've tested on ThinkPad T14s Gen 6._

## How it works

`Launcher.cs` is a self-contained C# program that calls the Win32 `SendMessageW` API, sending a `WM_APPCOMMAND / APPCOMMAND_MEDIA_PLAY_PAUSE` message directly to the foreground window. No subprocesses, no admin rights required.

## Usage

> [!IMPORTANT]
> In recent Lenovo/ThinkPad drivers, Lenovo has disabled selecting arbitrary executable files.
> To be able to select `LenovoPlayPause.exe`, you must first create a shortcut for it in the Start Menu:
>
> 1. Copy `dist\release\LenovoPlayPause.exe` to a permanent location (e.g. `C:\Program Files\LenovoPlayPause\`)
> 2. Create a shortcut of `LenovoPlayPause.exe`
> 3. Place the shortcut in:
>    ```
>    C:\Users\USERNAME\AppData\Roaming\Microsoft\Windows\Start Menu\Programs
>    ```

### Lenovo Keyboard Manager (recommended)

1. Open Control Panel → `System and Security` → `Lenovo - Keyboard Manager`
2. Go to the `User-defined key` tab
3. Choose `Add File` and select `LenovoPlayPause.exe`

> If `Lenovo - Keyboard Manager` is missing from Control Panel, reinstall [Hotkey Features Integration](https://support.lenovo.com/us/en/downloads/ds029026).

### Lenovo Vantage

1. Open Lenovo Vantage and go to the `User-defined Key` section
2. Choose `Open Files` and select `LenovoPlayPause.exe`

## Compiling

No extra tools needed — uses the .NET Framework C# compiler built into Windows.

Run in PowerShell (no admin required):

```powershell
# Create output folder
New-Item -ItemType Directory -Force "dist\release"

# Compile
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe `
  /target:winexe /platform:x64 /optimize `
  /out:"dist\release\LenovoPlayPause.exe" `
  Launcher.cs
```

Output is a single `LenovoPlayPause.exe` (~3.5 KB) with no dependencies.
