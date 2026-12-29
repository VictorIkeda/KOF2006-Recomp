// O visual do launcher: a imagem de fundo, os botões e as páginas de vidro desenhados por cima dela.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class Theme
{
    public static float F = 1f;
    public static int S(double v) { return (int)Math.Round(v * F); }
    public static Rectangle R(double x, double y, double w, double h) { return new Rectangle(S(x), S(y), S(w), S(h)); }
    public static readonly Color Back = Color.FromArgb(12, 14, 24), Panel = Color.FromArgb(22, 26, 40), Lit = Color.FromArgb(44, 50, 74),
        Ink = Color.FromArgb(240, 242, 248), Dim = Color.FromArgb(172, 178, 196), Off = Color.FromArgb(110, 116, 136), Accent = Color.FromArgb(236, 48, 44), Gold = Color.FromArgb(255, 214, 140);
    public static Font Font(double px, bool bold) { return new Font(bold ? "Segoe UI Semibold" : "Segoe UI", (float)(px * F), bold && !Semi ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel); }
    static readonly bool Semi = Has("Segoe UI Semibold");
    static bool Has(string name) { using (Font f = new Font(name, 10)) return f.Name == name; }

    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int what, ref int value, int size);
    // Barra de título escura (Windows 10 e 11).
    public static void DarkTitle(Form f)
    {
        f.HandleCreated += delegate { try { int on = 1, color = 0x1E1614; DwmSetWindowAttribute(f.Handle, 20, ref on, 4); DwmSetWindowAttribute(f.Handle, 35, ref color, 4); } catch { } };
    }

    public static GraphicsPath Round(RectangleF r, float d)
    {
        GraphicsPath p = new GraphicsPath(); d = Math.Min(d, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
        return p;
    }

    // Um vidro escuro com a borda clara.
    public static void Glass(Graphics g, Rectangle r, int radius, int alpha)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF q = new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1, r.Height - 1);
        using (GraphicsPath p = Round(q, S(radius) * 2))
        {
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(r.X, r.Y - 1, r.Width, r.Height + 2), Color.FromArgb(alpha, 22, 30, 50), Color.FromArgb(alpha, 12, 16, 30), 90f)) g.FillPath(b, p);
            using (Pen pen = new Pen(Color.FromArgb(120, 150, 164, 196), Math.Max(1f, 1.2f * F))) g.DrawPath(pen, p);
        }
    }
}

// As duas pinturas prontas do tamanho da janela: com o menu, e com a página aberta.
static class Scene
{
    public const int W = 1188, H = 788;
    public static readonly Rectangle Page = new Rectangle(604, 84, 560, 500);
    public static Bitmap Home, Open;

    public static void Paint(Size size, Rectangle bar)
    {
        if (Home != null) { Home.Dispose(); Open.Dispose(); }
        Home = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(Home))
        {
            g.Clear(Theme.Back); g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("fundo.png"))
                if (s != null) using (Image art = Image.FromStream(s)) using (ImageAttributes a = new ImageAttributes())
                {
                    a.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(art, new Rectangle(0, 0, size.Width, size.Height), 0, 0, art.Width, art.Height, GraphicsUnit.Pixel, a);
                }
            g.PixelOffsetMode = PixelOffsetMode.Default;
            if (bar.Width > 0) Theme.Glass(g, bar, 8, 176);
            using (Font f = Theme.Font(17, true)) Text(g, "v" + Kit.Version, f, Theme.R(356, 618, 140, 26), Theme.Gold, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
        Open = new Bitmap(Home);
        using (Graphics g = Graphics.FromImage(Open)) Theme.Glass(g, Theme.R(Page.X, Page.Y, Page.Width, Page.Height), 12, 228);
    }

    static bool OnPage(Control c) { for (; c != null; c = c.Parent) if (c is Page) return true; return false; }

    // O pedaço da pintura que fica atrás de um controle.
    public static void Behind(Graphics g, Control c)
    {
        Bitmap b = OnPage(c) ? Open : Home; int x = 0, y = 0; Control p = c;
        for (; p != null && !(p is LauncherForm || p is SetupForm); p = p.Parent) { x += p.Left; y += p.Top; }
        if (p == null || b == null) { g.Clear(c.Parent == null ? Theme.Back : c.Parent.BackColor); return; }
        g.DrawImage(b, new Rectangle(0, 0, c.Width, c.Height), x, y, c.Width, c.Height, GraphicsUnit.Pixel);
    }

    public static void Text(Graphics g, string s, Font f, Rectangle r, Color c, TextFormatFlags how)
    {
        r.Offset(1, 1); TextRenderer.DrawText(g, s, f, r, Color.FromArgb(4, 5, 12), how); r.Offset(-1, -1); TextRenderer.DrawText(g, s, f, r, c, how);
    }
}

static class Icons
{
    public static void Draw(Graphics g, string what, float x, float y, float size, Color c)
    {
        GraphicsState keep = g.Save(); g.SmoothingMode = SmoothingMode.AntiAlias; g.TranslateTransform(x, y); g.ScaleTransform(size / 20f, size / 20f);
        using (SolidBrush b = new SolidBrush(c)) using (Pen p = new Pen(c, 1.9f))
        {
            p.StartCap = p.EndCap = LineCap.Round;
            if (what == "gear")
                using (GraphicsPath q = new GraphicsPath())
                {
                    List<PointF> t = new List<PointF>();
                    for (int i = 0; i < 8; i++) foreach (float[] k in new float[][] { new float[] { -14, 7f }, new float[] { -9, 9.6f }, new float[] { 9, 9.6f }, new float[] { 14, 7f } })
                        { double a = (i * 45 + k[0]) * Math.PI / 180; t.Add(new PointF(10 + (float)Math.Cos(a) * k[1], 10 + (float)Math.Sin(a) * k[1])); }
                    q.FillMode = FillMode.Alternate; q.AddPolygon(t.ToArray()); q.AddEllipse(6.8f, 6.8f, 6.4f, 6.4f); g.FillPath(b, q);
                }
            else if (what == "sliders")
                for (int i = 0; i < 3; i++) { float l = 4 + i * 6, k = i == 1 ? 7 : i == 0 ? 13 : 12; g.DrawLine(p, 1.5f, l, k - 2.6f, l); g.DrawLine(p, k + 2.6f, l, 18.5f, l); g.DrawLine(p, k, l - 2.2f, k, l + 2.2f); }
            else if (what == "phones")
            {
                g.DrawArc(p, 2.4f, 2.2f, 15.2f, 16f, 180, 180); g.DrawLine(p, 2.4f, 10, 2.4f, 14); g.DrawLine(p, 17.6f, 10, 17.6f, 14);
                using (GraphicsPath q = Theme.Round(new RectangleF(1.6f, 11, 4.8f, 7.4f), 3)) g.FillPath(b, q); using (GraphicsPath q = Theme.Round(new RectangleF(13.6f, 11, 4.8f, 7.4f), 3)) g.FillPath(b, q);
            }
            else if (what == "spark") { Star(g, b, 11.6f, 11.4f, 8.2f); Star(g, b, 4.2f, 5f, 4.2f); Star(g, b, 9.4f, 2.2f, 2.2f); }
            else if (what == "globe")
            {
                p.Width = 1.4f; g.DrawEllipse(p, 1.6f, 1.6f, 16.8f, 16.8f); g.DrawEllipse(p, 6.2f, 1.6f, 7.6f, 16.8f); g.DrawLine(p, 1.8f, 10, 18.2f, 10); g.DrawLine(p, 3.2f, 5.8f, 16.8f, 5.8f); g.DrawLine(p, 3.2f, 14.2f, 16.8f, 14.2f);
            }
            else if (what == "play") g.FillPolygon(b, new PointF[] { new PointF(3, 0.5f), new PointF(19, 10), new PointF(3, 19.5f) });
            else if (what == "down") g.FillPolygon(b, new PointF[] { new PointF(3, 6), new PointF(17, 6), new PointF(10, 15) });
            else if (what == "close") { g.DrawLine(p, 4, 4, 16, 16); g.DrawLine(p, 16, 4, 4, 16); }
        }
        g.Restore(keep);
    }
    static void Star(Graphics g, Brush b, float x, float y, float r)
    {
        PointF[] t = new PointF[8];
        for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4 - Math.PI / 2; float k = i % 2 == 0 ? r : r * 0.3f; t[i] = new PointF(x + (float)Math.Cos(a) * k, y + (float)Math.Sin(a) * k); }
        g.FillPolygon(b, t);
    }
}

// A base dos botões: guarda se o mouse está em cima ou apertando.
class ArtButton : Button
{
    protected bool Hot, Down;
    public ArtButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Opaque, true);
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand; UseVisualStyleBackColor = false;
    }
    protected override void OnMouseEnter(EventArgs e) { Hot = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { Hot = Down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { Down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { Down = false; Invalidate(); base.OnMouseUp(e); }
    protected const TextFormatFlags Middle = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
}

class FlatButton : ArtButton
{
    readonly bool primary;
    public bool On = false;   // a opção escolhida entre várias
    public FlatButton(string text, double px, bool primary) { this.primary = primary; Text = Words.T(text); Font = Theme.Font(px, primary); }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; Scene.Behind(g, this); g.SmoothingMode = SmoothingMode.AntiAlias;
        Color top = primary ? Color.FromArgb(Hot ? 246 : 222, 40, 44) : On ? Color.FromArgb(120, 26, 34) : Hot ? Color.FromArgb(58, 66, 96) : Color.FromArgb(34, 40, 60);
        if (!Enabled) top = Color.FromArgb(38, 41, 54);
        if (Down) top = ControlPaint.Dark(top, 0.05f);
        using (GraphicsPath p = Theme.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Theme.S(12)))
        {
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, -1, Width, Height + 2), top, Color.FromArgb(top.R * 3 / 4, top.G * 3 / 4, top.B * 3 / 4), 90f)) g.FillPath(b, p);
            using (Pen pen = new Pen(primary ? Color.FromArgb(255, 116, 104) : On || Focused ? Theme.Accent : Color.FromArgb(82, 92, 124), Math.Max(1f, Theme.F))) g.DrawPath(pen, p);
        }
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? Color.White : Theme.Off, Middle);
    }
}

// SETTINGS, GRAPHICS... na barra de cima.
class NavButton : ArtButton
{
    readonly string icon; public bool On, First;
    public NavButton(string icon, string text) { this.icon = icon; Text = Words.T(text); Font = Theme.Font(14.5, true); }
    public int Wanted { get { return TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width + Theme.S(60); } }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; Scene.Behind(g, this); g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Hot || On || Focused && ShowFocusCues) using (GraphicsPath p = Theme.Round(new RectangleF(Theme.S(4), Theme.S(4), Width - Theme.S(8), Height - Theme.S(8)), Theme.S(10))) using (Brush b = new SolidBrush(Color.FromArgb(On ? 70 : 38, On ? 255 : 210, On ? 90 : 220, On ? 80 : 255))) g.FillPath(b, p);
        if (!First) using (Pen p = new Pen(Color.FromArgb(70, 200, 210, 235))) g.DrawLine(p, 0, Theme.S(11), 0, Height - Theme.S(11));
        Icons.Draw(g, icon, Theme.S(17), (Height - Theme.S(18)) / 2f, Theme.S(18), Color.White);
        Scene.Text(g, Text, Font, new Rectangle(Theme.S(43), 0, Width - Theme.S(43), Height), Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}

// O botão grande: a arte é a da própria imagem; só o texto e o brilho são desenhados.
class PlayButton : ArtButton
{
    public bool Arrow = true;
    public PlayButton() { Font = Theme.Font(25, true); }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        float k = Down ? 0.86f : Hot || Focused && ShowFocusCues ? 1.16f : 1f, s = Enabled ? 1f : 0.22f;
        const float r = 0.3f, v = 0.59f, a = 0.11f; float i = 1 - s;
        ColorMatrix m = new ColorMatrix(new float[][] { new float[] { (r * i + s) * k, r * i * k, r * i * k, 0, 0 }, new float[] { v * i * k, (v * i + s) * k, v * i * k, 0, 0 }, new float[] { a * i * k, a * i * k, (a * i + s) * k, 0, 0 }, new float[] { 0, 0, 0, 1, 0 }, new float[] { Hot && !Down ? 0.03f : 0, Hot && !Down ? 0.02f : 0, 0, 0, 1 } });
        Scene.Behind(g, this);
        using (ImageAttributes t = new ImageAttributes()) { t.SetColorMatrix(m); g.DrawImage(Scene.Home, new Rectangle(0, 0, Width, Height), Left, Top, Width, Height, GraphicsUnit.Pixel, t); }
        int wide = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width, mark = Arrow ? Theme.S(36) : 0, x = (Width - wide - mark) / 2;
        Scene.Text(g, Text, Font, new Rectangle(x, -Theme.S(1), wide + Theme.S(8), Height), Enabled ? Color.White : Color.FromArgb(210, 212, 220), TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        if (Arrow) Icons.Draw(g, "play", x + wide + Theme.S(14), (Height - Theme.S(23)) / 2f, Theme.S(23), Color.White);
    }
}

class LanguageButton : ArtButton
{
    public LanguageButton() { Font = Theme.Font(15, true); }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; Scene.Behind(g, this);
        Theme.Glass(g, new Rectangle(0, 0, Width, Height), 8, Hot || Focused ? 225 : 165);
        Icons.Draw(g, "globe", Theme.S(16), (Height - Theme.S(19)) / 2f, Theme.S(19), Color.White);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(Theme.S(36), 0, Width - Theme.S(62), Height), Color.White, Middle);
        Icons.Draw(g, "down", Width - Theme.S(28), (Height - Theme.S(13)) / 2f, Theme.S(13), Color.White);
    }
}

class CloseButton : ArtButton
{
    protected override void OnPaint(PaintEventArgs e)
    {
        Scene.Behind(e.Graphics, this);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        if (Hot) using (GraphicsPath p = Theme.Round(new RectangleF(0, 0, Width - 1, Height - 1), Theme.S(10))) using (Brush b = new SolidBrush(Theme.Accent)) e.Graphics.FillPath(b, p);
        Icons.Draw(e.Graphics, "close", (Width - Theme.S(17)) / 2f, (Height - Theme.S(17)) / 2f, Theme.S(17), Color.White);
    }
}

// Texto simples sobre a pintura.
class ArtLabel : Control
{
    public bool Low, Shadow; public Color Color = Theme.Dim;
    public ArtLabel() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Opaque, true); SetStyle(ControlStyles.Selectable, false); TabStop = false; }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        Scene.Behind(e.Graphics, this);
        TextFormatFlags f = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | (Low ? TextFormatFlags.Bottom : TextFormatFlags.Top);
        if (Shadow) Scene.Text(e.Graphics, Text, Font, ClientRectangle, Color, f); else TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Color, f);
    }
}

class ProgressLine : Control
{
    double part;
    public ProgressLine() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Opaque, true); }
    public double Part { set { part = Math.Max(0, Math.Min(1, value)); Invalidate(); } }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; Scene.Behind(g, this); g.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath p = Theme.Round(new RectangleF(0, 0, Width - 1, Height - 1), Height)) using (Brush b = new SolidBrush(Color.FromArgb(44, 50, 74))) g.FillPath(b, p);
        int w = (int)((Width - 1) * part); if (w < 2) return;
        using (GraphicsPath p = Theme.Round(new RectangleF(0, 0, Math.Max(w, Height), Height - 1), Height)) using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), Color.FromArgb(214, 30, 40), Color.FromArgb(255, 150, 60), 0f)) g.FillPath(b, p);
    }
}

// Uma página aberta sobre a imagem: título, X e o conteúdo.
class Page : Panel
{
    readonly string title; readonly Font big = Theme.Font(20, true);
    public Page(string title)
    {
        this.title = Words.T(title); SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Opaque, true);
        Bounds = Theme.R(Scene.Page.X, Scene.Page.Y, Scene.Page.Width, Scene.Page.Height); Visible = false;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; Scene.Behind(g, this);
        using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(Theme.S(22), 0, Theme.S(516), 4), Theme.Accent, Color.FromArgb(0, Theme.Accent), 0f)) g.FillRectangle(b, Theme.S(22), Theme.S(52), Theme.S(514), Theme.S(2));
        TextRenderer.DrawText(g, title, big, new Rectangle(Theme.S(22), Theme.S(12), Theme.S(470), Theme.S(36)), Theme.Gold, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
    }
}

// Linha de opção de jogo: nome à esquerda, "◄ valor ►" à direita. Mouse, roda ou setas do teclado.
class Selector : Control
{
    public string Label, Hint, Fixed;       // Fixed: texto mostrado quando a opção não se aplica
    public string[] Keys_, Names;
    int index;
    public event EventHandler Changed;
    readonly Font font = Theme.Font(15, false), bold = Theme.Font(15, true);

    public Selector(string label, string hint, string[] keys, string[] names)
    {
        Label = Words.T(label); Hint = Words.T(hint); Keys_ = keys; Names = Array.ConvertAll<string, string>(names, Words.T);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.Opaque, true);
        TabStop = true;
        AccessibleName = Label;
        AccessibleRole = AccessibleRole.ComboBox;
    }
    public string Value
    {
        get { return Keys_[index]; }
        set { int i = Array.IndexOf(Keys_, value); if (i >= 0) { index = i; Announce(); } }
    }
    public void Lock(string text) { Fixed = Words.T(text); Announce(); }
    void Announce() { AccessibleDescription = Fixed ?? Names[index]; Invalidate(); }
    void Step(int d)
    {
        if (Fixed != null) return;
        index = (index + d + Keys_.Length) % Keys_.Length;
        Announce();
        if (Changed != null) Changed(this, EventArgs.Empty);
    }
    Rectangle Box { get { int w = Theme.S(268); return new Rectangle(Width - w, 0, w, Height); } }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        if (Box.Contains(e.Location)) Step(e.X < Box.Left + Box.Width / 2 ? -1 : 1);
        base.OnMouseDown(e);
    }
    protected override void OnMouseWheel(MouseEventArgs e) { Step(e.Delta > 0 ? -1 : 1); }
    protected override void OnMouseEnter(EventArgs e) { Focus(); base.OnMouseEnter(e); }
    protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) Step(-1); else if (e.KeyCode == Keys.Right) Step(1);
        base.OnKeyDown(e);
    }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; Scene.Behind(g, this); g.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath p = Theme.Round(new RectangleF(0, 0, Width - 1, Height - 1), Theme.S(12)))
        {
            using (Brush b = new SolidBrush(Focused ? Color.FromArgb(150, 96, 30, 42) : Color.FromArgb(70, 70, 84, 124))) g.FillPath(b, p);
            if (Focused) using (Pen pen = new Pen(Color.FromArgb(200, Theme.Accent))) g.DrawPath(pen, p);
        }
        bool on = Fixed == null;
        TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        TextRenderer.DrawText(g, Label, font, new Rectangle(Theme.S(12), 0, Width - Box.Width - Theme.S(12), Height), on ? Theme.Ink : Theme.Off, f);
        Rectangle mid = new Rectangle(Box.Left + Theme.S(28), 0, Box.Width - Theme.S(56), Height);
        TextRenderer.DrawText(g, on ? Names[index] : Fixed, on ? bold : font, mid, on ? Color.White : Theme.Off, f | TextFormatFlags.HorizontalCenter);
        if (!on) return;
        int a = Theme.S(5), y = Height / 2, l = Box.Left + Theme.S(16), r = Box.Right - Theme.S(16);
        using (Brush b = new SolidBrush(Focused ? Color.FromArgb(255, 130, 100) : Theme.Dim))
        {
            g.FillPolygon(b, new Point[] { new Point(l - a, y), new Point(l + a, y - a), new Point(l + a, y + a) });
            g.FillPolygon(b, new Point[] { new Point(r + a, y), new Point(r - a, y - a), new Point(r - a, y + a) });
        }
    }
}

// A pergunta sobre os shaders.
class AskForm : Form
{
    public AskForm(string title, string text, string yes, string no)
    {
        Text = title; AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(Theme.S(540), Theme.S(264)); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false; BackColor = Theme.Back; DoubleBuffered = true; Theme.DarkTitle(this);
        Label head = new Label(), body = new Label();
        head.Text = title; head.Font = Theme.Font(20, true); head.ForeColor = Theme.Gold; head.BackColor = Theme.Back; head.Bounds = Theme.R(66, 22, 450, 34); Controls.Add(head);
        body.Text = text; body.Font = Theme.Font(15, false); body.ForeColor = Theme.Ink; body.BackColor = Theme.Back; body.Bounds = Theme.R(28, 70, 488, 116); Controls.Add(body);
        FlatButton go = new FlatButton(yes, 15, true), later = new FlatButton(no, 15, false);
        go.Bounds = Theme.R(28, 200, 260, 44); later.Bounds = Theme.R(300, 200, 212, 44); go.DialogResult = DialogResult.Yes; later.DialogResult = DialogResult.No;
        Controls.Add(go); Controls.Add(later); AcceptButton = go; CancelButton = later;
    }
    protected override void OnPaint(PaintEventArgs e) { Icons.Draw(e.Graphics, "spark", Theme.S(28), Theme.S(24), Theme.S(28), Theme.Gold); }
}

class DarkMenu : ProfessionalColorTable
{
    public override Color MenuItemSelected { get { return Theme.Lit; } }
    public override Color MenuItemSelectedGradientBegin { get { return Theme.Lit; } }
    public override Color MenuItemSelectedGradientEnd { get { return Theme.Lit; } }
    public override Color MenuItemBorder { get { return Theme.Accent; } }
    public override Color ToolStripDropDownBackground { get { return Theme.Panel; } }
    public override Color MenuBorder { get { return Theme.Lit; } }
}
