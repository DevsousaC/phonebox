// Shows a notice on the PhoneBox panel when a message arrives in WhatsApp on the PC.
// ONLY the name (person or group) is shown: the message is never read, sent or saved.
//   WhatsAppNotice.exe          stays in the background
//   WhatsAppNotice.exe stop     ends the one that is running
//   WhatsAppNotice.exe app=XYZ  uses the notifications of another program (for tests)
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Windows.Foundation;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

static class WhatsAppNotice
{
    const string Panel = "http://127.0.0.1:8765/api/notify";
    const int Seconds = 6;            // how long the notice stays on the screen
    const int IntervalMs = 1000;

    static string Folder = AppDomain.CurrentDomain.BaseDirectory;

    static void Status(string s)       // no names: only the state of the program
    {
        try { File.WriteAllText(Path.Combine(Folder, "status.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s); } catch { }
    }

    static int Main(string[] args)
    {
        string app = "WhatsApp";
        foreach (var a in args) if (a.StartsWith("app=")) app = a.Substring(4);
        bool stop = args.Length > 0 && args[0] == "stop";

        bool fresh;
        using (var end = new EventWaitHandle(false, EventResetMode.ManualReset, "PhoneBoxNotice-" + app, out fresh))
        {
            if (stop) { end.Set(); Thread.Sleep(1500); return 0; }
            if (!fresh) return 0;       // one is already running

            var listener = UserNotificationListener.Current;
            if (listener.GetAccessStatus() != UserNotificationListenerAccessStatus.Allowed)
            {
                Status("Windows does not allow reading notifications");
                return 1;
            }
            HashSet<string> seen = null;
            string last = null;
            do
            {
                string now;
                try
                {
                    var current = new HashSet<string>();
                    var op = listener.GetNotificationsAsync(NotificationKinds.Toast);
                    for (int i = 0; op.Status == AsyncStatus.Started && i < 500; i++) Thread.Sleep(10);
                    if (op.Status != AsyncStatus.Completed) throw new TimeoutException();
                    var list = op.GetResults();
                    foreach (var n in list)
                    {
                        string id;
                        try { id = n.AppInfo.AppUserModelId; } catch { continue; }
                        if (id == null || id.IndexOf(app, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        string key = n.Id + "|" + n.CreationTime.Ticks;
                        current.Add(key);
                        // the ones that were there at the start do not count
                        if (seen != null && !seen.Contains(key) && !Focus()) Notify(Name(n));
                    }
                    seen = current;
                    now = "running";
                }
                catch (Exception e) { now = "error: " + e.GetBaseException().GetType().Name; }
                if (now != last) { Status(now); last = now; }
            } while (!end.WaitOne(IntervalMs));
            Status("stopped");
        }
        return 0;
    }

    // focus mode is on: ../focus-mode keeps this event for as long as it runs
    static bool Focus()
    {
        EventWaitHandle e;
        if (!EventWaitHandle.TryOpenExisting("PhoneBoxFocus", out e)) return false;
        e.Dispose();
        return true;
    }

    // First line of the notification = name of the person or group. The other lines (the message) are not read.
    static string Name(UserNotification n)
    {
        try
        {
            var b = n.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric);
            if (b != null)
                foreach (var t in b.GetTextElements())
                    return string.IsNullOrWhiteSpace(t.Text) ? "New message" : t.Text.Trim();
        }
        catch { }
        return "New message";
    }

    static void Notify(string name)
    {
        try
        {
            if (name.Length > 80) name = name.Substring(0, 80);
            var body = Encoding.UTF8.GetBytes("{\"title\":\"WhatsApp\",\"text\":" + Json(name) +
                ",\"level\":\"ok\",\"vibrate\":true,\"seconds\":" + Seconds + "}");
            var r = (HttpWebRequest)WebRequest.Create(Panel);
            r.Method = "POST"; r.ContentType = "application/json"; r.Timeout = 3000; r.Proxy = null;
            using (var s = r.GetRequestStream()) s.Write(body, 0, body.Length);
            using (r.GetResponse()) { }
        }
        catch { }                      // PhoneBox is closed: this notice is lost
    }

    static string Json(string s)
    {
        var b = new StringBuilder("\"");
        foreach (char c in s)
            if (c == '"' || c == '\\') b.Append('\\').Append(c);
            else if (c < 32) b.Append(' ');
            else b.Append(c);
        return b.Append('"').ToString();
    }
}
