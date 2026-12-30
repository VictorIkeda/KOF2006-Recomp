// A primeira vez: a pessoa escolhe a imagem do próprio disco, e o jogo é traduzido e compilado no PC dela.
// Nada é baixado: as ferramentas estão em tools\portable e as bibliotecas em third_party. Fora da pasta de instalação ficam só o atalho,
// se a pessoa quiser, e a linha em Aplicativos instalados do Windows (HKEY_CURRENT_USER), que o desinstalador tira.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

static class Kit
{
    public const string Version = "0.9.1 beta", Mark = "versao-recomp.txt", Exe = "KOF2006-Recomp.exe", Remover = "Uninstall.exe", Title = "KOF 2006 Recomp", List = "instalado.txt";
    const string Entry = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\KOF2006-Recomp";
    public static readonly string[] Made = { "build", "generated", "games", "launcher.ini", Mark, List, Remover };   // o que nasce na instalação

    // A pasta publicada tem os recursos e os scripts ao lado do programa
    public static bool Has(string root) { return Directory.Exists(Path.Combine(root, "recursos")) && File.Exists(Path.Combine(root, "scripts\\port.sh")); }
    public static string Installed(string root) { try { return File.ReadAllText(Path.Combine(root, Mark)).Trim(); } catch { return ""; } }

    public static string PickDisc(IWin32Window owner, string from)
    {
        using (OpenFileDialog d = new OpenFileDialog())
        {
            d.Title = Words.T("Escolha a imagem do seu disco do KOF 2006"); d.Filter = Words.T("Imagem de disco") + " (*.iso;*.bin)|*.iso;*.bin";
            try { if (from != "") d.InitialDirectory = Path.GetDirectoryName(from); } catch { }
            return d.ShowDialog(owner) == DialogResult.OK ? d.FileName : null;
        }
    }

    public static bool Same(string a, string b) { return Path.GetFullPath(a).TrimEnd('\\').Equals(Path.GetFullPath(b).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase); }
    public static bool Within(string path, string folder) { return (Path.GetFullPath(path).TrimEnd('\\') + "\\").StartsWith(Path.GetFullPath(folder).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase); }

    // Onde o recomp está instalado, segundo o Windows ("" se não está)
    public static string Folder
    {
        get
        {
            try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Entry)) { string s = k == null ? "" : k.GetValue("InstallLocation", "") as string; return !string.IsNullOrEmpty(s) && Installed(s) != "" ? s : ""; } } catch { return ""; }
        }
    }
    public static void Register(string root)
    {
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Entry))
        {
            k.SetValue("DisplayName", Title); k.SetValue("DisplayVersion", Version); k.SetValue("Publisher", "GodVictor"); k.SetValue("InstallLocation", root);
            k.SetValue("DisplayIcon", Path.Combine(root, Exe)); k.SetValue("UninstallString", "\"" + Path.Combine(root, Remover) + "\"");
            k.SetValue("NoModify", 1, RegistryValueKind.DWord); k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
        }
    }
    public static void Unregister(string root) { if (Folder == "" || Same(Folder, root)) Registry.CurrentUser.DeleteSubKeyTree(Entry, false); }

    public static string Link { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Title + ".lnk"); } }
    static object Shell(out Type t) { t = Type.GetTypeFromProgID("WScript.Shell"); object s = Activator.CreateInstance(t); object l = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, s, new object[] { Link }); t = l.GetType(); return l; }
    public static void MakeLink(string root)
    {
        Type t; object l = Shell(out t);
        t.InvokeMember("TargetPath", BindingFlags.SetProperty, null, l, new object[] { Path.Combine(root, Exe) }); t.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, l, new object[] { root });
        t.InvokeMember("Save", BindingFlags.InvokeMethod, null, l, null);
    }
    public static bool LinkedTo(string root)
    {
        try { if (!File.Exists(Link)) return false; Type t; object l = Shell(out t); return Within((string)t.InvokeMember("TargetPath", BindingFlags.GetProperty, null, l, null), root); } catch { return false; }
    }

    // Abre o launcher instalado e passa a vez para a janela dele, senão ela nasce atrás das outras
    public static void Open(string root)
    {
        ProcessStartInfo s = new ProcessStartInfo(Path.Combine(root, Exe)); s.WorkingDirectory = root; s.UseShellExecute = false;
        using (Process p = Process.Start(s))
            try
            {
                AllowSetForegroundWindow(p.Id); p.WaitForInputIdle(15000);
                for (int i = 0; i < 50 && !p.HasExited; i++) { p.Refresh(); if (p.MainWindowHandle != IntPtr.Zero) { SetForegroundWindow(p.MainWindowHandle); break; } Thread.Sleep(100); }
            }
            catch { }
    }
    [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int process);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);

    // Outro launcher abriu este programa (o RecompLauncher define RECOMPLAUNCHER=1): o jogo fica nesta pasta, e quem cuida de atalho,
    // atualização e desinstalação é ele
    public static bool Hosted = Environment.GetEnvironmentVariable("RECOMPLAUNCHER") == "1";

    public static string Quote(string s) { return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""; }

    // A ISO mudou de lugar: só o endereço dela troca
    public static void Move(string root, string iso)
    {
        string file = Path.Combine(Path.Combine(Path.Combine(root, "games"), Finder.Name), "app.json"), text = File.ReadAllText(file, Encoding.UTF8);
        foreach (string key in new string[] { "iso", "source" })
            text = Regex.Replace(text, "(\"" + key + "\"\\s*:\\s*)\"(?:[^\"\\\\]|\\\\.)*\"", delegate(Match m) { return m.Groups[1].Value + Quote(iso); });
        File.WriteAllText(file, text, new UTF8Encoding(false));
    }

    // Os textos e imagens do jogo, refeitos quando alguém edita a pasta "recursos"
    public static bool Fresh(string root) { try { return File.ReadAllText(Path.Combine(Prompts_(root), "recursos-usados.txt")) == Disc.Stamp(Path.Combine(root, "recursos")); } catch { return false; } }
    public static void Make(string root, string iso)
    {
        string to = Prompts_(root), from = Path.Combine(root, "recursos"), stamp = Disc.Stamp(from);
        using (Disc d = new Disc(iso)) d.Make(from, to);
        File.WriteAllText(Path.Combine(to, "recursos-usados.txt"), stamp);
    }
    static string Prompts_(string root) { return Path.Combine(Path.Combine(Path.Combine(root, "games"), Finder.Name), "prompts"); }
}

// O trabalho, numa linha à parte: preparar o tradutor, compilar e refazer os textos e imagens.
class Builder
{
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint flags);
    readonly string home, root, iso, language, game;
    public volatile string Status = "", Detail = "", Error;   // Error: null enquanto dá certo
    public volatile bool Done, Cancelled, BadDisc;   // BadDisc: o erro é da imagem escolhida
    public double Part;
    public string Log { get { return Path.Combine(game, "instalar.log"); } }
    readonly object gate = new object();
    Process child; StreamWriter log; string worst = ""; int step; double from, to; DateTime stepStart; bool wide, unpackOnly;

    public Builder(string home, string root, string iso, string language)
    {
        this.home = home; this.root = root; this.iso = iso; this.language = language;
        game = Path.Combine(Path.Combine(root, "games"), Finder.Name);
        Thread t = new Thread(Run); t.IsBackground = true; t.Start();
    }

    public void Cancel()
    {
        Cancelled = true;
        lock (gate) if (child != null) Kill(child);
    }
    static void Kill(Process p)
    {
        try { if (!p.HasExited) { ProcessStartInfo k = new ProcessStartInfo("taskkill.exe", "/PID " + p.Id + " /T /F"); k.UseShellExecute = false; k.CreateNoWindow = true; using (Process x = Process.Start(k)) x.WaitForExit(8000); } } catch { }
    }

    void Say(string status, string detail) { Status = Words.T(status); Detail = Words.T(detail); }
    void Write(string s) { lock (gate) if (log != null) try { log.WriteLine(s); log.Flush(); } catch { } }
    class Stop : Exception { public Stop(string s) : base(s) { } }

    void Run()
    {
        try
        {
            SetThreadExecutionState(0x80000001);   // o PC não dorme no meio
            Directory.CreateDirectory(game);
            log = new StreamWriter(Log, false, new UTF8Encoding(false));
            Write("KOF 2006 Recomp " + Kit.Version + "  " + DateTime.Now.ToString("s")); Write("de: " + home); Write("para: " + root); Write("disco: " + iso);
            string tools = Path.Combine(Path.Combine(root, "tools"), "portable"), bash = Path.Combine(tools, "mingit\\usr\\bin\\bash.exe");
            if (Kit.Installed(root) != Kit.Version) File.WriteAllText(Path.Combine(root, Kit.Mark), "0");   // é nossa, ainda incompleta
            if (!Kit.Same(home, root)) { Stage(0, 0.12); Say("Copiando os arquivos", ""); Copy(); }
            foreach (string need in new string[] { "tools\\portable\\mingit\\usr\\bin\\bash.exe", "tools\\portable\\llvm-mingw\\bin\\clang++.exe", "tools\\portable\\cmake\\bin\\cmake.exe", "tools\\portable\\ninja\\ninja.exe", "tools\\portable\\python\\python.exe",
                "tools\\portable\\busybox\\busybox.exe", "third_party\\sdl2\\lib\\libSDL2.dll.a", "third_party\\wgpu-native\\lib\\libwgpu_native.a", "third_party\\dxc\\dxcompiler.dll", "scripts\\setup.sh", "CMakeLists.txt" })
                if (!File.Exists(Path.Combine(root, need))) throw new Stop(Words.T("A pasta está incompleta. Extraia o pacote inteiro de novo. Falta:") + "\n" + need);

            Stage(0.12, 0.2); Say("Preparando o tradutor", "");
            Start(bash, "\"" + Slash(Path.Combine(root, "scripts\\setup.sh")) + "\"", tools, x => "O tradutor não pôde ser preparado. O registro tem os detalhes.");

            Stage(0.2, 0.97); step = 0; Say("Lendo o disco", "");
            string port = "\"" + Slash(Path.Combine(root, "scripts\\port.sh")) + "\" " + Finder.Name + " \"" + Slash(iso) + "\" --native-only", disc = iso;
            if (Hosted.Packed(iso))
            {
                // um .chd vira games\...\disc.iso, que só então dá para conferir
                Stage(0.2, 0.3); disc = Path.Combine(game, "disc.iso"); unpackOnly = true; Start(bash, port, tools, x => "A imagem .chd não pôde ser aberta. O registro tem os detalhes."); unpackOnly = false;
                string bad = Disc.Problem(disc); if (bad != null) { File.Delete(disc); BadDisc = true; throw new Stop(Words.T(bad)); }
                Stage(0.3, 0.97);
            }
            Start(bash, port + " --pnach \"" + Slash(Path.Combine(root, "recursos\\patch-wide\\SLUS-21365_4EE93170.pnach")) + "\" --pnach-section \"Widescreen 16:9\"", tools,
                worst => worst.IndexOf("No space left", StringComparison.OrdinalIgnoreCase) >= 0 ? "Não há espaço livre suficiente no disco." : "O jogo não pôde ser compilado. O registro tem os detalhes.");

            Stage(0.97, 1); Say("Preparando textos e imagens", "");
            Kit.Make(root, disc);
            // um cartão de memória já preparado, para o jogo não perguntar na primeira vez
            string card = Path.Combine(game, Finder.Name + ".ps2");
            if (!File.Exists(card)) try { Start(Path.Combine(tools, "python\\python.exe"), "-I -X utf8 \"" + Path.Combine(root, "scripts\\mcformat.py") + "\" \"" + card + "\"", tools, x => "mcformat"); } catch (Stop) { Check(); }
            Check(); Finish(); Part = 1; Done = true; Write("pronto");
        }
        catch (Stop e) { Error = e.Message; Write("ERRO: " + e.Message); }
        catch (Exception e) { Write(e.ToString()); Error = e is IOException || e is UnauthorizedAccessException ? e.Message : Words.T("Algo deu errado. O registro tem os detalhes.") + "\n" + e.Message; }
        finally { SetThreadExecutionState(0x80000000); lock (gate) { if (log != null) log.Close(); log = null; } }
    }

    void Check() { if (Cancelled) throw new Stop(Words.T("Instalação interrompida. O que já foi compilado continua valendo.")); }
    void Stage(double a, double b) { Check(); from = a; to = b; Part = a; }
    static string Slash(string s) { return s.Replace('\\', '/'); }

    void Copy()
    {
        List<string> files = new List<string>(), tops = new List<string>();
        foreach (string d in Directory.GetDirectories(home)) { string n = Path.GetFileName(d); if (n == ".git" || Array.IndexOf(Kit.Made, n) >= 0) continue; tops.Add(n); files.AddRange(Directory.GetFiles(d, "*", SearchOption.AllDirectories)); }
        foreach (string f in Directory.GetFiles(home)) { string n = Path.GetFileName(f); if (n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) || Array.IndexOf(Kit.Made, n) >= 0) continue; tops.Add(n); files.Add(f); }
        File.WriteAllLines(Path.Combine(root, Kit.List), tops.ToArray(), new UTF8Encoding(false));
        int cut = home.TrimEnd('\\').Length + 1;
        for (int i = 0; i < files.Count; i++)
        {
            FileInfo a = new FileInfo(files[i]), b = new FileInfo(Path.Combine(root, files[i].Substring(cut)));
            if (!b.Exists || b.Length != a.Length || Math.Abs((b.LastWriteTimeUtc - a.LastWriteTimeUtc).TotalSeconds) > 2)
            {
                if (!b.Directory.Exists) b.Directory.Create(); else if (b.Exists && b.IsReadOnly) b.IsReadOnly = false;
                a.CopyTo(b.FullName, true);
            }
            if (i % 40 == 0) { Check(); At(i / (double)files.Count); Detail = string.Format(Words.T("Parte {0} de {1}"), i, files.Count); }
        }
    }

    static readonly string[] Kept = { "SystemRoot", "SystemDrive", "windir", "ComSpec", "PATHEXT", "TEMP", "TMP", "USERNAME", "USERPROFILE", "APPDATA", "LOCALAPPDATA", "ProgramData", "ProgramFiles", "ProgramFiles(x86)", "ProgramW6432",
        "CommonProgramFiles", "CommonProgramFiles(x86)", "CommonProgramW6432", "ALLUSERSPROFILE", "PUBLIC", "HOMEDRIVE", "HOMEPATH", "OS", "NUMBER_OF_PROCESSORS", "PROCESSOR_ARCHITECTURE", "PROCESSOR_IDENTIFIER", "PROCESSOR_LEVEL", "PROCESSOR_REVISION",
        "COMPUTERNAME", "DriverData", "Path" };

    void Start(string exe, string arguments, string tools, Func<string, string> problem)
    {
        worst = ""; stepStart = DateTime.Now; Write(""); Write("> " + exe + " " + arguments);
        ProcessStartInfo p = new ProcessStartInfo(exe, arguments);
        p.WorkingDirectory = root; p.UseShellExecute = false; p.CreateNoWindow = true; p.RedirectStandardOutput = p.RedirectStandardError = true; p.StandardOutputEncoding = p.StandardErrorEncoding = Encoding.UTF8;
        // só as ferramentas da pasta e o próprio Windows
        List<string> names = new List<string>(); foreach (string n in p.EnvironmentVariables.Keys) names.Add(n);
        foreach (string n in names) if (Array.FindIndex(Kept, delegate(string k) { return k.Equals(n, StringComparison.OrdinalIgnoreCase); }) < 0) p.EnvironmentVariables.Remove(n);
        if (unpackOnly) p.EnvironmentVariables["PS2_PORT_STOP"] = "disc";   // o port.sh para depois de ler o disco
        List<string> path = new List<string>();
        foreach (string d in new string[] { "llvm-mingw\\bin", "cmake\\bin", "ninja", "python", "mingit\\cmd", "mingit\\usr\\bin", "busybox" }) path.Add(Path.Combine(tools, d));
        path.Add(Environment.GetFolderPath(Environment.SpecialFolder.System)); p.EnvironmentVariables["Path"] = string.Join(";", path.ToArray());
        int code;
        using (Process c = new Process())
        {
            c.StartInfo = p;
            c.OutputDataReceived += delegate(object o, DataReceivedEventArgs e) { Line(e.Data); };
            c.ErrorDataReceived += delegate(object o, DataReceivedEventArgs e) { Line(e.Data); };
            lock (gate) { Check(); c.Start(); child = c; }
            c.BeginOutputReadLine(); c.BeginErrorReadLine();
            while (!c.WaitForExit(500)) { if (Cancelled) Kill(c); Creep(); }
            c.WaitForExit(); code = c.ExitCode;
            lock (gate) child = null;
        }
        Check();
        Write("[" + code + "]");
        if (code != 0) throw new Stop(Words.T(problem(worst)));
        Part = to;
    }

    void Line(string s)
    {
        if (s == null || (s = s.TrimEnd()) == "") return;
        Write(s);
        if (worst.Length < 20000) worst += s + "\n";
        Match m = Regex.Match(s, @"^== \[(\d)/6\]");
        if (m.Success)
        {
            step = int.Parse(m.Groups[1].Value); stepStart = DateTime.Now;
            At(new double[] { 0, 0, 0.03, 0.05, 0.12, 0.90, 0.92 }[step]);
            Say(new string[] { "", "Lendo o disco", "Aplicando o patch widescreen", "Traduzindo o código do jogo", "Compilando o jogo", "Traduzindo os programas gráficos", "Terminando de compilar" }[step], step == 4 ? "É a parte mais demorada. O jogo também é testado aqui, sem abrir janela." : "");
        }
        else if (s.StartsWith("[port] testing round")) { At(0.80); Say("Testando o jogo", "Ele roda sozinho por alguns instantes, sem abrir janela."); }
        else if (Regex.IsMatch(s, "^Play it natively:.* --widescreen( |$)")) wide = true;
    }
    void At(double f) { Part = Math.Max(Part, from + (to - from) * Math.Min(1, f)); }

    // Enquanto compila, o ninja escreve "[n/m]" no seu registro
    void Creep()
    {
        if (step != 4 && step != 6) return;
        try
        {
            FileInfo last = null;
            foreach (string d in Directory.GetDirectories(Path.Combine(root, "build"))) { FileInfo f = new FileInfo(Path.Combine(d, "ninja.log")); if (f.Exists && (last == null || f.LastWriteTimeUtc > last.LastWriteTimeUtc)) last = f; }
            if (last == null || (DateTime.UtcNow - last.LastWriteTimeUtc).TotalSeconds > 6 || last.LastWriteTime < stepStart) return;
            string t;
            using (FileStream f = new FileStream(last.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) { f.Position = Math.Max(0, f.Length - 4096); using (StreamReader r = new StreamReader(f)) t = r.ReadToEnd(); }
            MatchCollection all = Regex.Matches(t, @"\[(\d+)/(\d+)\]"); if (all.Count == 0) return;
            int n = int.Parse(all[all.Count - 1].Groups[1].Value), of = int.Parse(all[all.Count - 1].Groups[2].Value); string dir = last.Directory.Name;
            double a = 0.12, b = 0.2; if (dir.StartsWith("renderer")) { a = 0.2; b = 0.4; } else if (dir.StartsWith("native")) { a = 0.4; b = 0.8; }
            if (step == 6) { a = 0.92; b = 1; }
            At(a + (b - a) * n / Math.Max(1, of)); Detail = string.Format(Words.T("Parte {0} de {1}"), n, of);
        }
        catch { }
    }

    void Finish()
    {
        string exe = Path.Combine(root, "build\\native-" + Finder.Name + "\\ps2run.exe"), elf = Path.Combine(game, "patched\\SLUS_213.65");
        if (!File.Exists(exe) || !File.Exists(elf)) throw new Stop(Words.T("O jogo não pôde ser compilado. O registro tem os detalhes."));
        string own = Path.Combine(game, "disc.iso"), rel = "games\\" + Finder.Name + "\\", disc = File.Exists(own) ? rel + "disc.iso" : iso;
        File.WriteAllText(Path.Combine(game, "app.json"), "{\r\n    \"name\": " + Kit.Quote(Finder.Name) + ",\r\n    \"source\": " + Kit.Quote(iso) + ",\r\n    \"iso\": " + Kit.Quote(disc) + ",\r\n    \"elf\": " + Kit.Quote(rel + "patched\\SLUS_213.65") +
            ",\r\n    \"patches\": " + Kit.Quote(rel + "patches.txt") + ",\r\n    \"pnach\": " + Kit.Quote("recursos\\patch-wide\\SLUS-21365_4EE93170.pnach") + ",\r\n    \"sections\": [ \"Widescreen 16:9\" ],\r\n    \"widescreen\": \"" + (wide ? "1" : "") + "\",\r\n    \"version\": " + Kit.Quote("kof-" + Kit.Version) +
            ",\r\n    \"built\": \"" + DateTime.Now.ToString("s") + "\",\r\n    \"took\": \"\",\r\n    \"tex_pack\": \"\"\r\n}\r\n", new UTF8Encoding(false));
        string mine = Path.Combine(root, Kit.Exe);
        if (File.Exists(mine) && !Kit.Hosted) File.Copy(mine, Path.Combine(root, Kit.Remover), true);   // o mesmo programa: com este nome, ele desinstala
        Dictionary<string, string> o = new Dictionary<string, string>(); o["idioma"] = language;
        new IniFile(Path.Combine(root, "launcher.ini")).Set(o, "# Opcoes do launcher (as demais ficam no keys.ini de cada versao)");
        File.WriteAllText(Path.Combine(root, Kit.Mark), Kit.Version);
        if (!Kit.Hosted) try { Kit.Register(root); } catch (Exception e) { Write("registro do Windows: " + e.Message); }
    }
}

class SetupForm : Form
{
    readonly ArtLabel intro = new ArtLabel(), disc = new ArtLabel(), good = new ArtLabel(), folder = new ArtLabel(), state = new ArtLabel(), detail = new ArtLabel();
    readonly ProgressLine line = new ProgressLine();
    readonly FlatButton pick, where, notes;
    readonly PlayButton go = new PlayButton();
    readonly System.Windows.Forms.Timer watch = new System.Windows.Forms.Timer();
    readonly Page page; readonly LanguageButton language = new LanguageButton();
    string iso = "", work_log = "", root; readonly string home; Builder work;
    public bool Done;          // compilado; falso se a janela foi fechada
    public bool Again;         // reabrir com o outro idioma
    static string keepIso = "", keepRoot = "";

    // home: onde estão os arquivos; root: onde instalar; fixed_: conserto da própria pasta instalada, que não muda de lugar
    public SetupForm(string home, string root, string oldIso, bool update, bool fixed_)
    {
        this.home = home; this.root = keepRoot != "" ? keepRoot : root; if (keepIso != "") oldIso = keepIso;
        Text = "The King of Fighters 2006 Recomp"; AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(Theme.S(Scene.W), Theme.S(Scene.H));
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Back; ForeColor = Theme.Ink; DoubleBuffered = true; Font = Theme.Font(14, false); Theme.DarkTitle(this);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        Scene.Paint(ClientSize, Rectangle.Empty);

        page = new Page(update ? "ATUALIZAR" : "INSTALAR"); Controls.Add(page); page.Visible = true;
        Label(intro, 66, 66, 14.5, Theme.Ink); intro.Text = Words.T("O jogo não vem junto. Escolha a imagem do seu próprio disco (versão americana, SLUS-21365) e ele será compilado neste PC, com o patch widescreen 16:9 já incluído.");
        Head("Imagem do disco (.iso)", 146); Label(disc, 174, 22, 14, Theme.Dim, 372); pick = Button("Escolher .iso", 404, 156, 134, 40); Label(good, 202, 42, 13.5, Theme.Dim);
        Head("Pasta de instalação", 256); Label(folder, 284, 40, 14, Theme.Ink, 372); where = Button("Mudar pasta", 404, 266, 134, 40); where.Visible = !fixed_;
        Label(state, 340, 26, 15.5, Theme.Ink); Label(detail, 368, 62, 13.5, Theme.Dim); line.Bounds = Theme.R(22, 444, 516, 14); page.Controls.Add(line); line.Visible = false;
        notes = Button("Ver registro", 22, 436, 160, 36); notes.Visible = false;
        go.Text = Words.T(update ? "ATUALIZAR" : "INSTALAR"); go.Arrow = false; go.Bounds = Theme.R(28, 656, 380, 84); Controls.Add(go); AcceptButton = go;
        detail.Text = Words.T("Não usa internet: tudo o que é preciso já veio no pacote. Precisa de cerca de 3 GB livres e de um processador com AVX2. Leva de 2 a 30 minutos, conforme o PC.");

        ArtLabel by = new ArtLabel(); by.Font = Theme.Font(14, false); by.Shadow = true; by.Color = Color.FromArgb(196, 200, 212); by.Bounds = Theme.R(33, 743, 960, 40); Controls.Add(by);
        by.Text = Words.T("Projeto de fã, gratuito e sem ligação com a SNK. Código aberto (GPL-3.0).");
        language.Text = Words.Language == "pt" ? "PT-BR" : Words.Language.ToUpperInvariant(); language.Bounds = Theme.R(1041, 720, 122, 42); Controls.Add(language);
        language.Click += delegate
        {
            if (work != null) return;
            ContextMenuStrip m = new ContextMenuStrip(); m.Font = Theme.Font(15, false); m.BackColor = Theme.Panel; m.ForeColor = Theme.Ink; m.ShowImageMargin = false; m.Renderer = new ToolStripProfessionalRenderer(new DarkMenu());
            foreach (string[] l in new string[][] { new string[] { "pt", "Português (Brasil)" }, new string[] { "en", "English" }, new string[] { "es", "Español" } })
            { string code = l[0]; ToolStripMenuItem i = new ToolStripMenuItem(l[1]); i.ForeColor = Theme.Ink; i.Click += delegate { Words.Language = code; keepIso = iso; keepRoot = this.root; Again = true; Close(); }; m.Items.Add(i); }
            m.Show(language, new Point(language.Width, -Theme.S(4)), ToolStripDropDownDirection.AboveLeft);
        };
        pick.Click += delegate { string f = Kit.PickDisc(this, iso); if (f != null) Disc_(f); };
        where.Click += delegate
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = Words.T("Onde instalar o recomp"); if (d.ShowDialog(this) != DialogResult.OK) return;
                string p = d.SelectedPath;   // numa pasta que já tem outras coisas, cria uma só dele
                try { if (Kit.Installed(p) == "" && (Path.GetPathRoot(p) == p || Directory.GetFileSystemEntries(p).Length > 0)) p = Path.Combine(p, "KOF2006"); } catch { }
                this.root = p; Show_();
            }
        };
        go.Click += delegate { if (work != null) { go.Enabled = false; work.Cancel(); } else Go(); };
        notes.Click += delegate { try { Process.Start("notepad.exe", "\"" + work_log + "\""); } catch { } };
        watch.Interval = 200; watch.Tick += delegate { Watch(); };
        FormClosing += delegate(object o, FormClosingEventArgs e)
        {
            if (work == null || work.Done) return;
            using (AskForm f = new AskForm(Words.T("INSTALAR"), Words.T("A instalação ainda não terminou. Parar agora? O que já foi compilado continua valendo."), "Parar", "Continuar"))
                if (f.ShowDialog(this) != DialogResult.Yes) { e.Cancel = true; return; }
            work.Cancel();
        };
        if (oldIso != "" && File.Exists(oldIso)) Disc_(oldIso); else Show_();
        Shown += delegate { if (iso == "") pick.Focus(); else go.Focus(); };
    }

    void Label(ArtLabel l, double y, double h, double px, Color c) { Label(l, y, h, px, c, 516); }
    void Label(ArtLabel l, double y, double h, double px, Color c, double w) { l.Font = Theme.Font(px, false); l.Color = c; l.Bounds = Theme.R(22, y, w, h); page.Controls.Add(l); }
    void Head(string s, double y) { ArtLabel l = new ArtLabel(); Label(l, y, 24, 15.5, Theme.Gold, 372); l.Text = Words.T(s); }
    FlatButton Button(string s, double x, double y, double w, double h) { FlatButton b = new FlatButton(s, 14, false); b.Bounds = Theme.R(x, y, w, h); page.Controls.Add(b); return b; }

    static string Fit(string s, int n) { return s.Length <= n ? s : s.Substring(0, n / 3) + "…" + s.Substring(s.Length - (n - n / 3 - 1)); }

    void Disc_(string f)
    {
        Cursor = Cursors.WaitCursor; string p = Disc.Problem(f); Cursor = Cursors.Default;
        iso = p == null ? f : ""; disc.Text = Fit(f, 50);
        good.Text = p == null ? Words.T("Disco conferido: The King of Fighters 2006 (SLUS-21365).") : Words.T(p); good.Color = p == null ? Color.FromArgb(140, 226, 160) : Color.FromArgb(255, 150, 140);
        Show_();
    }

    void Show_()
    {
        if (disc.Text == "") disc.Text = Words.T("Nenhuma imagem escolhida");
        folder.Text = Fit(root, 50); go.Enabled = iso != ""; page.Invalidate(true);
    }

    string Wrong() { return Wrong(home, root); }
    public static string Wrong(string home, string root)
    {
        if (!Environment.Is64BitOperatingSystem) return "O recomp precisa do Windows de 64 bits.";
        try { if (!IsProcessorFeaturePresent(40)) return "O processador deste PC não tem AVX2, que o recomp exige."; } catch { }
        if (root.Length > 70) return "O caminho da pasta é longo demais para as ferramentas. Escolha um mais curto, como C:\\Games\\KOF2006.";
        if (root.IndexOfAny(new char[] { ';', '%', '[', ']' }) >= 0 || root.StartsWith("\\\\")) return "As ferramentas não aceitam essa pasta. Escolha outra, como C:\\Games\\KOF2006.";
        bool mine = Kit.Installed(root) != "" || Kit.Hosted && Kit.Same(home, root);
        if (!mine && Kit.Within(root, home)) return "Escolha uma pasta fora da pasta do instalador.";
        try
        {
            if (!mine && Directory.Exists(root) && Directory.GetFileSystemEntries(root).Length > 0) return "Essa pasta já tem outros arquivos. Escolha outra.";
            Directory.CreateDirectory(root); string t = Path.Combine(root, "teste.tmp"); File.WriteAllText(t, ""); File.Delete(t);
            if (!mine && new DriveInfo(Path.GetPathRoot(root)).AvailableFreeSpace < 3L << 30) return "Não há espaço livre suficiente no disco.";
        }
        catch { return "Não é possível gravar nessa pasta. Escolha outra."; }
        return null;
    }
    [DllImport("kernel32.dll")] static extern bool IsProcessorFeaturePresent(int feature);

    void Go()
    {
        string w = Wrong(); if (w != null) { Bad(Words.T(w)); return; }
        work = new Builder(home, root, iso, Words.Language); work_log = work.Log;
        pick.Enabled = where.Enabled = language.Enabled = false; notes.Visible = false; line.Visible = true; line.Part = 0; state.Color = Theme.Ink;
        go.Text = Words.T("CANCELAR"); go.Invalidate(); watch.Start(); Watch();
    }

    void Bad(string s) { state.Color = Color.FromArgb(255, 150, 140); state.Text = Words.T("Não deu certo"); detail.Text = s; state.Invalidate(); detail.Invalidate(); }

    void Watch()
    {
        if (work.Error != null)
        {
            watch.Stop(); string e = work.Error; bool mine = work.Cancelled; work = null;
            pick.Enabled = where.Enabled = language.Enabled = go.Enabled = true; line.Visible = false; go.Text = Words.T("TENTAR DE NOVO"); go.Invalidate(); notes.Visible = !mine; Bad(e); return;
        }
        if (work.Done)
        {
            watch.Stop(); line.Part = 1; go.Enabled = false; state.Text = Words.T("Instalação concluída"); detail.Text = "";
            if (!Kit.Hosted && !Kit.LinkedTo(root))
                using (AskForm f = new AskForm(Words.T("INSTALAÇÃO CONCLUÍDA"), Words.T("Deseja criar um atalho na área de trabalho?"), "Criar atalho", "Não criar"))
                    if (f.ShowDialog(this) == DialogResult.Yes) try { Kit.MakeLink(root); } catch (Exception e) { MessageBox.Show(this, e.Message, Text); }
            if (!Kit.Same(home, root)) Kit.Open(root);
            Done = true; Close(); return;
        }
        string s = work.Status + "   " + (int)(work.Part * 100) + "%"; if (state.Text != s) state.Text = s;
        if (detail.Text != work.Detail) detail.Text = work.Detail;
        line.Part = work.Part;
    }

    protected override void OnPaintBackground(PaintEventArgs e) { if (Scene.Home != null) e.Graphics.DrawImage(Scene.Home, new Rectangle(0, 0, Scene.Home.Width, Scene.Home.Height), 0, 0, Scene.Home.Width, Scene.Home.Height, GraphicsUnit.Pixel); }
}
