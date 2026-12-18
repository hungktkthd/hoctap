using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

public static class MathDraw
{
    public static Font MakeFont(float px, FontStyle style)
    {
        return new Font("Times New Roman", px, style, GraphicsUnit.Pixel);
    }

    // Measure text width tightly using GenericTypographic (zero extra GDI+ side-padding!)
    static StringFormat TypoSF()
    {
        var sf = new StringFormat(StringFormat.GenericTypographic);
        sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
        return sf;
    }

    abstract class Node
    {
        public float W, Asc, Desc;
        public abstract void Measure(Graphics g, float px, bool bold, bool italic);
        public abstract void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col);
    }

    class TextNode : Node
    {
        public string Text;
        public bool ForceItalic, ForceRoman;
        public TextNode(string t, bool fi = false, bool fr = false) { Text = t; ForceItalic = fi; ForceRoman = fr; }

        FontStyle GetStyle(bool bold, bool italic)
        {
            bool it = ForceRoman ? false : (ForceItalic ? true : italic);
            FontStyle fs = FontStyle.Regular;
            if (bold) fs |= FontStyle.Bold;
            if (it) fs |= FontStyle.Italic;
            return fs;
        }

        public override void Measure(Graphics g, float px, bool bold, bool italic)
        {
            using (var f = MakeFont(px, GetStyle(bold, italic)))
            using (var sf = TypoSF())
            {
                var sz = g.MeasureString(Text, f, new PointF(0, 0), sf);
                W = sz.Width;
                if (ForceItalic || (italic && !ForceRoman)) W += px * 0.05f;
                Asc = px * 0.80f;
                Desc = px * 0.24f;
            }
        }

        public override void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col)
        {
            using (var f = MakeFont(px, GetStyle(bold, italic)))
            using (var b = new SolidBrush(col))
            using (var sf = TypoSF())
            {
                // In Times New Roman with GenericTypographic, baseline is ~0.88*em below top
                float topY = baselineY - px * 0.89f;
                g.DrawString(Text, f, b, x, topY, sf);
            }
        }
    }

    // Crisp vector arrow for ⇒, →, ⟶ so never falls back to sans-serif!
    class ArrowNode : Node
    {
        public string Kind; // "=>" or "->" or "-->"
        public ArrowNode(string k) { Kind = k; }
        public override void Measure(Graphics g, float px, bool bold, bool italic)
        {
            W = (Kind == "-->") ? px * 1.45f : px * 0.95f;
            Asc = px * 0.72f;
            Desc = px * 0.18f;
        }
        public override void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col)
        {
            float cy = baselineY - px * 0.30f;
            float lw = Math.Max(1.6f, px * (bold ? 0.075f : 0.06f));
            float pad = px * 0.10f;
            float x1 = x + pad, x2 = x + W - pad;
            float hl = px * 0.28f, hw = px * 0.24f;
            using (var p = new Pen(col, lw))
            using (var b = new SolidBrush(col))
            {
                if (Kind == "=>")
                {
                    float sep = px * 0.10f;
                    g.DrawLine(p, x1, cy - sep, x2 - hl * 0.7f, cy - sep);
                    g.DrawLine(p, x1, cy + sep, x2 - hl * 0.7f, cy + sep);
                    // Chevron head
                    p.LineJoin = LineJoin.Miter;
                    g.DrawLines(p, new[] {
                        new PointF(x2 - hl * 1.05f, cy - hw * 1.05f),
                        new PointF(x2, cy),
                        new PointF(x2 - hl * 1.05f, cy + hw * 1.05f)
                    });
                }
                else
                {
                    g.DrawLine(p, x1, cy, x2 - hl * 0.7f, cy);
                    g.FillPolygon(b, new[] {
                        new PointF(x2, cy),
                        new PointF(x2 - hl, cy - hw * 0.65f),
                        new PointF(x2 - hl, cy + hw * 0.65f)
                    });
                }
            }
        }
    }

    class SeqNode : Node
    {
        public List<Node> Kids = new List<Node>();
        public override void Measure(Graphics g, float px, bool bold, bool italic)
        {
            W = 0; Asc = px * 0.75f; Desc = px * 0.22f;
            foreach (var k in Kids)
            {
                k.Measure(g, px, bold, italic);
                W += k.W;
                if (k.Asc > Asc) Asc = k.Asc;
                if (k.Desc > Desc) Desc = k.Desc;
            }
        }
        public override void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col)
        {
            float cx = x;
            foreach (var k in Kids)
            {
                k.Draw(g, cx, baselineY, px, bold, italic, col);
                cx += k.W;
            }
        }
    }

    class ScriptNode : Node
    {
        public Node Base, Sub, Sup;
        public override void Measure(Graphics g, float px, bool bold, bool italic)
        {
            Base.Measure(g, px, bold, italic);
            float subPx = px * 0.65f;
            float subW = 0, supW = 0;
            Asc = Base.Asc; Desc = Base.Desc;
            if (Sub != null)
            {
                Sub.Measure(g, subPx, bold, italic);
                subW = Sub.W;
                float d = px * 0.22f + Sub.Desc;
                if (d > Desc) Desc = d;
            }
            if (Sup != null)
            {
                Sup.Measure(g, subPx, bold, italic);
                supW = Sup.W;
                float a = px * 0.36f + Sup.Asc;
                if (a > Asc) Asc = a;
            }
            W = Base.W + Math.Max(subW, supW) + px * 0.03f;
        }
        public override void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col)
        {
            Base.Draw(g, x, baselineY, px, bold, italic, col);
            float subPx = px * 0.65f;
            float sx = x + Base.W;
            if (Sub != null) Sub.Draw(g, sx, baselineY + px * 0.21f, subPx, bold, italic, col);
            if (Sup != null) Sup.Draw(g, sx + px * 0.02f, baselineY - px * 0.35f, subPx, bold, italic, col);
        }
    }

    class DotNode : Node
    {
        public Node Inner;
        public DotNode(Node inner) { Inner = inner; }
        public override void Measure(Graphics g, float px, bool bold, bool italic)
        {
            Inner.Measure(g, px, bold, italic);
            W = Inner.W;
            Asc = Inner.Asc + px * 0.24f;
            Desc = Inner.Desc;
        }
        public override void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col)
        {
            Inner.Draw(g, x, baselineY, px, bold, italic, col);
            float r = Math.Max(2.0f, px * (bold ? 0.082f : 0.070f));
            // Shift slightly right for italic top slant
            float cx = x + Inner.W * 0.56f;
            float cy = baselineY - px * 0.86f;
            using (var b = new SolidBrush(col))
                g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
        }
    }

    class FracNode : Node
    {
        public Node Num, Den;
        public FracNode(Node n, Node d) { Num = n; Den = d; }
        public override void Measure(Graphics g, float px, bool bold, bool italic)
        {
            float fpx = px * 0.84f;
            Num.Measure(g, fpx, bold, italic);
            Den.Measure(g, fpx, bold, italic);
            W = Math.Max(Num.W, Den.W) + px * 0.24f;
            Asc = px * 0.34f + Num.Asc + Num.Desc + px * 0.08f;
            Desc = -px * 0.34f + Den.Asc + Den.Desc + px * 0.08f;
            if (Desc < px * 0.4f) Desc = px * 0.4f;
        }
        public override void Draw(Graphics g, float x, float baselineY, float px, bool bold, bool italic, Color col)
        {
            float fpx = px * 0.84f;
            float barY = baselineY - px * 0.30f;
            float barW = W - px * 0.10f;
            float xBar = x + px * 0.05f;
            using (var p = new Pen(col, Math.Max(1.5f, px * 0.055f)))
                g.DrawLine(p, xBar, barY, xBar + barW, barY);
            float nx = x + (W - Num.W) / 2f;
            float dx = x + (W - Den.W) / 2f;
            Num.Draw(g, nx, barY - Num.Desc - px * 0.06f, fpx, bold, italic, col);
            Den.Draw(g, dx, barY + Den.Asc + px * 0.06f, fpx, bold, italic, col);
        }
    }

    // Parse markup string into AST:
    // Outside $...$: roman text (supports => and -> for crisp vector arrows)
    // Inside $...$: italic Latin/lowercase-Greek vars; upright digits/operators/uppercase-Greek;
    //   \rm{...} upright text; \dot{...} phasor dot; \frac{a}{b}; _{...} sub; ^{...} sup
    static Node Parse(string s)
    {
        var root = new SeqNode();
        int i = 0, n = s.Length;
        bool inMath = false;
        while (i < n)
        {
            if (s[i] == '$')
            {
                inMath = !inMath;
                i++;
                continue;
            }
            if (!inMath)
            {
                if (s[i] == '⇒') { root.Kids.Add(new ArrowNode("=>")); i++; continue; }
                if (s[i] == '→') { root.Kids.Add(new ArrowNode("->")); i++; continue; }
                int j = i;
                while (j < n && s[j] != '$' && s[j] != '⇒' && s[j] != '→') j++;
                root.Kids.Add(new TextNode(s.Substring(i, j - i), false, true));
                i = j;
            }
            else
            {
                int j = s.IndexOf('$', i);
                if (j < 0) j = n;
                string m = s.Substring(i, j - i);
                int pos = 0;
                root.Kids.Add(ParseMathSeq(m, ref pos, m.Length));
                i = (j < n) ? j + 1 : n;
                inMath = false;
            }
        }
        return root;
    }

    static string ReadBrace(string m, ref int pos)
    {
        if (pos >= m.Length) return "";
        if (m[pos] == '\\')
        {
            int st = pos++;
            while (pos < m.Length && char.IsLetter(m[pos])) pos++;
            return m.Substring(st, pos - st);
        }
        if (m[pos] != '{') { return m[pos++].ToString(); }
        pos++;
        int depth = 1, start = pos;
        while (pos < m.Length && depth > 0)
        {
            if (m[pos] == '{') depth++;
            else if (m[pos] == '}') depth--;
            pos++;
        }
        return m.Substring(start, pos - start - 1);
    }

    static bool IsItalicMathChar(char c)
    {
        if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) return true;
        // Lowercase Greek italic in textbooks
        if ("αβγδεζηθλμνξπρστφχψω".IndexOf(c) >= 0) return true;
        return false;
    }

    static Node ParseMathSeq(string m, ref int pos, int end)
    {
        var seq = new SeqNode();
        while (pos < end)
        {
            Node atom = null;
            char c = m[pos];
            if (c == '\\')
            {
                pos++;
                if (pos < end && (m[pos] == ',' || m[pos] == ';' || m[pos] == ' '))
                {
                    pos++;
                    atom = new TextNode(" ", false, true);
                }
                else
                {
                    int cs = pos;
                    while (pos < end && char.IsLetter(m[pos])) pos++;
                    string cmd = m.Substring(cs, pos - cs);
                    if (cmd == "rm")
                    {
                        string arg = ReadBrace(m, ref pos);
                        atom = new TextNode(arg, false, true);
                    }
                    else if (cmd == "dot")
                    {
                        string arg = ReadBrace(m, ref pos);
                        int p2 = 0;
                        atom = new DotNode(ParseMathSeq(arg, ref p2, arg.Length));
                    }
                    else if (cmd == "frac")
                    {
                        string a1 = ReadBrace(m, ref pos);
                        string a2 = ReadBrace(m, ref pos);
                        int p1 = 0, p2 = 0;
                        atom = new FracNode(ParseMathSeq(a1, ref p1, a1.Length), ParseMathSeq(a2, ref p2, a2.Length));
                    }
                    else if (cmd == "alpha") atom = new TextNode("α", true, false);
                    else if (cmd == "beta") atom = new TextNode("β", true, false);
                    else if (cmd == "gamma") atom = new TextNode("γ", true, false);
                    else if (cmd == "delta") atom = new TextNode("δ", true, false);
                    else if (cmd == "theta") atom = new TextNode("θ", true, false);
                    else if (cmd == "sigma") atom = new TextNode("σ", true, false);
                    else if (cmd == "varphi" || cmd == "phi") atom = new TextNode("φ", true, false);
                    else if (cmd == "omega") atom = new TextNode("ω", true, false);
                    else if (cmd == "pi") atom = new TextNode("π", true, false);
                    else if (cmd == "nu") atom = new TextNode("ν", true, false);
                    else if (cmd == "eta") atom = new TextNode("η", true, false);
                    else if (cmd == "Phi") atom = new TextNode("Φ", false, true);
                    else if (cmd == "Delta") atom = new TextNode("Δ", false, true);
                    else if (cmd == "Omega") atom = new TextNode("Ω", false, true);
                    else if (cmd == "approx") atom = new TextNode("≈", false, true);
                    else if (cmd == "neq") atom = new TextNode("≠", false, true);
                    else if (cmd == "div") atom = new TextNode("÷", false, true);
                    else if (cmd == "cdot") atom = new TextNode("·", false, true);
                    else if (cmd == "times") atom = new TextNode("×", false, true);
                    else if (cmd == "pm") atom = new TextNode("±", false, true);
                    else if (cmd == "circ") atom = new TextNode("°", false, true);
                    else if (cmd == "gg") atom = new TextNode(">>", false, true);
                    else if (cmd == "perp") atom = new TextNode("⊥", false, true);
                    else if (cmd == "parallel") atom = new TextNode("∥", false, true);
                    else if (cmd == "sin" || cmd == "cos") atom = new TextNode(cmd, false, true);
                    else atom = new TextNode(cmd, false, true);
                }
            }
            else if (c == '⇒') { atom = new ArrowNode("=>"); pos++; }
            else if (c == '→') { atom = new ArrowNode("->"); pos++; }
            else if (c == '{')
            {
                string arg = ReadBrace(m, ref pos);
                int p2 = 0;
                atom = ParseMathSeq(arg, ref p2, arg.Length);
            }
            else if (IsItalicMathChar(c))
            {
                // Group consecutive italic chars unless followed by _ or ^
                int start = pos;
                pos++;
                // Check if single char + prime ' + script
                string tok = m.Substring(start, 1);
                if (pos < end && (m[pos] == '\'' || m[pos] == '′'))
                {
                    tok += "'";
                    pos++;
                }
                atom = new TextNode(tok, true, false);
            }
            else
            {
                int start = pos;
                pos++;
                while (pos < end && !IsItalicMathChar(m[pos]) && m[pos] != '\\' && m[pos] != '_' && m[pos] != '^' && m[pos] != '{' && m[pos] != '⇒' && m[pos] != '→')
                    pos++;
                string raw = m.Substring(start, pos - start).Replace("-", "−");
                atom = new TextNode(raw, false, true);
            }

            // Attach optional _{...} and ^{...} in either order!
            Node sub = null, sup = null;
            while (pos < end && (m[pos] == '_' || m[pos] == '^'))
            {
                char kind = m[pos++];
                string arg = ReadBrace(m, ref pos);
                int p2 = 0;
                Node sn = ParseMathSeq(arg, ref p2, arg.Length);
                if (kind == '_') sub = sn; else sup = sn;
            }
            if (sub != null || sup != null)
                seq.Kids.Add(new ScriptNode { Base = atom, Sub = sub, Sup = sup });
            else
                seq.Kids.Add(atom);
        }
        return seq;
    }

    public static SizeF Measure(Graphics g, string markup, float px, bool bold = false)
    {
        var ast = Parse(markup);
        ast.Measure(g, px, bold, false);
        return new SizeF(ast.W, ast.Asc + ast.Desc);
    }

    // align: 0 = Left, 1 = Center, 2 = Right
    public static void Draw(Graphics g, string markup, float px, bool bold, Color col, RectangleF box, int align = 1)
    {
        string[] lines = markup.Split('\n');
        var asts = new Node[lines.Length];
        float totalH = 0;
        float lineGap = px * 0.22f;
        for (int i = 0; i < lines.Length; i++)
        {
            asts[i] = Parse(lines[i]);
            asts[i].Measure(g, px, bold, false);
            totalH += asts[i].Asc + asts[i].Desc;
            if (i > 0) totalH += lineGap;
        }
        float curY = box.Y + (box.Height - totalH) / 2f;
        for (int i = 0; i < lines.Length; i++)
        {
            var a = asts[i];
            float x = box.X;
            if (align == 1) x = box.X + (box.Width - a.W) / 2f;
            else if (align == 2) x = box.Right - a.W;
            float baselineY = curY + a.Asc;
            a.Draw(g, x, baselineY, px, bold, false, col);
            curY += a.Asc + a.Desc + lineGap;
        }
    }
}
