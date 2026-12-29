// A janela de teclas do launcher: mostra cada comando do jogo com as duas teclas e o botão do controle, e grava no keys.ini.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

static class KeyNames
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetKeyNameText(int lParam, StringBuilder text, int size);

    // código de varredura do Windows (0x100: tecla estendida) e o nome que o keys.ini usa: vale o lugar no teclado, não a letra impressa
    static readonly object[] Table = {
        0x01, "Esc", 0x02, "1", 0x03, "2", 0x04, "3", 0x05, "4", 0x06, "5", 0x07, "6", 0x08, "7", 0x09, "8", 0x0A, "9", 0x0B, "0", 0x0C, "Minus", 0x0D, "Plus", 0x0E, "Backspace", 0x0F, "Tab",
        0x10, "Q", 0x11, "W", 0x12, "E", 0x13, "R", 0x14, "T", 0x15, "Y", 0x16, "U", 0x17, "I", 0x18, "O", 0x19, "P", 0x1A, "Key 47", 0x1B, "Key 48", 0x1C, "Enter", 0x1D, "Left Ctrl",
        0x1E, "A", 0x1F, "S", 0x20, "D", 0x21, "F", 0x22, "G", 0x23, "H", 0x24, "J", 0x25, "K", 0x26, "L", 0x27, "Semicolon", 0x28, "Key 52", 0x29, "Key 53", 0x2A, "Left Shift", 0x2B, "Key 49",
        0x2C, "Z", 0x2D, "X", 0x2E, "C", 0x2F, "V", 0x30, "B", 0x31, "N", 0x32, "M", 0x33, "Comma", 0x34, "Period", 0x35, "Key 56", 0x36, "Right Shift", 0x37, "Keypad *", 0x38, "Left Alt", 0x39, "Space", 0x3A, "CapsLock",
        0x3D, "F3", 0x3E, "F4", 0x40, "F6", 0x41, "F7", 0x44, "F10", 0x58, "F12", 0x3B, "F1", 0x3C, "F2", 0x3F, "F5", 0x42, "F8", 0x43, "F9", 0x57, "F11",
        0x47, "Keypad 7", 0x48, "Keypad 8", 0x49, "Keypad 9", 0x4A, "Key 86", 0x4B, "Keypad 4", 0x4C, "Keypad 5", 0x4D, "Keypad 6", 0x4E, "Key 87", 0x4F, "Keypad 1", 0x50, "Keypad 2", 0x51, "Keypad 3", 0x52, "Keypad 0", 0x53, "Key 99",
        0x56, "Key 100", 0x73, "Key 135", 0x7E, "Key 133", 0x11C, "Keypad Enter", 0x11D, "Right Ctrl", 0x135, "Key 84", 0x138, "Right Alt",
        0x147, "Home", 0x148, "Up", 0x149, "PageUp", 0x14B, "Left", 0x14D, "Right", 0x14F, "End", 0x150, "Down", 0x151, "PageDown", 0x152, "Insert", 0x153, "Delete" };

    static readonly string[,] Nice = {
        { "space", "Espaço", "Space", "Espacio" }, { "enter", "Enter", "Enter", "Enter" }, { "return", "Enter", "Enter", "Enter" }, { "esc", "Esc", "Esc", "Esc" }, { "escape", "Esc", "Esc", "Esc" }, { "backspace", "Backspace", "Backspace", "Retroceso" },
        { "up", "↑", "↑", "↑" }, { "down", "↓", "↓", "↓" }, { "left", "←", "←", "←" }, { "right", "→", "→", "→" },
        { "leftshift", "Shift esq.", "L Shift", "Shift izq." }, { "rightshift", "Shift dir.", "R Shift", "Shift der." }, { "leftctrl", "Ctrl esq.", "L Ctrl", "Ctrl izq." }, { "rightctrl", "Ctrl dir.", "R Ctrl", "Ctrl der." },
        { "leftalt", "Alt", "L Alt", "Alt" }, { "rightalt", "Alt Gr", "R Alt", "Alt Gr" }, { "capslock", "Caps Lock", "Caps Lock", "Bloq Mayús" }, { "keypadenter", "Enter num.", "Num Enter", "Enter num." },
        { "leftmouse", "Mouse esq.", "L Mouse", "Ratón izq." }, { "rightmouse", "Mouse dir.", "R Mouse", "Ratón der." }, { "middlemouse", "Mouse meio", "M Mouse", "Ratón medio" }, { "mousex1", "Mouse 4", "Mouse 4", "Ratón 4" }, { "mousex2", "Mouse 5", "Mouse 5", "Ratón 5" },
        { "wheelup", "Roda ↑", "Wheel ↑", "Rueda ↑" }, { "wheeldown", "Roda ↓", "Wheel ↓", "Rueda ↓" }, { "pageup", "Page Up", "Page Up", "Re Pág" }, { "pagedown", "Page Down", "Page Down", "Av Pág" }, { "insert", "Insert", "Insert", "Insert" }, { "delete", "Delete", "Delete", "Supr" } };

    static readonly string[,] Pads = { { "a", "A   |   ✕" }, { "b", "B   |   ○" }, { "x", "X   |   □" }, { "y", "Y   |   △" }, { "leftshoulder", "LB  |  L1" }, { "rightshoulder", "RB  |  R1" }, { "axis:lefttrigger+", "LT  |  L2" }, { "axis:righttrigger+", "RT  |  R2" },
        { "leftstick", "LS  |  L3" }, { "rightstick", "RS  |  R3" }, { "back", "View | Create" }, { "start", "Menu | Options" }, { "dpup", "D-pad ↑" }, { "dpdown", "D-pad ↓" }, { "dpleft", "D-pad ←" }, { "dpright", "D-pad →" }, { "none", "—" } };
    public static int PadCount { get { return Pads.GetLength(0); } }
    public static string PadWord(int i) { return Pads[i, 0]; }

    public static string Squash(string s) { StringBuilder b = new StringBuilder(); foreach (char c in s) if (char.IsLetterOrDigit(c)) b.Append(char.ToLowerInvariant(c)); return b.ToString(); }

    public static string FromScan(int scan)
    {
        for (int i = 0; i < Table.Length; i += 2) if ((int)Table[i] == scan) return (string)Table[i + 1];
        return null;
    }

    public static string Show(string name)
    {
        if (string.IsNullOrEmpty(name) || name == "none") return "";
        string q = Squash(name); int lang = Words.Language == "es" ? 3 : Words.Language == "en" ? 2 : 1;
        for (int i = 0; i < Nice.GetLength(0); i++) if (Nice[i, 0] == q) return Nice[i, lang];
        if (q.StartsWith("keypad") && q.Length == 7) return "Num " + q.Substring(6).ToUpperInvariant();
        if (q.StartsWith("key") || q == "semicolon" || q == "comma" || q == "period" || q == "minus" || q == "plus" || q == "equals")   // o que está impresso muda com o teclado
            for (int i = 0; i < Table.Length; i += 2)
                if (Squash((string)Table[i + 1]) == q || (q == "equals" && (int)Table[i] == 0x0D))
                {
                    StringBuilder b = new StringBuilder(64); int scan = (int)Table[i];
                    if (GetKeyNameText((scan & 0xFF) << 16 | (scan & 0x100) << 16, b, 64) > 0) return b.Length <= 1 ? b.ToString().ToUpperInvariant() : b.ToString();
                }
        return name.Length <= 1 ? name.ToUpperInvariant() : char.ToUpperInvariant(name[0]) + name.Substring(1);
    }

    public static string ShowPad(string word)
    {
        for (int i = 0; i < Pads.GetLength(0); i++) if (Pads[i, 0] == word) return Pads[i, 1];
        return word;
    }
}

class KeysForm : Form
{
    class Row { public string Name, Action, Walk; public int Group; public List<string> Keys = new List<string>(); public string Second = "", Pad = "none"; }

    // Name, ação do keys.ini, ação da segunda coluna (só no movimento), grupo, teclas e botão de fábrica
    static readonly string[][] Setup = {
        new string[] { "Cima", "dpad_up", "left_up", "0", "Up|W", "dpup" }, new string[] { "Baixo", "dpad_down", "left_down", "0", "Down|S", "dpdown" },
        new string[] { "Esquerda", "dpad_left", "left_left", "0", "Left|A", "dpleft" }, new string[] { "Direita", "dpad_right", "left_right", "0", "Right|D", "dpright" },
        new string[] { "Provocação", "l1", "", "1", "Left Shift|Mouse X2", "leftshoulder" }, new string[] { "Aparar (Sabaki)", "l2", "", "1", "Q", "axis:lefttrigger+" },
        new string[] { "Pausa", "start", "", "1", "Esc", "start" }, new string[] { "Modo foto", "select", "", "1", "Tab|Backspace", "back" },
        new string[] { "Soco fraco", "square", "", "2", "Left Mouse", "x" }, new string[] { "Soco forte", "triangle", "", "2", "Right Mouse", "y" },
        new string[] { "Chute fraco", "cross", "", "2", "Space|Enter|Keypad Enter", "a" }, new string[] { "Chute forte", "circle", "", "2", "E|Middle Mouse", "b" },
        new string[] { "Soco + chute fracos", "r1", "", "3", "F", "rightshoulder" }, new string[] { "Soco + chute fortes", "r2", "", "3", "R", "axis:righttrigger+" },
        new string[] { "Esquiva (fundo)", "l3", "", "3", "X", "leftstick" }, new string[] { "Esquiva (frente)", "r3", "", "3", "C", "rightstick" } };
    static readonly string[] Groups = { "MOVIMENTO", "OUTROS COMANDOS", "GOLPES", "COMBOS E ESQUIVA" };

    readonly List<Row> rows = new List<Row>();
    readonly IniFile file;
    readonly Label note = new Label();
    readonly Timer blink = new Timer();
    readonly Font small = Theme.Font(12, true), text = Theme.Font(15, false), cap = Theme.Font(14, true), tiny = Theme.Font(11.5, true);
    int row = 0, col = 0, hotRow = -1, hotCol = -1, phase;
    bool capture, changed;

    public KeysForm(IniFile keys)
    {
        file = keys;
        Text = Words.T("Teclas e botões"); AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(Theme.S(980), Theme.S(690));
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false; StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
        BackColor = Theme.Back; ForeColor = Theme.Ink; DoubleBuffered = true; KeyPreview = true; Theme.DarkTitle(this);
        foreach (string[] s in Setup)
        {
            Row r = new Row(); r.Name = Words.T(s[0]); r.Action = s[1]; r.Walk = s[2]; r.Group = int.Parse(s[3]);
            r.Keys = Split(file.Get(s[1], s[2] == "" ? s[4].Replace('|', ',') : s[4].Split('|')[0]));
            if (s[2] != "") { List<string> w = Split(file.Get(s[2], s[4].Split('|')[1])); r.Second = w.Count > 0 ? w[0] : ""; }
            r.Pad = file.Get("pad_" + s[1], s[5]);
            rows.Add(r);
        }
        note.Font = Theme.Font(14, false); note.ForeColor = Theme.Dim; note.BackColor = Theme.Back; note.TextAlign = ContentAlignment.MiddleLeft;
        note.SetBounds(Theme.S(24), Theme.S(630), Theme.S(500), Theme.S(42)); Controls.Add(note);
        FlatButton factory = new FlatButton("Padrão", 15, false), cancel = new FlatButton("Cancelar", 15, false), save = new FlatButton("Salvar", 15, true);
        FlatButton[] b = { factory, cancel, save };
        for (int i = 0; i < 3; i++) { b[i].SetBounds(Theme.S(536 + i * 142), Theme.S(630), Theme.S(134), Theme.S(42)); b[i].TabStop = false; Controls.Add(b[i]); }
        factory.Click += delegate { Factory(); }; cancel.Click += delegate { DialogResult = DialogResult.Cancel; }; save.Click += delegate { Save(); };
        blink.Interval = 60; blink.Tick += delegate { phase++; Invalidate(CellBounds(row, col)); };
        Say("Clique em um lugar e aperte a nova tecla. Botão direito limpa.");
    }

    static List<string> Split(string s)
    {
        List<string> r = new List<string>();
        foreach (string k in s.Split(',')) { string t = k.Trim(); if (t != "" && t != "none") r.Add(t); }
        return r;
    }

    void Say(string s) { note.Text = Words.T(s); }

    // --- lugares ---
    int RowInGroup(int i) { int n = 0; for (int k = 0; k < i; k++) if (rows[k].Group == rows[i].Group) n++; return n; }
    Rectangle CardBounds(int g) { return new Rectangle(Theme.S(g < 2 ? 24 : 496), Theme.S(g % 2 == 0 ? 74 : 312), Theme.S(460), Theme.S(226)); }
    Rectangle RowBounds(int i) { Rectangle c = CardBounds(rows[i].Group); return new Rectangle(c.X + Theme.S(8), c.Y + Theme.S(42 + RowInGroup(i) * 44), c.Width - Theme.S(16), Theme.S(42)); }
    Rectangle CellBounds(int i, int c) { Rectangle r = RowBounds(i); return new Rectangle(r.X + Theme.S(158 + c * 95), r.Y + Theme.S(3), Theme.S(91), Theme.S(36)); }
    bool At(Point p, out int r, out int c)
    {
        for (r = 0; r < rows.Count; r++) for (c = 0; c < 3; c++) if (CellBounds(r, c).Contains(p)) return true;
        r = c = -1; return false;
    }

    string Value(Row r, int c)
    {
        if (c == 2) return r.Pad;
        if (r.Walk != "" && c == 1) return r.Second;
        return c < r.Keys.Count ? r.Keys[c] : "";
    }
    void Put(Row r, int c, string v)
    {
        changed = true;
        if (c == 2) { r.Pad = v == "" ? "none" : v; return; }
        if (r.Walk != "" && c == 1) { r.Second = v; return; }
        if (v == "") { if (c < r.Keys.Count) r.Keys.RemoveAt(c); return; }
        if (c < r.Keys.Count) r.Keys[c] = v; else r.Keys.Add(v);
    }

    // --- mudar ---
    void Begin(int r, int c)
    {
        row = r; col = c;
        if (c == 2) { PadMenu(); return; }
        capture = true; phase = 0; blink.Start();
        note.ForeColor = Color.FromArgb(255, 196, 170);
        note.Text = string.Format(Words.T("{0}: aperte a tecla ou o botão do mouse. Esc cancela."), rows[r].Name);
        Invalidate();
    }
    void End() { capture = false; blink.Stop(); note.ForeColor = Theme.Dim; Invalidate(); }

    void Take(string key)
    {
        Row me = rows[row]; string old = Value(me, col); int where = col; string other = "";
        End();
        if (key == null) { Say("Essa tecla não pode ser usada aqui."); return; }
        string q = KeyNames.Squash(key);
        if (q == "f1" || q == "f2" || q == "f5" || q == "f7" || q == "f8" || q == "f9" || q == "f11") { note.Text = string.Format(Words.T("{0} já tem função no programa. Escolha outra tecla."), key); return; }
        if (KeyNames.Squash(old) == q) return;
        foreach (Row r in rows)
        {
            for (int i = r.Keys.Count - 1; i >= 0; i--)
                if (KeyNames.Squash(r.Keys[i]) == q) { if (r != me) other = r.Name; if (old != "" && (r != me || i != where)) r.Keys[i] = old; else r.Keys.RemoveAt(i); if (r == me && i < where && old == "") where--; }
            if (r.Walk != "" && KeyNames.Squash(r.Second) == q) { if (r != me) other = r.Name; r.Second = old; }
        }
        Put(me, where, key);
        note.Text = me.Name + " = " + KeyNames.Show(key) + "." + (other == "" ? "" : " " + string.Format(Words.T(old == "" ? "{0} ficou sem essa tecla." : "{0} recebeu a tecla antiga."), other));
        Invalidate();
    }

    void PadMenu()
    {
        Row me = rows[row];
        ContextMenuStrip m = new ContextMenuStrip(); m.Font = Theme.Font(14, false); m.BackColor = Theme.Panel; m.ForeColor = Theme.Ink; m.ShowImageMargin = false; m.Renderer = new ToolStripProfessionalRenderer(new DarkMenu());
        for (int i = 0; i < KeyNames.PadCount; i++)
        {
            string word = KeyNames.PadWord(i);
            ToolStripMenuItem item = new ToolStripMenuItem(KeyNames.ShowPad(word)); item.ForeColor = word == me.Pad ? Color.FromArgb(255, 122, 84) : Theme.Ink;
            item.Click += delegate
            {
                string old = me.Pad, other = "";
                if (word != "none") foreach (Row r in rows) if (r != me && r.Pad == word) { r.Pad = old; other = r.Name; }
                Put(me, 2, word);
                note.Text = me.Name + " = " + KeyNames.ShowPad(word) + "." + (other == "" ? "" : " " + string.Format(Words.T("{0} recebeu o botão antigo."), other)); Invalidate();
            };
            m.Items.Add(item);
        }
        Rectangle c = CellBounds(row, 2); m.Show(this, c.X, c.Bottom);
    }

    void Clear(int r, int c)
    {
        if (Value(rows[r], c) == "" || Value(rows[r], c) == "none") return;
        Put(rows[r], c, ""); note.Text = rows[r].Name + ": " + Words.T("limpo."); Invalidate();
    }

    void Factory()
    {
        End();
        for (int i = 0; i < rows.Count; i++)
        {
            string[] k = Setup[i][4].Split('|');
            if (rows[i].Walk != "") { rows[i].Keys = new List<string>(new string[] { k[0] }); rows[i].Second = k[1]; } else rows[i].Keys = new List<string>(k);
            rows[i].Pad = Setup[i][5];
        }
        changed = true; Say("Teclas e botões originais de volta. Clique em Salvar para valer."); Invalidate();
    }

    void Save()
    {
        End();
        if (changed)
        {
            Dictionary<string, string> v = new Dictionary<string, string>();
            foreach (Row r in rows)
            {
                v[r.Action] = r.Keys.Count == 0 ? "none" : string.Join(", ", r.Keys.ToArray());
                if (r.Walk != "") v[r.Walk] = r.Second == "" ? "none" : r.Second;
                v["pad_" + r.Action] = r.Pad;
            }
            try { file.Set(v, "# written by the app before the first start"); }
            catch (Exception e) { note.Text = e.Message; return; }
        }
        DialogResult = DialogResult.OK;
    }

    // --- entrada ---
    protected override bool ProcessCmdKey(ref Message m, Keys k)
    {
        const int Down = 0x100, SysDown = 0x104;
        if (m.Msg != Down && m.Msg != SysDown) return base.ProcessCmdKey(ref m, k);
        int l = unchecked((int)m.LParam.ToInt64()), scan = (l >> 16 & 0xFF) | (l >> 16 & 0x100);
        bool again = (l & 1 << 30) != 0;
        if (capture)
        {
            if (again) return true;
            if (scan == 0x01 && rows[row].Action != "start") { End(); Say("Nada mudou."); return true; }
            Take(KeyNames.FromScan(scan)); return true;
        }
        if (k == (Keys.Alt | Keys.F4)) return base.ProcessCmdKey(ref m, k);
        switch (k & Keys.KeyCode)
        {
            case Keys.Up: case Keys.W: Step(-1, 0); return true;
            case Keys.Down: case Keys.S: Step(1, 0); return true;
            case Keys.Left: case Keys.A: Step(0, -1); return true;
            case Keys.Right: case Keys.D: Step(0, 1); return true;
            case Keys.Enter: if (!again) Begin(row, col); return true;
            case Keys.Delete: Clear(row, col); return true;
            case Keys.Escape: case Keys.Back: DialogResult = DialogResult.Cancel; return true;
        }
        return base.ProcessCmdKey(ref m, k);
    }

    void Step(int d, int c)
    {
        if (d != 0) row = (row + d + rows.Count) % rows.Count;
        col += c;
        if (col > 2) { col = 0; row = row < 8 ? row + 8 : row - 8; }
        if (col < 0) { col = 2; row = row < 8 ? row + 8 : row - 8; }
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (capture)
        {
            Take(e.Button == MouseButtons.Left ? "Left Mouse" : e.Button == MouseButtons.Right ? "Right Mouse" : e.Button == MouseButtons.Middle ? "Middle Mouse" : e.Button == MouseButtons.XButton1 ? "Mouse X1" : "Mouse X2");
            return;
        }
        int r, c;
        if (At(e.Location, out r, out c)) { if (e.Button == MouseButtons.Left) Begin(r, c); else if (e.Button == MouseButtons.Right) { row = r; col = c; Clear(r, c); } }
        base.OnMouseDown(e);
    }
    protected override void OnMouseWheel(MouseEventArgs e) { if (capture) Take(e.Delta > 0 ? "Wheel Up" : "Wheel Down"); }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        int r, c; At(e.Location, out r, out c);
        if (r != hotRow || c != hotCol) { hotRow = r; hotCol = c; Cursor = r >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
        base.OnMouseMove(e);
    }

    // --- desenho ---
    static GraphicsPath Round(Rectangle r, int d)
    {
        GraphicsPath p = new GraphicsPath(); p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
    }

    void Cap(Graphics g, Rectangle r, string s, bool pad, bool lit, bool wait)
    {
        TextFormatFlags f = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        r.Inflate(-Theme.S(2), -Theme.S(2)); int d = pad ? r.Height - 1 : Theme.S(9);
        if (wait)
        {
            int k = 120 + (int)(100 * Math.Abs(Math.Sin(phase / 8.0)));
            using (GraphicsPath p = Round(r, d)) { using (Brush b = new SolidBrush(Color.FromArgb(60, 232, 62, 48))) g.FillPath(b, p); using (Pen pen = new Pen(Color.FromArgb(k, 255, 122, 84), Theme.S(2))) g.DrawPath(pen, p); }
            TextRenderer.DrawText(g, Words.T("aperte..."), cap, r, Color.FromArgb(255, 196, 170), f); return;
        }
        if (s == "" || s == "—")
        {
            using (GraphicsPath p = Round(r, d)) { if (lit) using (Brush b = new SolidBrush(Theme.Lit)) g.FillPath(b, p); using (Pen pen = new Pen(lit ? Theme.Accent : Color.FromArgb(58, 62, 78), 1f)) { pen.DashStyle = DashStyle.Dash; g.DrawPath(pen, p); } }
            TextRenderer.DrawText(g, "+", cap, r, lit ? Theme.Ink : Theme.Off, f); return;
        }
        if (pad)
        {
            using (GraphicsPath p = Round(r, d)) { using (Brush b = new SolidBrush(lit ? Color.FromArgb(58, 62, 80) : Color.FromArgb(34, 37, 48))) g.FillPath(b, p); using (Pen pen = new Pen(lit ? Theme.Accent : Color.FromArgb(70, 75, 94), Math.Max(1, Theme.S(1.4)))) g.DrawPath(pen, p); }
            TextRenderer.DrawText(g, s, s.Length > 10 ? tiny : cap, r, Theme.Ink, f); return;
        }
        // a tecla: base escura, tampa clara com um leve degradê
        using (GraphicsPath p = Round(r, d)) using (Brush b = new SolidBrush(lit ? Theme.Accent : Color.FromArgb(120, 122, 134))) g.FillPath(b, p);
        Rectangle top = new Rectangle(r.X + 1, r.Y, r.Width - 2, r.Height - Theme.S(4));
        using (GraphicsPath p = Round(top, d)) using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(top.X, top.Y - 1, top.Width, top.Height + 2), Color.FromArgb(250, 250, 253), Color.FromArgb(216, 218, 226), 90f)) g.FillPath(b, p);
        int way = "↑→↓←".IndexOf(s);
        if (way >= 0)   // a seta desenhada: a da fonte é fina demais
        {
            float u = Theme.S(6); GraphicsState keep = g.Save();
            g.TranslateTransform(top.X + top.Width / 2f, top.Y + top.Height / 2f); g.RotateTransform(way * 90);
            using (Brush b = new SolidBrush(Color.FromArgb(26, 28, 36))) g.FillPolygon(b, new PointF[] { new PointF(0, -u), new PointF(u * 1.1f, u * 0.8f), new PointF(-u * 1.1f, u * 0.8f) });
            g.Restore(keep); return;
        }
        Size w = TextRenderer.MeasureText(g, s, cap, Size.Empty, f);
        TextRenderer.DrawText(g, s, w.Width > top.Width - Theme.S(6) ? tiny : cap, top, Color.FromArgb(26, 28, 36), f | TextFormatFlags.EndEllipsis);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        TextFormatFlags f = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter;
        using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, ClientSize.Width, Theme.S(60)), Color.FromArgb(120, 24, 24), Color.FromArgb(24, 18, 28), 0f)) g.FillRectangle(b, 0, 0, ClientSize.Width, Theme.S(60));
        using (Font big = Theme.Font(24, true)) TextRenderer.DrawText(g, Words.T("Teclas e botões"), big, new Rectangle(Theme.S(24), 0, Theme.S(500), Theme.S(60)), Color.White, f);
        TextRenderer.DrawText(g, Words.T("Estas teclas valem na luta."), text, new Rectangle(Theme.S(496), 0, Theme.S(460), Theme.S(60)), Color.FromArgb(230, 205, 200), f | TextFormatFlags.Right);
        for (int n = 0; n < 4; n++)
        {
            Rectangle c = CardBounds(n);
            using (GraphicsPath p = Round(c, Theme.S(14))) using (Brush b = new SolidBrush(Theme.Panel)) g.FillPath(b, p);
            using (Brush b = new SolidBrush(Theme.Accent)) g.FillRectangle(b, c.X + Theme.S(16), c.Y + Theme.S(15), Theme.S(4), Theme.S(14));
            TextRenderer.DrawText(g, Words.T(Groups[n]), small, new Rectangle(c.X + Theme.S(28), c.Y + Theme.S(8), Theme.S(150), Theme.S(28)), Theme.Ink, f);
            string[] head = { n == 0 ? "SETAS" : "TECLA 1", n == 0 ? "ANDAR" : "TECLA 2", "CONTROLE" };
            for (int k = 0; k < 3; k++) TextRenderer.DrawText(g, Words.T(head[k]), tiny, new Rectangle(c.X + Theme.S(166 + k * 95), c.Y + Theme.S(8), Theme.S(91), Theme.S(28)), Theme.Off, f | TextFormatFlags.HorizontalCenter);
        }
        for (int i = 0; i < rows.Count; i++)
        {
            Rectangle r = RowBounds(i);
            if (i == row) using (GraphicsPath p = Round(r, Theme.S(10))) using (Brush b = new SolidBrush(Color.FromArgb(32, 35, 46))) g.FillPath(b, p);
            TextRenderer.DrawText(g, rows[i].Name, text, new Rectangle(r.X + Theme.S(10), r.Y, Theme.S(150), r.Height), Theme.Ink, f | TextFormatFlags.EndEllipsis);
            for (int c = 0; c < 3; c++)
            {
                string v = Value(rows[i], c);
                Cap(g, CellBounds(i, c), c == 2 ? KeyNames.ShowPad(v) : KeyNames.Show(v), c == 2, i == row && c == col || i == hotRow && c == hotCol, capture && i == row && c == col);
            }
        }
        // as teclas dos menus, que não mudam
        Rectangle s = new Rectangle(Theme.S(24), Theme.S(552), Theme.S(932), Theme.S(62));
        using (GraphicsPath p = Round(s, Theme.S(14))) using (Brush b = new SolidBrush(Color.FromArgb(20, 21, 28))) g.FillPath(b, p);
        using (GraphicsPath p = Round(s, Theme.S(14))) using (Pen pen = new Pen(Theme.Lit)) g.DrawPath(pen, p);
        TextRenderer.DrawText(g, Words.T("NOS MENUS (FIXAS)"), small, new Rectangle(s.X + Theme.S(18), s.Y, Theme.S(140), s.Height), Theme.Dim, f);
        float x = s.X + Theme.S(166);
        string[] fixedKeys = { "↑", "↓", "←", "→", "/", "W", "A", "S", "D", "=mover", "Enter", "=escolher", "Esc", "/", "Backspace", "=voltar" };
        foreach (string k in fixedKeys)
        {
            bool word = k.StartsWith("=") || k == "/"; string t = k.StartsWith("=") ? Words.T(k.Substring(1)) : k;
            int w = word ? TextRenderer.MeasureText(g, t, text, Size.Empty, f).Width + Theme.S(k == "/" ? 8 : 26) : t.Length == 1 ? Theme.S(34) : t.Length < 4 ? Theme.S(48) : t.Length < 6 ? Theme.S(64) : Theme.S(92);
            Rectangle r = new Rectangle((int)x, s.Y + Theme.S(13), w, Theme.S(36));
            if (word) TextRenderer.DrawText(g, t, text, new Rectangle(r.X + Theme.S(k == "/" ? 4 : 6), r.Y, r.Width, r.Height), Theme.Dim, f); else Cap(g, r, t, false, false, false);
            x += w + Theme.S(1);
        }
    }
}
