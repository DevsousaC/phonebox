// Shows Microsoft Teams notices and incoming calls on the PhoneBox panel, and answers or declines a call from there.
//   TeamsPanel.exe           stays in the background and keeps the panel up to date
//   TeamsPanel.exe accept    answers the call that is ringing, with audio
//   TeamsPanel.exe decline   declines it
//   TeamsPanel.exe look      writes the button names of small Teams windows to last-run.txt, presses nothing
//   TeamsPanel.exe stop      ends the one in the background
// With PhoneBox on another port, add port=NNNN when starting it.
// Only the first line of a notice (who it is from) is read, never the message. Nothing leaves this PC and its panel.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;
using Windows.Foundation;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

static class TeamsPanel
{
    static string Api = "http://127.0.0.1:8765/api/";
    const string Page = "teams", Key = "teams";
    const int MaxNotices = 12;

    // The accept button must have one word of each of the first two lists: a plain "Accept" can be a meeting invitation.
    // If a Teams update changes the names, "look" shows them and this is the place to fix.
    static readonly string[] Accept = { "aceitar", "atender", "accept", "answer" };
    static readonly string[] Kind = { "\u00e1udio", "audio", "voz", "chamada", "call" };
    static readonly string[] Decline = { "recusar", "rejeitar", "decline", "reject" };
    static readonly string[] Video = { "v\u00eddeo", "video" };

    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32")] static extern bool EnumWindows(EnumProc f, IntPtr l);
    [DllImport("user32")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32")] static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
    [DllImport("user32")] static extern bool GetWindowRect(IntPtr h, out Rect r);
    struct Rect { public int L, T, R, B; }

    class Call { public AutomationElement Yes, No; public string Who; }

    // the window of an incoming call is small; the big ones are left alone, as reading them each second would be slow
    static List<IntPtr> SmallWindows()
    {
        var pids = new HashSet<int>(Process.GetProcessesByName("ms-teams").Select(p => p.Id));
        var l = new List<IntPtr>();
        if (pids.Count == 0) return l;
        EnumWindows((h, _) =>
        {
            int pid; Rect r;
            GetWindowThreadProcessId(h, out pid);
            if (pids.Contains(pid) && IsWindowVisible(h) && GetWindowRect(h, out r))
            {
                int w = r.R - r.L, t = r.B - r.T;
                if (w > 80 && t > 40 && w < 900 && t < 700) l.Add(h);
            }
            return true;
        }, IntPtr.Zero);
        return l;
    }

    static List<AutomationElement> All(AutomationElement w, ControlType t)
    {
        return w.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, t)).Cast<AutomationElement>().ToList();
    }

    static bool Has(string name, string[] words) { return words.Any(x => name.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0); }

    static Call Ringing()
    {
        foreach (var h in SmallWindows())
            try
            {
                var w = AutomationElement.FromHandle(h);
                var b = All(w, ControlType.Button);
                var no = b.Find(x => Has(x.Current.Name, Decline));
                var yes = b.Find(x => Has(x.Current.Name, Accept) && Has(x.Current.Name, Kind) && !Has(x.Current.Name, Video));
                if (yes == null || no == null) continue;      // both in the same window, or it is not a call
                var who = All(w, ControlType.Text).Select(x => x.Current.Name.Trim()).FirstOrDefault(x => x.Length > 1)
                          ?? w.Current.Name.Split('|')[0].Trim();
                return new Call { Yes = yes, No = no, Who = who == "" ? "Teams" : who };
            }
            catch { }                                         // closed while being read
        return null;
    }

    static int Answer(bool yes)
    {
        bool pressed = false;
        var t = Stopwatch.StartNew(); long wait = 0;
        while (t.ElapsedMilliseconds < 5000)
        {
            var c = Ringing();
            if (c == null)
            {
                if (pressed) return Say(0, yes ? "call answered" : "call declined");
                if (t.ElapsedMilliseconds > 1500) return Say(3, "no call is ringing");
            }
            else if (t.ElapsedMilliseconds >= wait)
                try
                {
                    ((InvokePattern)(yes ? c.Yes : c.No).GetCurrentPattern(InvokePattern.Pattern)).Invoke();
                    pressed = true; wait = t.ElapsedMilliseconds + 1500;
                }
                catch { }
            Thread.Sleep(120);
        }
        return Say(4, pressed ? "pressed, but the call is still ringing" : "could not press the button");
    }

    static int Look()
    {
        var b = new StringBuilder("small Teams windows:");
        foreach (var h in SmallWindows())
            try { b.Append("\r\n- ").Append(string.Join(" / ", All(AutomationElement.FromHandle(h), ControlType.Button).Select(x => x.Current.Name))); } catch { }
        return Say(0, b.ToString());
    }

    static int Say(int code, string s)
    {
        try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "last-run.txt"), DateTime.Now.ToString("s") + "  " + s + "\r\n"); } catch { }
        return code;
    }

    [MTAThread]
    static int Main(string[] a)
    {
        string what = a.Length > 0 ? a[0] : "";
        if (what == "accept" || what == "decline") return Answer(what == "accept");
        if (what == "look") return Look();
        string app = "MSTeams";
        foreach (var x in a)
        {
            int port;
            if (x.StartsWith("app=")) app = x.Substring(4);   // another program's notices, for tests
            if (x.StartsWith("port=") && int.TryParse(x.Substring(5), out port)) Api = "http://127.0.0.1:" + port + "/api/";
        }
        bool fresh;
        using (var end = new EventWaitHandle(false, EventResetMode.ManualReset, "PhoneBoxTeams", out fresh))
        {
            if (what == "stop") { end.Set(); Thread.Sleep(1500); return 0; }
            if (!fresh) return 0;                             // one is already running
            Watch(app, end);
            Send("DELETE", "push/" + Key, null);
            Say(0, "stopped");
        }
        return 0;
    }

    static void Watch(string app, EventWaitHandle end)
    {
        var listener = UserNotificationListener.Current;
        bool notices = listener.GetAccessStatus() == UserNotificationListenerAccessStatus.Allowed;
        Say(0, notices ? "running" : "running, calls only: Windows does not allow reading notifications");
        HashSet<string> seen = null; string last = null, ringing = null;
        do
        {
            var items = new List<string>();
            var c = Ringing();
            var who = c == null ? null : Cut(c.Who);
            if (who != null) items.Add(Item("call", who));
            if (notices)
                try
                {
                    var now = new HashSet<string>();
                    foreach (var n in Read(listener, app))
                    {
                        string id = n.Id + "|" + n.CreationTime.Ticks, name = Cut(From(n));
                        now.Add(id);
                        items.Add(Item(n.CreationTime.ToUnixTimeMilliseconds().ToString(), name));
                        // the ones that were there at the start are listed, without a notice
                        if (seen != null && !seen.Contains(id) && !Focus()) Notify("Teams", name, "ok", 6);
                    }
                    seen = now;
                }
                catch { }
            if (who != null && ringing == null)
            {
                Send("POST", "goto/" + Page + "?countdown=0", "{}");
                Notify("Chamada do Teams", who, "warn", 5);
            }
            var body = "{\"title\":\"Teams\",\"ttl\":" + (who != null ? 90 : 43200) + ",\"items\":[" + string.Join(",", items) + "]}";
            // a ringing call expires by itself, so a crash never leaves it on the panel
            if (body != last && Send("POST", "push/" + Key, body)) last = body;
            ringing = who;
        } while (!end.WaitOne(1000));
    }

    static List<UserNotification> Read(UserNotificationListener l, string app)
    {
        var op = l.GetNotificationsAsync(NotificationKinds.Toast);
        for (int i = 0; op.Status == AsyncStatus.Started && i < 300; i++) Thread.Sleep(10);
        if (op.Status != AsyncStatus.Completed) throw new TimeoutException();
        var r = new List<UserNotification>();
        foreach (var n in op.GetResults())
            try { if (n.AppInfo.AppUserModelId.IndexOf(app, StringComparison.OrdinalIgnoreCase) >= 0) r.Add(n); } catch { }
        return r.OrderByDescending(n => n.CreationTime).Take(MaxNotices).ToList();
    }

    // focus mode is on (../focus-mode keeps this event while it runs): notices are only listed, calls still ring
    static bool Focus()
    {
        EventWaitHandle e;
        if (!EventWaitHandle.TryOpenExisting("PhoneBoxFocus", out e)) return false;
        e.Dispose();
        return true;
    }

    static string From(UserNotification n)
    {
        try
        {
            var b = n.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric);
            if (b != null) foreach (var t in b.GetTextElements()) return string.IsNullOrWhiteSpace(t.Text) ? "Teams" : t.Text.Trim();
        }
        catch { }
        return "Teams";
    }

    static string Cut(string s) { return s.Length > 80 ? s.Substring(0, 80) : s; }
    static string Item(string label, string value) { return "{\"label\":" + J(label) + ",\"value\":" + J(value) + "}"; }

    static void Notify(string title, string text, string level, int seconds)
    {
        Send("POST", "notify", "{\"title\":" + J(title) + ",\"text\":" + J(text) + ",\"level\":\"" + level + "\",\"vibrate\":true,\"seconds\":" + seconds + "}");
    }

    static bool Send(string method, string path, string json)
    {
        try
        {
            var q = (HttpWebRequest)WebRequest.Create(Api + path);
            q.Method = method; q.Timeout = 3000; q.Proxy = null;
            if (json != null)
            {
                var d = Encoding.UTF8.GetBytes(json);
                q.ContentType = "application/json";
                using (var s = q.GetRequestStream()) s.Write(d, 0, d.Length);
            }
            using (q.GetResponse()) { }
            return true;
        }
        catch { return false; }                               // PhoneBox is closed: try again next time
    }

    static string J(string s)
    {
        var b = new StringBuilder("\"");
        foreach (char ch in s)
            if (ch == '"' || ch == '\\') b.Append('\\').Append(ch);
            else if (ch < 32) b.Append(' ');
            else b.Append(ch);
        return b.Append('"').ToString();
    }
}
