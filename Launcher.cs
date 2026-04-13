using System;
using System.Runtime.InteropServices;

class Launcher
{
    const int WM_APPCOMMAND = 0x0319;
    const int APPCOMMAND_MEDIA_PLAY_PAUSE = 14;

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern IntPtr SendMessageW(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

    static void Main()
    {
        IntPtr hwnd = GetForegroundWindow();
        SendMessageW(hwnd, WM_APPCOMMAND, hwnd, (IntPtr)(APPCOMMAND_MEDIA_PLAY_PAUSE << 16));
    }
}
