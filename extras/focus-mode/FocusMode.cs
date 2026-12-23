// Focus mode for the PhoneBox panel: turns on Do not disturb in Windows and quiets the notices of WhatsAppNotice and
// TeamsPanel for a while. When it ends, Do not disturb goes back to how it was.
//   FocusMode.exe 50     focus for 50 minutes (0 = until you stop it); while it is on, sets a new time
//   FocusMode.exe stop   ends it
// Windows keeps its focus API for approved apps, so this presses the button in the notification center, which shows for
// a moment. While it runs, the event "PhoneBoxFocus" exists: that is how the other programs know. If it crashes, they
// are not left quiet.
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;

static class FocusMode
{
    [DllImport("user32")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32")] static extern void keybd_event(byte v, byte s, uint f, UIntPtr e);

    static int Main(string[] a)
    {
        string what = a.Length > 0 ? a[0] : "50";
        int minutes = 0;
        bool stop = what == "stop";
        if (!stop && (!int.TryParse(what, out minutes) || minutes < 0 || minutes > 600)) return 2;

        // a new start replaces the running one, which hands over the Do not disturb state it found
        EventWaitHandle old;
        string handover = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "handover.txt");
        bool? wasOn = null;
        if (EventWaitHandle.TryOpenExisting("PhoneBoxFocus", out old))
        {
            if (!stop) File.WriteAllText(handover, "wait");
            old.Set(); old.Dispose();
            for (int i = 0; i < 80; i++)
            {
                Thread.Sleep(100);
                if (!EventWaitHandle.TryOpenExisting("PhoneBoxFocus", out old)) break;
                old.Dispose();
            }
            if (!stop)
            {
                string s = File.Exists(handover) ? File.ReadAllText(handover) : "";
                if (s == "on" || s == "off") wasOn = s == "on";
                File.Delete(handover);
            }
        }
        if (stop) return 0;

        bool fresh;
        using (var end = new EventWaitHandle(false, EventResetMode.ManualReset, "PhoneBoxFocus", out fresh))
        {
            if (!fresh) return 3;
            long until = minutes == 0 ? 0 : (long)(DateTime.UtcNow.AddMinutes(minutes) - new DateTime(1970, 1, 1)).TotalMilliseconds;
            Panel(until);
            if (wasOn == null) wasOn = Quiet(true);
            Say(wasOn == null ? "focus on, but the Do not disturb button was not found" : "focus on");

            bool stopped = minutes == 0 ? end.WaitOne() : end.WaitOne(TimeSpan.FromMinutes(minutes));
            if (stopped && File.Exists(handover))
            {
                File.WriteAllText(handover, wasOn == null ? "none" : wasOn.Value ? "on" : "off");
                return 0;
            }
            if (wasOn == false) Quiet(false);
            Send("DELETE", "push/focus", null);
            Say("focus off");
            if (!stopped) Send("POST", "notify", "{\"title\":\"Foco\",\"text\":\"Tempo de foco encerrado\",\"level\":\"ok\",\"vibrate\":true,\"seconds\":8}");
        }
        return 0;
    }

    // sets Do not disturb and returns how it was; null when the button is not there (screen locked, for example)
    static bool? Quiet(bool on)
    {
        for (int round = 0; round < 2; round++)               // the first Win+N closes the notification center if it was open
        {
            WinN();
            var t = Stopwatch.StartNew();
            while (t.ElapsedMilliseconds < 2500)
            {
                Thread.Sleep(120);
                try
                {
                    var b = AutomationElement.FromHandle(GetForegroundWindow()).FindFirst(TreeScope.Descendants,
                        new PropertyCondition(AutomationElement.AutomationIdProperty, "DoNotDisturbButton"));
                    object p;
                    if (b == null || !b.TryGetCurrentPattern(TogglePattern.Pattern, out p)) continue;
                    var g = (TogglePattern)p;
                    bool was = g.Current.ToggleState == ToggleState.On;
                    if (was != on) { g.Toggle(); Thread.Sleep(300); }
                    WinN();
                    return was;
                }
                catch { }
            }
        }
        return null;
    }

    static void WinN()
    {
        keybd_event(0x5B, 0, 1, UIntPtr.Zero); keybd_event(0x4E, 0, 0, UIntPtr.Zero);
        keybd_event(0x4E, 0, 2, UIntPtr.Zero); keybd_event(0x5B, 0, 3, UIntPtr.Zero);
    }

    static void Panel(long until)
    {
        long ttl = until == 0 ? 86400 : Math.Max(60, (until - (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds) / 1000);
        Send("POST", "push/focus", "{\"title\":\"Foco\",\"ttl\":" + ttl + ",\"items\":[{\"label\":\"until\",\"value\":\"" + until + "\"}]}");
    }

    static void Say(string s)
    {
        try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "last-run.txt"), DateTime.Now.ToString("s") + "  " + s + "\r\n"); } catch { }
    }

    static void Send(string method, string path, string json)
    {
        try
        {
            var q = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:8765/api/" + path);
            q.Method = method; q.Timeout = 3000; q.Proxy = null;
            if (json != null)
            {
                var d = Encoding.UTF8.GetBytes(json);
                q.ContentType = "application/json";
                using (var s = q.GetRequestStream()) s.Write(d, 0, d.Length);
            }
            using (q.GetResponse()) { }
        }
        catch { }                                             // PhoneBox is closed
    }
}
