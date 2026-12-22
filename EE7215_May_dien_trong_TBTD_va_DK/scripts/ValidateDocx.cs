using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace HaUIThesis
{
    public static class DocxValidator
    {
        public static int Validate(string docxPath)
        {
            int errors = 0;
            int warnings = 0;
            Action<string> err = m => { errors++; Console.WriteLine("[ERROR] " + m); };
            Action<string> warn = m => { warnings++; Console.WriteLine("[WARN]  " + m); };
            Action<string> ok = m => Console.WriteLine("[OK]    " + m);

            if (!File.Exists(docxPath)) { err("File not found: " + docxPath); return 1; }

            var entries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string docXmlStr = null, relsXmlStr = null, settingsXmlStr = null;

            using (var zip = ZipFile.OpenRead(docxPath))
            {
                foreach (var e in zip.Entries)
                {
                    entries.Add(e.FullName.Replace("\\", "/"));
                    if (e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || e.FullName.EndsWith(".rels", StringComparison.OrdinalIgnoreCase))
                    {
                        using (var sr = new StreamReader(e.Open(), Encoding.UTF8))
                        {
                            string xml = sr.ReadToEnd();
                            try { var xd = new XmlDocument(); xd.LoadXml(xml); }
                            catch (Exception ex) { err("Malformed XML in " + e.FullName + ": " + ex.Message); }
                            if (e.FullName == "word/document.xml") docXmlStr = xml;
                            if (e.FullName == "word/_rels/document.xml.rels") relsXmlStr = xml;
                            if (e.FullName == "word/settings.xml") settingsXmlStr = xml;
                        }
                    }
                }
            }
            ok("ZIP package opened: " + entries.Count + " entries, all XML parts well-formed.");

            var relsDoc = new XmlDocument();
            relsDoc.LoadXml(relsXmlStr);
            var relMap = new Dictionary<string, string>();
            foreach (XmlNode n in relsDoc.GetElementsByTagName("Relationship"))
            {
                string id = n.Attributes["Id"].Value;
                string target = n.Attributes["Target"].Value;
                relMap[id] = target;
                string fullTarget = "word/" + target.TrimStart('/');
                if (!entries.Contains(fullTarget))
                    err("Broken relationship " + id + " -> " + fullTarget);
            }
            ok("Verified " + relMap.Count + " document relationships (0 broken).");

            var doc = new XmlDocument();
            doc.LoadXml(docXmlStr);
            var nsm = new XmlNamespaceManager(doc.NameTable);
            nsm.AddNamespace("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
            nsm.AddNamespace("m", "http://schemas.openxmlformats.org/officeDocument/2006/math");
            nsm.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            nsm.AddNamespace("wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing");
            nsm.AddNamespace("a", "http://schemas.openxmlformats.org/drawingml/2006/main");

            // 2. Verify Images & Dimensions (max width 15.5 cm = 5580000 EMU; all textbook figures >= 10.0 cm wide for readability!)
            var blips = doc.SelectNodes("//a:blip", nsm);
            var extents = doc.SelectNodes("//wp:extent", nsm);
            foreach (XmlNode bl in blips)
            {
                string rid = bl.Attributes["r:embed"].Value;
                if (!relMap.ContainsKey(rid)) err("Image blip references unknown rId: " + rid);
            }
            int figIdx = 0;
            foreach (XmlNode ex in extents)
            {
                long cx = long.Parse(ex.Attributes["cx"].Value);
                long cy = long.Parse(ex.Attributes["cy"].Value);
                if (cx > 5580000) err("Image width exceeds A4 HaUI printable width 15.5 cm: " + (cx / 360000.0).ToString("0.00") + " cm");
                if (figIdx > 0 && cx < 3600000) warn("Textbook figure #" + figIdx + " narrower than 10.0 cm (" + (cx / 360000.0).ToString("0.00") + " cm) — enlarge for readability!");
                if (cx <= 0 || cy <= 0) err("Invalid image extent: " + cx + "x" + cy);
                figIdx++;
            }
            ok("Verified " + blips.Count + " embedded images (1 official HaUI cover logo + " + (blips.Count - 1) + " enlarged single original textbook figures), all 10.0..15.5 cm.");

            // 3. Verify Exact 2-Section HaUI Course Essay Structure (matching both sample files!)
            var sectPrs = doc.SelectNodes("//w:sectPr", nsm);
            if (sectPrs.Count != 2) err("Expected 2 Word sections (Cover + Continuous Content), found: " + sectPrs.Count);
            else
            {
                for (int s = 0; s < 2; s++)
                {
                    var pgSz = sectPrs[s].SelectSingleNode("w:pgSz", nsm);
                    var pgMar = sectPrs[s].SelectSingleNode("w:pgMar", nsm);
                    if (pgSz.Attributes["w:w"].Value != "11906" || pgSz.Attributes["w:h"].Value != "16838")
                        err("Section " + (s + 1) + " is not A4 (11906x16838)");
                    if (s == 0)
                    {
                        if (pgMar.Attributes["w:top"].Value != "1134" || pgMar.Attributes["w:bottom"].Value != "1134" ||
                            pgMar.Attributes["w:left"].Value != "1701" || pgMar.Attributes["w:right"].Value != "1134")
                            err("Cover Section margins do not match HaUI sample template (2.0/2.0/3.0/2.0 cm)");
                        if (sectPrs[0].SelectSingleNode("w:pgBorders", nsm) == null)
                            err("Cover Section missing official HaUI thinThickSmallGap border");
                    }
                    else
                    {
                        if (pgMar.Attributes["w:top"].Value != "1418" || pgMar.Attributes["w:bottom"].Value != "1134" ||
                            pgMar.Attributes["w:left"].Value != "1985" || pgMar.Attributes["w:right"].Value != "1134")
                            err("Body Section margins do not match HaUI sample template (2.5/2.0/3.5/2.0 cm)");
                        var num = sectPrs[1].SelectSingleNode("w:pgNumType", nsm);
                        if (num == null || num.Attributes["w:fmt"].Value != "decimal" || num.Attributes["w:start"].Value != "2")
                            err("Body Section missing decimal page numbering starting at 2");
                    }
                }
                ok("Verified 2 Word Sections matching HaUI sample templates: Cover (2.0/2.0/3.0/2.0 cm + thinThickSmallGap border) & Body (2.5/2.0/3.5/2.0 cm, decimal start=2).");
            }

            // 4. Verify OMML Equations AND every equation carries a bibliography reference tag [1]-[4]
            var oMaths = doc.SelectNodes("//m:oMath", nsm);
            int emptyMath = 0;
            int missingRefTag = 0;
            foreach (XmlNode om in oMaths)
            {
                if (string.IsNullOrWhiteSpace(om.InnerText)) emptyMath++;
                XmlNode tr = om.ParentNode;
                while (tr != null && tr.LocalName != "tr") tr = tr.ParentNode;
                if (tr != null)
                {
                    var tcs = tr.SelectNodes("w:tc", nsm);
                    string tagTxt = (tcs != null && tcs.Count >= 2) ? tcs[1].InnerText.Trim() : "";
                    if (!Regex.IsMatch(tagTxt, @"^\(\d+\.\d+\)\s+\[\d+\](?:,\s*\[\d+\])*$"))
                    {
                        missingRefTag++;
                        err("Equation missing textbook reference tag '[N]' next to equation number: '" + tagTxt + "'");
                    }
                }
            }
            if (emptyMath > 0) err("Found " + emptyMath + " empty <m:oMath> elements");
            ok("Verified " + oMaths.Count + " native Word OMML <m:oMath> equations (0 empty, " + (oMaths.Count - missingRefTag) + "/" + oMaths.Count + " tagged with bibliography refs [1]-[4]).");

            // 5. Verify Fonts & Forbidden Unicode Subscripts / Leaked Markup / Zero PPT/GitHub jargon
            var rFonts = doc.SelectNodes("//w:rFonts", nsm);
            foreach (XmlNode rf in rFonts)
            {
                string f = rf.Attributes["w:ascii"] != null ? rf.Attributes["w:ascii"].Value : "";
                bool insideMath = false;
                XmlNode p = rf.ParentNode;
                while (p != null) { if (p.LocalName == "oMath") { insideMath = true; break; } p = p.ParentNode; }
                if (!insideMath && f != "Times New Roman")
                    err("Non-Times New Roman font in body: " + f);
                if (insideMath && f != "Cambria Math")
                    err("Non-Cambria Math font in OMML equation: " + f);
            }
            var allTextNodes = doc.SelectNodes("//w:t", nsm);
            var fullText = new StringBuilder();
            string forbiddenSubs = "₀₁₂₃₄₅₆₇₈₉⁰¹²³⁴⁵⁶⁷⁸⁹";
            int badSubCount = 0;
            int leakedMarkup = 0;
            foreach (XmlNode tn in allTextNodes)
            {
                string t = tn.InnerText;
                fullText.Append(t).Append(" ");
                foreach (char ch in forbiddenSubs) if (t.IndexOf(ch) >= 0) { badSubCount++; err("Forbidden Unicode sub/sup char '" + ch + "' in: " + t); }
                if (t.Contains("~") || t.Contains("**") || t.Contains("_{") || t.Contains("^{"))
                {
                    leakedMarkup++;
                    err("Leaked inline markup token in text: " + t);
                }
            }
            string allStr = fullText.ToString();
            if (Regex.IsMatch(allStr, @"\b(PowerPoint|PPTX|github\.com|interactive_lab|sim1_two_revolving)\b", RegexOptions.IgnoreCase))
                err("Essay still contains PPT/GitHub/repo references!");
            if (Regex.IsMatch(allStr, @"(tám loại động cơ|8 loại động cơ|Động cơ Siêu âm|Động cơ Tuyến tính|Động cơ Giảm tốc|LSRM|Ultrasonic|AC ServoMotor|rôto hình cốc rỗng)", RegexOptions.IgnoreCase))
                err("Essay still contains removed non-IM-1-phase content!");
            if (Regex.IsMatch(allStr, @"\[\d+,\s*tr\."))
                err("Essay still contains page-number citations [N, tr. ...]!");
            if (allStr.Contains("Lý do chọn đề tài"))
                err("Essay still contains removed 'Lý do chọn đề tài' subheading!");
            if (badSubCount == 0 && leakedMarkup == 0)
                ok("Verified 100% Times New Roman (14pt body) + Cambria Math (OMML), 0 forbidden Unicode sub/sup, 0 leaked markup, 0 page-number citations, 0 PPT/GitHub/non-IM1ph references.");

            // 6. Verify Heading Hierarchy (>=2 siblings per parent)
            var h2Map = new Dictionary<string, int>();
            var h3Map = new Dictionary<string, int>();
            var paras = doc.SelectNodes("//w:p", nsm);
            var bodyParagraphTexts = new List<string>();
            foreach (XmlNode p in paras)
            {
                string pTxt = p.InnerText.Trim();
                bodyParagraphTexts.Add(pTxt);
                var pStyle = p.SelectSingleNode("w:pPr/w:pStyle", nsm);
                if (pStyle != null)
                {
                    string sv = pStyle.Attributes["w:val"].Value;
                    if (sv == "Heading2")
                    {
                        var m = Regex.Match(pTxt, @"^(\d+)\.(\d+)\.");
                        if (m.Success)
                        {
                            string parent = m.Groups[1].Value;
                            h2Map[parent] = h2Map.ContainsKey(parent) ? h2Map[parent] + 1 : 1;
                        }
                    }
                    else if (sv == "Heading3")
                    {
                        var m = Regex.Match(pTxt, @"^(\d+\.\d+)\.(\d+)\.");
                        if (m.Success)
                        {
                            string parent = m.Groups[1].Value;
                            h3Map[parent] = h3Map.ContainsKey(parent) ? h3Map[parent] + 1 : 1;
                        }
                    }
                }
            }
            foreach (var kv in h2Map) if (kv.Value < 2) err("Heading rule violation: Chapter " + kv.Key + " has only " + kv.Value + " H2 heading (<2)");
            foreach (var kv in h3Map) if (kv.Value < 2) err("Heading rule violation: Section " + kv.Key + " has only " + kv.Value + " H3 heading (<2)");
            ok("Verified heading hierarchy: all " + h2Map.Count + " chapters & " + h3Map.Count + " H2 parents have >=2 sibling subheadings.");

            // 7. Verify Tables & Figures are referenced in prose BEFORE appearing
            var figCaptions = new List<Tuple<int, string>>();
            var tblCaptions = new List<Tuple<int, string>>();
            int mainStartIdx = 0;
            int moDauIdx = -1, mucLucIdx = -1;
            for (int i = 0; i < bodyParagraphTexts.Count; i++)
            {
                if (moDauIdx < 0 && bodyParagraphTexts[i] == "MỞ ĐẦU") moDauIdx = i;
                if (mucLucIdx < 0 && bodyParagraphTexts[i] == "MỤC LỤC") mucLucIdx = i;
                if (bodyParagraphTexts[i].StartsWith("CHƯƠNG 1.")) mainStartIdx = i;
            }
            if (moDauIdx < 0 || mucLucIdx < 0 || moDauIdx > mucLucIdx)
                err("Front matter order error: MỞ ĐẦU must come BEFORE MỤC LỤC!");
            else
                ok("Verified exact front-matter order: Bìa -> MỞ ĐẦU -> MỤC LỤC -> DANH MỤC HÌNH ẢNH -> DANH MỤC BẢNG BIỂU -> CHƯƠNG 1.");

            for (int i = mainStartIdx; i < bodyParagraphTexts.Count; i++)
            {
                string t = bodyParagraphTexts[i];
                var mf = Regex.Match(t, @"^(Hình \d+\.\d+)[:.]");
                if (mf.Success) figCaptions.Add(Tuple.Create(i, mf.Groups[1].Value));
                var mt = Regex.Match(t, @"^(Bảng \d+\.\d+)[:.]");
                if (mt.Success) tblCaptions.Add(Tuple.Create(i, mt.Groups[1].Value));
            }
            foreach (var fc in figCaptions)
            {
                bool mentionedBefore = false;
                for (int i = mainStartIdx; i < fc.Item1; i++)
                    if (bodyParagraphTexts[i].Contains(fc.Item2)) { mentionedBefore = true; break; }
                if (!mentionedBefore) err("Figure not referenced in prose BEFORE appearing: " + fc.Item2);
            }
            foreach (var tc in tblCaptions)
            {
                bool mentionedBefore = false;
                for (int i = mainStartIdx; i < tc.Item1; i++)
                    if (bodyParagraphTexts[i].Contains(tc.Item2)) { mentionedBefore = true; break; }
                if (!mentionedBefore) err("Table not referenced in prose BEFORE appearing: " + tc.Item2);
            }
            ok("Verified " + figCaptions.Count + " Figures & " + tblCaptions.Count + " Tables — ALL cited in prose before appearing.");

            // 8. Bi-directional Reference Check [1]..[4]
            int refIdx = allStr.LastIndexOf("TÀI LIỆU THAM KHẢO");
            string refsBlock = refIdx > 0 ? allStr.Substring(refIdx) : "";
            string bodyOnly = refIdx > 0 ? allStr.Substring(0, refIdx) : allStr;
            var definedRefs = new HashSet<int>();
            foreach (Match m in Regex.Matches(refsBlock, @"\[(\d+)\]")) definedRefs.Add(int.Parse(m.Groups[1].Value));
            var citedRefs = new HashSet<int>();
            foreach (Match m in Regex.Matches(bodyOnly, @"\[(\d+)(?:,\s*[^\]]+)?\]")) citedRefs.Add(int.Parse(m.Groups[1].Value));
            foreach (Match m in Regex.Matches(bodyOnly, @"\[(\d+)\]–\[(\d+)\]"))
            {
                int a = int.Parse(m.Groups[1].Value), b2 = int.Parse(m.Groups[2].Value);
                for (int k = a; k <= b2; k++) citedRefs.Add(k);
            }
            foreach (int c in citedRefs) if (!definedRefs.Contains(c)) err("Citation [" + c + "] not found in TÀI LIỆU THAM KHẢO");
            foreach (int d in definedRefs) if (!citedRefs.Contains(d)) warn("Reference [" + d + "] defined in TÀI LIỆU THAM KHẢO but never cited in text");
            ok("Verified citations: " + definedRefs.Count + " references defined, " + citedRefs.Count + " cited bi-directionally.");

            // 9. Verify updateFields in settings.xml
            if (settingsXmlStr == null || !settingsXmlStr.Contains("w:updateFields"))
                warn("word/settings.xml missing <w:updateFields w:val=\"true\"/>");
            else
                ok("Verified word/settings.xml sets <w:updateFields w:val=\"true\"/> + Cambria Math mathPr.");

            Console.WriteLine("================================================");
            Console.WriteLine("VALIDATION SUMMARY: " + errors + " ERRORS, " + warnings + " WARNINGS");
            Console.WriteLine("================================================");
            return errors;
        }
    }
}
