using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public static class SimplePdfMerger
{
    // Clean, binary-safe PDF 1.4 merger for Chromium/Skia PDFs (plain N 0 obj, no /ObjStm)
    public static void Merge(string[] inputPdfs, string outputPdf)
    {
        var enc = Encoding.GetEncoding("ISO-8859-1");
        var outMs = new MemoryStream();
        Action<string> writeStr = s => { byte[] b = enc.GetBytes(s); outMs.Write(b, 0, b.Length); };

        writeStr("%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");

        var offsets = new Dictionary<int, long>();
        var allPageObjIds = new List<int>();
        int nextObjId = 3; // 1 = Catalog, 2 = unified Pages tree

        foreach (string pdfPath in inputPdfs)
        {
            byte[] raw = File.ReadAllBytes(pdfPath);
            string txt = enc.GetString(raw);

            // Parse xref table (match standalone "\nxref" BEFORE "trailer", NOT "startxref"!)
            int trailerPos = txt.LastIndexOf("trailer");
            int xrefPos = trailerPos > 0 ? txt.LastIndexOf("\nxref", trailerPos) : -1;
            if (xrefPos < 0 && trailerPos > 0) xrefPos = txt.LastIndexOf("\rxref", trailerPos);
            if (xrefPos >= 0) xrefPos++; // step past leading newline
            if (xrefPos < 0 || trailerPos < 0 || trailerPos <= xrefPos) throw new Exception("Unsupported PDF (no classic xref): " + pdfPath);

            // Find all "N 0 obj" headers and their exact start offsets using xref entries
            var objStarts = new SortedDictionary<long, int>();
            string xrefBlock = txt.Substring(xrefPos, trailerPos - xrefPos);
            var lines = xrefBlock.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int curId = 0;
            foreach (string ln in lines)
            {
                string t = ln.Trim();
                if (t == "xref") continue;
                var mHdr = Regex.Match(t, @"^(\d+)\s+(\d+)$");
                if (mHdr.Success) { curId = int.Parse(mHdr.Groups[1].Value); continue; }
                var mEnt = Regex.Match(t, @"^(\d{10})\s+(\d{5})\s+([nf])$");
                if (mEnt.Success)
                {
                    if (mEnt.Groups[3].Value == "n")
                    {
                        long off = long.Parse(mEnt.Groups[1].Value);
                        if (off > 0) objStarts[off] = curId;
                    }
                    curId++;
                }
            }

            // Extract raw bytes of each object by scanning from offset to "endobj"
            var oldToNew = new Dictionary<int, int>();
            var objBodies = new Dictionary<int, byte[]>();
            var pagesKidsMap = new Dictionary<int, List<int>>();
            var pagesIds = new HashSet<int>();
            var leafPageIds = new HashSet<int>();
            int rootPagesId = -1;

            var startList = new List<KeyValuePair<long, int>>(objStarts);
            for (int idx = 0; idx < startList.Count; idx++)
            {
                long st = startList[idx].Key;
                int oid = startList[idx].Value;
                long limit = (idx + 1 < startList.Count) ? startList[idx + 1].Key : xrefPos;
                if (limit <= st) continue;
                string slice = txt.Substring((int)st, (int)(limit - st));
                var mHdrObj = Regex.Match(slice, @"^\s*\d+\s+\d+\s+obj\b");
                if (!mHdrObj.Success) continue;
                int hdrEnd = mHdrObj.Index + mHdrObj.Length;
                int endPos = slice.LastIndexOf("endobj");
                if (endPos < hdrEnd) continue;
                int bodyStart = (int)st + hdrEnd;
                int bodyLen = endPos - hdrEnd;
                byte[] bodyBytes = new byte[bodyLen];
                Array.Copy(raw, bodyStart, bodyBytes, 0, bodyLen);
                string bodyStr = enc.GetString(bodyBytes);

                if (Regex.IsMatch(bodyStr, @"/Type\s*/Catalog\b"))
                {
                    var mp = Regex.Match(bodyStr, @"/Pages\s+(\d+)\s+0\s+R\b");
                    if (mp.Success) rootPagesId = int.Parse(mp.Groups[1].Value);
                    continue;
                }
                if (Regex.IsMatch(bodyStr, @"/Type\s*/Pages\b"))
                {
                    pagesIds.Add(oid);
                    var kids = new List<int>();
                    var mk = Regex.Match(bodyStr, @"/Kids\s*\[([^\]]*)\]", RegexOptions.Singleline);
                    if (mk.Success)
                    {
                        foreach (Match r in Regex.Matches(mk.Groups[1].Value, @"(\d+)\s+0\s+R"))
                            kids.Add(int.Parse(r.Groups[1].Value));
                    }
                    pagesKidsMap[oid] = kids;
                    continue;
                }
                if (Regex.IsMatch(bodyStr, @"/Type\s*/Page\b(?!s)"))
                    leafPageIds.Add(oid);

                objBodies[oid] = bodyBytes;
                oldToNew[oid] = nextObjId++;
            }

            // Recursively traverse /Pages tree from rootPagesId to get EXACT ordered leaf pages
            var orderedLeafPages = new List<int>();
            Action<int> walkPages = null;
            walkPages = nodeId =>
            {
                if (leafPageIds.Contains(nodeId)) { orderedLeafPages.Add(nodeId); return; }
                List<int> kids;
                if (pagesKidsMap.TryGetValue(nodeId, out kids))
                    foreach (int k in kids) walkPages(k);
            };
            if (rootPagesId > 0) walkPages(rootPagesId);
            if (orderedLeafPages.Count == 0) orderedLeafPages.AddRange(leafPageIds);
            foreach (int pid in orderedLeafPages)
                if (oldToNew.ContainsKey(pid)) allPageObjIds.Add(oldToNew[pid]);

            // Rewrite indirect references inside dictionary/non-stream parts of each object (keeping binary streams untouched!)
            foreach (var kv in objBodies)
            {
                int oldId = kv.Key;
                int newId = oldToNew[oldId];
                byte[] bBytes = kv.Value;
                string bStr = enc.GetString(bBytes);

                int streamIdx = bStr.IndexOf("stream");
                string dictPart = (streamIdx >= 0) ? bStr.Substring(0, streamIdx) : bStr;

                // Rewrite /Parent <any pagesId> 0 R -> /Parent 2 0 R, and all other N 0 R -> mappedId 0 R
                string rewrittenDict = Regex.Replace(dictPart, @"(\d+)\s+0\s+R\b", m =>
                {
                    int refOld = int.Parse(m.Groups[1].Value);
                    if (pagesIds.Contains(refOld)) return "2 0 R";
                    int refNew;
                    if (oldToNew.TryGetValue(refOld, out refNew)) return refNew + " 0 R";
                    return "0 0 R";
                });

                offsets[newId] = outMs.Position;
                writeStr(newId + " 0 obj");
                writeStr(rewrittenDict);
                if (streamIdx >= 0)
                {
                    outMs.Write(bBytes, streamIdx, bBytes.Length - streamIdx);
                }
                writeStr("\nendobj\n");
            }
        }

        // Object 1: Catalog
        offsets[1] = outMs.Position;
        writeStr("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

        // Object 2: Unified Pages
        offsets[2] = outMs.Position;
        var sbKids = new StringBuilder();
        foreach (int pid in allPageObjIds) sbKids.Append(pid).Append(" 0 R ");
        writeStr("2 0 obj\n<< /Type /Pages /Kids [ " + sbKids.ToString() + "] /Count " + allPageObjIds.Count + " >>\nendobj\n");

        // XRef table
        long finalXrefPos = outMs.Position;
        writeStr("xref\n0 " + nextObjId + "\n");
        writeStr("0000000000 65535 f \n");
        for (int id = 1; id < nextObjId; id++)
        {
            long off = offsets.ContainsKey(id) ? offsets[id] : 0;
            writeStr(off.ToString("D10") + " 00000 n \n");
        }
        writeStr("trailer\n<< /Size " + nextObjId + " /Root 1 0 R >>\nstartxref\n" + finalXrefPos + "\n%%EOF\n");

        File.WriteAllBytes(outputPdf, outMs.ToArray());
    }
}
