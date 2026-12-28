// Ikona w zasobniku: przelacza sluchawki Bluetooth miedzy stereo (A2DP) a zestawem z mikrofonem (Hands-Free).
// Kompilacja: C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /platform:x64 /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll HeadsetToggle.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class MMDeviceEnumerator { }
[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceEnumerator {
    [PreserveSig] int EnumAudioEndpoints(int flow, int mask, out IMMDeviceCollection list);
    [PreserveSig] int GetDefaultAudioEndpoint(int flow, int role, out IMMDevice dev);
    [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice dev);
}
[ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceCollection { [PreserveSig] int GetCount(out int n); [PreserveSig] int Item(int i, out IMMDevice dev); }
[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDevice {
    [PreserveSig] int Activate(ref Guid iid, int ctx, IntPtr p, out IntPtr o);
    [PreserveSig] int OpenPropertyStore(int access, out IPropertyStore s);
    [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
    [PreserveSig] int GetState(out int state);
}
[StructLayout(LayoutKind.Sequential)] struct PropKey { public Guid fmt; public int pid; public PropKey(string g, int p) { fmt = new Guid(g); pid = p; } }
[StructLayout(LayoutKind.Sequential)] struct PropVariant { public ushort vt, r1, r2, r3; public IntPtr p, p2; }
[ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPropertyStore { [PreserveSig] int GetCount(out int n); [PreserveSig] int GetAt(int i, out PropKey k); [PreserveSig] int GetValue(ref PropKey k, out PropVariant v); }
[ComImport, Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")] class PolicyConfig { }
[ComImport, Guid("F8679F50-850A-41CF-9C72-430F290290C8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPolicyConfig {
    void a(); void b(); void c(); void d(); void e(); void f(); void g(); void h(); void i(); void j();
    [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string id, int role);
    [PreserveSig] int SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string id, int visible);
}

class Pair { public string Name, Stereo, Mic; }
enum Mode { None, Headphones, Headset }

static class Audio {
    const int Render = 0, Capture = 1, Active = 1, Disabled = 2;
    const string Suffix = " Hands-Free";
    [DllImport("ole32.dll")] static extern int PropVariantClear(ref PropVariant v);

    static IMMDeviceEnumerator Enum() { return (IMMDeviceEnumerator)new MMDeviceEnumerator(); }
    static string Prop(IMMDevice d, string g, int pid) {
        IPropertyStore s;
        if (d.OpenPropertyStore(0, out s) != 0) return "";
        var k = new PropKey(g, pid); PropVariant v;
        if (s.GetValue(ref k, out v) != 0) return "";
        string t = v.vt == 31 ? Marshal.PtrToStringUni(v.p) : "";
        PropVariantClear(ref v);
        return t ?? "";
    }
    public static int State(string id) {
        IMMDevice d; int s;
        return id != null && Enum().GetDevice(id, out d) == 0 && d.GetState(out s) == 0 ? s & 0xF : 0;
    }
    static string Default(int flow, int role) {
        IMMDevice d; string id;
        return Enum().GetDefaultAudioEndpoint(flow, role, out d) == 0 && d.GetId(out id) == 0 ? id : null;
    }
    // Sluchawki "X", ktore maja tez mikrofon "X Hands-Free". Polaczone maja pierwszenstwo.
    public static Pair Find() {
        var stereo = new Dictionary<string, string>(); var mic = new Dictionary<string, string>();
        for (int flow = 0; flow < 2; flow++) {
            IMMDeviceCollection list; int n;
            if (Enum().EnumAudioEndpoints(flow, Active | Disabled | 8, out list) != 0) continue;
            list.GetCount(out n);
            for (int i = 0; i < n; i++) {
                IMMDevice d; string id;
                if (list.Item(i, out d) != 0 || d.GetId(out id) != 0) continue;
                string dev = Prop(d, "b3f8fa53-0004-438e-9003-51a46e139bfc", 6);
                bool h = dev.EndsWith(Suffix, StringComparison.Ordinal);
                if (flow == Render && !h) stereo[dev] = id;
                if (flow == Capture && h) mic[dev.Substring(0, dev.Length - Suffix.Length)] = id;
            }
        }
        Pair best = null;
        foreach (var kv in stereo) {
            if (!mic.ContainsKey(kv.Key)) continue;
            var p = new Pair { Name = kv.Key, Stereo = kv.Value, Mic = mic[kv.Key] };
            if (State(p.Stereo) == Active) return p;
            if (best == null) best = p;
        }
        return best;
    }
    public static Mode Current(Pair p) {
        if (p == null || State(p.Stereo) != Active) return Mode.None;
        return State(p.Mic) == Active ? Mode.Headset : Mode.Headphones;
    }
    static void Check(int hr, string what) { if (hr != 0) throw new Exception(what + " (0x" + hr.ToString("X8") + ")"); }
    static void Wait(string id, string what) {
        for (int i = 0; i < 50; i++) { if (State(id) == Active) return; Thread.Sleep(100); }
        throw new Exception(what);
    }
    static readonly int[] Roles = { 0, 1, 2 };

    // Windows 11 sam przechodzi w tryb zestawu, gdy program otworzy mikrofon sluchawek.
    // Bez tego mikrofonu nic nie moze zepsuc dzwieku stereo.
    public static void Set(Pair p, Mode m) {
        var pc = (IPolicyConfig)new PolicyConfig();
        if (m == Mode.Headset) {
            foreach (int r in Roles) { string c = Default(Capture, r); if (c != p.Mic) Saved.Put("mic" + r, c); }
            Check(pc.SetEndpointVisibility(p.Mic, 1), "Nie udało się włączyć mikrofonu słuchawek");
            Wait(p.Mic, "Mikrofon słuchawek się nie zgłosił");
            foreach (int r in Roles) Check(pc.SetDefaultEndpoint(p.Mic, r), "Nie udało się ustawić mikrofonu");
        } else {
            foreach (int r in Roles) {
                string c = Saved.Get("mic" + r);
                if (Default(Capture, r) == p.Mic && c != p.Mic && State(c) == Active) pc.SetDefaultEndpoint(c, r);
            }
            Check(pc.SetEndpointVisibility(p.Mic, 0), "Nie udało się wyłączyć mikrofonu słuchawek");
        }
    }
    // Przy wychodzeniu z programu: nie zostawiaj mikrofonu wylaczonego.
    public static void Release(Pair p) { if (p != null) ((IPolicyConfig)new PolicyConfig()).SetEndpointVisibility(p.Mic, 1); }
}

static class Saved {
    const string Key = @"Software\HeadsetToggle";
    public static void Put(string n, string v) { using (var k = Registry.CurrentUser.CreateSubKey(Key)) if (v != null) k.SetValue(n, v); }
    public static string Get(string n) { using (var k = Registry.CurrentUser.OpenSubKey(Key)) return k == null ? null : k.GetValue(n) as string; }
}

class Tray : ApplicationContext {
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run", App = "HeadsetToggle";
    readonly NotifyIcon icon = new NotifyIcon();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 2000 };
    readonly Dictionary<Mode, Icon> icons = new Dictionary<Mode, Icon>();
    readonly ToolStripMenuItem phones, headset, auto;
    readonly SynchronizationContext ui;
    Pair pair; Mode mode = (Mode)(-1); bool busy; int ticks;

    public Tray() {
        ui = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        icons[Mode.None] = Draw("\uE7F6", Color.Gray);
        icons[Mode.Headphones] = Draw("\uE7F6", Color.FromArgb(76, 194, 255));
        icons[Mode.Headset] = Draw("\uE95B", Color.FromArgb(255, 170, 40));
        phones = new ToolStripMenuItem("Słuchawki (stereo, bez mikrofonu)", null, delegate { Go(Mode.Headphones); });
        headset = new ToolStripMenuItem("Zestaw słuchawkowy (z mikrofonem)", null, delegate { Go(Mode.Headset); });
        auto = new ToolStripMenuItem("Uruchamiaj z Windows", null, delegate { SetAuto(!IsAuto()); });
        var menu = new ContextMenuStrip();
        menu.Items.AddRange(new ToolStripItem[] { phones, headset, new ToolStripSeparator(), auto, new ToolStripMenuItem("Zakończ", null, delegate { Quit(); }) });
        menu.Opening += delegate { auto.Checked = IsAuto(); phones.Checked = mode == Mode.Headphones; headset.Checked = mode == Mode.Headset; phones.Enabled = headset.Enabled = mode != Mode.None && !busy; };
        icon.ContextMenuStrip = menu;
        icon.MouseClick += delegate(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) Go(mode == Mode.Headset ? Mode.Headphones : Mode.Headset); };
        Refresh(); icon.Visible = true;
        timer.Tick += delegate { Refresh(); }; timer.Start();
    }
    void Refresh() {
        if (busy) return;
        try { if (mode == Mode.None || ticks++ % 15 == 0) pair = Audio.Find(); Show(Audio.Current(pair)); } catch (COMException) { Show(Mode.None); }
    }
    void Show(Mode m) {
        if (m == mode) return;
        mode = m; icon.Icon = icons[m];
        string t = m == Mode.Headset ? "Zestaw z mikrofonem" : m == Mode.Headphones ? "Słuchawki stereo" : "Słuchawki niepołączone";
        if (pair != null) t += ": " + pair.Name;
        icon.Text = t.Length > 63 ? t.Substring(0, 63) : t;
    }
    void Go(Mode m) {
        if (busy) return;
        if (mode == Mode.None) { icon.ShowBalloonTip(3000, "Słuchawki", "Nie widzę połączonych słuchawek Bluetooth z mikrofonem.", ToolTipIcon.Info); return; }
        busy = true; var p = pair;
        var t = new Thread((ThreadStart)delegate {
            string error = null;
            try { Audio.Set(p, m); } catch (Exception e) { error = e.Message; }
            ui.Post(delegate { busy = false; Refresh(); if (error != null) icon.ShowBalloonTip(5000, "Nie przełączono słuchawek", error, ToolTipIcon.Error); }, null);
        });
        t.SetApartmentState(ApartmentState.MTA); t.IsBackground = true; t.Start();
    }
    void Quit() { timer.Stop(); try { Audio.Release(pair); } catch (COMException) { } icon.Visible = false; ExitThread(); }
    static bool IsAuto() { using (var k = Registry.CurrentUser.OpenSubKey(Run)) return k != null && k.GetValue(App) != null; }
    static void SetAuto(bool on) { using (var k = Registry.CurrentUser.CreateSubKey(Run)) if (on) k.SetValue(App, "\"" + Application.ExecutablePath + "\""); else k.DeleteValue(App, false); }
    static Icon Draw(string glyph, Color c) {
        using (var b = new Bitmap(32, 32)) using (var g = Graphics.FromImage(b)) using (var f = new Font("Segoe MDL2 Assets", 28, GraphicsUnit.Pixel)) using (var br = new SolidBrush(c)) {
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            var sf = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(glyph, f, br, new RectangleF(0, 0, 32, 32), sf);
            return Icon.FromHandle(b.GetHicon());
        }
    }
}

static class Program {
    [STAThread] static int Main(string[] a) {
        if (a.Length > 0) { // --headset | --headphones: przelacz i zakoncz (np. pod skrot klawiszowy)
            try {
                var p = Audio.Find();
                if (Audio.Current(p) == Mode.None) return 2;
                if (a[0] == "--headset") Audio.Set(p, Mode.Headset); else if (a[0] == "--headphones") Audio.Set(p, Mode.Headphones); else return 3;
                return 0;
            } catch (Exception e) { File.WriteAllText(Path.Combine(Path.GetTempPath(), "HeadsetToggle-error.txt"), e.ToString()); return 1; }
        }
        bool first;
        using (new Mutex(true, "HeadsetToggle.Tray", out first)) {
            if (!first) return 0;
            Application.EnableVisualStyles();
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            Application.Run(new Tray());
        }
        return 0;
    }
}
