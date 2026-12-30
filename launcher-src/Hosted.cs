// Os dois modos sem janela, para outro launcher (o RecompLauncher) preparar e abrir o jogo. Sem estes argumentos, nada muda.
//   KOF2006-Recomp.exe --prepare --game=<imagem do disco>   compila nesta pasta e escreve linhas "progress 0.4 Texto"
//   KOF2006-Recomp.exe --play --game=<imagem do disco>      abre o jogo direto
using System;
using System.IO;
using System.Text;
using System.Threading;

static class Hosted
{
    const int NoCopy = 20, NotReady = 21, NotOpened = 22;   // explicados em exit_codes, no recomplauncher.json
    static StreamWriter output;

    public static bool Packed(string iso) { return iso.EndsWith(".chd", StringComparison.OrdinalIgnoreCase); }

    public static int Run(string home, string[] args)
    {
        Kit.Hosted = true; string iso = "";
        foreach (string a in args) if (a.StartsWith("--game=")) iso = a.Substring(7).Trim('"');
        output = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)); output.AutoFlush = true;
        Words.Language = new IniFile(Path.Combine(home, "launcher.ini")).Get("idioma", Words.Default());
        try { return args[0] == "--play" ? Play(home, iso) : Prepare(home, iso); }
        catch (Exception e) { Line(e.Message); return 1; }
    }

    static void Line(string s) { try { output.WriteLine(s); } catch { } }
    static int Refuse(string why) { Line("wrong-input game " + why.Replace("\n", " ")); return 2; }

    static GameVersion Built(string home)
    {
        foreach (GameVersion v in Finder.All(home)) if (v.Id == "nativa" && Kit.Same(v.Root, home) && (v.Problem == null || v.NoDisc)) return v;
        return null;
    }

    // A imagem mudou de lugar: o jogo passa a ler a nova. Um .chd foi desempacotado nesta pasta e não é mais lido.
    static void Follow(string home, GameVersion v, string iso)
    {
        if (iso == "" || Packed(iso) || Kit.Same(v.Disc_, iso) || Kit.Within(v.Disc_, home) && File.Exists(v.Disc_)) return;
        Kit.Move(home, iso);
    }

    static int Prepare(string home, string iso)
    {
        GameVersion ready = Built(home);
        if (iso != "" && !File.Exists(iso)) return Refuse(Words.T("A imagem do disco não está mais em:") + " " + iso);
        if (iso != "" && !Packed(iso)) { string p = Disc.Problem(iso); if (p != null) return Refuse(Words.T(p)); }
        if (ready != null && Kit.Installed(home) == Kit.Version) { Follow(home, ready, iso); Line("progress 1 Already built"); return 0; }
        if (iso == "") { Line(Words.T("Nenhuma imagem escolhida")); return 1; }

        string wrong = SetupForm.Wrong(home, home);
        if (wrong == null && ready == null && new DriveInfo(Path.GetPathRoot(home)).AvailableFreeSpace < 3L << 30) wrong = "Não há espaço livre suficiente no disco.";
        if (wrong != null) { Line(Words.T(wrong)); return 1; }
        if (ready == null) Clean(home);

        Builder work = new Builder(home, home, iso, Words.Language); string last = ""; DateTime said = DateTime.MinValue;
        while (!work.Done && work.Error == null)
        {
            string now = "progress " + work.Part.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " " + work.Status;
            if (work.Status != "" && (now != last || (DateTime.Now - said).TotalSeconds > 60)) { Line(now); last = now; said = DateTime.Now; }
            Thread.Sleep(300);
        }
        if (work.Error != null)
        {
            if (work.BadDisc) return Refuse(work.Error);
            Line("Log: " + work.Log); Line(work.Error); return 1;
        }
        using (LauncherForm f = new LauncherForm(home)) f.FirstOptions();
        Line("progress 1 " + Words.T("Instalação concluída")); return 0;
    }

    // Uma preparação cortada no meio pode deixar uma trava do compilador ou meia imagem
    static void Clean(string home)
    {
        string game = Path.Combine(Path.Combine(home, "games"), Finder.Name), build = Path.Combine(home, "build");
        if (Directory.Exists(game)) foreach (string f in new string[] { "disc.iso", "disc.iso.part" }) File.Delete(Path.Combine(game, f));
        if (Directory.Exists(build)) foreach (string d in Directory.GetDirectories(build, "*.lock")) Directory.Delete(d, true);
    }

    static int Play(string home, string iso)
    {
        GameVersion v = Built(home); if (v == null) { Line("The game is not set up yet."); return NotReady; }
        if (iso != "" && File.Exists(iso)) Follow(home, v, iso);
        v = Built(home); if (v.NoDisc) { Line("The disc image is not there: " + v.Problem); return NoCopy; }
        using (LauncherForm f = new LauncherForm(home)) { int code = f.PlayNow(); return code == -1 ? NotOpened : code; }
    }
}
