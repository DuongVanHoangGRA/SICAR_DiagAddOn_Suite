using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace SICAR_DiagAddOn.Data
{
    public sealed class UiTextSymbolEntry
    {
        public int Id { get; set; }
        public string IconSymbol { get; set; }
        public string ShortText { get; set; }
        public string LongText { get; set; }
    }

    public sealed class ScreenSoftkeyDefinition
    {
        public int ScreenNumber { get; set; }
        public int[] PrimaryIds { get; } = new int[16];
        public int[] SecondaryIds { get; } = new int[16];
    }

    public sealed class PlcCommParameter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string S7TiaValue { get; set; }      // Column S7_1 (TIA Portal S7-1500: DB997, DB990, DB993)
        public string S7ClassicValue { get; set; }  // Column S7_2 (STEP 7 Classic: DB97, DB90, DB93)
        public string Description { get; set; }
    }

    public sealed class SequenceBlockEntry
    {
        public int Id { get; set; }
        public string Identifier { get; set; }      // Kennung_SK_MB ("SK" = Sequence, "MB" = Message Block)
        public int MessageCount { get; set; }
        public string TitleDe { get; set; }
    }

    public sealed class MovementOverviewGroup
    {
        public int Id { get; set; }
        public string TitleDe { get; set; }
        public string TitleEn { get; set; }

        public string GetTitle(bool preferGerman = false)
        {
            if (preferGerman && !string.IsNullOrWhiteSpace(TitleDe)) return TitleDe.Trim();
            if (!string.IsNullOrWhiteSpace(TitleEn)) return TitleEn.Trim();
            if (!string.IsNullOrWhiteSpace(TitleDe)) return TitleDe.Trim();
            return $"Group {Id}";
        }
    }

    public sealed class MovementEntry
    {
        public int Id { get; set; }
        public int GroupId => Id / 10;
        public int KeyNumber { get; set; }
        public string NameDe { get; set; }
        public string NameEn { get; set; }
        public int ChainLeft { get; set; }
        public int StepLeft { get; set; }
        public string EndPosLeftEn { get; set; }
        public string EndPosLeftSymbol { get; set; }
        public string ActionLeftTextDe { get; set; }
        public string ActionLeftTextEn { get; set; }
        public string ActionLeftSymbol { get; set; }
        public string LeftPrimarySensor { get; set; }
        public int ChainRight { get; set; }
        public int StepRight { get; set; }
        public string EndPosRightEn { get; set; }
        public string EndPosRightSymbol { get; set; }
        public string ActionRightTextDe { get; set; }
        public string ActionRightTextEn { get; set; }
        public string ActionRightSymbol { get; set; }
        public string RightPrimarySensor { get; set; }
        public List<string> LeftInterlocks { get; } = new List<string>();
        public List<string> RightInterlocks { get; } = new List<string>();
    }

    public sealed class AlarmMessageTemplate
    {
        public int Id { get; set; }
        public int Category { get; set; }
        public string TextDe { get; set; }
        public string TextEn { get; set; }
        public string Explanation { get; set; }
    }

    /// <summary>
    /// Reads Siemens SICAR Jet (.mdb) databases using 32-bit Microsoft.Jet.OLEDB.4.0:
    /// - File_management.mdb
    /// - lp_system.mdb
    /// - lp_hmi.mdb
    /// - Lp_Projects\&lt;Station&gt;\&lt;Station&gt;.mdb
    /// </summary>
    public sealed class SicarDatabaseRepository
    {
        public string BaseDirectory { get; }

        public SicarDatabaseRepository(string baseDirectory)
        {
            BaseDirectory = baseDirectory ?? throw new ArgumentNullException(nameof(baseDirectory));
        }

        private static string BuildConnString(string mdbPath)
            => $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={mdbPath};Mode=Share Deny None;";

        public DataTable QueryTable(string mdbPath, string sql)
        {
            if (!File.Exists(mdbPath))
                throw new FileNotFoundException("MDB database not found: " + mdbPath, mdbPath);

            using (var conn = new OleDbConnection(BuildConnString(mdbPath)))
            {
                conn.Open();
                using (var adapter = new OleDbDataAdapter(sql, conn))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public string GetConfiguredProjectMdbRelativePath()
        {
            string fmPath = Path.Combine(BaseDirectory, "File_management.mdb");
            DataTable dt = QueryTable(fmPath, "SELECT [ID], [name], [explanation] FROM [file_management] WHERE [ID] = 1");
            if (dt.Rows.Count > 0)
            {
                return Convert.ToString(dt.Rows[0]["name"]).TrimStart('\\', '/');
            }
            return @"Lp_Projects\application\application.mdb";
        }

        public Dictionary<int, UiTextSymbolEntry> LoadUiSymbols(string languagePrefix = "Englisch")
        {
            string sysMdb = Path.Combine(BaseDirectory, "lp_system.mdb");
            DataTable dt = QueryTable(sysMdb, "SELECT * FROM [TexteSymbole] ORDER BY [ID]");
            var dict = new Dictionary<int, UiTextSymbolEntry>();

            string baseLang = languagePrefix.Replace("_kurz", "").Replace("_lang", "");
            string shortCol = dt.Columns.Contains(baseLang + "_kurz") ? (baseLang + "_kurz") : "Englisch_kurz";
            string longCol = dt.Columns.Contains(baseLang + "_lang") ? (baseLang + "_lang") : "Englisch_lang";

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string iconSym = Convert.ToString(row["Symbol"]).Trim();
                string sTxt = Convert.ToString(row[shortCol]).Trim();
                string lTxt = Convert.ToString(row[longCol]).Trim();
                dict[id] = new UiTextSymbolEntry
                {
                    Id = id,
                    IconSymbol = iconSym,
                    ShortText = sTxt,
                    LongText = lTxt
                };
            }
            return dict;
        }

        public Dictionary<int, ScreenSoftkeyDefinition> LoadScreenSoftkeyDefinitions()
        {
            string hmiMdb = Path.Combine(BaseDirectory, "lp_hmi.mdb");
            DataTable dt = QueryTable(hmiMdb, "SELECT * FROM [Bilddefinitionen] ORDER BY [Bildnummer]");
            var dict = new Dictionary<int, ScreenSoftkeyDefinition>();
            foreach (DataRow row in dt.Rows)
            {
                int screenNo = Convert.ToInt32(row["Bildnummer"]);
                var def = new ScreenSoftkeyDefinition { ScreenNumber = screenNo };
                for (int i = 0; i < 16; i++)
                {
                    string colP = $"F{i + 1}";
                    string colS = $"F{i + 1}b";
                    if (dt.Columns.Contains(colP))
                        int.TryParse(Convert.ToString(row[colP]), out def.PrimaryIds[i]);
                    if (dt.Columns.Contains(colS))
                        int.TryParse(Convert.ToString(row[colS]), out def.SecondaryIds[i]);
                }
                dict[screenNo] = def;
            }
            return dict;
        }

        public List<PlcCommParameter> LoadCommunicationParameters()
        {
            string hmiMdb = Path.Combine(BaseDirectory, "lp_hmi.mdb");
            DataTable dt = QueryTable(hmiMdb, "SELECT * FROM [Kommunikation] ORDER BY [ID]");
            var list = new List<PlcCommParameter>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new PlcCommParameter
                {
                    Id = Convert.ToInt32(r["ID"]),
                    Name = Convert.ToString(r["Name"]),
                    S7TiaValue = Convert.ToString(r["S7_1"]),
                    S7ClassicValue = Convert.ToString(r["S7_2"]),
                    Description = dt.Columns.Contains("Beschreibung") ? Convert.ToString(r["Beschreibung"]) : ""
                });
            }
            return list;
        }

        public List<AlarmMessageTemplate> LoadAlarmTemplates()
        {
            string hmiMdb = Path.Combine(BaseDirectory, "lp_hmi.mdb");
            DataTable dt = QueryTable(hmiMdb, "SELECT * FROM [TexteMeldungen] ORDER BY [ID]");
            var list = new List<AlarmMessageTemplate>();
            foreach (DataRow r in dt.Rows)
            {
                int.TryParse(Convert.ToString(r["KategorieWert"]), out int cat);
                list.Add(new AlarmMessageTemplate
                {
                    Id = Convert.ToInt32(r["ID"]),
                    Category = cat,
                    TextDe = Convert.ToString(r["Deutsch"]),
                    TextEn = Convert.ToString(r["Englisch"]),
                    Explanation = Convert.ToString(r["Explanation"])
                });
            }
            return list;
        }

        public Dictionary<string, string> LoadStationSystemSettings(string stationMdbPath)
        {
            DataTable dt = QueryTable(stationMdbPath, "SELECT * FROM [System] ORDER BY [ID]");
            var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dt.Rows)
            {
                string key = Convert.ToString(r["Name"]).Trim();
                string code = Convert.ToString(r["Code"]).Trim();
                if (!string.IsNullOrEmpty(key))
                    settings[key] = code;
            }
            return settings;
        }

        public List<SequenceBlockEntry> LoadStationSequenceBlocks(string stationMdbPath)
        {
            DataTable dt = QueryTable(stationMdbPath, "SELECT * FROM [Schrittketten_Meldebausteine] ORDER BY [ID]");
            var list = new List<SequenceBlockEntry>();
            foreach (DataRow r in dt.Rows)
            {
                int.TryParse(Convert.ToString(r["Anzahl_Meldungen"]), out int cnt);
                list.Add(new SequenceBlockEntry
                {
                    Id = Convert.ToInt32(r["ID"]),
                    Identifier = Convert.ToString(r["Kennung_SK_MB"]).Trim(),
                    MessageCount = cnt,
                    TitleDe = Convert.ToString(r["Text_Deutsch"]).Trim()
                });
            }
            return list;
        }

        public List<MovementOverviewGroup> LoadStationMovementGroups(string stationMdbPath)
        {
            var groups = new List<MovementOverviewGroup>();
            try
            {
                DataTable dt = QueryTable(stationMdbPath, "SELECT * FROM [Uebersicht_Bewegungen] ORDER BY [ID]");
                foreach (DataRow r in dt.Rows)
                {
                    int id = Convert.ToInt32(r["ID"]);
                    string de = dt.Columns.Contains("Bildueberschrift_Deutsch") ? Convert.ToString(r["Bildueberschrift_Deutsch"]).Trim() : "";
                    string en = dt.Columns.Contains("Bildueberschrift_Englisch") ? Convert.ToString(r["Bildueberschrift_Englisch"]).Trim() : "";
                    if (id > 0 && (!string.IsNullOrEmpty(de) || !string.IsNullOrEmpty(en)))
                    {
                        groups.Add(new MovementOverviewGroup
                        {
                            Id = id,
                            TitleDe = de,
                            TitleEn = en
                        });
                    }
                }
            }
            catch
            {
                // Fallback handled by caller if table is absent
            }
            return groups;
        }

        public List<MovementEntry> LoadStationMovements(string stationMdbPath)
        {
            DataTable dt = QueryTable(stationMdbPath, "SELECT * FROM [Bewegungen] ORDER BY [ID]");
            var list = new List<MovementEntry>();
            foreach (DataRow r in dt.Rows)
            {
                int.TryParse(Convert.ToString(r["Taste"]), out int keyNo);
                int.TryParse(Convert.ToString(r["Kette_Links"]), out int cl);
                int.TryParse(Convert.ToString(r["Schritt_Links"]), out int sl);
                int.TryParse(Convert.ToString(r["Kette_Rechts"]), out int cr);
                int.TryParse(Convert.ToString(r["Schritt_Rechts"]), out int sr);

                var m = new MovementEntry
                {
                    Id = Convert.ToInt32(r["ID"]),
                    KeyNumber = keyNo,
                    NameDe = Convert.ToString(r["Bewegung_Text_Deutsch"]).Trim(),
                    NameEn = Convert.ToString(r["Bewegung_Text_Englisch"]).Trim(),
                    ChainLeft = cl,
                    StepLeft = sl,
                    EndPosLeftEn = Convert.ToString(r["Endlage_Text_Links_Englisch"]).Trim(),
                    EndPosLeftSymbol = dt.Columns.Contains("Endlage_Symbol_Links") ? Convert.ToString(r["Endlage_Symbol_Links"]).Trim() : "",
                    ActionLeftTextDe = dt.Columns.Contains("Aktion_Text_Links_Deutsch") ? Convert.ToString(r["Aktion_Text_Links_Deutsch"]).Trim() : "",
                    ActionLeftTextEn = dt.Columns.Contains("Aktion_Text_Links_Englisch") ? Convert.ToString(r["Aktion_Text_Links_Englisch"]).Trim() : "",
                    ActionLeftSymbol = Convert.ToString(r["Aktion_Symbol_Links"]).Trim(),
                    ChainRight = cr,
                    StepRight = sr,
                    EndPosRightEn = Convert.ToString(r["Endlage_Text_Rechts_Englisch"]).Trim(),
                    EndPosRightSymbol = dt.Columns.Contains("Endlage_Symbol_Rechts") ? Convert.ToString(r["Endlage_Symbol_Rechts"]).Trim() : "",
                    ActionRightTextDe = dt.Columns.Contains("Aktion_Text_Rechts_Deutsch") ? Convert.ToString(r["Aktion_Text_Rechts_Deutsch"]).Trim() : "",
                    ActionRightTextEn = dt.Columns.Contains("Aktion_Text_Rechts_Englisch") ? Convert.ToString(r["Aktion_Text_Rechts_Englisch"]).Trim() : "",
                    ActionRightSymbol = Convert.ToString(r["Aktion_Symbol_Rechts"]).Trim()
                };

                for (int i = 1; i <= 8; i++)
                {
                    string opL = Convert.ToString(r[$"E{i}_L_Operation"]).Trim();
                    string symL = dt.Columns.Contains($"E{i}_L_Symbol") ? Convert.ToString(r[$"E{i}_L_Symbol"]).Trim() : "";
                    string operandL = Convert.ToString(r[$"E{i}_L_Operand"]).Trim();
                    string byteL = Convert.ToString(r[$"E{i}_L_Byteadresse"]).Trim();
                    string bitL = Convert.ToString(r[$"E{i}_L_Bitadresse"]).Trim();
                    string adrL = !string.IsNullOrEmpty(operandL) ? $"{operandL}{byteL}.{bitL}" : "";
                    if (!string.IsNullOrEmpty(opL) || !string.IsNullOrEmpty(symL) || !string.IsNullOrEmpty(operandL))
                    {
                        m.LeftInterlocks.Add($"{opL} {adrL} ({symL})".Trim());
                        if (string.IsNullOrEmpty(m.LeftPrimarySensor))
                            m.LeftPrimarySensor = !string.IsNullOrEmpty(symL) ? symL : (!string.IsNullOrEmpty(m.EndPosLeftSymbol) ? m.EndPosLeftSymbol : adrL);
                    }

                    string opR = Convert.ToString(r[$"E{i}_R_Operation"]).Trim();
                    string symR = dt.Columns.Contains($"E{i}_R_Symbol") ? Convert.ToString(r[$"E{i}_R_Symbol"]).Trim() : "";
                    string operandR = Convert.ToString(r[$"E{i}_R_Operand"]).Trim();
                    string byteR = Convert.ToString(r[$"E{i}_R_Byteadresse"]).Trim();
                    string bitR = Convert.ToString(r[$"E{i}_R_Bitadresse"]).Trim();
                    string adrR = !string.IsNullOrEmpty(operandR) ? $"{operandR}{byteR}.{bitR}" : "";
                    if (!string.IsNullOrEmpty(opR) || !string.IsNullOrEmpty(symR) || !string.IsNullOrEmpty(operandR))
                    {
                        m.RightInterlocks.Add($"{opR} {adrR} ({symR})".Trim());
                        if (string.IsNullOrEmpty(m.RightPrimarySensor))
                            m.RightPrimarySensor = !string.IsNullOrEmpty(symR) ? symR : (!string.IsNullOrEmpty(m.EndPosRightSymbol) ? m.EndPosRightSymbol : adrR);
                    }
                }

                if (string.IsNullOrEmpty(m.LeftPrimarySensor))
                    m.LeftPrimarySensor = !string.IsNullOrEmpty(m.EndPosLeftSymbol) ? m.EndPosLeftSymbol : m.ActionLeftSymbol;
                if (string.IsNullOrEmpty(m.RightPrimarySensor))
                    m.RightPrimarySensor = !string.IsNullOrEmpty(m.EndPosRightSymbol) ? m.EndPosRightSymbol : m.ActionRightSymbol;

                list.Add(m);
            }
            return list;
        }
    }
}
