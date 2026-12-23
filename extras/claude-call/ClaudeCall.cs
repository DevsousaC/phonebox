// Presses the voice call buttons of the Claude desktop app through Windows accessibility, without moving the mouse.
// Usage: ClaudeCall.exe call   ends the current call; with no call, opens a new session and starts one
//        ClaudeCall.exe mic    turns the call's microphone off or on
//        ClaudeCall.exe look   only writes down what it found, presses nothing
// The result of the last run is in last-run.txt, next to the program. Nothing leaves this computer.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;

static class ClaudeCall
{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);

    // button names, in Portuguese and English; if a Claude update renames one, change it here
    static readonly string[] End = { "Encerrar chamada", "End call" };
    static readonly string[] MicOff = { "Desativar microfone", "Turn off microphone" };
    static readonly string[] MicOn = { "Ativar microfone", "Ligar microfone", "Turn on microphone" };
    static readonly string[] Start = { "Falar com o Claude", "Falar com Claude", "Fale com o Claude", "Fale com Claude",
        "Conversar com o Claude", "Conversar com Claude", "Converse com o Claude", "Converse com Claude",
        "Ligar para o Claude", "Ligar para Claude", "Iniciar chamada", "Iniciar chamada de voz", "Talk to Claude", "Start call" };

    static readonly Condition Button = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button);

    static List<AutomationElement> Windows()
    {
        var pids = new HashSet<int>(Process.GetProcessesByName("claude").Select(p => p.Id));
        return AutomationElement.RootElement.FindAll(TreeScope.Children, Condition.TrueCondition).Cast<AutomationElement>()
            .Where(w => { try { return pids.Contains(w.Current.ProcessId); } catch { return false; } }).ToList();
    }

    static AutomationElement Find(params string[][] names)
    {
        var any = names.SelectMany(n => n).Select(n => (Condition)new PropertyCondition(AutomationElement.NameProperty, n)).ToArray();
        var c = new AndCondition(Button, new OrCondition(any));
        foreach (var w in Windows())
            try { var b = w.FindFirst(TreeScope.Descendants, c); if (b != null) return b; } catch { }
        return null;
    }

    static bool Press(AutomationElement b)
    {
        try
        {
            object p;
            if (b.TryGetCurrentPattern(InvokePattern.Pattern, out p)) { ((InvokePattern)p).Invoke(); return true; }
            if (b.TryGetCurrentPattern(TogglePattern.Pattern, out p)) { ((TogglePattern)p).Toggle(); return true; }
        }
        catch { }                        // the button was redrawn at that very moment
        return false;
    }

    // Right after the accessibility wakes up, the button can be there and refuse the press: look again until it takes,
    // and call it done only when the name changes (off <-> on).
    static int Mic()
    {
        string before = null; bool pressed = false;
        var t = Stopwatch.StartNew(); long wait = 0; int tries = 0;
        while (t.ElapsedMilliseconds < 5000)
        {
            var m = Find(MicOff, MicOn);
            string n = null;
            try { if (m != null) n = m.Current.Name; } catch { }
            if (n != null)
            {
                if (before == null) before = n;
                else if (pressed && MicOff.Contains(n) != MicOff.Contains(before))
                    return Say(0, "pressed: " + before + " (now: " + n + ", tries: " + tries + ")");
                if (t.ElapsedMilliseconds >= wait && tries < 3 && Press(m))
                {
                    pressed = true; tries++;
                    wait = t.ElapsedMilliseconds + 1500;   // time for the app to react before trying again
                }
            }
            Thread.Sleep(120);
        }
        if (before == null) return Say(3, "no call: microphone button not found");
        return Say(4, (pressed ? "pressed, but the button did not change: " : "could not press: ") + before);
    }

    // an open session has its title as a button, "<name>, rename session"; a new one does not have it
    static bool InSession()
    {
        foreach (var w in Windows())
            try
            {
                foreach (AutomationElement b in w.FindAll(TreeScope.Descendants, Button))
                {
                    var n = b.Current.Name;
                    if (n.EndsWith(", renomear sess\u00e3o") || n.EndsWith(", rename session")) return true;
                }
            }
            catch { }
        return false;
    }

    static int Say(int code, string s)
    {
        try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "last-run.txt"), DateTime.Now.ToString("s") + "  " + s + "\r\n"); } catch { }
        return code;
    }

    static int Main(string[] a)
    {
        string what = a.Length > 0 ? a[0] : "look";
        try
        {
            if (Windows().Count == 0 && what != "call") return Say(2, "Claude is not open");
            Find(End);                       // the first read only wakes up the app's accessibility
            if (what == "mic") return Mic();
            var end = Find(End);
            if (what != "call")
            {
                var s = Find(Start); var m = Find(MicOff, MicOn);
                return Say(0, "end=" + (end != null) + " microphone=" + (m == null ? "no" : m.Current.Name)
                    + " start=" + (s == null ? "no" : s.Current.Name) + " session=" + InSession());
            }
            if (end != null)
            {
                for (int i = 0; i < 20 && end != null; i++)   // same care as the microphone
                {
                    if (Press(end)) return Say(0, "call ended");
                    Thread.Sleep(150);
                    end = Find(End);
                }
                return Say(4, "could not end the call");
            }

            var before = GetForegroundWindow();
            Process.Start(new ProcessStartInfo("claude://code/new") { UseShellExecute = true });
            var t = Stopwatch.StartNew();
            Thread.Sleep(1200);
            while (t.ElapsedMilliseconds < 12000 && (Windows().Count == 0 || InSession())) Thread.Sleep(300);
            if (InSession()) return Say(5, "the new session did not open; no call was started in the current one");
            AutomationElement st = null;
            while (t.ElapsedMilliseconds < 18000 && (st = Find(Start)) == null) Thread.Sleep(300);
            if (st == null) return Say(6, "new session open, but the button that starts a call was not found");
            var name = st.Current.Name;
            bool ok = Press(st);
            Thread.Sleep(600);
            if (before != IntPtr.Zero && before != GetForegroundWindow())
            {
                keybd_event(0x12, 0, 0, UIntPtr.Zero);   // Windows allows the switch only after a key press
                SetForegroundWindow(before);
                keybd_event(0x12, 0, 2, UIntPtr.Zero);
            }
            return ok ? Say(0, "call started with: " + name) : Say(4, "could not press: " + name);
        }
        catch (Exception e) { return Say(1, "error: " + e.Message); }
    }
}
