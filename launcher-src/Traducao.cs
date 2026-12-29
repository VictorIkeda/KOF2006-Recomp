// Junta os textos traduzidos (recursos\textos\pt) num arquivo que o jogo lê. O que estiver errado num texto vai para a lista de avisos.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

static class Traducao
{
    static readonly int[] Args = { 2, 2, 2, 1, 1, 1, 1, 4, 1, 1 };   // quantos numeros cada codigo tem
    class Token { public int Op = -1; public int[] A; public string Text; }
    class Message { public int Number, Table; public bool English, Changed; public List<Token> T; }
    class Line { public int Position, Advance; public List<int> Texts = new List<int>(); }
    class Entry { public string File, Id; public int Row; public List<string> Lines = new List<string>(); }
    static StringBuilder notes;

    static void Problem(Entry e, string what) { notes.AppendLine("ERRO  " + e.File + ", linha " + e.Row + " [" + e.Id + "]: " + what); }
    static void Warn(Entry e, string what) { notes.AppendLine("aviso " + e.File + ", linha " + e.Row + " [" + e.Id + "]: " + what); }

    static List<Token> Read(byte[] b, int at)
    {
        List<Token> r = new List<Token>(); StringBuilder s = new StringBuilder();
        for (; ; )
        {
            int c = BitConverter.ToUInt16(b, at); at += 2;
            if (c != 0 && c != 0x1b) { s.Append((char)c); continue; }
            if (s.Length > 0) { r.Add(new Token { Text = s.ToString() }); s.Length = 0; }
            if (c == 0) return r;
            Token t = new Token { Op = BitConverter.ToUInt16(b, at) }; at += 2; t.A = new int[Args[t.Op]];
            for (int i = 0; i < t.A.Length; i++, at += 2) t.A[i] = BitConverter.ToUInt16(b, at);
            r.Add(t);
        }
    }

    static byte[] Write(List<Token> m)
    {
        MemoryStream s = new MemoryStream(); BinaryWriter w = new BinaryWriter(s);
        foreach (Token t in m)
            if (t.Op < 0) foreach (char c in t.Text) w.Write((ushort)c);
            else { w.Write((ushort)0x1b); w.Write((ushort)t.Op); foreach (int a in t.A) w.Write((ushort)a); }
        w.Write((ushort)0);
        return s.ToArray();
    }

    static List<Line> Lines(List<Token> m)
    {
        List<Line> r = new List<Line>(); Line now = null; int advance = 16;
        for (int i = 0; i < m.Count; i++)
            if (m[i].Op == 2) { now = new Line { Position = i, Advance = advance }; r.Add(now); }
            else if (m[i].Op == 4) advance = m[i].A[0] & 255;
            else if (m[i].Op < 0 && now != null) { if (now.Texts.Count == 0) now.Advance = advance; now.Texts.Add(i); }
        return r;
    }

    static string Shown(List<Token> m, Line l)
    {
        StringBuilder s = new StringBuilder();
        for (int i = 0; i < l.Texts.Count; i++) { if (i > 0) s.Append("{" + i + "}"); s.Append(m[l.Texts[i]].Text); }
        return s.ToString();
    }

    static int Letters(string s) { return Regex.Replace(s, @"\{\d+\}", "").Length; }

    // As letras com acento usam o tamanho do codigo 3 e as comuns o do codigo 4: iguala os dois antes de um texto com acento.
    static List<Token> Accents(List<Token> m)
    {
        List<Token> r = new List<Token>(); int plain = -1, wide = -1;
        foreach (Token t in m)
        {
            if (t.Op == 4) plain = t.A[0];
            else if (t.Op == 3) wide = t.A[0];
            else if (t.Op < 0 && plain >= 0 && wide != plain && Regex.IsMatch(t.Text, "[\u00A0-\u017F]")) { r.Add(new Token { Op = 3, A = new int[] { plain } }); wide = plain; }
            r.Add(t);
        }
        return r;
    }

    static string Clean(Entry e, string s, HashSet<char> known)
    {
        s = s.Replace("\u2026", "...").Replace('\u2013', '-').Replace('\u2014', '-').Replace('\t', ' ').Replace("\u00AD", "").Replace("\uFEFF", "").Normalize(NormalizationForm.FormC);
        StringBuilder bad = new StringBuilder();
        foreach (char c in s) if (!(c >= 32 && c < 127 || c >= 0xA0 && c < 0x100 || known.Contains(c)) && bad.ToString().IndexOf(c) < 0) bad.Append(c);
        if (bad.Length > 0) Warn(e, "a fonte do jogo pode nao ter: " + bad);
        return s;
    }

    static List<string> Wrap(string p, int width)
    {
        List<string> r = new List<string>(); string now = " "; bool empty = true;
        foreach (string word in p.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!empty && now.Length + 1 + word.Length > width) { r.Add(now); now = word; continue; }
            now += (empty ? "" : " ") + word; empty = false;
        }
        r.Add(empty ? "" : now);
        return r;
    }

    static List<Entry> Load(string dir)
    {
        List<Entry> all = new List<Entry>(); string[] files = Directory.GetFiles(dir, "*.txt"); Array.Sort(files);
        foreach (string f in files)
        {
            byte[] raw = File.ReadAllBytes(f); string text;
            if (raw.Length > 1 && raw[0] == 0xFF && raw[1] == 0xFE) text = Encoding.Unicode.GetString(raw);
            else try { text = new UTF8Encoding(false, true).GetString(raw); } catch { text = Encoding.GetEncoding(1252).GetString(raw); }
            Entry e = null; int row = 0;
            foreach (string l0 in text.TrimStart('\uFEFF').Split('\n'))
            {
                row++; string l = l0.TrimEnd('\r', ' '); Match h = Regex.Match(l, @"^\s*\[(\d{5})\]");
                if (h.Success) { e = new Entry { File = Path.GetFileName(f), Id = h.Groups[1].Value, Row = row }; all.Add(e); }
                else if (e != null && !l.StartsWith(";")) e.Lines.Add(l);
            }
        }
        return all;
    }

    static void Apply(Entry e, string[] how, Dictionary<long, Message> at, HashSet<char> known)
    {
        string align = how[1]; string[] most = how[2].Split(','), places = how[3].Split(' ');
        while (e.Lines.Count > 0 && e.Lines[e.Lines.Count - 1].Trim() == "") e.Lines.RemoveAt(e.Lines.Count - 1);
        while (e.Lines.Count > 0 && e.Lines[0].Trim() == "") e.Lines.RemoveAt(0);
        for (int i = 0; i < e.Lines.Count; i++) e.Lines[i] = Clean(e, e.Lines[i], known);
        if (align == "B") { Story(e, places[0], at); return; }
        e.Lines.RemoveAll(delegate(string s) { return s.Trim() == ""; });
        if (e.Lines.Count > align.Length) { Problem(e, "tem " + e.Lines.Count + " linhas, mas so cabem " + align.Length + ". Ficou o texto anterior."); return; }
        for (int i = 0; i < e.Lines.Count; i++)
            if (Letters(e.Lines[i]) > int.Parse(most[i])) Warn(e, "linha com " + Letters(e.Lines[i]) + " letras (maximo " + most[i] + "), pode sair da tela: " + e.Lines[i].Trim());
        foreach (string place in places)
        {
            string[] p = place.Split(':'); Message m = at[(long.Parse(p[0]) << 32) + long.Parse(p[1])]; List<Line> lines = Lines(m.T); string[] which = p[2].Split(',');
            for (int i = 0; i < which.Length; i++)
            {
                Line l = lines[int.Parse(which[i])]; string old = Shown(m.T, l), now = i < e.Lines.Count ? e.Lines[i] : null;
                if (now != null && now.Trim() == old.Trim()) continue;
                string[] parts = new string[l.Texts.Count];
                if (now == null) for (int k = 0; k < parts.Length; k++) parts[k] = "";
                else
                {
                    if (align[i] != 'E') now = now.Trim();
                    MatchCollection marks = Regex.Matches(now, @"\{(\d+)\}"); bool right = marks.Count == parts.Length - 1; int from = 0;
                    for (int k = 0; right && k < marks.Count; k++) { right = marks[k].Groups[1].Value == (k + 1).ToString(); parts[k] = now.Substring(from, marks[k].Index - from); from = marks[k].Index + marks[k].Length; }
                    if (!right) { Problem(e, "faltam marcas {1}, {2}... ou estao fora de ordem. Ficou o texto anterior."); return; }
                    parts[parts.Length - 1] = now.Substring(from);
                }
                int wide = Letters(old) * l.Advance, wider = now == null ? 0 : Letters(now) * l.Advance;
                Token where = m.T[l.Position]; int x = where.A[0];
                if (align[i] == 'C') x += (wide - wider) / 2; else if (align[i] == 'D') x += wide - wider;
                where.A = new int[] { Math.Max(0, x), where.A[1] };
                for (int k = 0; k < parts.Length; k++) m.T[l.Texts[k]] = new Token { Text = parts[k] };
                m.Changed = true;
            }
        }
    }

    static void Story(Entry e, string place, Dictionary<long, Message> at)
    {
        string[] p = place.Split(':'); List<string> rows = new List<string>();
        foreach (string para in e.Lines) rows.AddRange(para.Trim() == "" ? new List<string> { "" } : Wrap(para.Trim(), 32));
        if (rows.Count > 300) { Problem(e, "a biografia tem " + rows.Count + " linhas na tela; o maximo e 300. Ficou o texto anterior."); return; }
        for (int page = 0; page < 10; page++)
        {
            List<Token> t = new List<Token>();
            t.Add(new Token { Op = 1, A = new int[] { 0, 0 } }); t.Add(new Token { Op = 4, A = new int[] { 4104 } }); t.Add(new Token { Op = 3, A = new int[] { 4104 } });
            for (int k = 0; k < 30; k++)
            {
                t.Add(new Token { Op = 2, A = new int[] { 0, (page * 30 + k) * 24 } }); t.Add(new Token { Op = 0, A = new int[] { 51400, 65480 } });
                if (page * 30 + k < rows.Count && rows[page * 30 + k] != "") t.Add(new Token { Text = rows[page * 30 + k] });
            }
            Message m = at[(long.Parse(p[0]) << 32) + int.Parse(p[1]) + page];
            if (Convert.ToBase64String(Write(t)) != Convert.ToBase64String(Write(m.T))) { m.T = t; m.Changed = true; }
        }
    }

    // b: a base (pt-base.dif já montado); devolve o conteúdo de texto_pt.bin
    public static byte[] Build(byte[] b, string index, string dir, StringBuilder log)
    {
        notes = log;
        int tables = BitConverter.ToInt32(b, 4), words = BitConverter.ToInt32(b, 8), at = 16, texts = 16 + words * 4;
        List<int[]> places = new List<int[]>(); List<Message> all = new List<Message>(); Dictionary<long, Message> by = new Dictionary<long, Message>(); HashSet<char> known = new HashSet<char>();
        for (int t = 0; t < tables; t++)
        {
            int count = BitConverter.ToInt32(b, at), changed = BitConverter.ToInt32(b, at + 4); at += 8;
            int[] p = new int[count]; for (int i = 0; i < count; i++, at += 4) p[i] = BitConverter.ToInt32(b, at); places.Add(p);
            for (int i = 0; i < changed; i++, at += 12)
            {
                Message m = new Message { Table = t, Number = BitConverter.ToInt32(b, at), English = BitConverter.ToInt32(b, at + 8) != 0, T = Read(b, texts + BitConverter.ToInt32(b, at + 4)) };
                all.Add(m); by[((long)t << 32) + m.Number] = m;
                foreach (Token k in m.T) if (k.Op < 0) foreach (char c in k.Text) known.Add(c);
            }
        }
        Dictionary<string, string[]> how = new Dictionary<string, string[]>();
        foreach (string l in File.ReadAllLines(index)) { string[] f = l.Split('|'); if (f.Length == 4) how[f[0]] = f; }
        HashSet<string> seen = new HashSet<string>();
        foreach (Entry e in Load(dir))
        {
            if (!how.ContainsKey(e.Id)) Problem(e, "este numero nao existe; nao mude os numeros entre colchetes.");
            else if (!seen.Add(e.Id)) Problem(e, "numero repetido.");
            else Apply(e, how[e.Id], by, known);
        }
        MemoryStream blob = new MemoryStream(), body = new MemoryStream(); BinaryWriter w = new BinaryWriter(body); Dictionary<string, int> done = new Dictionary<string, int>(); 
        for (int t = 0; t < tables; t++)
        {
            List<Message> mine = all.FindAll(delegate(Message m) { return m.Table == t && (!m.English || m.Changed); });
            w.Write(places[t].Length); w.Write(mine.Count); foreach (int p in places[t]) w.Write(p);
            foreach (Message m in mine)
            {
                byte[] d = Write(m.Changed ? Accents(m.T) : m.T); string key = Convert.ToBase64String(d); int where;
                if (!done.TryGetValue(key, out where)) { where = (int)blob.Length; done[key] = where; blob.Write(d, 0, d.Length); }
                w.Write(m.Number); w.Write(where);
            }
        }
        if (blob.Length > 0x3FF000) throw new Exception("os textos ficaram grandes demais (" + blob.Length + " bytes; o maximo e 4190208).");
        using (MemoryStream m = new MemoryStream()) using (BinaryWriter o = new BinaryWriter(m)) { o.Write(0x3158544B); o.Write((int)(body.Length / 4)); o.Write((int)blob.Length); o.Write(body.ToArray()); o.Write(blob.ToArray()); o.Flush(); return m.ToArray(); }
    }

}
