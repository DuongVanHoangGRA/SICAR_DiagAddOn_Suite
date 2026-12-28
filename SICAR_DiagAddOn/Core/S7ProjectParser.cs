using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SICAR_DiagAddOn.Core
{
    public sealed class SdfSymbolEntry
    {
        public string Symbol { get; set; }
        public string Address { get; set; }
        public string DataType { get; set; }
        public string Comment { get; set; }
    }

    public sealed class S7StlNetwork
    {
        public int NetworkNumber { get; set; }
        public int StepNumber { get; set; }
        public int NextStepNumber { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string TitleDe { get; set; }
        public List<string> Instructions { get; } = new List<string>();

        public string GetLocalizedTitle(bool preferGerman = false)
        {
            if (preferGerman && !string.IsNullOrWhiteSpace(TitleDe)) return TitleDe;
            if (!string.IsNullOrWhiteSpace(TitleEn)) return TitleEn;
            return Title ?? "";
        }
    }

    public sealed class S7BlockDefinition
    {
        public string BlockKind { get; set; } // "FB", "FC", "UDT", "DATA_BLOCK"
        public string BlockIdentifier { get; set; }
        public int BlockNumber { get; set; }
        public string Title { get; set; }
        public string Family { get; set; }
        public string Name { get; set; }
        public List<S7StlNetwork> Networks { get; } = new List<S7StlNetwork>();
    }

    public sealed class S7StationPackage
    {
        public string StationName { get; set; }
        public string S7lPath { get; set; }
        public string SdfPath { get; set; }
        public string IniPath { get; set; }
        public int Db979ArraySize { get; set; }
        public int Db995ArraySize { get; set; }
        public int Db996ArraySize { get; set; }
        public Dictionary<string, string> IniSettings { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public List<string> Keywords { get; } = new List<string>();
        public List<SdfSymbolEntry> Symbols { get; } = new List<SdfSymbolEntry>();
        public Dictionary<string, SdfSymbolEntry> SymbolByAddress { get; } = new Dictionary<string, SdfSymbolEntry>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, SdfSymbolEntry> SymbolByName { get; } = new Dictionary<string, SdfSymbolEntry>(StringComparer.OrdinalIgnoreCase);
        public List<S7BlockDefinition> Blocks { get; } = new List<S7BlockDefinition>();
    }

    public sealed class EvaluatedConditionLine
    {
        public string Operation { get; set; }
        public string Operand { get; set; }
        public string NormalizedAddress { get; set; }
        public string SymbolicName { get; set; }
        public string Comment { get; set; }
        public bool OperandState { get; set; }
        public bool LineSatisfied { get; set; }
        public bool CurrentRlo { get; set; }
        public bool IsOutputAssignment => Operation == "=" || Operation == "S" || Operation == "R";
        public bool IsMissingCondition => !LineSatisfied;

        public string FormatOperand(bool displaySym, bool displayWithoutDb)
        {
            string val = displaySym && !string.IsNullOrWhiteSpace(SymbolicName) ? SymbolicName : Operand;
            if (displayWithoutDb && !string.IsNullOrEmpty(val))
            {
                int dot = val.IndexOf('.');
                if (dot > 0 && (val.StartsWith("DB", StringComparison.OrdinalIgnoreCase) || val.IndexOf("_DB.", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    val = val.Substring(dot + 1);
                }
            }
            return val;
        }

        public string FormatDetailFooter()
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(SymbolicName))
                sb.Append(SymbolicName);
            else
                sb.Append(Operand);

            if (!string.IsNullOrWhiteSpace(Comment))
                sb.Append(" ( ").Append(Comment);

            if (!string.IsNullOrWhiteSpace(NormalizedAddress) &&
                !string.Equals(NormalizedAddress, SymbolicName, StringComparison.OrdinalIgnoreCase))
            {
                sb.Append(" (").Append(NormalizedAddress).Append(")");
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Reconstructs s7l_Sub.bas + diag_Sub_Bedg.bas:
    /// Parses .INI, .SDF (STEP 7 symbol table), and .S7L (DiagGen STL &amp; IF_2..IF_12 bundle)
    /// and computes live RLO (VKE) and missing interlock conditions (strBedFehlende).
    /// </summary>
    public static class S7ProjectParser
    {
        private static readonly Regex CsvRegex = new Regex("\"([^\"]*)\"", RegexOptions.Compiled);
        private static readonly Regex StepLabelPrefixRegex = new Regex(@"^([A-Za-z_][A-Za-z0-9_]*):\s*(.*)$", RegexOptions.Compiled);
        private static readonly Regex StepTitleNumberRegex = new Regex(@"^S(\d+)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex StlCondRegex = new Regex(@"^(A|AN|U|UN|O|ON|=|S|R)\s+(.+?)\s*;?$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex StlLoadConstRegex = new Regex(@"^L\s+(\d+)\s*;?$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex BlockNumRegex = new Regex(@"(\d+)", RegexOptions.Compiled);

        public static S7StationPackage LoadStationPackage(string projectDir)
        {
            if (!Directory.Exists(projectDir))
                throw new DirectoryNotFoundException("Station project directory not found: " + projectDir);

            string stationName = Path.GetFileName(projectDir.TrimEnd('\\', '/'));
            string s7l = Directory.GetFiles(projectDir, "*.s7l").FirstOrDefault();
            string sdf = Directory.GetFiles(projectDir, "*.sdf").FirstOrDefault();
            string ini = Directory.GetFiles(projectDir, "*.ini").FirstOrDefault();

            var pkg = new S7StationPackage
            {
                StationName = stationName,
                S7lPath = s7l,
                SdfPath = sdf,
                IniPath = ini
            };

            if (!string.IsNullOrEmpty(ini) && File.Exists(ini))
                ParseIni(ini, pkg);

            if (!string.IsNullOrEmpty(sdf) && File.Exists(sdf))
                ParseSdf(sdf, pkg);

            if (!string.IsNullOrEmpty(s7l) && File.Exists(s7l))
                ParseS7l(s7l, pkg);

            return pkg;
        }

        private static void ParseIni(string iniPath, S7StationPackage pkg)
        {
            foreach (string rawLine in File.ReadAllLines(iniPath, Encoding.Default))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("'")) continue;
                int quoteComment = line.IndexOf('\'');
                if (quoteComment > 0) line = line.Substring(0, quoteComment).Trim();

                int colon = line.IndexOf(':');
                if (colon > 0)
                {
                    string k = line.Substring(0, colon).Trim();
                    string v = line.Substring(colon + 1).Trim();
                    pkg.IniSettings[k] = v;
                }
            }
        }

        public static void ParseSdf(string sdfPath, S7StationPackage pkg)
        {
            foreach (string line in File.ReadAllLines(sdfPath, Encoding.Default))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                MatchCollection matches = CsvRegex.Matches(line);
                if (matches.Count >= 3)
                {
                    var entry = new SdfSymbolEntry
                    {
                        Symbol = matches[0].Groups[1].Value.Trim(),
                        Address = NormalizeAddress(matches[1].Groups[1].Value),
                        DataType = matches[2].Groups[1].Value.Trim(),
                        Comment = matches.Count >= 4 ? matches[3].Groups[1].Value.Trim() : ""
                    };
                    pkg.Symbols.Add(entry);
                    if (!string.IsNullOrEmpty(entry.Address) && !pkg.SymbolByAddress.ContainsKey(entry.Address))
                        pkg.SymbolByAddress[entry.Address] = entry;
                    if (!string.IsNullOrEmpty(entry.Symbol) && !pkg.SymbolByName.ContainsKey(entry.Symbol))
                        pkg.SymbolByName[entry.Symbol] = entry;
                }
            }
        }

        public static string NormalizeAddress(string rawAddr)
        {
            if (string.IsNullOrWhiteSpace(rawAddr)) return "";
            string up = Regex.Replace(rawAddr.Trim(), @"\s+", " ").ToUpperInvariant();
            // Canonicalize DBxxxx.DBX yyy.z -> DBxxxx.DBX yyy.z and E/A -> I/Q aliases handled at lookup
            up = Regex.Replace(up, @"^(DB\d+)\.DBX(\d+\.\d+)$", "$1.DBX $2");
            up = Regex.Replace(up, @"^([IQMEA])(\d+\.\d+)$", "$1 $2");
            return up;
        }

        public static SdfSymbolEntry ResolveSymbol(S7StationPackage pkg, string rawOperand)
        {
            if (pkg == null || string.IsNullOrWhiteSpace(rawOperand)) return null;
            string norm = NormalizeAddress(rawOperand);
            if (pkg.SymbolByAddress.TryGetValue(norm, out var s)) return s;

            string compact = norm.Replace(" ", "");
            if (pkg.SymbolByAddress.TryGetValue(compact, out s)) return s;

            // German <-> English mnemonic fallback (E <-> I, A <-> Q)
            if (norm.StartsWith("I ") && pkg.SymbolByAddress.TryGetValue("E " + norm.Substring(2), out s)) return s;
            if (norm.StartsWith("E ") && pkg.SymbolByAddress.TryGetValue("I " + norm.Substring(2), out s)) return s;
            if (norm.StartsWith("Q ") && pkg.SymbolByAddress.TryGetValue("A " + norm.Substring(2), out s)) return s;
            if (norm.StartsWith("A ") && pkg.SymbolByAddress.TryGetValue("Q " + norm.Substring(2), out s)) return s;

            string cleanSym = rawOperand.Trim('\"');
            if (pkg.SymbolByName.TryGetValue(cleanSym, out s)) return s;

            // Resolve DB number prefix if DB itself has a symbol name in SDF (e.g. DB 20000 -> STATION_IF_DB)
            int dot = norm.IndexOf('.');
            if (dot > 2 && norm.StartsWith("DB"))
            {
                string dbPart = "DB " + norm.Substring(2, dot - 2).Trim();
                if (pkg.SymbolByAddress.TryGetValue(dbPart, out var dbSym))
                {
                    return new SdfSymbolEntry
                    {
                        Symbol = $"{dbSym.Symbol}.{norm.Substring(dot + 1).Replace(" ", "")}",
                        Address = norm,
                        DataType = "BOOL",
                        Comment = dbSym.Comment
                    };
                }
            }

            if (norm == "M 3.0")
            {
                return new SdfSymbolEntry { Symbol = "RLO_0", Address = "M 3.0", DataType = "BOOL", Comment = "result of logic operation = 0" };
            }
            if (norm == "M 3.1")
            {
                return new SdfSymbolEntry { Symbol = "RLO_1", Address = "M 3.1", DataType = "BOOL", Comment = "result of logic operation = 1" };
            }

            return null;
        }

        public static void ParseS7l(string s7lPath, S7StationPackage pkg)
        {
            string[] lines = File.ReadAllLines(s7lPath, Encoding.Default);
            bool inKeywords = false;
            S7BlockDefinition currentBlock = null;
            S7StlNetwork currentNet = null;
            int netCounter = 0;
            int lastLoadedConst = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string trimmed = lines[i].Trim();

                if (trimmed.StartsWith("DB979ArrayGroesse ", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1), out int sz);
                    pkg.Db979ArraySize = sz;
                }
                else if (trimmed.StartsWith("DB995ArrayGroesse ", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1), out int sz);
                    pkg.Db995ArraySize = sz;
                }
                else if (trimmed.StartsWith("DB996ArrayGroesse ", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1), out int sz);
                    pkg.Db996ArraySize = sz;
                }

                if (trimmed.Equals("KEYWORDs_for_DiagAddOn", StringComparison.OrdinalIgnoreCase))
                {
                    inKeywords = true;
                    continue;
                }

                if (trimmed.StartsWith("TYPE ", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.StartsWith("FUNCTION_BLOCK ", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.StartsWith("FUNCTION ", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.StartsWith("DATA_BLOCK ", StringComparison.OrdinalIgnoreCase))
                {
                    inKeywords = false;
                    int sp = trimmed.IndexOf(' ');
                    string idStr = trimmed.Substring(sp + 1).Trim();
                    int blkNo = 0;
                    Match bm = BlockNumRegex.Match(idStr);
                    if (bm.Success) int.TryParse(bm.Groups[1].Value, out blkNo);

                    currentBlock = new S7BlockDefinition
                    {
                        BlockKind = trimmed.Substring(0, sp).ToUpperInvariant(),
                        BlockIdentifier = idStr,
                        BlockNumber = blkNo
                    };
                    pkg.Blocks.Add(currentBlock);
                    currentNet = null;
                    netCounter = 0;
                    continue;
                }

                if (trimmed.Equals("END_TYPE", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.Equals("END_FUNCTION_BLOCK", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.Equals("END_FUNCTION", StringComparison.OrdinalIgnoreCase) ||
                    trimmed.Equals("END_DATA_BLOCK", StringComparison.OrdinalIgnoreCase))
                {
                    currentBlock = null;
                    currentNet = null;
                    continue;
                }

                if (inKeywords)
                {
                    if (!string.IsNullOrEmpty(trimmed) && !trimmed.Contains("Number_of_keywords:"))
                        pkg.Keywords.Add(trimmed);
                    continue;
                }

                if (currentBlock != null)
                {
                    if (trimmed.StartsWith("TITLE =", StringComparison.OrdinalIgnoreCase) ||
                        trimmed.StartsWith("TITLE=", StringComparison.OrdinalIgnoreCase))
                    {
                        string t = trimmed.Substring(trimmed.IndexOf('=') + 1).Trim();
                        if (currentNet != null)
                        {
                            currentNet.Title = t;
                            Match sm = StepTitleNumberRegex.Match(t);
                            if (sm.Success && int.TryParse(sm.Groups[1].Value, out int stNo))
                                currentNet.StepNumber = stNo;
                        }
                        else
                        {
                            currentBlock.Title = t;
                        }
                    }
                    else if (trimmed.StartsWith("FAMILY :", StringComparison.OrdinalIgnoreCase))
                    {
                        currentBlock.Family = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                    }
                    else if (trimmed.StartsWith("NAME :", StringComparison.OrdinalIgnoreCase))
                    {
                        currentBlock.Name = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                    }
                    else if (trimmed.Equals("NETWORK", StringComparison.OrdinalIgnoreCase))
                    {
                        netCounter++;
                        currentNet = new S7StlNetwork { NetworkNumber = netCounter };
                        currentBlock.Networks.Add(currentNet);
                        lastLoadedConst = 0;
                    }
                    else if (currentNet != null && !string.IsNullOrEmpty(trimmed))
                    {
                        if (trimmed.StartsWith("//Title_english", StringComparison.OrdinalIgnoreCase))
                        {
                            currentNet.TitleEn = trimmed.Substring("//Title_english".Length).Trim();
                        }
                        else if (trimmed.StartsWith("//Title_deutsch", StringComparison.OrdinalIgnoreCase))
                        {
                            currentNet.TitleDe = trimmed.Substring("//Title_deutsch".Length).Trim();
                        }

                        currentNet.Instructions.Add(trimmed);

                        // Detect step label prefix (e.g. S001: A M 3.1;) and NextStep transition (L 10; T #sequence.stepNplus1;)
                        string body = trimmed;
                        Match lm = StepLabelPrefixRegex.Match(trimmed);
                        if (lm.Success)
                        {
                            string lbl = lm.Groups[1].Value;
                            body = lm.Groups[2].Value.Trim();
                            if (currentNet.StepNumber == 0 && lbl.Length >= 2 && (lbl[0] == 'S' || lbl[0] == 's'))
                            {
                                if (int.TryParse(lbl.Substring(1), out int sNum))
                                    currentNet.StepNumber = sNum;
                            }
                        }

                        Match cm = StlLoadConstRegex.Match(body);
                        if (cm.Success)
                        {
                            int.TryParse(cm.Groups[1].Value, out lastLoadedConst);
                        }
                        else if (lastLoadedConst > 0 && body.IndexOf("stepNplus1", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            currentNet.NextStepNumber = lastLoadedConst;
                            lastLoadedConst = 0;
                        }
                    }
                }
            }
        }

        private struct NestFrame
        {
            public string Op;
            public bool SavedRlo;
            public bool SavedFirstCheck;
        }

        /// <summary>
        /// Evaluates STL boolean instructions of an S7 network against a live PLC signal state map
        /// (reconstructing GenerateVKE &amp; ctlDiagBed missing-condition detection, including Sxxx: labels and A(/O( brackets).
        /// </summary>
        public static List<EvaluatedConditionLine> EvaluateNetworkRlo(
            S7StlNetwork network,
            S7StationPackage package,
            IDictionary<string, bool> signalStates)
        {
            var results = new List<EvaluatedConditionLine>();
            if (network == null) return results;

            bool rlo = true;
            bool firstCheck = true;
            var stack = new Stack<NestFrame>();

            foreach (string rawLine in network.Instructions)
            {
                string instr = rawLine.Trim();
                if (string.IsNullOrEmpty(instr) || instr.StartsWith("//")) continue;

                // Strip optional jump/step label like "S001: A M 3.1;"
                Match labelMatch = StepLabelPrefixRegex.Match(instr);
                if (labelMatch.Success)
                {
                    instr = labelMatch.Groups[2].Value.Trim();
                    if (string.IsNullOrEmpty(instr)) continue;
                }

                string upperToken = instr.TrimEnd(';').Trim().ToUpperInvariant();
                if (upperToken == "A(" || upperToken == "U(" || upperToken == "AN(" || upperToken == "UN(" ||
                    upperToken == "O(" || upperToken == "ON(")
                {
                    stack.Push(new NestFrame { Op = upperToken, SavedRlo = rlo, SavedFirstCheck = firstCheck });
                    firstCheck = true;
                    rlo = true;
                    continue;
                }
                if (upperToken == ")")
                {
                    if (stack.Count > 0)
                    {
                        NestFrame f = stack.Pop();
                        bool sub = (f.Op == "AN(" || f.Op == "UN(" || f.Op == "ON(") ? !rlo : rlo;
                        if (f.Op.StartsWith("O"))
                            rlo = f.SavedFirstCheck ? sub : (f.SavedRlo || sub);
                        else
                            rlo = f.SavedFirstCheck ? sub : (f.SavedRlo && sub);
                        firstCheck = false;
                    }
                    continue;
                }
                if (upperToken == "O")
                {
                    // Standalone OR branch separator in S7 STL: save current AND-chain onto OR frame if true
                    stack.Push(new NestFrame { Op = "O_BRANCH", SavedRlo = rlo, SavedFirstCheck = firstCheck });
                    firstCheck = true;
                    rlo = true;
                    continue;
                }

                Match m = StlCondRegex.Match(instr);
                if (!m.Success) continue;

                string op = m.Groups[1].Value.ToUpperInvariant();
                string rawOperand = m.Groups[2].Value.Trim().TrimEnd(';').Trim();
                string normOp = NormalizeAddress(rawOperand);

                // Built-in SICAR constant flags M 3.1 (RLO_1 = Always 1) and M 3.0 (RLO_0 = Always 0)
                bool state = (normOp == "M 3.1");
                if (signalStates != null)
                {
                    if (signalStates.TryGetValue(normOp, out bool explicitState))
                        state = explicitState;
                    else if (signalStates.TryGetValue(rawOperand, out explicitState))
                        state = explicitState;
                }

                bool negated = (op == "AN" || op == "UN" || op == "ON");
                bool lineSatisfied = negated ? !state : state;

                if (op == "A" || op == "U" || op == "AN" || op == "UN")
                {
                    rlo = firstCheck ? lineSatisfied : (rlo && lineSatisfied);
                    firstCheck = false;
                }
                else if (op == "O" || op == "ON")
                {
                    rlo = firstCheck ? lineSatisfied : (rlo || lineSatisfied);
                    firstCheck = false;
                }
                else if (op == "=" || op == "S" || op == "R")
                {
                    // Drain any pending standalone O_BRANCH frames before assignment
                    while (stack.Count > 0 && stack.Peek().Op == "O_BRANCH")
                    {
                        NestFrame ob = stack.Pop();
                        if (!ob.SavedFirstCheck)
                            rlo = ob.SavedRlo || rlo;
                    }
                    lineSatisfied = rlo;
                    firstCheck = true;
                }

                SdfSymbolEntry sym = ResolveSymbol(package, rawOperand);

                results.Add(new EvaluatedConditionLine
                {
                    Operation = op,
                    Operand = rawOperand,
                    NormalizedAddress = normOp,
                    SymbolicName = sym != null ? sym.Symbol : rawOperand,
                    Comment = sym != null ? sym.Comment : "",
                    OperandState = state,
                    LineSatisfied = lineSatisfied,
                    CurrentRlo = rlo
                });
            }

            return results;
        }
    }
}
