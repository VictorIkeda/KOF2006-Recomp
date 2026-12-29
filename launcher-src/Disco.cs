// Lê a imagem do disco do jogador: confere se é o jogo certo e refaz, a partir dela, os textos e as imagens que o recomp muda.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

class Disc : IDisposable
{
    class Entry { public long At; public int Size; }
    readonly FileStream f;
    readonly int sector = 2048, skip = 0;
    readonly Dictionary<string, Entry> files = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);   // da pasta principal
    readonly Dictionary<string, Entry> paks = new Dictionary<string, Entry>();
    const string Boot = "SLUS_213.65"; const uint Sum = 0x4EE93170;

    public Disc(string path)
    {
        f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16);
        byte[] raw = Raw(0, 16);
        if (raw[0] == 0 && raw[1] == 255 && raw[10] == 255 && raw[11] == 0) { sector = 2352; skip = raw[15] == 1 ? 16 : 24; }
        byte[] top = Read(16 * 2048, 2048);
        if (Encoding.ASCII.GetString(top, 1, 5) != "CD001") { f.Dispose(); throw new InvalidDataException(); }
        int len = BitConverter.ToInt32(top, 166); byte[] d = Read((long)BitConverter.ToInt32(top, 158) * 2048, Math.Min(len, 1 << 20));
        for (int p = 0; p < d.Length; )
        {
            int n = d[p]; if (n == 0) { p = (p / 2048 + 1) * 2048; continue; }
            Entry e = new Entry(); e.At = (long)BitConverter.ToInt32(d, p + 2) * 2048; e.Size = BitConverter.ToInt32(d, p + 10);
            files[Encoding.ASCII.GetString(d, p + 33, d[p + 32]).Split(';')[0]] = e; p += n;
        }
    }
    public void Dispose() { f.Dispose(); }

    byte[] Raw(long at, int n)
    {
        byte[] b = new byte[n]; f.Position = at; int k = 0;
        while (k < n) { int r = f.Read(b, k, n - k); if (r <= 0) throw new EndOfStreamException(); k += r; }
        return b;
    }
    byte[] Read(long at, int n)
    {
        if (sector == 2048) return Raw(at, n);
        byte[] b = new byte[n];
        for (int k = 0; k < n; ) { long s = (at + k) / 2048; int o = (int)((at + k) % 2048), m = Math.Min(2048 - o, n - k); Buffer.BlockCopy(Raw(s * sector + skip + o, m), 0, b, k, m); k += m; }
        return b;
    }

    // null: é o disco certo. Senão, o motivo.
    public static string Problem(string path)
    {
        try
        {
            using (Disc d = new Disc(path))
            {
                Entry cnf, exe;
                if (!d.files.TryGetValue("SYSTEM.CNF", out cnf)) return "Este não é um disco de jogo de PS2.";
                Match m = Regex.Match(Encoding.ASCII.GetString(d.Read(cnf.At, Math.Min(cnf.Size, 4096))), @"BOOT2\s*=\s*cdrom0?:\\?([^;\s]+)", RegexOptions.IgnoreCase);
                string boot = m.Success ? m.Groups[1].Value.TrimStart('\\') : "?";
                if (!boot.Equals(Boot, StringComparison.OrdinalIgnoreCase)) return string.Format(Words.T("Este disco é {0}. O recomp só funciona com a versão americana, SLUS-21365."), boot);
                if (!d.files.TryGetValue(Boot, out exe)) return "A imagem do disco está incompleta.";
                byte[] b = d.Read(exe.At, exe.Size); uint x = 0;
                for (int i = 0; i + 4 <= b.Length; i += 4) x ^= BitConverter.ToUInt32(b, i);
                return x == Sum ? null : "O jogo desta imagem foi modificado. Use uma cópia original do seu disco.";
            }
        }
        catch (InvalidDataException) { return "Este arquivo não é a imagem de um disco."; }
        catch (EndOfStreamException) { return "A imagem do disco está incompleta."; }
        catch (Exception e) { return e.Message; }
    }

    // --- os pacotes do jogo ---
    void List()
    {
        foreach (KeyValuePair<string, Entry> file in files)
        {
            if (!file.Key.EndsWith(".AFS", StringComparison.OrdinalIgnoreCase) || file.Key.StartsWith("VOICE") || file.Key.StartsWith("BGM")) continue;
            long at = file.Value.At; int count = BitConverter.ToInt32(Read(at, 8), 4);
            if (count <= 0 || count > 65000) continue;
            byte[] toc = Read(at + 8, count * 8 + 8); long names = BitConverter.ToUInt32(toc, count * 8), size = BitConverter.ToUInt32(toc, count * 8 + 4);
            if (names == 0 || size < count * 48) continue;
            byte[] t = Read(at + names, count * 48);
            for (int i = 0; i < count; i++)
            {
                int e = 0; while (e < 32 && t[i * 48 + e] != 0) e++;
                string name = Encoding.ASCII.GetString(t, i * 48, e);
                if (paks.ContainsKey(name)) continue;
                Entry x = new Entry(); x.At = at + BitConverter.ToUInt32(toc, i * 8); x.Size = BitConverter.ToInt32(toc, i * 8 + 4); paks[name] = x;
            }
        }
    }

    static byte[] Loosen(byte[] s, int p, int size)
    {
        byte[] o = new byte[size]; int at = 0, ctrl = 0, n = 0;
        try
        {
            while (true)
            {
                if (n == 0) { ctrl = s[p++]; n = 8; }
                if ((ctrl >> --n & 1) != 0) { o[at++] = s[p++]; continue; }
                if (n == 0) { ctrl = s[p++]; n = 8; }
                int c, off;
                if ((ctrl >> --n & 1) != 0)
                {
                    int v = s[p] << 8 | s[p + 1]; p += 2; c = v & 31; off = (v >> 5) - 0x800;
                    if (c != 0) c += 2; else { c = s[p++]; if (c == 0) return at == size ? o : null; c++; }
                }
                else
                {
                    if (n == 0) { ctrl = s[p++]; n = 8; } c = (ctrl >> --n & 1) << 1;
                    if (n == 0) { ctrl = s[p++]; n = 8; } c |= ctrl >> --n & 1;
                    c += 2; off = s[p++] - 256;
                }
                for (; c > 0; c--, at++) o[at] = o[at + off];
            }
        }
        catch (IndexOutOfRangeException) { return null; }
    }

    // As partes de um pacote: "PK", 0, tipo (0 sem compressão), tamanho, e os dados 16 bytes adiante
    List<byte[]> Parts(string pak)
    {
        Entry e; List<byte[]> r = new List<byte[]>();
        if (!paks.TryGetValue(pak, out e)) throw new InvalidDataException(pak);
        byte[] d = Read(e.At, e.Size);
        for (int p = 0; p + 16 < d.Length; p++)
        {
            if (d[p] != 0x50 || d[p + 1] != 0x4B || d[p + 2] != 0 || d[p + 3] > 2) continue;
            int size = BitConverter.ToInt32(d, p + 4); if (size < 0 || size > 1 << 26) continue;
            byte[] q;
            if (d[p + 3] == 0) { if (p + 16 + size > d.Length) continue; q = new byte[size]; Buffer.BlockCopy(d, p + 16, q, 0, size); }
            else q = Loosen(d, p + 16, size);
            if (q != null) r.Add(q);
            p += 3;
        }
        return r;
    }

    // --- uma textura: 256 cores, guardada na ordem dos blocos da memória de vídeo ---
    static readonly int[] B8 = { 0,1,4,5,16,17,20,21, 2,3,6,7,18,19,22,23, 8,9,12,13,24,25,28,29, 10,11,14,15,26,27,30,31 };
    static readonly int[] C32 = { 0,1,4,5,8,9,12,13, 2,3,6,7,10,11,14,15, 16,17,20,21,24,25,28,29, 18,19,22,23,26,27,30,31, 32,33,36,37,40,41,44,45, 34,35,38,39,42,43,46,47, 48,49,52,53,56,57,60,61, 50,51,54,55,58,59,62,63 };
    static readonly int[] C8 = {
        0,4,16,20,32,36,48,52,2,6,18,22,34,38,50,54,
        8,12,24,28,40,44,56,60,10,14,26,30,42,46,58,62,
        33,37,49,53,1,5,17,21,35,39,51,55,3,7,19,23,
        41,45,57,61,9,13,25,29,43,47,59,63,11,15,27,31,
        96,100,112,116,64,68,80,84,98,102,114,118,66,70,82,86,
        104,108,120,124,72,76,88,92,106,110,122,126,74,78,90,94,
        65,69,81,85,97,101,113,117,67,71,83,87,99,103,115,119,
        73,77,89,93,105,109,121,125,75,79,91,95,107,111,123,127,
        128,132,144,148,160,164,176,180,130,134,146,150,162,166,178,182,
        136,140,152,156,168,172,184,188,138,142,154,158,170,174,186,190,
        161,165,177,181,129,133,145,149,163,167,179,183,131,135,147,151,
        169,173,185,189,137,141,153,157,171,175,187,191,139,143,155,159,
        224,228,240,244,192,196,208,212,226,230,242,246,194,198,210,214,
        232,236,248,252,200,204,216,220,234,238,250,254,202,206,218,222,
        193,197,209,213,225,229,241,245,195,199,211,215,227,231,243,247,
        201,205,217,221,233,237,249,253,203,207,219,223,235,239,251,255 };

    static List<int[]> Chunks(byte[] q, int a, int e)
    {
        List<int[]> r = new List<int[]>();
        while (a + 12 <= e) { int s = BitConverter.ToInt32(q, a + 4); r.Add(new int[] { BitConverter.ToInt32(q, a), a + 12, s }); a += 12 + s; }
        return r;
    }

    static int[] Texture(byte[] q, int index, out int w, out int h)
    {
        w = h = 0; int[] top = Chunks(q, 0, q.Length)[0]; int n = 0;
        foreach (int[] t in Chunks(q, top[1], top[1] + top[2]))
        {
            if (t[0] != 0x15 || n++ != index) continue;
            int[] body = Chunks(q, t[1], t[1] + t[2])[3]; List<int[]> hs = Chunks(q, body[1], body[1] + body[2]);
            int head = hs[0][1], data = hs[1][1], size = hs[1][2]; w = BitConverter.ToInt32(q, head); h = BitConverter.ToInt32(q, head + 4);
            int colors = data + (size == 80 + w * h + 80 + 1024 ? size - 1024 : 80 + w * h + 80);
            int[] pal = new int[256], block = new int[32], img = new int[w * h];
            for (int i = 0; i < 256; i++)
            {
                int c = BitConverter.ToInt32(q, colors + i * 4), k = (i & 24) == 8 ? i + 8 : (i & 24) == 16 ? i - 8 : i;
                pal[k] = c & unchecked((int)0xFF00FF00) | (c & 255) << 16 | c >> 16 & 255;
            }
            for (int i = 0; i < 32; i++) block[B8[i]] = i;
            byte[] raw = new byte[256];
            for (int by = 0; by < h / 16; by++)
                for (int bx = 0; bx < w / 16; bx++)
                {
                    int at = block[B8[by % 4 * 8 + bx % 8]], x0 = bx / 8 * 64 + at % 8 * 8, y0 = by / 4 * 32 + at / 8 * 8;
                    for (int i = 0; i < 64; i++) Buffer.BlockCopy(q, data + 80 + ((y0 + i / 8) * (w / 2) + x0 + i % 8) * 4, raw, C32[i] * 4, 4);
                    for (int i = 0; i < 256; i++) img[(by * 16 + i / 16) * w + bx * 16 + i % 16] = pal[raw[C8[i]]];
                }
            return img;
        }
        throw new InvalidDataException();
    }

    static byte[] Png(int[] p, int w, int h)
    {
        using (Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppArgb)) using (MemoryStream m = new MemoryStream())
        {
            BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            for (int y = 0; y < h; y++) Marshal.Copy(p, y * w, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), w);
            b.UnlockBits(d); b.Save(m, ImageFormat.Png); return m.ToArray();
        }
    }

    static int[] Pixels(string file, out int w, out int h)
    {
        using (Bitmap b = new Bitmap(file))
        {
            w = b.Width; h = b.Height; int[] p = new int[w * h];
            BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            for (int y = 0; y < h; y++) Marshal.Copy(new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), p, y * w, w);
            b.UnlockBits(d); return p;
        }
    }

    // Um .dif: "C posição tamanho" copia do disco, "N hexadecimal" é novo, ";" é comentário
    static byte[] Mount(string file, byte[] from)
    {
        MemoryStream o = new MemoryStream();
        foreach (string l in File.ReadAllLines(file))
        {
            if (l.StartsWith("C ")) { string[] f = l.Split(' '); o.Write(from, int.Parse(f[1]), int.Parse(f[2])); }
            else if (l.StartsWith("N ")) for (int i = 2; i + 1 < l.Length; i += 2) o.WriteByte(Convert.ToByte(l.Substring(i, 2), 16));
        }
        return o.ToArray();
    }

    static string In(params string[] p) { string s = p[0]; for (int i = 1; i < p.Length; i++) s = Path.Combine(s, p[i]); return s; }
    static IEnumerable<string> Rows(string file) { foreach (string l in File.ReadAllLines(file)) if (l != "" && l[0] != ';' && l[0] != '#') yield return l.Trim(); }
    static string[] Pngs(string dir) { if (!Directory.Exists(dir)) return new string[0]; string[] f = Directory.GetFiles(dir, "*.png"); Array.Sort(f, StringComparer.Ordinal); return f; }

    // Junta a pasta "recursos" com o que há no disco e grava em "to" (a pasta prompts) o que o jogo usa.
    public void Make(string recipe, string to)
    {
        List();
        string ui = In(to, "ui"), based = In(to, "base"), texts = In(recipe, "textos"), images = In(recipe, "imagens"); Directory.CreateDirectory(ui); Directory.CreateDirectory(based);
        MemoryStream words = new MemoryStream();
        foreach (string name in Rows(In(texts, "scripts.txt")))
            foreach (byte[] q in Parts(name)) if (q.Length > 4 && q[0] == 'T' && q[1] == 'X' && q[2] == 'T' && q[3] == 'D') words.Write(q, 0, q.Length);
        byte[] from = words.ToArray(); StringBuilder log = new StringBuilder();
        File.WriteAllBytes(In(ui, "texto_en.bin"), Mount(In(texts, "en.dif"), from)); File.WriteAllBytes(In(ui, "texto_es.bin"), Mount(In(texts, "es.dif"), from));
        File.WriteAllBytes(In(ui, "texto_pt.bin"), Traducao.Build(Mount(In(texts, "pt-base.dif"), from), In(texts, "indice.txt"), In(texts, "pt"), log));
        File.WriteAllText(In(to, "avisos-da-traducao.txt"), log.Length == 0 ? "Nenhum aviso.\r\n" : log.ToString(), new UTF8Encoding(true));

        Dictionary<string, int[]> pictures = new Dictionary<string, int[]>(); string last = ""; List<byte[]> parts = null; int w, h;
        foreach (string row in Rows(In(images, "texturas.txt")))
        {
            string[] f = row.Split(' '); if (f[1] != last) { parts = Parts(f[1]); last = f[1]; }
            int[] p = Texture(parts[int.Parse(f[2])], int.Parse(f[3]), out w, out h); pictures[f[0]] = p;
            File.WriteAllBytes(In(based, f[0]), Png(p, w, h));
        }
        foreach (string l in new string[] { "en", "es", "pt" })
        {
            List<byte> kinds = new List<byte>(); List<string> names = new List<string>(); List<byte[]> data = new List<byte[]>(); string dir = In(images, l);
            foreach (string file in Pngs(In(dir, "mudancas")))   // os pixels trocados de uma textura do disco; magenta transparente é "igual ao disco"
            {
                int[] n = Pixels(file, out w, out h), p; if (!pictures.TryGetValue(Path.GetFileName(file), out p) || p.Length != n.Length) throw new InvalidDataException(file);
                p = (int[])p.Clone(); for (int k = 0; k < n.Length; k++) if (n[k] != 0x00FF00FF) p[k] = n[k];
                kinds.Add(0); names.Add(Path.GetFileName(file)); data.Add(Png(p, w, h));
            }
            foreach (string file in Pngs(In(dir, "letras"))) { kinds.Add(1); names.Add(Path.GetFileName(file)); data.Add(File.ReadAllBytes(file)); }
            foreach (string file in Pngs(In(dir, "prontas"))) { kinds.Add(2); names.Add(Path.GetFileName(file)); data.Add(File.ReadAllBytes(file)); }
            using (BinaryWriter o = new BinaryWriter(File.Create(In(ui, "imagens_" + l + ".bin"))))
            {
                o.Write(0x474D494B); o.Write(names.Count);
                for (int i = 0; i < names.Count; i++) { byte[] n = Encoding.ASCII.GetBytes(names[i]); o.Write(kinds[i]); o.Write((byte)n.Length); o.Write(n); o.Write(data[i].Length); o.Write(data[i]); }
            }
        }
        string[] menus = Pngs(In(recipe, "menus"));
        using (BinaryWriter o = new BinaryWriter(File.Create(In(ui, "ui.bin"))))
        {
            o.Write(Encoding.ASCII.GetBytes("KUI1")); o.Write(menus.Length);
            foreach (string file in menus)
            {
                byte[] n = new byte[16]; string name = Path.GetFileNameWithoutExtension(file); Encoding.ASCII.GetBytes(name, 0, Math.Min(16, name.Length), n, 0);
                int[] p = Pixels(file, out w, out h); byte[] b = new byte[p.Length * 4];
                for (int i = 0; i < p.Length; i++) { int c = p[i]; b[i * 4] = (byte)(c >> 16); b[i * 4 + 1] = (byte)(c >> 8); b[i * 4 + 2] = (byte)c; b[i * 4 + 3] = (byte)(c >> 24); }
                o.Write(n); o.Write(w); o.Write(h); o.Write(b);
            }
        }
        foreach (string file in Directory.GetFiles(In(recipe, "foto"), "*.png", SearchOption.AllDirectories))
        {
            string there = In(ui, "foto", file.Substring(In(recipe, "foto").Length + 1)); Directory.CreateDirectory(Path.GetDirectoryName(there)); File.Copy(file, there, true);
        }
        File.Copy(In(recipe, "icones.txt"), In(to, "icones.txt"), true);
        File.Delete(In(to, "pronto.txt"));   // os ícones dos botões são refeitos na próxima abertura
    }

    // Muda quando alguém edita a pasta "recursos"
    public static string Stamp(string recipe)
    {
        long newest = 0, size = 0; int n = 0;
        foreach (string f in Directory.GetFiles(recipe, "*", SearchOption.AllDirectories)) { FileInfo i = new FileInfo(f); newest = Math.Max(newest, i.LastWriteTimeUtc.Ticks); size += i.Length; n++; }
        return n + " " + size + " " + newest;
    }
}
