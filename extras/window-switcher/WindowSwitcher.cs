// Lists the open windows for PhoneBox (pushed value "window-switcher") and brings one to the front.
// Usage: WindowSwitcher.exe        only refreshes the list
//        WindowSwitcher.exe <id>   brings window <id> to the front, then refreshes the list
//        WindowSwitcher.exe max    maximizes the front window (Win+Up only moves a snapped one to the top half)
// Talks only to the PhoneBox agent on this computer. The list expires by itself after 10 minutes.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static class WindowSwitcher
{
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc f, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint c);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetWindowLongPtr(IntPtr h, int i);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int size);

    class Item { public long Id; public string App, Title; public bool Min; }

    static List<Item> List()
    {
        var r = new List<Item>();
        EnumWindows((h, l) =>
        {
            if (!IsWindowVisible(h)) return true;
            long ex = GetWindowLongPtr(h, -20).ToInt64();
            bool appWin = (ex & 0x40000) != 0;
            if ((ex & 0x80) != 0 && !appWin) return true;                 // tool window
            if (GetWindow(h, 4) != IntPtr.Zero && !appWin) return true;   // owned by another window
            var t = new StringBuilder(300); GetWindowText(h, t, 300);
            if (t.Length == 0) return true;
            var c = new StringBuilder(200); GetClassName(h, c, 200);
            string cls = c.ToString();
            if (cls == "Progman" || cls == "WorkerW" || cls == "Windows.UI.Core.CoreWindow") return true;
            int cloak = 0; DwmGetWindowAttribute(h, 14, out cloak, 4);
            // 2 = hidden by the shell: on another virtual desktop, but also a suspended store app
            if (cloak != 0 && !(cloak == 2 && cls != "ApplicationFrameWindow")) return true;
            uint pid; GetWindowThreadProcessId(h, out pid);
            string app = "";
            try { app = Process.GetProcessById((int)pid).ProcessName; } catch { }
            r.Add(new Item { Id = h.ToInt64(), App = app, Title = t.ToString(), Min = IsIconic(h) });
            return true;
        }, IntPtr.Zero);
        return r;
    }

    static string J(string s)
    {
        var b = new StringBuilder("\"");
        foreach (char ch in s)
        {
            if (ch == '"' || ch == '\\') b.Append('\\').Append(ch);
            else if (ch < 32) b.Append(' ');
            else b.Append(ch);
        }
        return b.Append('"').ToString();
    }

    static void Push()
    {
        long front = GetForegroundWindow().ToInt64();
        var b = new StringBuilder("{\"title\":\"Windows\",\"ttl\":600,\"items\":[");
        int n = 0;
        foreach (var w in List())
        {
            if (n == 24) break;
            string t = w.Title.Length > 90 ? w.Title.Substring(0, 90) : w.Title;
            if (n++ > 0) b.Append(',');
            b.Append("{\"label\":").Append(J(w.App + "\u00a6" + t))
             .Append(",\"value\":").Append(J(w.Id + (w.Id == front ? "*" : w.Min ? "-" : ""))).Append('}');
        }
        b.Append("]}");
        var q = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + Port() + "/api/push/window-switcher");
        q.Method = "POST"; q.ContentType = "application/json"; q.Timeout = 4000; q.Proxy = null;
        var d = Encoding.UTF8.GetBytes(b.ToString());
        using (var s = q.GetRequestStream()) s.Write(d, 0, d.Length);
        using (q.GetResponse()) { }
    }

    // the agent writes the port it really uses here, in case the default one was taken
    static int Port()
    {
        try
        {
            var f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PhoneBox", "running-port");
            int p;
            if (int.TryParse(File.ReadAllText(f).Trim(), out p) && p > 0 && p < 65536) return p;
        }
        catch { }
        return 8765;
    }

    static int Main(string[] a)
    {
        long id;
        if (a.Length > 0 && a[0] == "max")
        {
            long front = GetForegroundWindow().ToInt64();
            var all = List();
            // with the taskbar in front, use the topmost open window
            var w = all.Find(x => x.Id == front) ?? all.Find(x => !x.Min);
            if (w == null) return 1;
            ShowWindow(new IntPtr(w.Id), 3);
            return 0;
        }
        if (a.Length > 0 && long.TryParse(a[0], out id) && id > 0)
        {
            var w = List().Find(x => x.Id == id);   // only a window that is in the list
            if (w != null)
            {
                var h = new IntPtr(id);
                if (IsIconic(h)) ShowWindow(h, 9);
                keybd_event(0x12, 0, 0, UIntPtr.Zero);   // Windows allows the switch only after a key press
                SetForegroundWindow(h);
                keybd_event(0x12, 0, 2, UIntPtr.Zero);
                Thread.Sleep(350);
            }
        }
        try { Push(); return 0; } catch { return 1; }
    }
}
