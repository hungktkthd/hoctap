using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace HaUIThesis
{
    public class TocEntry
    {
        public int Level; // 0=Front/Unnumbered H1, 1=Chapter H1, 2=H2, 3=H3
        public string BookmarkId;
        public string Title;
        public string PageStr;
    }

    public class CaptionEntry
    {
        public string Kind;  // "Bảng" or "Hình"
        public string Label; // e.g. "Bảng 1.1:" or "Hình 1.1:"
        public string Title;
        public string BookmarkId;
        public string PageStr;
    }

    // Native OOXML OMML + synchronized HTML Math representation (14pt Cambria Math / Times New Roman)
    public class MathExpr
    {
        public string Omml;
        public string Html;
        public MathExpr(string omml, string html) { Omml = omml; Html = html; }
    }

    public static class M
    {
        static string Esc(string s)
        {
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        public static MathExpr Var(string s)
        {
            string e = Esc(s);
            string omml = "<m:r><w:rPr><w:rFonts w:ascii=\"Cambria Math\" w:hAnsi=\"Cambria Math\" w:cs=\"Cambria Math\"/><w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/></w:rPr><m:t>" + e + "</m:t></m:r>";
            return new MathExpr(omml, "<i>" + e + "</i>");
        }

        public static MathExpr Txt(string s)
        {
            string e = Esc(s);
            string omml = "<m:r><m:rPr><m:nor/></m:rPr><w:rPr><w:rFonts w:ascii=\"Cambria Math\" w:hAnsi=\"Cambria Math\" w:cs=\"Cambria Math\"/><w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/></w:rPr><m:t xml:space=\"preserve\">" + e + "</m:t></m:r>";
            return new MathExpr(omml, "<span class=\"mn\">" + e + "</span>");
        }

        public static MathExpr Op(string s)
        {
            string e = Esc(s);
            string omml = "<m:r><m:rPr><m:sty m:val=\"p\"/></m:rPr><w:rPr><w:rFonts w:ascii=\"Cambria Math\" w:hAnsi=\"Cambria Math\" w:cs=\"Cambria Math\"/><w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/></w:rPr><m:t xml:space=\"preserve\">" + e + "</m:t></m:r>";
            string h = e;
            if (s == "=" || s == "+" || s == "−" || s == "-" || s == ">" || s == "<" || s == "≈" || s == "⇒" || s == "⇔" || s == "≤" || s == "≥" || s == "≫" || s == "∝" || s == "÷")
                h = " " + e + " ";
            return new MathExpr(omml, "<span class=\"mo\">" + h + "</span>");
        }

        public static MathExpr Cat(params MathExpr[] parts)
        {
            var sbO = new StringBuilder();
            var sbH = new StringBuilder();
            foreach (var p in parts) { sbO.Append(p.Omml); sbH.Append(p.Html); }
            return new MathExpr(sbO.ToString(), sbH.ToString());
        }

        public static MathExpr Sub(MathExpr b, MathExpr sub)
        {
            string omml = "<m:sSub><m:e>" + b.Omml + "</m:e><m:sub>" + sub.Omml + "</m:sub></m:sSub>";
            return new MathExpr(omml, b.Html + "<sub>" + sub.Html + "</sub>");
        }

        public static MathExpr Sup(MathExpr b, MathExpr sup)
        {
            string omml = "<m:sSup><m:e>" + b.Omml + "</m:e><m:sup>" + sup.Omml + "</m:sup></m:sSup>";
            return new MathExpr(omml, b.Html + "<sup>" + sup.Html + "</sup>");
        }

        public static MathExpr SubSup(MathExpr b, MathExpr sub, MathExpr sup)
        {
            string omml = "<m:sSubSup><m:e>" + b.Omml + "</m:e><m:sub>" + sub.Omml + "</m:sub><m:sup>" + sup.Omml + "</m:sup></m:sSubSup>";
            return new MathExpr(omml, "<span class=\"msubsup\">" + b.Html + "<span class=\"scripts\"><span class=\"ms\">" + sup.Html + "</span><span class=\"mb\">" + sub.Html + "</span></span></span>");
        }

        public static MathExpr Dot(MathExpr b)
        {
            string omml = "<m:acc><m:accPr><m:chr m:val=\"\u02D9\"/></m:accPr><m:e>" + b.Omml + "</m:e></m:acc>";
            return new MathExpr(omml, "<span class=\"mdot\">" + b.Html + "</span>");
        }

        public static MathExpr Frac(MathExpr num, MathExpr den)
        {
            string omml = "<m:f><m:num>" + num.Omml + "</m:num><m:den>" + den.Omml + "</m:den></m:f>";
            return new MathExpr(omml, "<span class=\"mfrac\"><span class=\"mnum\">" + num.Html + "</span><span class=\"mden\">" + den.Html + "</span></span>");
        }

        public static MathExpr Sqrt(MathExpr inner)
        {
            string omml = "<m:rad><m:radPr><m:degHide m:val=\"1\"/></m:radPr><m:deg/><m:e>" + inner.Omml + "</m:e></m:rad>";
            return new MathExpr(omml, "<span class=\"msqrt\">&radic;<span class=\"mrad\">" + inner.Html + "</span></span>");
        }

        public static MathExpr Paren(MathExpr inner, string beg = "(", string end = ")")
        {
            string omml = "<m:d><m:dPr><m:begChr m:val=\"" + Esc(beg) + "\"/><m:endChr m:val=\"" + Esc(end) + "\"/></m:dPr><m:e>" + inner.Omml + "</m:e></m:d>";
            return new MathExpr(omml, "<span class=\"mdelim\">" + Esc(beg) + inner.Html + Esc(end) + "</span>");
        }

        public static MathExpr Sys(params MathExpr[] rows)
        {
            var sbO = new StringBuilder();
            sbO.Append("<m:d><m:dPr><m:begChr m:val=\"{\"/><m:endChr m:val=\"\"/></m:dPr><m:e><m:eqArr>");
            var sbH = new StringBuilder();
            sbH.Append("<span class=\"msys\"><span class=\"mbrace\">{</span><span class=\"msysrows\">");
            foreach (var r in rows)
            {
                sbO.Append("<m:e>").Append(r.Omml).Append("</m:e>");
                sbH.Append("<span class=\"msysrow\">").Append(r.Html).Append("</span>");
            }
            sbO.Append("</m:eqArr></m:e></m:d>");
            sbH.Append("</span></span>");
            return new MathExpr(sbO.ToString(), sbH.ToString());
        }

        public static MathExpr Stack(params MathExpr[] rows)
        {
            var sbO = new StringBuilder();
            sbO.Append("<m:eqArr>");
            var sbH = new StringBuilder();
            sbH.Append("<span class=\"msysrows\" style=\"align-items:center;\">");
            foreach (var r in rows)
            {
                sbO.Append("<m:e>").Append(r.Omml).Append("</m:e>");
                sbH.Append("<span class=\"msysrow\" style=\"text-align:center;\">").Append(r.Html).Append("</span>");
            }
            sbO.Append("</m:eqArr>");
            sbH.Append("</span>");
            return new MathExpr(sbO.ToString(), sbH.ToString());
        }

        public static MathExpr DotSub(string ch, string sub, bool prime = false, bool subRoman = false)
        {
            if (prime)
                return SubSup(Dot(Var(ch)), subRoman ? Txt(sub) : Var(sub), Op("′"));
            return Sub(Dot(Var(ch)), subRoman ? Txt(sub) : Var(sub));
        }

        public static MathExpr VarSub(string ch, string sub, bool subRoman = false)
        {
            return Sub(Var(ch), subRoman ? Txt(sub) : Var(sub));
        }

        public static MathExpr PrimeSub(string ch, string sub, bool subRoman = false)
        {
            return SubSup(Var(ch), subRoman ? Txt(sub) : Var(sub), Op("′"));
        }

        public static MathExpr PrimeSubSq(string ch, string sub, bool subRoman = false)
        {
            return SubSup(Var(ch), subRoman ? Txt(sub) : Var(sub), Cat(Op("′"), Txt("2")));
        }
    }

    public class HaUIDocxBuilder
    {
        readonly StringBuilder _docBody = new StringBuilder();
        readonly StringBuilder _htmlBody = new StringBuilder();
        readonly List<Tuple<string, string>> _media = new List<Tuple<string, string>>(); // (relId, fullPath)
        public readonly List<TocEntry> TocEntries = new List<TocEntry>();
        public readonly List<CaptionEntry> TableEntries = new List<CaptionEntry>();
        public readonly List<CaptionEntry> FigureEntries = new List<CaptionEntry>();
        readonly Dictionary<string, string> _pageMap;

        int _nextBookmarkId = 1;
        int _nextPicId = 1;
        int _nextRelId = 10;
        bool _inHtmlSection = false;

        const string PLACEHOLDER_TOC_DOC = "<!--__TOC_PLACEHOLDER__-->";
        const string PLACEHOLDER_LOT_DOC = "<!--__LOT_PLACEHOLDER__-->";
        const string PLACEHOLDER_LOF_DOC = "<!--__LOF_PLACEHOLDER__-->";
        const string PLACEHOLDER_TOC_HTML = "<!--__TOC_HTML__-->";
        const string PLACEHOLDER_LOT_HTML = "<!--__LOT_HTML__-->";
        const string PLACEHOLDER_LOF_HTML = "<!--__LOF_HTML__-->";

        public HaUIDocxBuilder(Dictionary<string, string> pageMap = null)
        {
            _pageMap = pageMap ?? new Dictionary<string, string>();
        }

        string GetPage(string key, string fallback)
        {
            string val;
            if (_pageMap != null && _pageMap.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            return fallback;
        }

        static string XmlEsc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
        }

        static string HtmlEsc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        // Parse inline rich markup into native OOXML <w:r> runs AND synchronized HTML spans
        // Syntax: **bold**, *italic*, ~mathVar~, _{sub}, ^{sup}
        static void ParseInline(string text, int szHalfPt, bool baseBold, bool baseItalic, string colorHex, out string ooxmlRuns, out string htmlOut)
        {
            var sbW = new StringBuilder();
            var sbH = new StringBuilder();
            bool bold = baseBold;
            bool italic = baseItalic;

            Action<string, bool, bool, string> emit = (seg, b, it, vAlign) =>
            {
                if (string.IsNullOrEmpty(seg)) return;
                sbW.Append("<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/>");
                if (b) sbW.Append("<w:b/><w:bCs/>");
                if (it) sbW.Append("<w:i/><w:iCs/>");
                if (!string.IsNullOrEmpty(colorHex)) sbW.Append("<w:color w:val=\"").Append(colorHex).Append("\"/>");
                sbW.Append("<w:sz w:val=\"").Append(szHalfPt).Append("\"/><w:szCs w:val=\"").Append(szHalfPt).Append("\"/>");
                if (vAlign == "sub") sbW.Append("<w:vertAlign w:val=\"subscript\"/>");
                else if (vAlign == "sup") sbW.Append("<w:vertAlign w:val=\"superscript\"/>");
                sbW.Append("</w:rPr><w:t xml:space=\"preserve\">").Append(XmlEsc(seg)).Append("</w:t></w:r>");

                string h = HtmlEsc(seg);
                if (vAlign == "sub") h = "<sub>" + h + "</sub>";
                else if (vAlign == "sup") h = "<sup>" + h + "</sup>";
                if (it && !baseItalic) h = "<i>" + h + "</i>";
                if (b && !baseBold) h = "<b>" + h + "</b>";
                sbH.Append(h);
            };

            int i = 0, n = text.Length;
            var cur = new StringBuilder();
            Action flush = () => { if (cur.Length > 0) { emit(cur.ToString(), bold, italic, null); cur.Clear(); } };

            while (i < n)
            {
                if (i + 1 < n && text[i] == '*' && text[i + 1] == '*')
                {
                    flush(); bold = !bold; i += 2; continue;
                }
                if (text[i] == '*')
                {
                    flush(); italic = !italic; i++; continue;
                }
                if (text[i] == '~')
                {
                    int close = text.IndexOf('~', i + 1);
                    if (close > i)
                    {
                        flush();
                        emit(text.Substring(i + 1, close - i - 1), bold, true, null);
                        i = close + 1;
                        continue;
                    }
                }
                if (i + 1 < n && (text[i] == '_' || text[i] == '^') && text[i + 1] == '{')
                {
                    int close = text.IndexOf('}', i + 2);
                    if (close > i + 1)
                    {
                        flush();
                        string subTxt = text.Substring(i + 2, close - i - 2);
                        string vMode = (text[i] == '_') ? "sub" : "sup";
                        int j = 0;
                        while (j < subTxt.Length)
                        {
                            int tPos = subTxt.IndexOf('~', j);
                            if (tPos < 0)
                            {
                                emit(subTxt.Substring(j), bold, italic, vMode);
                                break;
                            }
                            if (tPos > j)
                                emit(subTxt.Substring(j, tPos - j), bold, italic, vMode);
                            int tEnd = subTxt.IndexOf('~', tPos + 1);
                            if (tEnd > tPos)
                            {
                                emit(subTxt.Substring(tPos + 1, tEnd - tPos - 1), bold, true, vMode);
                                j = tEnd + 1;
                            }
                            else
                            {
                                emit(subTxt.Substring(tPos), bold, italic, vMode);
                                break;
                            }
                        }
                        i = close + 1;
                        continue;
                    }
                }
                cur.Append(text[i]);
                i++;
            }
            flush();
            ooxmlRuns = sbW.ToString();
            htmlOut = sbH.ToString();
        }

        void OpenHtmlSection(string cssClass)
        {
            if (_inHtmlSection) _htmlBody.Append("</div>\n");
            _htmlBody.Append("<div class=\"").Append(cssClass).Append("\">\n");
            _inHtmlSection = true;
        }

        // ---- EXACT 2-SECTION HaUI COURSE ESSAY ARCHITECTURE (matching both sample files!) ----
        // Section 1: Single Cover Page with official HaUI Logo & thinThickSmallGap border, unnumbered.
        // Section 2: All content starting on Page 2 (continuous Arabic numbering centered at TOP).
        public void BuildSingleCoverPage(string logoFullPath)
        {
            OpenHtmlSection("sec-cover");
            _htmlBody.Append("<div class=\"cover-frame\">\n");

            Action<string, int, bool, bool, int, int> cp = (txt, pt, bold, italic, bef, aft) =>
            {
                string wRuns, hTxt;
                ParseInline(txt, pt * 2, bold, italic, "000000", out wRuns, out hTxt);
                _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"").Append(bef).Append("\" w:after=\"").Append(aft)
                    .Append("\" w:line=\"288\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>").Append(wRuns).Append("</w:p>\n");
                _htmlBody.Append("<p class=\"cp").Append(bold ? " b" : "").Append(italic ? " i" : "")
                    .Append("\" style=\"font-size:").Append(pt).Append("pt;margin-top:").Append(Math.Round(bef / 20.0, 1).ToString(CultureInfo.InvariantCulture))
                    .Append("pt;margin-bottom:").Append(Math.Round(aft / 20.0, 1).ToString(CultureInfo.InvariantCulture)).Append("pt;\">")
                    .Append(hTxt).Append("</p>\n");
            };

            cp("BỘ CÔNG THƯƠNG", 14, false, false, 180, 40);
            cp("ĐẠI HỌC CÔNG NGHIỆP HÀ NỘI", 14, true, false, 0, 260);

            // Embed official HaUI Yellow Logo centered (exact 3.65 cm square badge matching both samples!)
            string relId = "rIdImg" + (_nextRelId++);
            _media.Add(Tuple.Create(relId, logoFullPath));
            int pxW, pxH;
            using (var img = Image.FromFile(logoFullPath)) { pxW = img.Width; pxH = img.Height; }
            double aspect = (double)pxW / pxH;
            double hCm = 3.70;
            double wCm = hCm * aspect;
            long cx = (long)Math.Round(wCm * 360000.0);
            long cy = (long)Math.Round(hCm * 360000.0);
            int picId = _nextPicId++;

            _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"80\" w:after=\"360\" w:line=\"240\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
            _docBody.Append("<w:r><w:drawing><wp:inline distT=\"0\" distB=\"0\" distL=\"0\" distR=\"0\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\">");
            _docBody.Append("<wp:extent cx=\"").Append(cx).Append("\" cy=\"").Append(cy).Append("\"/>");
            _docBody.Append("<wp:effectExtent l=\"0\" t=\"0\" r=\"0\" b=\"0\"/>");
            _docBody.Append("<wp:docPr id=\"").Append(picId).Append("\" name=\"HaUI_Logo\"/>");
            _docBody.Append("<wp:cNvGraphicFramePr><a:graphicFrameLocks xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" noChangeAspect=\"1\"/></wp:cNvGraphicFramePr>");
            _docBody.Append("<a:graphic xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\"><a:graphicData uri=\"http://schemas.openxmlformats.org/drawingml/2006/picture\">");
            _docBody.Append("<pic:pic xmlns:pic=\"http://schemas.openxmlformats.org/drawingml/2006/picture\"><pic:nvPicPr><pic:cNvPr id=\"").Append(picId).Append("\" name=\"haui_logo.png\"/><pic:cNvPicPr/></pic:nvPicPr>");
            _docBody.Append("<pic:blipFill><a:blip r:embed=\"").Append(relId).Append("\"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>");
            _docBody.Append("<pic:spPr><a:xfrm><a:off x=\"0\" y=\"0\"/><a:ext cx=\"").Append(cx).Append("\" cy=\"").Append(cy).Append("\"/></a:xfrm><a:prstGeom prst=\"rect\"><a:avLst/></a:prstGeom></pic:spPr>");
            _docBody.Append("</pic:pic></a:graphicData></a:graphic></wp:inline></w:drawing></w:r></w:p>\n");

            string logoUri = "file:///" + logoFullPath.Replace("\\", "/");
            _htmlBody.Append("<div class=\"cover-logo\"><img src=\"").Append(logoUri)
                .Append("\" style=\"width:").Append(wCm.ToString("0.00", CultureInfo.InvariantCulture))
                .Append("cm;height:").Append(hCm.ToString("0.00", CultureInfo.InvariantCulture)).Append("cm;\"/></div>\n");

            cp("BÀI TIỂU LUẬN", 20, true, false, 160, 140);
            cp("HỌC PHẦN: MÁY ĐIỆN TRONG THIẾT BỊ TỰ ĐỘNG VÀ ĐIỀU KHIỂN", 14, true, false, 60, 320);
            cp("ĐỀ TÀI", 14, true, false, 60, 120);
            cp("NGHIÊN CỨU CHI TIẾT ĐỘNG CƠ KHÔNG ĐỒNG BỘ MỘT PHA", 15, true, false, 40, 40);
            cp("(SINGLE-PHASE INDUCTION MOTOR — IM 1 PHA)", 13, true, false, 0, 560);

            // Clean 4-column borderless metadata table matching Sample 1 & Sample 2 (colspan on rows without ID so IDs sit comfortably inside border!)
            var rows = new List<string[]> {
                new[] { "Giảng viên hướng dẫn", ":", "TS. Phí Hoàng Nhã", "" },
                new[] { "Nhóm học viên thực hiện", ":", "Nghiêm Đức Bình", "–  2026700059" },
                new[] { "", "", "Nguyễn Phi Hùng", "–  2026700235" },
                new[] { "Lớp / Ngành đào tạo", ":", "Cao học Kỹ thuật điện (8520201)", "" }
            };
            int[] colW = { 3300, 300, 2650, 2350 }; // Total = 8600 twips (comfortably centered inside cover border!)
            _docBody.Append("<w:tbl><w:tblPr><w:tblW w:w=\"8600\" w:type=\"dxa\"/><w:jc w:val=\"center\"/><w:tblBorders>");
            foreach (var b in new[] { "top", "left", "bottom", "right", "insideH", "insideV" })
                _docBody.Append("<w:").Append(b).Append(" w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\"/>");
            _docBody.Append("</w:tblBorders></w:tblPr><w:tblGrid>");
            foreach (int w in colW) _docBody.Append("<w:gridCol w:w=\"").Append(w).Append("\"/>");
            _docBody.Append("</w:tblGrid>");

            _htmlBody.Append("<table class=\"cover-meta\">\n");
            foreach (var r in rows)
            {
                bool spanRight = string.IsNullOrEmpty(r[3]);
                _docBody.Append("<w:tr>");
                _htmlBody.Append("<tr>");
                for (int c = 0; c < (spanRight ? 3 : 4); c++)
                {
                    int wCell = (spanRight && c == 2) ? (colW[2] + colW[3]) : colW[c];
                    string wTxt, hTxt;
                    ParseInline(r[c], 27, true, false, "000000", out wTxt, out hTxt);
                    _docBody.Append("<w:tc><w:tcPr><w:tcW w:w=\"").Append(wCell).Append("\" w:type=\"dxa\"/>");
                    if (spanRight && c == 2) _docBody.Append("<w:gridSpan w:val=\"2\"/>");
                    _docBody.Append("</w:tcPr><w:p><w:pPr><w:spacing w:before=\"50\" w:after=\"50\" w:line=\"276\" w:lineRule=\"auto\"/><w:jc w:val=\"left\"/></w:pPr>")
                        .Append(wTxt).Append("</w:p></w:tc>");
                    string cls = (c == 0) ? "cm-l" : (c == 1 ? "cm-c" : (c == 2 ? "cm-n" : "cm-id"));
                    _htmlBody.Append("<td class=\"").Append(cls).Append("\"").Append((spanRight && c == 2) ? " colspan=\"2\"" : "").Append(">").Append(hTxt).Append("</td>");
                }
                _docBody.Append("</w:tr>");
                _htmlBody.Append("</tr>\n");
            }
            _docBody.Append("</w:tbl>\n");
            _htmlBody.Append("</table>\n");

            // Bottom city/year strictly on Page 1
            string wBot, hBot;
            ParseInline("Hà Nội, 2026", 28, true, false, "000000", out wBot, out hBot);
            _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"1680\" w:after=\"0\" w:line=\"240\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>")
                .Append(wBot).Append("</w:p>\n");
            _htmlBody.Append("<p class=\"cp b cover-bottom\" style=\"font-size:14pt;\">").Append(hBot).Append("</p>\n");
            _htmlBody.Append("</div>\n");

            // Zero-height section-break carrier paragraph closing Section 1 (Cover) with exact Sample 1/2 border & margins
            _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"0\" w:after=\"0\" w:line=\"20\" w:lineRule=\"exact\"/><w:rPr><w:sz w:val=\"2\"/></w:rPr><w:sectPr>");
            _docBody.Append("<w:headerReference w:type=\"default\" r:id=\"rIdHdr1\"/>");
            _docBody.Append("<w:pgSz w:w=\"11906\" w:h=\"16838\"/>");
            _docBody.Append("<w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1701\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/>");
            _docBody.Append("<w:pgBorders>");
            _docBody.Append("<w:top w:val=\"thinThickSmallGap\" w:sz=\"24\" w:space=\"1\" w:color=\"000000\"/>");
            _docBody.Append("<w:left w:val=\"thinThickSmallGap\" w:sz=\"24\" w:space=\"4\" w:color=\"000000\"/>");
            _docBody.Append("<w:bottom w:val=\"thickThinSmallGap\" w:sz=\"24\" w:space=\"1\" w:color=\"000000\"/>");
            _docBody.Append("<w:right w:val=\"thickThinSmallGap\" w:sz=\"24\" w:space=\"4\" w:color=\"000000\"/>");
            _docBody.Append("</w:pgBorders>");
            _docBody.Append("</w:sectPr></w:pPr></w:p>\n");

            OpenHtmlSection("sec-main");
        }

        public void PageBreak()
        {
            _docBody.Append("<w:p><w:r><w:br w:type=\"page\"/></w:r></w:p>\n");
            _htmlBody.Append("<div class=\"page-break\"></div>\n");
        }

        // ---- HEADINGS (Exact Sample 1 & Sample 2 sizes: H1=16pt Bold Uppercase Centered, H2=14pt Bold, H3=14pt Bold Italic) ----
        public void AddFrontTitle(string title, bool pageBreakBefore = true, bool includeInToc = true)
        {
            string bm = "_Toc_" + (_nextBookmarkId++);
            int bmNum = _nextBookmarkId;
            if (includeInToc)
                TocEntries.Add(new TocEntry { Level = 0, BookmarkId = bm, Title = title });

            string wRuns, hTxt;
            ParseInline(title, 32, true, false, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Heading1\"/>");
            if (pageBreakBefore) _docBody.Append("<w:pageBreakBefore/>");
            _docBody.Append("<w:keepNext/><w:spacing w:before=\"0\" w:after=\"200\" w:line=\"320\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
            _docBody.Append("<w:bookmarkStart w:id=\"").Append(bmNum).Append("\" w:name=\"").Append(bm).Append("\"/>");
            _docBody.Append(wRuns);
            _docBody.Append("<w:bookmarkEnd w:id=\"").Append(bmNum).Append("\"/></w:p>\n");

            _htmlBody.Append("<h1 class=\"h1-center").Append(pageBreakBefore ? " pb-before" : "").Append("\" data-bm=\"").Append(bm).Append("\">").Append(hTxt).Append("</h1>\n");
        }

        public void AddChapter(string title, bool pageBreakBefore = true)
        {
            string bm = "_Toc_" + (_nextBookmarkId++);
            int bmNum = _nextBookmarkId;
            TocEntries.Add(new TocEntry { Level = 1, BookmarkId = bm, Title = title });

            string wRuns, hTxt;
            ParseInline(title, 32, true, false, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Heading1\"/>");
            if (pageBreakBefore) _docBody.Append("<w:pageBreakBefore/>");
            _docBody.Append("<w:keepNext/><w:spacing w:before=\"0\" w:after=\"200\" w:line=\"320\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
            _docBody.Append("<w:bookmarkStart w:id=\"").Append(bmNum).Append("\" w:name=\"").Append(bm).Append("\"/>");
            _docBody.Append(wRuns);
            _docBody.Append("<w:bookmarkEnd w:id=\"").Append(bmNum).Append("\"/></w:p>\n");

            _htmlBody.Append("<h1 class=\"h1-center").Append(pageBreakBefore ? " pb-before" : "").Append("\" data-bm=\"").Append(bm).Append("\">").Append(hTxt).Append("</h1>\n");
        }

        public void AddH2(string title)
        {
            string bm = "_Toc_" + (_nextBookmarkId++);
            int bmNum = _nextBookmarkId;
            TocEntries.Add(new TocEntry { Level = 2, BookmarkId = bm, Title = title });

            string wRuns, hTxt;
            ParseInline(title, 28, true, false, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Heading2\"/><w:keepNext/><w:spacing w:before=\"180\" w:after=\"80\" w:line=\"320\" w:lineRule=\"auto\"/><w:jc w:val=\"left\"/></w:pPr>");
            _docBody.Append("<w:bookmarkStart w:id=\"").Append(bmNum).Append("\" w:name=\"").Append(bm).Append("\"/>");
            _docBody.Append(wRuns);
            _docBody.Append("<w:bookmarkEnd w:id=\"").Append(bmNum).Append("\"/></w:p>\n");

            _htmlBody.Append("<h2 class=\"h2\" data-bm=\"").Append(bm).Append("\">").Append(hTxt).Append("</h2>\n");
        }

        // Heading 3: 14pt Bold Italic (matching BOTH Sample 1 & Sample 2!)
        public void AddH3(string title)
        {
            string bm = "_Toc_" + (_nextBookmarkId++);
            int bmNum = _nextBookmarkId;
            TocEntries.Add(new TocEntry { Level = 3, BookmarkId = bm, Title = title });

            string wRuns, hTxt;
            ParseInline(title, 28, true, true, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Heading3\"/><w:keepNext/><w:spacing w:before=\"140\" w:after=\"60\" w:line=\"320\" w:lineRule=\"auto\"/><w:jc w:val=\"left\"/></w:pPr>");
            _docBody.Append("<w:bookmarkStart w:id=\"").Append(bmNum).Append("\" w:name=\"").Append(bm).Append("\"/>");
            _docBody.Append(wRuns);
            _docBody.Append("<w:bookmarkEnd w:id=\"").Append(bmNum).Append("\"/></w:p>\n");

            _htmlBody.Append("<h3 class=\"h3\" data-bm=\"").Append(bm).Append("\">").Append(hTxt).Append("</h3>\n");
        }

        // Lettered sub-heading like Sample 1: "a) Lớp cảm nhận..." (14pt Italic, indented 0.75cm, not in TOC)
        public void AddSubItemHeading(string title)
        {
            string wRuns, hTxt;
            ParseInline(title, 28, false, true, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Normal\"/><w:keepNext/><w:spacing w:before=\"120\" w:after=\"60\" w:line=\"330\" w:lineRule=\"auto\"/><w:ind w:left=\"425\"/><w:jc w:val=\"left\"/></w:pPr>")
                .Append(wRuns).Append("</w:p>\n");
            _htmlBody.Append("<p class=\"p-subhead\">").Append(hTxt).Append("</p>\n");
        }

        // ---- BODY PARAGRAPHS (14pt Times New Roman, justified, 1.27cm first-line indent) ----
        public void AddPara(string text, bool firstLineIndent = true, bool keepNext = false, string align = "both", int afterTwips = 100)
        {
            string wRuns, hTxt;
            ParseInline(text, 28, false, false, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Normal\"/>");
            if (keepNext) _docBody.Append("<w:keepNext/>");
            _docBody.Append("<w:spacing w:before=\"0\" w:after=\"").Append(afterTwips).Append("\" w:line=\"336\" w:lineRule=\"auto\"/>");
            if (firstLineIndent) _docBody.Append("<w:ind w:firstLine=\"720\"/>");
            else _docBody.Append("<w:ind w:firstLine=\"0\"/>");
            _docBody.Append("<w:jc w:val=\"").Append(align).Append("\"/></w:pPr>").Append(wRuns).Append("</w:p>\n");

            string cls = "p-body" + (firstLineIndent ? " p-indent" : " p-noindent") + (align == "right" ? " p-right" : (align == "center" ? " p-center" : ""));
            string extraStyle = (afterTwips > 180) ? (" style=\"margin-bottom:" + Math.Round(afterTwips / 20.0, 1).ToString(CultureInfo.InvariantCulture) + "pt;\"") : "";
            _htmlBody.Append("<p class=\"").Append(cls).Append("\"").Append(extraStyle).Append(">").Append(hTxt).Append("</p>\n");
        }

        // Clean academic dash list item (used sparingly like Sample 1 page 8 Mục tiêu nghiên cứu)
        public void AddBullet(string text, int afterTwips = 60)
        {
            string wRuns, hTxt;
            ParseInline("–  " + text, 28, false, false, "000000", out wRuns, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Normal\"/><w:spacing w:before=\"0\" w:after=\"").Append(afterTwips)
                .Append("\" w:line=\"336\" w:lineRule=\"auto\"/><w:ind w:left=\"720\" w:hanging=\"280\"/><w:jc w:val=\"both\"/></w:pPr>")
                .Append(wRuns).Append("</w:p>\n");
            _htmlBody.Append("<p class=\"p-bullet\">").Append(hTxt).Append("</p>\n");
        }

        public void AddRefItem(string refNum, string text)
        {
            string wNum, hNum, wTxt, hTxt;
            ParseInline(refNum + "  ", 28, false, false, "000000", out wNum, out hNum);
            ParseInline(text, 28, false, false, "000000", out wTxt, out hTxt);
            _docBody.Append("<w:p><w:pPr><w:pStyle w:val=\"Normal\"/><w:spacing w:before=\"0\" w:after=\"120\" w:line=\"336\" w:lineRule=\"auto\"/>")
                .Append("<w:ind w:left=\"680\" w:hanging=\"680\"/><w:jc w:val=\"both\"/></w:pPr>")
                .Append(wNum).Append(wTxt).Append("</w:p>\n");
            _htmlBody.Append("<p class=\"p-ref\">").Append(hNum).Append(hTxt).Append("</p>\n");
        }

        // ---- NATIVE OMML DISPLAY EQUATION (centered 14pt Cambria Math + right-aligned (X.Y) [N] ref tag!) ----
        public void AddEquation(MathExpr expr, string eqNum, bool keepWithNext = false)
        {
            _docBody.Append("<w:tbl><w:tblPr><w:tblW w:w=\"8787\" w:type=\"dxa\"/><w:jc w:val=\"center\"/><w:tblBorders>");
            foreach (var b in new[] { "top", "left", "bottom", "right", "insideH", "insideV" })
                _docBody.Append("<w:").Append(b).Append(" w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\"/>");
            _docBody.Append("</w:tblBorders></w:tblPr><w:tblGrid><w:gridCol w:w=\"6987\"/><w:gridCol w:w=\"1800\"/></w:tblGrid>");
            _docBody.Append("<w:tr><w:trPr><w:cantSplit/></w:trPr>");

            _docBody.Append("<w:tc><w:tcPr><w:tcW w:w=\"6987\" w:type=\"dxa\"/><w:vAlign w:val=\"center\"/></w:tcPr>");
            _docBody.Append("<w:p><w:pPr>");
            if (keepWithNext) _docBody.Append("<w:keepNext/>");
            _docBody.Append("<w:spacing w:before=\"60\" w:after=\"60\" w:line=\"260\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
            _docBody.Append("<m:oMath>").Append(expr.Omml).Append("</m:oMath>");
            _docBody.Append("</w:p></w:tc>");

            string wNum, hNum;
            ParseInline(eqNum, 27, false, false, "000000", out wNum, out hNum);
            _docBody.Append("<w:tc><w:tcPr><w:tcW w:w=\"1800\" w:type=\"dxa\"/><w:vAlign w:val=\"center\"/></w:tcPr>");
            _docBody.Append("<w:p><w:pPr>");
            if (keepWithNext) _docBody.Append("<w:keepNext/>");
            _docBody.Append("<w:spacing w:before=\"60\" w:after=\"60\" w:line=\"260\" w:lineRule=\"auto\"/><w:jc w:val=\"right\"/></w:pPr>");
            _docBody.Append(wNum).Append("</w:p></w:tc>");
            _docBody.Append("</w:tr></w:tbl>\n");

            _htmlBody.Append("<table class=\"eq-tbl\"><tr><td class=\"eq-math\">").Append(expr.Html)
                .Append("</td><td class=\"eq-num\">").Append(hNum).Append("</td></tr></table>\n");
        }

        // ---- CLEAN ACADEMIC TABLE (Exact Sample 1 & Sample 2 style: centered Bold+Italic caption ABOVE, crisp black grid, white bold header!) ----
        public void AddTable(string label, string title, string[] headers, string[][] rows, int[] colWidthsTwips, string sourceText = null, bool registerInLot = true, double fontSizePt = 12.0)
        {
            int szHalfPt = (int)Math.Round(fontSizePt * 2.0);
            string bm = "_Lot_" + (_nextBookmarkId++);
            int bmNum = _nextBookmarkId;
            if (registerInLot)
                TableEntries.Add(new CaptionEntry { Kind = "Bảng", Label = label, Title = title, BookmarkId = bm });

            if (!string.IsNullOrEmpty(label))
            {
                string wL, hL, wT, hT;
                ParseInline(label + " ", 28, true, false, "000000", out wL, out hL);
                ParseInline(title, 28, false, true, "000000", out wT, out hT);
                _docBody.Append("<w:p><w:pPr><w:keepNext/><w:spacing w:before=\"140\" w:after=\"80\" w:line=\"276\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
                _docBody.Append("<w:bookmarkStart w:id=\"").Append(bmNum).Append("\" w:name=\"").Append(bm).Append("\"/>");
                _docBody.Append(wL).Append(wT);
                _docBody.Append("<w:bookmarkEnd w:id=\"").Append(bmNum).Append("\"/></w:p>\n");

                _htmlBody.Append("<p class=\"tbl-cap\" data-bm=\"").Append(bm).Append("\">").Append(hL).Append(hT).Append("</p>\n");
            }

            int totalW = 0;
            foreach (int w in colWidthsTwips) totalW += w;

            _docBody.Append("<w:tbl><w:tblPr><w:tblW w:w=\"").Append(totalW).Append("\" w:type=\"dxa\"/><w:jc w:val=\"center\"/>");
            _docBody.Append("<w:tblBorders>");
            foreach (var b in new[] { "top", "left", "bottom", "right", "insideH", "insideV" })
                _docBody.Append("<w:").Append(b).Append(" w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"000000\"/>");
            _docBody.Append("</w:tblBorders>");
            _docBody.Append("<w:tblCellMar><w:top w:w=\"65\" w:type=\"dxa\"/><w:left w:w=\"100\" w:type=\"dxa\"/><w:bottom w:w=\"65\" w:type=\"dxa\"/><w:right w:w=\"100\" w:type=\"dxa\"/></w:tblCellMar>");
            _docBody.Append("</w:tblPr><w:tblGrid>");
            foreach (int w in colWidthsTwips) _docBody.Append("<w:gridCol w:w=\"").Append(w).Append("\"/>");
            _docBody.Append("</w:tblGrid>");

            _htmlBody.Append("<table class=\"haui-tbl\" style=\"font-size:").Append(fontSizePt.ToString("0.#", CultureInfo.InvariantCulture)).Append("pt;\"><colgroup>");
            foreach (int w in colWidthsTwips)
                _htmlBody.Append("<col style=\"width:").Append(Math.Round(100.0 * w / totalW, 2).ToString(CultureInfo.InvariantCulture)).Append("%;\">");
            _htmlBody.Append("</colgroup><thead><tr>");

            // Clean white Bold header row (matching Sample 1 & Sample 2!)
            _docBody.Append("<w:tr><w:trPr><w:tblHeader/><w:cantSplit/></w:trPr>");
            for (int c = 0; c < headers.Length; c++)
            {
                string wH, hH;
                ParseInline(headers[c], szHalfPt, true, false, "000000", out wH, out hH);
                _docBody.Append("<w:tc><w:tcPr><w:tcW w:w=\"").Append(colWidthsTwips[c]).Append("\" w:type=\"dxa\"/><w:vAlign w:val=\"center\"/></w:tcPr>");
                _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"20\" w:after=\"20\" w:line=\"260\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>")
                    .Append(wH).Append("</w:p></w:tc>");
                _htmlBody.Append("<th>").Append(hH).Append("</th>");
            }
            _docBody.Append("</w:tr>");
            _htmlBody.Append("</tr></thead><tbody>");

            for (int r = 0; r < rows.Length; r++)
            {
                _docBody.Append("<w:tr><w:trPr><w:cantSplit/></w:trPr>");
                _htmlBody.Append("<tr>");
                for (int c = 0; c < rows[r].Length; c++)
                {
                    string wC, hC;
                    ParseInline(rows[r][c], szHalfPt, false, false, "000000", out wC, out hC);
                    _docBody.Append("<w:tc><w:tcPr><w:tcW w:w=\"").Append(colWidthsTwips[c]).Append("\" w:type=\"dxa\"/><w:vAlign w:val=\"center\"/></w:tcPr>");
                    _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"20\" w:after=\"20\" w:line=\"260\" w:lineRule=\"auto\"/><w:jc w:val=\"left\"/></w:pPr>")
                        .Append(wC).Append("</w:p></w:tc>");
                    _htmlBody.Append("<td>").Append(hC).Append("</td>");
                }
                _docBody.Append("</w:tr>");
                _htmlBody.Append("</tr>");
            }
            _docBody.Append("</w:tbl>\n");
            _htmlBody.Append("</tbody></table>\n");

            if (!string.IsNullOrEmpty(sourceText))
            {
                string wS, hS;
                ParseInline(sourceText, 24, false, true, "000000", out wS, out hS);
                _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"40\" w:after=\"120\" w:line=\"260\" w:lineRule=\"auto\"/><w:jc w:val=\"right\"/></w:pPr>")
                    .Append(wS).Append("</w:p>\n");
                _htmlBody.Append("<p class=\"tbl-src\">").Append(hS).Append("</p>\n");
            }
            else
            {
                _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"0\" w:after=\"80\" w:line=\"240\" w:lineRule=\"auto\"/></w:pPr></w:p>\n");
            }
        }

        // ---- ORIGINAL TEXTBOOK FIGURE (centered, Bold "Hình X.Y:" + Italic caption BELOW matching Sample 2!) ----
        public void AddFigure(string label, string title, string imgFullPath, double maxWidthCm = 14.8, double maxHeightCm = 9.8)
        {
            string relId = "rIdImg" + (_nextRelId++);
            _media.Add(Tuple.Create(relId, imgFullPath));

            int pxW, pxH;
            using (var img = Image.FromFile(imgFullPath)) { pxW = img.Width; pxH = img.Height; }
            double aspect = (double)pxW / pxH;
            double wCm = maxWidthCm;
            double hCm = wCm / aspect;
            if (hCm > maxHeightCm)
            {
                hCm = maxHeightCm;
                wCm = hCm * aspect;
            }
            long cx = (long)Math.Round(wCm * 360000.0);
            long cy = (long)Math.Round(hCm * 360000.0);
            int picId = _nextPicId++;

            string bm = "_Lof_" + (_nextBookmarkId++);
            int bmNum = _nextBookmarkId;
            string lofTitle = Regex.Replace(title, @"\s*\([^)]*\[\d+[^)]*\)\.?$", "");
            lofTitle = Regex.Replace(lofTitle, @"\s*\[\d+[^\]]*\](?:,\s*\[\d+[^\]]*\])*\.?$", "");
            lofTitle = lofTitle.TrimEnd('.');
            FigureEntries.Add(new CaptionEntry { Kind = "Hình", Label = label, Title = lofTitle, BookmarkId = bm });

            _docBody.Append("<w:p><w:pPr><w:keepNext/><w:spacing w:before=\"120\" w:after=\"60\" w:line=\"240\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
            _docBody.Append("<w:r><w:drawing><wp:inline distT=\"0\" distB=\"0\" distL=\"0\" distR=\"0\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\">");
            _docBody.Append("<wp:extent cx=\"").Append(cx).Append("\" cy=\"").Append(cy).Append("\"/>");
            _docBody.Append("<wp:effectExtent l=\"0\" t=\"0\" r=\"0\" b=\"0\"/>");
            _docBody.Append("<wp:docPr id=\"").Append(picId).Append("\" name=\"Picture ").Append(picId).Append("\"/>");
            _docBody.Append("<wp:cNvGraphicFramePr><a:graphicFrameLocks xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" noChangeAspect=\"1\"/></wp:cNvGraphicFramePr>");
            _docBody.Append("<a:graphic xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\"><a:graphicData uri=\"http://schemas.openxmlformats.org/drawingml/2006/picture\">");
            _docBody.Append("<pic:pic xmlns:pic=\"http://schemas.openxmlformats.org/drawingml/2006/picture\"><pic:nvPicPr><pic:cNvPr id=\"").Append(picId).Append("\" name=\"").Append(XmlEsc(Path.GetFileName(imgFullPath))).Append("\"/><pic:cNvPicPr/></pic:nvPicPr>");
            _docBody.Append("<pic:blipFill><a:blip r:embed=\"").Append(relId).Append("\"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>");
            _docBody.Append("<pic:spPr><a:xfrm><a:off x=\"0\" y=\"0\"/><a:ext cx=\"").Append(cx).Append("\" cy=\"").Append(cy).Append("\"/></a:xfrm><a:prstGeom prst=\"rect\"><a:avLst/></a:prstGeom></pic:spPr>");
            _docBody.Append("</pic:pic></a:graphicData></a:graphic></wp:inline></w:drawing></w:r></w:p>\n");

            string wL, hL, wT, hT;
            ParseInline(label + " ", 27, true, false, "000000", out wL, out hL);
            ParseInline(title, 27, false, true, "000000", out wT, out hT);
            _docBody.Append("<w:p><w:pPr><w:spacing w:before=\"20\" w:after=\"140\" w:line=\"276\" w:lineRule=\"auto\"/><w:jc w:val=\"center\"/></w:pPr>");
            _docBody.Append("<w:bookmarkStart w:id=\"").Append(bmNum).Append("\" w:name=\"").Append(bm).Append("\"/>");
            _docBody.Append(wL).Append(wT);
            _docBody.Append("<w:bookmarkEnd w:id=\"").Append(bmNum).Append("\"/></w:p>\n");

            string imgUri = "file:///" + imgFullPath.Replace("\\", "/");
            _htmlBody.Append("<div class=\"fig-block\" data-bm=\"").Append(bm).Append("\">");
            _htmlBody.Append("<img src=\"").Append(imgUri).Append("\" style=\"width:").Append(wCm.ToString("0.00", CultureInfo.InvariantCulture))
                .Append("cm;height:").Append(hCm.ToString("0.00", CultureInfo.InvariantCulture)).Append("cm;\"/>");
            _htmlBody.Append("<p class=\"fig-cap\">").Append(hL).Append(hT).Append("</p></div>\n");
        }

        public void InsertTocPlaceholder() { _docBody.Append(PLACEHOLDER_TOC_DOC); _htmlBody.Append(PLACEHOLDER_TOC_HTML); }
        public void InsertLotPlaceholder() { _docBody.Append(PLACEHOLDER_LOT_DOC); _htmlBody.Append(PLACEHOLDER_LOT_HTML); }
        public void InsertLofPlaceholder() { _docBody.Append(PLACEHOLDER_LOF_DOC); _htmlBody.Append(PLACEHOLDER_LOF_HTML); }

        string BuildTocRowDocx(string leftText, string pageStr, int indentTwips, bool bold, string bookmarkId, bool compact = false)
        {
            int sz = compact ? 23 : 26;
            string lineSp = compact ? "240" : "288";
            string aftSp = compact ? "10" : "44";
            string befSp = bold ? "60" : (compact ? "8" : "18");
            string wLeft, hLeft, wPg, hPg;
            ParseInline(leftText, sz, bold, false, "000000", out wLeft, out hLeft);
            ParseInline(pageStr, sz, bold, false, "000000", out wPg, out hPg);
            string rPrPg = "<w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/>" +
                           (bold ? "<w:b/><w:bCs/>" : "") + "<w:sz w:val=\"" + sz + "\"/><w:szCs w:val=\"" + sz + "\"/></w:rPr>";
            var sb = new StringBuilder();
            sb.Append("<w:p><w:pPr><w:tabs><w:tab w:val=\"right\" w:leader=\"dot\" w:pos=\"8787\"/></w:tabs>");
            sb.Append("<w:spacing w:before=\"").Append(befSp).Append("\" w:after=\"").Append(aftSp).Append("\" w:line=\"").Append(lineSp).Append("\" w:lineRule=\"auto\"/>");
            sb.Append("<w:ind w:left=\"").Append(indentTwips).Append("\"/></w:pPr>");
            sb.Append("<w:hyperlink w:anchor=\"").Append(bookmarkId).Append("\" w:history=\"1\">");
            sb.Append(wLeft);
            sb.Append("<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"").Append(sz).Append("\"/></w:rPr><w:tab/></w:r>");
            sb.Append("<w:r>").Append(rPrPg).Append("<w:fldChar w:fldCharType=\"begin\"/></w:r>");
            sb.Append("<w:r>").Append(rPrPg).Append("<w:instrText xml:space=\"preserve\"> PAGEREF ").Append(bookmarkId).Append(" \\h </w:instrText></w:r>");
            sb.Append("<w:r>").Append(rPrPg).Append("<w:fldChar w:fldCharType=\"separate\"/></w:r>");
            sb.Append(wPg);
            sb.Append("<w:r>").Append(rPrPg).Append("<w:fldChar w:fldCharType=\"end\"/></w:r>");
            sb.Append("</w:hyperlink></w:p>\n");
            return sb.ToString();
        }

        string BuildTocRowHtml(string leftText, string pageStr, int indentMm, bool bold, bool compact = false)
        {
            string wLeft, hLeft;
            ParseInline(leftText, compact ? 25 : 26, bold, false, "000000", out wLeft, out hLeft);
            return "<div class=\"toc-row" + (bold ? " toc-bold" : "") + (compact ? " toc-compact" : "") + "\" style=\"padding-left:" + indentMm + "mm;\">" +
                   "<span class=\"toc-t\">" + hLeft + "</span><span class=\"toc-dots\"></span><span class=\"toc-p\">" + HtmlEsc(pageStr) + "</span></div>\n";
        }

        void RenderLists(out string tocDoc, out string tocHtml, out string lotDoc, out string lotHtml, out string lofDoc, out string lofHtml)
        {
            var sd = new StringBuilder();
            var sh = new StringBuilder();
            sh.Append("<div class=\"toc-list\">\n");
            for (int idx = 0; idx < TocEntries.Count; idx++)
            {
                var e = TocEntries[idx];
                string pg = GetPage(e.BookmarkId, "2");
                int indTw = e.Level <= 1 ? 0 : (e.Level == 2 ? 360 : 720);
                int indMm = e.Level <= 1 ? 0 : (e.Level == 2 ? 6 : 12);
                bool b = (e.Level <= 2); // Sample 1 bolds Chapters + H2 in TOC!
                string rowXml = BuildTocRowDocx(e.Title, pg, indTw, b, e.BookmarkId);
                if (idx == 0)
                {
                    int pos = rowXml.IndexOf("<w:hyperlink");
                    rowXml = rowXml.Insert(pos, "<w:r><w:fldChar w:fldCharType=\"begin\"/></w:r><w:r><w:instrText xml:space=\"preserve\"> TOC \\o \"1-3\" \\h \\z \\u </w:instrText></w:r><w:r><w:fldChar w:fldCharType=\"separate\"/></w:r>");
                }
                if (idx == TocEntries.Count - 1)
                {
                    int pos = rowXml.LastIndexOf("</w:p>");
                    rowXml = rowXml.Insert(pos, "<w:r><w:fldChar w:fldCharType=\"end\"/></w:r>");
                }
                sd.Append(rowXml);
                sh.Append(BuildTocRowHtml(e.Title, pg, indMm, b));
            }
            sh.Append("</div>\n");
            tocDoc = sd.ToString(); tocHtml = sh.ToString();

            sd.Clear(); sh.Clear();
            sh.Append("<div class=\"toc-list\">\n");
            foreach (var t in TableEntries)
            {
                string pg = GetPage(t.BookmarkId, "2");
                sd.Append(BuildTocRowDocx(t.Label + " " + t.Title, pg, 0, false, t.BookmarkId));
                sh.Append(BuildTocRowHtml(t.Label + " " + t.Title, pg, 0, false));
            }
            sh.Append("</div>\n");
            lotDoc = sd.ToString(); lotHtml = sh.ToString();

            sd.Clear(); sh.Clear();
            sh.Append("<div class=\"toc-list\">\n");
            foreach (var f in FigureEntries)
            {
                string pg = GetPage(f.BookmarkId, "2");
                sd.Append(BuildTocRowDocx(f.Label + " " + f.Title, pg, 0, false, f.BookmarkId, true));
                sh.Append(BuildTocRowHtml(f.Label + " " + f.Title, pg, 0, false, true));
            }
            sh.Append("</div>\n");
            lofDoc = sd.ToString(); lofHtml = sh.ToString();
        }

        public void Save(string docxPath, string htmlPath)
        {
            string tocDoc, tocHtml, lotDoc, lotHtml, lofDoc, lofHtml;
            RenderLists(out tocDoc, out tocHtml, out lotDoc, out lotHtml, out lofDoc, out lofHtml);

            string bodyFinal = _docBody.ToString()
                .Replace(PLACEHOLDER_TOC_DOC, tocDoc)
                .Replace(PLACEHOLDER_LOT_DOC, lotDoc)
                .Replace(PLACEHOLDER_LOF_DOC, lofDoc);

            // Section 2 (Main body) exact Sample 1 & Sample 2 margins (T:2.5cm, R:2.0cm, B:2.0cm, L:3.5cm) + continuous numbering from 2!
            string mainSectPr =
                "<w:sectPr>" +
                "<w:headerReference w:type=\"default\" r:id=\"rIdHdr2\"/>" +
                "<w:pgSz w:w=\"11906\" w:h=\"16838\"/>" +
                "<w:pgMar w:top=\"1418\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1985\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/>" +
                "<w:pgNumType w:fmt=\"decimal\" w:start=\"2\"/>" +
                "</w:sectPr>";

            string documentXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<w:document xmlns:wpc=\"http://schemas.microsoft.com/office/word/2010/wordprocessingCanvas\" " +
                "xmlns:mc=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" " +
                "xmlns:o=\"urn:schemas-microsoft-com:office:office\" " +
                "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" " +
                "xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" " +
                "xmlns:v=\"urn:schemas-microsoft-com:vml\" " +
                "xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" " +
                "xmlns:w10=\"urn:schemas-microsoft-com:office:word\" " +
                "xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" " +
                "xmlns:w14=\"http://schemas.microsoft.com/office/word/2010/wordml\" " +
                "mc:Ignorable=\"w14\">\n<w:body>\n" +
                bodyFinal + mainSectPr + "\n</w:body>\n</w:document>";

            string stylesXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<w:styles xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:docDefaults><w:rPrDefault><w:rPr>" +
                "<w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/>" +
                "<w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/><w:lang w:val=\"vi-VN\"/>" +
                "</w:rPr></w:rPrDefault><w:pPrDefault><w:pPr><w:spacing w:after=\"100\" w:line=\"336\" w:lineRule=\"auto\"/></w:pPr></w:pPrDefault></w:docDefaults>" +
                "<w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\"><w:name w:val=\"Normal\"/>" +
                "<w:pPr><w:widowControl/><w:spacing w:after=\"100\" w:line=\"336\" w:lineRule=\"auto\"/><w:jc w:val=\"both\"/></w:pPr>" +
                "<w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/></w:rPr></w:style>" +
                "<w:style w:type=\"paragraph\" w:styleId=\"Heading1\"><w:name w:val=\"heading 1\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/>" +
                "<w:pPr><w:keepNext/><w:outlineLvl w:val=\"0\"/><w:jc w:val=\"center\"/></w:pPr>" +
                "<w:rPr><w:b/><w:bCs/><w:sz w:val=\"32\"/><w:szCs w:val=\"32\"/></w:rPr></w:style>" +
                "<w:style w:type=\"paragraph\" w:styleId=\"Heading2\"><w:name w:val=\"heading 2\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/>" +
                "<w:pPr><w:keepNext/><w:outlineLvl w:val=\"1\"/></w:pPr>" +
                "<w:rPr><w:b/><w:bCs/><w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/></w:rPr></w:style>" +
                "<w:style w:type=\"paragraph\" w:styleId=\"Heading3\"><w:name w:val=\"heading 3\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/>" +
                "<w:pPr><w:keepNext/><w:outlineLvl w:val=\"2\"/></w:pPr>" +
                "<w:rPr><w:b/><w:bCs/><w:i/><w:iCs/><w:sz w:val=\"28\"/><w:szCs w:val=\"28\"/></w:rPr></w:style>" +
                "<w:style w:type=\"character\" w:styleId=\"Hyperlink\"><w:name w:val=\"Hyperlink\"/><w:rPr><w:color w:val=\"000000\"/></w:rPr></w:style>" +
                "</w:styles>";

            string settingsXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<w:settings xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\">" +
                "<w:updateFields w:val=\"true\"/>" +
                "<w:defaultTabStop w:val=\"720\"/>" +
                "<m:mathPr><m:mathFont m:val=\"Cambria Math\"/><m:brkBin m:val=\"before\"/><m:brkBinSub m:val=\"--\"/><m:smallFrac m:val=\"0\"/><m:dispDef/><m:lMargin m:val=\"0\"/><m:rMargin m:val=\"0\"/><m:defJc m:val=\"centerGroup\"/><m:wrapIndent m:val=\"1440\"/><m:intLim m:val=\"subSup\"/><m:naryLim m:val=\"undOvr\"/></m:mathPr>" +
                "</w:settings>";

            string hdrEmpty =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<w:hdr xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:p/></w:hdr>";

            string hdrPageNum =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<w:hdr xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:p><w:pPr><w:jc w:val=\"center\"/><w:spacing w:before=\"0\" w:after=\"0\"/></w:pPr>" +
                "<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"26\"/></w:rPr><w:fldChar w:fldCharType=\"begin\"/></w:r>" +
                "<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"26\"/></w:rPr><w:instrText xml:space=\"preserve\"> PAGE </w:instrText></w:r>" +
                "<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"26\"/></w:rPr><w:fldChar w:fldCharType=\"separate\"/></w:r>" +
                "<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"26\"/></w:rPr><w:t>2</w:t></w:r>" +
                "<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"26\"/></w:rPr><w:fldChar w:fldCharType=\"end\"/></w:r>" +
                "</w:p></w:hdr>";

            string rootRels =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/>" +
                "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties\" Target=\"docProps/core.xml\"/>" +
                "<Relationship Id=\"rId3\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties\" Target=\"docProps/app.xml\"/>" +
                "</Relationships>";

            string appProps =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<Properties xmlns=\"http://schemas.openxmlformats.org/officeDocument/2006/extended-properties\">" +
                "<Application>Microsoft Office Word</Application>" +
                "<Company>Đại học Công nghiệp Hà Nội</Company>" +
                "</Properties>";

            string fontTableXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<w:fonts xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:font w:name=\"Times New Roman\"><w:charset w:val=\"A3\"/><w:family w:val=\"roman\"/><w:pitch w:val=\"variable\"/></w:font>" +
                "<w:font w:name=\"Cambria Math\"><w:charset w:val=\"00\"/><w:family w:val=\"roman\"/><w:pitch w:val=\"variable\"/></w:font>" +
                "</w:fonts>";

            string coreProps =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<cp:coreProperties xmlns:cp=\"http://schemas.openxmlformats.org/package/2006/metadata/core-properties\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\">" +
                "<dc:title>Nghiên cứu chi tiết Động cơ không đồng bộ một pha</dc:title>" +
                "<dc:creator>Nghiêm Đức Bình, Nguyễn Phi Hùng (HaUI)</dc:creator>" +
                "<dc:subject>Học phần EE7215 — Máy điện trong thiết bị tự động và điều khiển</dc:subject>" +
                "</cp:coreProperties>";

            var sbDocRels = new StringBuilder();
            sbDocRels.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n");
            sbDocRels.Append("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            sbDocRels.Append("<Relationship Id=\"rIdStyles\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>");
            sbDocRels.Append("<Relationship Id=\"rIdSettings\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings\" Target=\"settings.xml\"/>");
            sbDocRels.Append("<Relationship Id=\"rIdFontTable\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/fontTable\" Target=\"fontTable.xml\"/>");
            sbDocRels.Append("<Relationship Id=\"rIdHdr1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/header\" Target=\"header1.xml\"/>");
            sbDocRels.Append("<Relationship Id=\"rIdHdr2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/header\" Target=\"header2.xml\"/>");
            for (int i = 0; i < _media.Count; i++)
            {
                string mediaName = "media/img_" + (i + 1) + ".png";
                sbDocRels.Append("<Relationship Id=\"").Append(_media[i].Item1)
                    .Append("\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/image\" Target=\"").Append(mediaName).Append("\"/>");
            }
            sbDocRels.Append("</Relationships>");

            string contentTypes =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n" +
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Default Extension=\"png\" ContentType=\"image/png\"/>" +
                "<Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/>" +
                "<Override PartName=\"/word/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml\"/>" +
                "<Override PartName=\"/word/settings.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.settings+xml\"/>" +
                "<Override PartName=\"/word/fontTable.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.fontTable+xml\"/>" +
                "<Override PartName=\"/word/header1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.header+xml\"/>" +
                "<Override PartName=\"/word/header2.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.header+xml\"/>" +
                "<Override PartName=\"/docProps/core.xml\" ContentType=\"application/vnd.openxmlformats-package.core-properties+xml\"/>" +
                "<Override PartName=\"/docProps/app.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.extended-properties+xml\"/>" +
                "</Types>";

            if (File.Exists(docxPath)) File.Delete(docxPath);
            using (var zip = ZipFile.Open(docxPath, ZipArchiveMode.Create))
            {
                Action<string, string> writeStr = (entryName, content) =>
                {
                    var e = zip.CreateEntry(entryName, CompressionLevel.Optimal);
                    using (var sw = new StreamWriter(e.Open(), new UTF8Encoding(false))) sw.Write(content);
                };
                writeStr("[Content_Types].xml", contentTypes);
                writeStr("_rels/.rels", rootRels);
                writeStr("docProps/core.xml", coreProps);
                writeStr("docProps/app.xml", appProps);
                writeStr("word/document.xml", documentXml);
                writeStr("word/styles.xml", stylesXml);
                writeStr("word/settings.xml", settingsXml);
                writeStr("word/fontTable.xml", fontTableXml);
                writeStr("word/header1.xml", hdrEmpty);
                writeStr("word/header2.xml", hdrPageNum);
                writeStr("word/_rels/document.xml.rels", sbDocRels.ToString());

                for (int i = 0; i < _media.Count; i++)
                {
                    var e = zip.CreateEntry("word/media/img_" + (i + 1) + ".png", CompressionLevel.Optimal);
                    using (var fs = File.OpenRead(_media[i].Item2))
                    using (var es = e.Open())
                        fs.CopyTo(es);
                }
            }

            if (_inHtmlSection) _htmlBody.Append("</div>\n");
            string htmlContent = _htmlBody.ToString()
                .Replace(PLACEHOLDER_TOC_HTML, tocHtml)
                .Replace(PLACEHOLDER_LOT_HTML, lotHtml)
                .Replace(PLACEHOLDER_LOF_HTML, lofHtml);

            string fullHtml = BuildMirrorHtmlTemplate(htmlContent);
            Directory.CreateDirectory(Path.GetDirectoryName(htmlPath));
            File.WriteAllText(htmlPath, fullHtml, new UTF8Encoding(true));
        }

        string BuildMirrorHtmlTemplate(string bodyHtml)
        {
            return @"<!DOCTYPE html>
<html lang=""vi"">
<head>
<meta charset=""utf-8""/>
<title>Bài tiểu luận — Động cơ không đồng bộ một pha (HaUI)</title>
<style>
  @page { size: A4 portrait; margin: 2.5cm 2.0cm 2.0cm 3.5cm; }
  * { box-sizing: border-box; }
  body {
    font-family: 'Times New Roman', Times, serif;
    font-size: 14pt;
    line-height: 1.4;
    color: #000;
    margin: 0;
    padding: 0;
  }
  .page-break { break-after: page; height: 0; }
  .pb-before { break-before: page; }
  .cover-frame {
    border: 4.5pt double #000;
    outline: 1pt solid #000;
    outline-offset: -7pt;
    padding: 20pt 22pt 20pt 22pt;
    height: 25.4cm;
    display: flex;
    flex-direction: column;
    align-items: center;
  }
  .cover-logo { text-align: center; margin: 6pt 0 18pt 0; }
  .cover-logo img { display: block; margin: 0 auto; }
  .cover-bottom { margin-top: auto !important; padding-bottom: 6pt; }
  .cp { text-align: center; line-height: 1.3; margin: 0; }
  .cp.b { font-weight: bold; }
  .cp.i { font-style: italic; }
  .cover-meta { width: 92%; border-collapse: collapse; margin: 6pt auto 0 auto; font-size: 13pt; line-height: 1.42; font-weight: bold; }
  .cover-meta td { padding: 3.5pt 3pt; vertical-align: top; }
  .cover-meta .cm-l { width: 38%; white-space: nowrap; }
  .cover-meta .cm-c { width: 4%; text-align: center; }
  .cover-meta .cm-n { width: 32%; white-space: nowrap; }
  .cover-meta .cm-id { width: 26%; white-space: nowrap; }

  h1.h1-center {
    font-size: 16pt; font-weight: bold; text-align: center;
    margin: 0 0 12pt 0; line-height: 1.35; break-after: avoid;
  }
  h2.h2 {
    font-size: 14pt; font-weight: bold; text-align: left;
    margin: 12pt 0 6pt 0; line-height: 1.35; break-after: avoid;
  }
  h3.h3 {
    font-size: 14pt; font-weight: bold; font-style: italic; text-align: left;
    margin: 9pt 0 4pt 0; line-height: 1.35; break-after: avoid;
  }
  p.p-subhead {
    font-size: 14pt; font-style: italic; text-align: left;
    margin: 8pt 0 4pt 0; padding-left: 0.75cm; line-height: 1.35; break-after: avoid;
  }
  p.p-body { text-align: justify; margin: 0 0 5.5pt 0; line-height: 1.4; orphans: 2; widows: 2; }
  p.p-indent { text-indent: 1.27cm; }
  p.p-noindent { text-indent: 0; }
  p.p-right { text-align: right; text-indent: 0; }
  p.p-center { text-align: center; text-indent: 0; }
  p.p-bullet { text-align: justify; margin: 0 0 3.5pt 0; padding-left: 1.27cm; text-indent: -0.49cm; line-height: 1.4; }
  p.p-ref { text-align: justify; margin: 0 0 6pt 0; padding-left: 1.2cm; text-indent: -1.2cm; line-height: 1.4; }

  /* Equations — 14pt centered math + right-aligned (X.Y) [N] */
  .eq-tbl { width: 100%; border-collapse: collapse; margin: 4pt 0 6pt 0; break-inside: avoid; }
  .eq-tbl td { border: none; padding: 2pt 0; vertical-align: middle; }
  .eq-math { width: 80%; text-align: center; font-family: 'Times New Roman', serif; font-size: 13.5pt; line-height: 1.25; }
  .eq-num { width: 20%; text-align: right; font-family: 'Times New Roman', serif; font-size: 13pt; white-space: nowrap; }
  .mn { font-style: normal; }
  .mo { font-style: normal; }
  .mfrac { display: inline-flex; flex-direction: column; align-items: stretch; vertical-align: middle; margin: 0 2pt; line-height: 1.1; text-align: center; }
  .mfrac .mfrac { font-size: 0.86em; margin: 0 1pt; }
  .mnum { border-bottom: 0.85pt solid #000; padding: 0 4pt 1.5pt 4pt; text-align: center; }
  .mden { padding: 1.5pt 4pt 0 4pt; text-align: center; }
  .mdot { position: relative; display: inline-block; }
  .mdot::before { content: '\02D9'; position: absolute; top: -0.45em; left: 54%; transform: translateX(-50%); font-style: normal; font-weight: bold; }
  .msubsup { display: inline-flex; align-items: center; vertical-align: baseline; }
  .scripts { display: inline-flex; flex-direction: column; align-items: flex-start; font-size: 0.72em; line-height: 0.95; margin-left: 1pt; }
  .msqrt { display: inline-flex; align-items: center; }
  .mrad { border-top: 0.8pt solid #000; padding: 0 2pt; }
  .msys { display: inline-flex; align-items: center; }
  .mbrace { font-size: 2.4em; font-weight: 100; line-height: 0.85; margin-right: 5pt; }
  .msysrows { display: inline-flex; flex-direction: column; align-items: flex-start; gap: 5pt; }
  .msysrow { display: block; text-align: left; }

  /* Tables — Clean black-bordered white-header academic style matching Sample 1 & Sample 2! */
  p.tbl-cap { font-size: 13.5pt; margin: 9pt 0 4pt 0; line-height: 1.3; break-after: avoid; text-align: center; }
  table.haui-tbl { width: 100%; border-collapse: collapse; margin: 0 0 3pt 0; line-height: 1.25; }
  table.haui-tbl th, table.haui-tbl td { border: 0.6pt solid #000; padding: 4pt 6pt; vertical-align: middle; }
  table.haui-tbl th { background: #fff; text-align: center; font-weight: bold; }
  table.haui-tbl tr { break-inside: avoid; }
  table.haui-tbl thead { display: table-header-group; }
  p.tbl-src { font-size: 11.5pt; font-style: italic; text-align: right; color: #000; margin: 2pt 0 9pt 0; line-height: 1.2; }

  /* Figures */
  .fig-block { text-align: center; margin: 6pt 0 8pt 0; break-inside: avoid; }
  .fig-block img { display: block; margin: 0 auto 4pt auto; max-width: 100%; }
  p.fig-cap { font-size: 13pt; text-align: center; margin: 0; line-height: 1.3; }

  /* TOC / LOT / LOF */
  .toc-list { width: 100%; }
  .toc-row { display: flex; align-items: flex-end; margin: 2pt 0; font-size: 13pt; line-height: 1.35; }
  .toc-compact { font-size: 11.2pt; line-height: 1.18; margin: 0.7pt 0; }
  .toc-bold { font-weight: bold; margin-top: 4pt; }
  .toc-t { flex: 0 1 auto; }
  .toc-dots { flex: 1 1 auto; border-bottom: 1pt dotted #000; margin: 0 4pt 3pt 4pt; min-width: 14pt; }
  .toc-p { flex: 0 0 auto; text-align: right; }
</style>
</head>
<body>
" + bodyHtml + @"
</body>
</html>";
        }
    }
}
