// O desinstalador: o mesmo programa, com o nome Uninstall.exe. Ele se copia para a pasta temporária, porque um programa aberto não se apaga.
// Só apaga o que está em instalado.txt (o que veio no pacote) e o que a instalação criou. A .iso nunca é tocada.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

class RemoverForm : Form
{
    readonly string root; readonly Label body = new Label(); readonly CheckBox keep = new CheckBox(); readonly FlatButton go, no;
    readonly System.Windows.Forms.Timer watch = new System.Windows.Forms.Timer(); Thread work; volatile string now = "", error; bool done;

    public static int Run(string home, string[] args)
    {
        if (args.Length != 2 || args[0] != "--uninstall")
        {
            string dir = Path.Combine(Path.GetTempPath(), "KOF2006-Uninstall"), exe = Path.Combine(dir, Kit.Remover); Directory.CreateDirectory(dir);
            File.Copy(Application.ExecutablePath, exe, true);
            ProcessStartInfo p = new ProcessStartInfo(exe, "--uninstall \"" + home + "\""); p.WorkingDirectory = dir; p.UseShellExecute = false; Process.Start(p); return 0;
        }
        string root = args[1].TrimEnd('\\'); Words.Language = new IniFile(Path.Combine(root, "launcher.ini")).Get("idioma", Words.Default());
        if (Kit.Installed(root) == "" || !File.Exists(Path.Combine(root, Kit.List))) { MessageBox.Show(Words.T("O recomp não está instalado nesta pasta:") + "\n" + root, Kit.Title); return 1; }
        Application.Run(new RemoverForm(root));
        string mine = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');   // a cópia temporária some depois de fechar
        if (Path.GetFileName(mine) == "KOF2006-Uninstall") try { ProcessStartInfo p = new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 > nul & rmdir /s /q \"" + mine + "\""); p.WorkingDirectory = Path.GetTempPath(); p.UseShellExecute = false; p.CreateNoWindow = true; Process.Start(p); } catch { }
        return 0;
    }

    RemoverForm(string root)
    {
        this.root = root; Text = Kit.Title; AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(Theme.S(560), Theme.S(300)); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen; BackColor = Theme.Back; ForeColor = Theme.Ink; DoubleBuffered = true; Theme.DarkTitle(this);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        Label head = new Label(); head.Text = Words.T("DESINSTALAR"); head.Font = Theme.Font(20, true); head.ForeColor = Theme.Gold; head.Bounds = Theme.R(28, 20, 500, 34); Controls.Add(head);
        body.Text = Words.T("O KOF 2006 Recomp será removido desta pasta. A sua .iso não será apagada.") + "\n\n" + root; body.Font = Theme.Font(15, false); body.Bounds = Theme.R(28, 66, 504, 104); Controls.Add(body);
        keep.Text = Words.T("Manter os saves e as configurações"); keep.Font = Theme.Font(15, false); keep.Checked = true; keep.Bounds = Theme.R(30, 180, 500, 30); Controls.Add(keep);
        go = new FlatButton("Desinstalar", 15, true); no = new FlatButton("Cancelar", 15, false); go.Bounds = Theme.R(28, 232, 270, 46); no.Bounds = Theme.R(312, 232, 220, 46); Controls.Add(go); Controls.Add(no); CancelButton = no;
        go.Click += delegate { Go(); }; no.Click += delegate { Close(); };
        FormClosing += delegate(object o, FormClosingEventArgs e) { if (work != null && !done) e.Cancel = true; };
        watch.Interval = 200; watch.Tick += delegate { Watch(); }; Shown += delegate { Activate(); no.Focus(); };
    }

    string Running()
    {
        foreach (Process p in Process.GetProcesses()) using (p) try { if (p.Id != Process.GetCurrentProcess().Id && Kit.Within(p.MainModule.FileName, root)) return p.ProcessName; } catch { }
        return null;
    }

    void Go()
    {
        string open = Running(); if (open != null) { MessageBox.Show(this, Words.T("Feche antes este programa:") + " " + open, Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        go.Enabled = no.Enabled = keep.Enabled = false; bool saves = keep.Checked; error = null;
        work = new Thread((ThreadStart)delegate { try { Remove(saves); } catch (Exception e) { error = e.Message; } }); work.IsBackground = true; work.Start(); watch.Start();
    }

    void Watch()
    {
        if (work.IsAlive) { body.Text = Words.T("Removendo...") + "\n\n" + now; return; }
        watch.Stop(); keep.Visible = false;
        if (error != null) { body.Text = Words.T("Não deu certo") + "\n\n" + error; work = null; go.Enabled = no.Enabled = true; return; }
        done = true; body.Text = Words.T("O KOF 2006 Recomp foi removido.") + (Directory.Exists(root) ? "\n\n" + Words.T("Os saves e as configurações ficaram em:") + "\n" + root : ""); go.Visible = false; no.Text = Words.T("Fechar"); no.Enabled = true; no.Focus();
    }

    void Remove(bool saves)
    {
        bool linked = Kit.LinkedTo(root); List<string> tops = new List<string>(Kit.Made); string game = Path.Combine(Path.Combine(root, "games"), Finder.Name);
        foreach (string n in File.ReadAllLines(Path.Combine(root, Kit.List))) if (n != "" && n.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && n != "." && n != "..") tops.Add(n);
        List<string> stay = new List<string>();
        if (saves) foreach (string s in new string[] { Path.Combine(root, "launcher.ini"), Path.Combine(game, "keys.ini"), Path.Combine(game, Finder.Name + ".ps2"), Path.Combine(game, Finder.Name + ".backups"), Path.Combine(game, "states") }) stay.Add(s);
        // a marca e a lista saem por último: se algo impedir no meio, dá para tentar de novo
        tops.Remove(Kit.Mark); tops.Remove(Kit.List);
        foreach (string n in tops) Delete(Path.Combine(root, n), stay);
        File.Delete(Path.Combine(root, Kit.List));
        if (saves && Directory.Exists(game)) File.WriteAllText(Path.Combine(root, Kit.Mark), "0"); else File.Delete(Path.Combine(root, Kit.Mark));
        if (linked) File.Delete(Kit.Link);
        Kit.Unregister(root);
        try { if (Directory.GetFileSystemEntries(root).Length == 0) Directory.Delete(root); } catch { }
    }

    // Um atalho de pasta (link) é tirado sem entrar nele
    void Delete(string path, List<string> stay)
    {
        foreach (string s in stay) if (Kit.Same(s, path)) return;
        if (File.Exists(path)) { Erase(path); return; }
        if (!Directory.Exists(path)) return;
        now = path.Substring(root.Length + 1);
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) { Directory.Delete(path); return; }
        foreach (string e in Directory.GetFileSystemEntries(path)) Delete(e, stay);
        if (Directory.GetFileSystemEntries(path).Length == 0) for (int i = 0; ; i++) try { Directory.Delete(path); break; } catch (IOException) { if (i == 20) throw; Thread.Sleep(100); }
    }

    static void Erase(string f)
    {
        for (int i = 0; ; i++) try { if ((File.GetAttributes(f) & FileAttributes.ReadOnly) != 0) File.SetAttributes(f, FileAttributes.Normal); File.Delete(f); return; }
            catch (Exception e) { if (i == 20 || !(e is IOException || e is UnauthorizedAccessException)) throw; Thread.Sleep(150); }
    }
}
