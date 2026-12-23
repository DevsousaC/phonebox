// Lists the sessions of the Claude desktop app on the PhoneBox panel and opens the tapped one on the PC.
//   ClaudeSessions.exe            sends the list (title and time) to the panel
//   ClaudeSessions.exe <number>   opens the session with that number in Claude
// It reads the app's own session files, changes nothing in them and does not read the conversations.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

static class ClaudeSessions
{
    const int HowMany = 12;

    [DllImport("user32")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32")] static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32")] static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);

    class S { public string Id, Cli, Title, Account; public long When; }

    static IEnumerable<string> Folders()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var data = Path.Combine(local, "Claude-Data");
        if (Directory.Exists(data)) foreach (var d in Directory.GetDirectories(data)) yield return Path.Combine(d, "claude-code-sessions");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Claude", "claude-code-sessions");
    }

    static List<S> Read()
    {
        var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue, RecursionLimit = 200 };
        var all = new List<S>();
        foreach (var p in Folders().Where(Directory.Exists))
            foreach (var f in Directory.GetFiles(p, "local_*.json", SearchOption.AllDirectories))
                try
                {
                    string t;
                    using (var r = new StreamReader(new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete), Encoding.UTF8)) t = r.ReadToEnd();
                    var d = js.Deserialize<Dictionary<string, object>>(t);
                    object v;
                    if (d.TryGetValue("isArchived", out v) && v is bool && (bool)v) continue;
                    var s = new S { Id = Text(d, "sessionId"), Cli = Text(d, "cliSessionId"), Title = Text(d, "title"), Account = Path.GetDirectoryName(f),
                                    When = d.TryGetValue("lastActivityAt", out v) ? Convert.ToInt64(v) : 0 };
                    if (Regex.IsMatch(s.Id, "^local_[0-9a-f-]{36}$") && Regex.IsMatch(s.Cli, "^[0-9a-f]{8}-[0-9a-f-]{27}$")) all.Add(s);
                }
                catch { }              // being written right now: next time
        if (all.Count == 0) return all;
        var account = all.OrderByDescending(s => s.When).First().Account;   // only the account in use
        return all.Where(s => s.Account == account).OrderByDescending(s => s.When).ToList();
    }

    static string Text(Dictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) && v != null ? v.ToString() : ""; }
    static uint Num(S s) { return uint.Parse(s.Cli.Substring(0, 8), NumberStyles.HexNumber); }

    static int Main(string[] a)
    {
        try
        {
            var l = Read();
            uint n;
            if (a.Length > 0)
            {
                if (!uint.TryParse(a[0], out n)) return 2;
                var s = l.Find(x => Num(x) == n);      // opens only what is in the app's own list
                if (s == null) return 3;
                Process.Start(new ProcessStartInfo("claude://claude.ai/epitaxy/" + s.Id) { UseShellExecute = true });
                Front();
                return 0;
            }
            var js = new JavaScriptSerializer();
            var body = Encoding.UTF8.GetBytes(js.Serialize(new { title = "Claude", items = l.Take(HowMany).Select(s => new {
                label = s.When + "\u00a6" + (s.Title == "" ? "Untitled" : s.Title.Length > 90 ? s.Title.Substring(0, 90) : s.Title),
                value = Num(s).ToString() }).ToArray() }));
            var q = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:8765/api/push/claude-sessions");
            q.Method = "POST"; q.ContentType = "application/json"; q.Timeout = 4000; q.Proxy = null;
            using (var w = q.GetRequestStream()) w.Write(body, 0, body.Length);
            using (q.GetResponse()) { }
            return 0;
        }
        catch { return 1; }
    }

    static void Front()
    {
        for (int i = 0; i < 12; i++)
        {
            Thread.Sleep(250);
            var p = Process.GetProcessesByName("claude").FirstOrDefault(x => x.MainWindowHandle != IntPtr.Zero);
            if (p == null) continue;
            var h = p.MainWindowHandle;
            if (IsIconic(h)) ShowWindow(h, 9);
            if (GetForegroundWindow() == h) return;
            if (i < 2) continue;                       // the app usually comes to the front by itself
            keybd_event(0x12, 0, 0, UIntPtr.Zero);     // Windows allows the switch only after a key press
            SetForegroundWindow(h);
            keybd_event(0x12, 0, 2, UIntPtr.Zero);
        }
    }
}
