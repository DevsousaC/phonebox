// Opens Iriun Webcam, or shows its window when it already runs, and brings it to the front.
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static class PhoneCamera
{
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

    static IntPtr Find()
    {
        IntPtr r = IntPtr.Zero;
        foreach (Process p in Process.GetProcessesByName("IriunWebcam"))
            EnumWindows((h, l) =>
            {
                uint id; GetWindowThreadProcessId(h, out id);
                if (id != p.Id || !IsWindowVisible(h)) return true;
                var t = new StringBuilder(100); GetWindowText(h, t, 100);
                if (!t.ToString().StartsWith("Iriun Webcam")) return true;
                r = h; return false;
            }, IntPtr.Zero);
        return r;
    }

    static int Main()
    {
        string exe = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) + @"\Iriun Webcam\IriunWebcam.exe";
        try { Process.Start(exe); } catch { return 2; }
        IntPtr h = IntPtr.Zero;
        for (int i = 0; i < 50 && h == IntPtr.Zero; i++) { Thread.Sleep(200); h = Find(); }
        if (h == IntPtr.Zero) return 3;
        for (int i = 0; i < 5 && GetForegroundWindow() != h; i++)
        {
            if (IsIconic(h)) ShowWindow(h, 9);
            keybd_event(0x12, 0, 0, UIntPtr.Zero);      // Windows allows the change only after a key
            SetForegroundWindow(h);
            keybd_event(0x12, 0, 2, UIntPtr.Zero);
            Thread.Sleep(300);
        }
        return GetForegroundWindow() == h ? 0 : 1;
    }
}
