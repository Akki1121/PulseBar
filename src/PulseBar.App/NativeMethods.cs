using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows;

namespace PulseBar.App;

internal static class NativeMethods
{
    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }


    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    private static readonly IntPtr HWND_TOPMOST = new(-1);
    private const uint SWP_NOACTIVATE = 0x0010, SWP_NOMOVE = 0x0002, SWP_NOSIZE = 0x0001;

    /// <summary>Primary taskbar bounds i device pixels. </summary>
    public static bool TryGetTaskbarBounds(out Rect bounds)
    {
        var hwnd = FindWindow("Shell_TrayWnd", null);

        if (hwnd == IntPtr.Zero || !GetWindowRect(hwnd, out var rect))
        {
            bounds = Rect.Empty;
            return false;
        }
        bounds = new Rect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
        return true;
    }

    /// <summary>Re-Asserts topmost so clicking the taskbar doesn't bury our window.</summary>
    public static void KeepOnTop(Window window)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd != IntPtr.Zero)
            SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
    }
}