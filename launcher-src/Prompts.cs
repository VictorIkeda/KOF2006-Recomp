// Desenha os botões do jogo para o teclado e para o controle Xbox: um pequeno pacote de texturas por dispositivo, feito das texturas do
// próprio jogo (prompts\base, tiradas com F7) e das teclas do keys.ini. icones.txt diz onde fica cada botão.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

static class Prompts
{
    const int Z = 4;                    // ampliação das texturas
    const string Version = "5";         // muda quando o desenho muda, para refazer os pacotes

    class Spot { public string Style, Button; public float X, Y; }

    static readonly string[] Buttons = { "cross", "circle", "square", "triangle", "l1", "r1", "l2", "r2", "l3", "r3", "select", "dpad_up", "dpad_down", "dpad_left", "dpad_right" };
    static readonly string[] PadDefaults = { "a", "b", "x", "y", "leftshoulder", "rightshoulder", "axis:lefttrigger+", "axis:righttrigger+", "leftstick", "rightstick", "back", "", "", "", "" };
    static readonly string[] KeyDefaults = { "Space", "E", "Left Mouse", "Right Mouse", "Left Shift", "F", "Q", "R", "X", "C", "Tab", "Up", "Down", "Left", "Right" };

    // Refaz os pacotes quando as teclas mudaram. Devolve false quando faltam as texturas de base.
    public static string Language = "en";   // do painel do modo foto: en, pt ou es

    public static bool Build(string dir, IniFile keys)
    {
        string list = Path.Combine(dir, "icones.txt"), source = Path.Combine(dir, "base");
        if (!File.Exists(list) || !Directory.Exists(source)) return false;
        Dictionary<string, string> key = new Dictionary<string, string>(), pad = new Dictionary<string, string>();
        StringBuilder stamp = new StringBuilder(Version + "|" + Language + "|" + File.GetLastWriteTimeUtc(list).Ticks);
        for (int i = 0; i < Buttons.Length; i++)
        {
            string k = keys.Get(Buttons[i], KeyDefaults[i]).Split(',')[0].Trim(), p = keys.Get("pad_" + Buttons[i], PadDefaults[i]);
            key[Buttons[i]] = k; pad[Buttons[i]] = p;
            stamp.Append("|" + k + "|" + p);
        }
        string mark = Path.Combine(dir, "pronto.txt");
        if (File.Exists(mark) && File.ReadAllText(mark) == stamp.ToString()) return true;

        Dictionary<string, List<Spot>> spots = new Dictionary<string, List<Spot>>();
        foreach (string row in File.ReadAllLines(list))
        {
            string[] f = row.Split(' ');
            if (row.StartsWith("#") || f.Length != 5) continue;
            if (!spots.ContainsKey(f[0])) spots[f[0]] = new List<Spot>();
            Spot s = new Spot(); s.Style = f[1]; s.Button = f[2];
            s.X = float.Parse(f[3], CultureInfo.InvariantCulture); s.Y = float.Parse(f[4], CultureInfo.InvariantCulture);
            spots[f[0]].Add(s);
        }
        // Nos menus as teclas são fixas (Enter, Esc, setas); só as telas de configuração mostram as do jogador.
        Dictionary<string, string> menu = new Dictionary<string, string>(key);
        foreach (string way in new string[] { "up", "down", "left", "right" }) menu["dpad_" + way] = way;
        string extra = Path.Combine(dir, "ui");
        Dictionary<string, byte[]> basis = new Dictionary<string, byte[]>(), over = new Dictionary<string, byte[]>(), ready = new Dictionary<string, byte[]>();
        Unpack(Path.Combine(extra, "imagens_base.bin"), basis, over, ready);
        Unpack(Path.Combine(extra, "imagens_" + Language + ".bin"), basis, over, ready);   // as imagens com texto no idioma escolhido
        string photo = Path.Combine(Path.Combine(extra, "foto"), Language);   // o painel do modo foto, por aparelho
        foreach (string kind in new string[] { "keyboard", "xbox", "playstation" })
        {
            string target = Path.Combine(dir, kind);
            Directory.CreateDirectory(target);
            Dictionary<string, bool> made = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, List<Spot>> t in spots)
            {
                string file = Path.Combine(source, t.Key);
                byte[] image, words;
                if (!basis.TryGetValue(t.Key, out image)) { if (!File.Exists(file)) continue; image = File.ReadAllBytes(file); }
                over.TryGetValue(t.Key, out words);
                if (kind == "playstation" && words == null) continue;   // sem texto novo, o jogo já tem a dele
                Texture(image, words, Path.Combine(target, t.Key), t.Value, kind, kind == "keyboard" ? key : pad, menu);
                made[t.Key] = true;
            }
            foreach (KeyValuePair<string, byte[]> r in ready) { File.WriteAllBytes(Path.Combine(target, r.Key), r.Value); made[r.Key] = true; }
            string panel = Path.Combine(photo, kind);
            if (Directory.Exists(panel))
                foreach (string f in Directory.GetFiles(panel, "*.png")) { File.Copy(f, Path.Combine(target, Path.GetFileName(f)), true); made[Path.GetFileName(f)] = true; }
            foreach (string f in Directory.GetFiles(target, "*.png"))
                if (!made.ContainsKey(Path.GetFileName(f))) try { File.Delete(f); } catch (IOException) { }   // de outro idioma
        }
        File.WriteAllText(mark, stamp.ToString());
        return true;
    }

    // Um pacote de imagens: "KIMG", quantas, e de cada uma o tipo (0 base, 1 letras em 4x, 2 pronta), o nome e o PNG
    static void Unpack(string file, Dictionary<string, byte[]> basis, Dictionary<string, byte[]> over, Dictionary<string, byte[]> ready)
    {
        if (!File.Exists(file)) return;
        using (BinaryReader r = new BinaryReader(File.OpenRead(file)))
        {
            if (r.ReadInt32() != 0x474D494B) return;
            for (int n = r.ReadInt32(); n > 0; n--)
            {
                int kind = r.ReadByte(); string name = Encoding.ASCII.GetString(r.ReadBytes(r.ReadByte())); byte[] data = r.ReadBytes(r.ReadInt32());
                (kind == 0 ? basis : kind == 1 ? over : ready)[name] = data;
            }
        }
    }

    static int[] Pixels(Bitmap b)
    {
        int[] p = new int[b.Width * b.Height];
        BitmapData d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        for (int y = 0; y < b.Height; y++) Marshal.Copy(new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), p, y * b.Width, b.Width);
        b.UnlockBits(d);
        return p;
    }

    static void Texture(byte[] from, byte[] words, string to, List<Spot> spots, string kind, Dictionary<string, string> names, Dictionary<string, string> menu)
    {
        bool keyboard = kind == "keyboard";
        int w, h; int[] src;
        using (Bitmap b = new Bitmap(new MemoryStream(from))) { w = b.Width; h = b.Height; src = Pixels(b); }
        using (Bitmap layer = new Bitmap(w * Z, h * Z, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(layer))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                if (words != null) using (Bitmap b = new Bitmap(new MemoryStream(words))) g.DrawImage(b, new Rectangle(0, 0, w * Z, h * Z), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel);
                int[] clean = (int[])src.Clone();
                foreach (Spot s in spots)
                {
                    bool dpad = s.Button.StartsWith("dpad"), pair = s.Style == "menu" && s.Button.Length > 2 && !dpad && s.Button != "select";
                    if (kind == "playstation" || (s.Style == "tecla" && !keyboard)) continue;
                    if (dpad && !keyboard) continue;   // o direcional do jogo já serve para os controles
                    if (s.Style == "plaqueta") { Plate(g, Short(keyboard ? names[s.Button] : names[s.Button] == "back" ? "View" : names[s.Button]), s.X, s.Y); continue; }
                    if (s.Style != "tecla") Clear(clean, src, w, h, s, dpad);
                    if (keyboard && pair) continue;   // o par de botões vira uma tecla só, do estilo "tecla"
                    g.ResetTransform(); g.ScaleTransform(Z, Z); g.TranslateTransform(s.X, s.Y);
                    if (s.Style == "tecla") Key(g, s.Button == "ok" ? "menu enter" : "escape", s.Button == "ok" ? 38 : 32, 19, Color.FromArgb(236, 238, 242), Color.FromArgb(24, 26, 32));
                    else if (dpad) Arrows(g, s.Button.Substring(5), s.Style == "barra", menu);
                    else if (s.Style == "glow") Glow(g, s.Button, names[s.Button], keyboard, to);
                    else if (keyboard) Key(g, names[s.Button], s.Button.Length == 2 ? 25 : s.Style == "config" ? 21 : 19, s.Style == "config" ? 20 : 19, Color.FromArgb(236, 238, 242), Color.FromArgb(24, 26, 32));
                    else Pad(g, names[s.Button], s.Style == "config" ? 21 : 19.5f, Color.Empty);
                }
                src = clean;
            }
            int[] top = Pixels(layer), result = new int[top.Length];
            int W = w * Z, H = h * Z;
            for (int y = 0; y < H; y++)
            {
                float fy = Math.Max(0, Math.Min(h - 1, (y + 0.5f) / Z - 0.5f)); int y0 = (int)fy, y1 = Math.Min(h - 1, y0 + 1); float ty = fy - y0;
                for (int x = 0; x < W; x++)
                {
                    float fx = Math.Max(0, Math.Min(w - 1, (x + 0.5f) / Z - 0.5f)); int x0 = (int)fx, x1 = Math.Min(w - 1, x0 + 1); float tx = fx - x0;
                    int p = src[y0 * w + x0], q = src[y0 * w + x1], r = src[y1 * w + x0], s = src[y1 * w + x1], t = top[y * W + x];
                    float a = (t >> 24 & 255) / 255f;
                    float below = Mix(p, q, r, s, 24, tx, ty), under = below * (1 - a), over = 128 * a, sum = under + over;
                    int o = (int)(sum + 0.5f) << 24;   // no PS2 128 é opaco
                    for (int c = 0; c < 24; c += 8)
                    {
                        float v = Mix(p, q, r, s, c, tx, ty);
                        if (a > 0 && sum > 0) v = (v * under + (t >> c & 255) * over) / sum;
                        o |= Math.Max(0, Math.Min(255, (int)(v + 0.5f))) << c;
                    }
                    result[y * W + x] = o;
                }
            }
            using (Bitmap done = new Bitmap(W, H, PixelFormat.Format32bppArgb))
            {
                BitmapData d = done.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                for (int y = 0; y < H; y++) Marshal.Copy(result, y * W, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), W);
                done.UnlockBits(d);
                done.Save(to, ImageFormat.Png);
            }
        }
    }

    static float Mix(int p, int q, int r, int s, int shift, float tx, float ty)
    {
        float a = (p >> shift & 255) * (1 - tx) + (q >> shift & 255) * tx, b = (r >> shift & 255) * (1 - tx) + (s >> shift & 255) * tx;
        return a * (1 - ty) + b * ty;
    }

    // Apaga o botão original: transparente nos textos soltos, a cor da barra vermelha onde há barra, preto no brilho da seleção.
    static void Clear(int[] to, int[] from, int w, int h, Spot s, bool dpad)
    {
        float rx = dpad ? (s.Style == "barra" ? 13.6f : 15.6f) : s.Style == "glow" ? (s.Button.Length == 2 ? 20 : 15) : s.Button.Length == 2 ? 15 : s.Style == "config" ? 12 : 10;
        float ry = dpad ? (s.Style == "barra" ? 8.5f : 12.5f) : s.Style == "glow" ? 15 : s.Style == "config" ? 13 : 11.5f;
        int band = Bar(from, w, h, s);
        for (int y = (int)Math.Floor(s.Y - ry); y < s.Y + ry; y++)
            for (int x = (int)Math.Floor(s.X - rx + 0.5f) - (dpad || s.Style == "glow" ? 0 : 2); x < s.X + rx - 0.5f; x++)
                if (x >= 0 && y >= 0 && x < w && y < h)
                    to[y * w + x] = s.Style == "glow" ? unchecked((int)0x80000000) : band >= 0 ? from[(band + y % 32) * w + 250] : 0;
    }

    // A faixa de 32 linhas com a barra vermelha lisa na coluna 250, ou -1 quando a textura não tem barra.
    static int Bar(int[] p, int w, int h, Spot s)
    {
        if (w < 256) return -1;
        foreach (int band in new int[] { 64, 96, 0, 128, 32 })
        {
            if (band + 32 > h) continue;
            int c = p[(band + 26) * w + 250];
            if ((c >> 24 & 255) == 128 && (c >> 16 & 255) > 60 && (c >> 16 & 255) < 90 && (c >> 8 & 255) < 25 && Math.Abs((p[(band + 15) * w + 250] >> 16 & 255) - 60) < 8) return band;
        }
        return -1;
    }

    static GraphicsPath Round(float x, float y, float w, float h, float r)
    {
        GraphicsPath p = new GraphicsPath(); r *= 2;
        p.AddArc(x, y, r, r, 180, 90); p.AddArc(x + w - r, y, r, r, 270, 90); p.AddArc(x + w - r, y + h - r, r, r, 0, 90); p.AddArc(x, y + h - r, r, r, 90, 90);
        p.CloseFigure(); return p;
    }

    // Texto centrado em (cx, cy) que cabe em w x h, pela forma das letras e não pela caixa da fonte
    static void Text(Graphics g, string s, float cx, float cy, float w, float h, Color c)
    {
        using (GraphicsPath p = new GraphicsPath())
        using (FontFamily f = new FontFamily("Arial"))
        {
            p.AddString(s, f, (int)FontStyle.Bold, 100, new PointF(0, 0), StringFormat.GenericTypographic);
            RectangleF b = p.GetBounds();
            if (b.Width <= 0 || b.Height <= 0) return;
            float k = Math.Min(h / 72f, w / b.Width);   // 72: altura das maiúsculas em 100
            using (Matrix m = new Matrix(k, 0, 0, k, cx - (b.X + b.Width / 2) * k, cy - (b.Y + b.Height / 2) * k)) p.Transform(m);
            using (Brush brush = new SolidBrush(c)) g.FillPath(brush, p);
        }
    }

    // A plaqueta "SELECT" da pausa: a mesma chapa, com o nome da tecla
    static void Plate(Graphics g, string name, float x, float y)
    {
        g.ResetTransform(); g.ScaleTransform(Z, Z); g.TranslateTransform(x, y);
        RectangleF r = new RectangleF(-25.5f, -8f, 51, 16);
        using (Brush b = new SolidBrush(Color.FromArgb(40, 40, 42))) g.FillRectangle(b, r);
        r.Inflate(-1, -1);
        using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), Color.FromArgb(196, 196, 198), Color.FromArgb(150, 148, 146), 90f)) g.FillRectangle(b, r);
        name = name.ToUpperInvariant();
        Text(g, name, 0, 0, 45, 9.5f, Color.FromArgb(34, 34, 36));
    }

    // A tecla com o que está escrito nela
    static void Key(Graphics g, string name, float w, float h, Color face, Color ink)
    {
        if (name.Contains("mouse") || name.StartsWith("wheel")) { Mouse(g, name, h, face, ink); return; }
        using (GraphicsPath p = Round(-w / 2, -h / 2, w, h, h * 0.2f)) using (Brush b = new SolidBrush(Color.FromArgb(12, 13, 17))) g.FillPath(b, p);
        using (GraphicsPath p = Round(-w / 2 + 1, -h / 2 + 1, w - 2, h - 2, h * 0.16f)) using (Brush b = new SolidBrush(Blend(face, 0.62f))) g.FillPath(b, p);
        using (GraphicsPath p = Round(-w / 2 + 1, -h / 2 + 1, w - 2, h - 4, h * 0.16f)) using (Brush b = new SolidBrush(face)) g.FillPath(b, p);
        Legend(g, name, 0, -1, w - 5, h - 9, ink);
    }

    static Color Blend(Color c, float k) { return Color.FromArgb((int)(c.R * k), (int)(c.G * k), (int)(c.B * k)); }

    static void Legend(Graphics g, string name, float x, float y, float w, float h, Color c)
    {
        float u = Math.Min(w, h) / 2;
        using (Pen pen = new Pen(c, Math.Max(0.8f, u * 0.32f)))
        using (Brush b = new SolidBrush(c))
        {
            pen.LineJoin = LineJoin.Round;
            switch (name)
            {
                case "up": Arrow(g, b, x, y, u, 0); return;
                case "right": Arrow(g, b, x, y, u, 90); return;
                case "down": Arrow(g, b, x, y, u, 180); return;
                case "left": Arrow(g, b, x, y, u, 270); return;
                case "space": g.DrawLines(pen, new PointF[] { new PointF(x - w * 0.42f, y), new PointF(x - w * 0.42f, y + u * 0.7f), new PointF(x + w * 0.42f, y + u * 0.7f), new PointF(x + w * 0.42f, y) }); return;
                case "enter": case "return": case "keypad enter":
                    g.DrawLines(pen, new PointF[] { new PointF(x + u, y - u * 0.9f), new PointF(x + u, y + u * 0.25f), new PointF(x - u * 0.5f, y + u * 0.25f) });
                    g.FillPolygon(b, new PointF[] { new PointF(x - u * 1.25f, y + u * 0.25f), new PointF(x - u * 0.35f, y - u * 0.45f), new PointF(x - u * 0.35f, y + u * 0.95f) }); return;
                case "left shift": case "right shift": case "shift":
                    g.DrawPolygon(pen, new PointF[] { new PointF(x, y - u), new PointF(x + u, y), new PointF(x + u * 0.45f, y), new PointF(x + u * 0.45f, y + u), new PointF(x - u * 0.45f, y + u), new PointF(x - u * 0.45f, y), new PointF(x - u, y) }); return;
            }
        }
        Text(g, Short(name), x, y, w, h, c);
    }

    static string Short(string n)
    {
        string[] a = { "left ctrl", "Ctrl", "right ctrl", "Ctrl", "left alt", "Alt", "right alt", "Alt", "escape", "Esc", "backspace", "Bksp", "capslock", "Caps", "delete", "Del", "insert", "Ins",
                       "pageup", "PgUp", "pagedown", "PgDn", "comma", ",", "period", ".", "semicolon", ";", "minus", "-", "plus", "=", "none", "-", "menu enter", "Enter" };
        for (int i = 0; i < a.Length; i += 2) if (n == a[i]) return a[i + 1];
        if (n.StartsWith("keypad ")) return "N" + n.Substring(7).ToUpperInvariant();
        return n.Length <= 1 ? n.ToUpperInvariant() : char.ToUpperInvariant(n[0]) + n.Substring(1);
    }

    static void Arrow(Graphics g, Brush b, float x, float y, float u, float turn)
    {
        GraphicsState s = g.Save();
        g.TranslateTransform(x, y); g.RotateTransform(turn);
        g.FillPolygon(b, new PointF[] { new PointF(0, -u), new PointF(u * 0.95f, u * 0.75f), new PointF(-u * 0.95f, u * 0.75f) });
        g.Restore(s);
    }

    static void Mouse(Graphics g, string name, float h, Color face, Color ink)
    {
        float w = h * 0.72f, x = -w / 2, y = -h / 2;
        Color hot = Color.FromArgb(232, 62, 48);
        using (GraphicsPath p = Round(x, y, w, h, w * 0.46f)) using (Brush b = new SolidBrush(Color.FromArgb(12, 13, 17))) g.FillPath(b, p);
        using (GraphicsPath p = Round(x + 1, y + 1, w - 2, h - 2, w * 0.40f))
        {
            using (Brush b = new SolidBrush(face)) g.FillPath(b, p);
            Region old = g.Clip; g.SetClip(p, CombineMode.Intersect);
            using (Brush b = new SolidBrush(hot))
            {
                if (name.StartsWith("left")) g.FillRectangle(b, x, y, w / 2, h * 0.46f);
                else if (name.StartsWith("right")) g.FillRectangle(b, 0, y, w / 2, h * 0.46f);
            }
            using (Pen pen = new Pen(ink, 1f)) { g.DrawLine(pen, x, y + h * 0.46f, x + w, y + h * 0.46f); g.DrawLine(pen, 0, y, 0, y + h * 0.46f); }
            g.Clip = old;
        }
        bool wheel = name.StartsWith("middle") || name.StartsWith("wheel");
        using (GraphicsPath p = Round(-1.6f, y + h * 0.14f, 3.2f, h * 0.24f, 1.5f)) using (Brush b = new SolidBrush(wheel ? hot : ink)) g.FillPath(b, p);
        if (name.EndsWith("x1") || name.EndsWith("x2")) Text(g, name.Substring(name.Length - 1), 0, h * 0.2f, w * 0.5f, h * 0.3f, ink);
    }

    // As quatro teclas de direção no lugar do direcional; as que a tela usa ficam acesas
    static void Arrows(Graphics g, string which, bool small, Dictionary<string, string> names)
    {
        float k = small ? 8.2f : 9.8f, kh = small ? 7.8f : 10.6f;
        string[] n = { "up", "left", "down", "right" };
        float[] x = { 0, -k, 0, k }, y = { -kh / 2, kh / 2, kh / 2, kh / 2 };
        for (int i = 0; i < 4; i++)
        {
            bool on = which == "all" || (which == "ud") == (i % 2 == 0);
            using (GraphicsPath p = Round(x[i] - k / 2, y[i] - kh / 2, k, kh, 1.8f)) using (Brush b = new SolidBrush(Color.FromArgb(12, 13, 17))) g.FillPath(b, p);
            using (GraphicsPath p = Round(x[i] - k / 2 + 0.7f, y[i] - kh / 2 + 0.7f, k - 1.4f, kh - 1.4f, 1.3f))
            using (Brush b = new SolidBrush(on ? Color.FromArgb(236, 238, 242) : Color.FromArgb(62, 65, 74))) g.FillPath(b, p);
            Legend(g, names["dpad_" + n[i]], x[i], y[i], k - 3.4f, kh - 4f, on ? Color.FromArgb(24, 26, 32) : Color.FromArgb(130, 134, 145));
        }
    }

    // Botões do controle: letra colorida no disco escuro; ombros e gatilhos numa plaqueta. tint: só o contorno, para o brilho
    static void Pad(Graphics g, string name, float size, Color tint)
    {
        string text; Color c = Color.FromArgb(236, 238, 242); bool face = true;
        switch (name)
        {
            case "a": text = "A"; c = Color.FromArgb(106, 200, 60); break;
            case "b": text = "B"; c = Color.FromArgb(240, 70, 58); break;
            case "x": text = "X"; c = Color.FromArgb(62, 150, 240); break;
            case "y": text = "Y"; c = Color.FromArgb(250, 190, 40); break;
            case "leftshoulder": text = "LB"; face = false; break;
            case "rightshoulder": text = "RB"; face = false; break;
            case "axis:lefttrigger+": text = "LT"; face = false; break;
            case "axis:righttrigger+": text = "RT"; face = false; break;
            case "leftstick": text = "LS"; face = false; break;
            case "rightstick": text = "RS"; face = false; break;
            case "back": text = "Bk"; face = false; break;
            case "start": text = "St"; face = false; break;
            case "none": text = "-"; face = false; break;
            default: text = Short(name.Replace("axis:", "").Replace("dp", "D-")); face = false; break;
        }
        float w = face ? size : size > 20 ? 26 : size, h = face ? size : 19;
        if (!tint.IsEmpty)
        {
            using (Pen pen = new Pen(tint, 1.6f)) if (face) g.DrawEllipse(pen, -w / 2 + 1, -h / 2 + 1, w - 2, h - 2); else using (GraphicsPath p = Round(-w / 2 + 1, -h / 2 + 1, w - 2, h - 2, 4)) g.DrawPath(pen, p);
            Text(g, text, 0, 0, w - 8, h * 0.52f, tint); return;
        }
        RectangleF box = new RectangleF(-w / 2, -h / 2, w, h);
        using (GraphicsPath p = face ? new GraphicsPath() : Round(box.X, box.Y, w, h, 4.5f))
        {
            if (face) p.AddEllipse(box);
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(box.X, box.Y - 1, w, h + 2), Color.FromArgb(150, 152, 158), Color.FromArgb(20, 20, 24), 90f)) g.FillPath(b, p);
        }
        using (GraphicsPath p = face ? new GraphicsPath() : Round(box.X + 1.2f, box.Y + 1.2f, w - 2.4f, h - 2.4f, 3.6f))
        {
            if (face) p.AddEllipse(box.X + 1.2f, box.Y + 1.2f, w - 2.4f, h - 2.4f);
            using (Brush b = new SolidBrush(Color.FromArgb(14, 15, 19))) g.FillPath(b, p);
        }
        Text(g, text, 0, 0, w - 6, h * 0.56f, c);
    }

    // O brilho sobre o botão selecionado: contorno branco com halo na cor da textura
    static void Glow(Graphics g, string button, string name, bool keyboard, string file)
    {
        Color halo = Path.GetFileName(file).StartsWith("7352") ? Color.FromArgb(200, 84, 0) : Color.FromArgb(0, 94, 200);
        bool wide = button.Length == 2;
        float w = wide ? 25 : keyboard ? 21 : 21, h = 20;
        bool round = !keyboard && !wide;
        for (int i = 6; i >= 1; i--)
            using (Pen pen = new Pen(Color.FromArgb(46, halo), i * 1.7f))
            using (GraphicsPath p = Round(-w / 2 + 1, -h / 2 + 1, w - 2, h - 2, round ? h / 2 - 1.01f : 3.6f)) g.DrawPath(pen, p);
        Color white = Color.FromArgb(253, 253, 253);
        if (!keyboard) { Pad(g, name, 21, white); return; }
        using (Pen pen = new Pen(white, 1.6f)) using (GraphicsPath p = Round(-w / 2 + 1, -h / 2 + 1, w - 2, h - 2, 3.6f)) g.DrawPath(pen, p);
        if (name.Contains("mouse") || name.StartsWith("wheel")) Text(g, name.StartsWith("left") ? "LMB" : name.StartsWith("right") ? "RMB" : "MB", 0, 0, w - 6, h * 0.4f, white);
        else Legend(g, name, 0, 0, w - 7, h - 10, white);
    }
}
