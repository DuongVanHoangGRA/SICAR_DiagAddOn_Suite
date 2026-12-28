using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DiagGen;
using SICAR_DiagAddOn.Communication;
using SICAR_DiagAddOn.Core;
using SICAR_DiagAddOn.Data;
using SICAR_DiagAddOn.Forms;
using SICAR_DiagAddOn.Native;

namespace DiagAddOn.Tests
{
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        [STAThread]
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("========================================================================");
            Console.WriteLine("  SICAR DiagAddOn Suite - Automated Build & Verification Runner (x86)");
            Console.WriteLine("========================================================================");

            string sicarOutDir = Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, @"..\..\SICAR_DiagAddOn\bin\Debug"));
            if (!Directory.Exists(Path.Combine(sicarOutDir, "Lp_Projects")))
            {
                sicarOutDir = AppDomain.CurrentDomain.BaseDirectory;
            }

            string generatedSdfPath = null;

            RunTest("1.1 [DiagGen] TIA Portal Openness Multi-Version Resolver (V16 & V19)", () =>
            {
                string pathV19 = Resolver.GetAssemblyPath("19.0");
                string pathV16 = Resolver.GetAssemblyPath("16.0");
                Assert(!string.IsNullOrEmpty(pathV19) && File.Exists(pathV19), "Failed to resolve Siemens.Engineering V19: " + pathV19);
                Assert(!string.IsNullOrEmpty(pathV16) && File.Exists(pathV16), "Failed to resolve Siemens.Engineering V16: " + pathV16);
                Console.WriteLine($"      -> Resolved V19: {pathV19}");
                Console.WriteLine($"      -> Resolved V16: {pathV16}");
            });

            RunTest("1.2 [DiagGen] FormMain & All 7 Option Dialogs + Embedded DbDummy.xml", () =>
            {
                using (var mainForm = new FormMain(new string[0]))
                using (var fMne = new FormMnemonic_Languages())
                using (var fPmc = new FormPMC_Messages())
                using (var fCr = new FormCrossRef())
                using (var fExt = new FormEXT_SYNC())
                using (var fSeq = new FormSeq_Cat())
                using (var fTxt = new FormTextlist())
                using (var fPwd = new FormPassword())
                {
                    Assert(mainForm.strXMLNameUDT998neu == "typeMessage", "UDT998 mapping mismatch");
                    Assert(mainForm.strXMLNameUDT999neu == "typeSeq", "UDT999 mapping mismatch");
                    Assert(mainForm.strNameDB979neu == "CommHMIBuffer_DB", "DB979 mapping mismatch");
                    Assert(mainForm.strNameDB995neu == "SeqAnalysisDiagAddOn_DB", "DB995 mapping mismatch");
                    Assert(!string.IsNullOrEmpty(fPwd.sPassword), "FormPassword property check failed");

                    using (Stream s = typeof(FormMain).Assembly.GetManifestResourceStream("DiagGen.DbDummy.xml"))
                    {
                        Assert(s != null && s.Length > 100, "Embedded DiagGen.DbDummy.xml missing");
                        using (var sr = new StreamReader(s))
                        {
                            string xml = sr.ReadToEnd();
                            Assert(xml.Contains("%%DBNAME%%"), "DbDummy.xml placeholder missing");
                        }
                    }
                    Console.WriteLine($"      -> Instantiated FormMain + 7 Dialogs; Title='{mainForm.Text}'");
                }
            });

            RunTest("1.3 [DiagGen] XML2AWLSDF SimaticML TagTable XML -> STEP 7 .SDF Conversion", () =>
            {
                string tempDir = Path.Combine(Path.GetTempPath(), "DiagGen_Verify_" + Guid.NewGuid().ToString("N").Substring(0, 8));
                Directory.CreateDirectory(tempDir);

                string sampleTagXml = Path.Combine(tempDir, "VF6NP_StationTags.xml");
                File.WriteAllText(sampleTagXml, @"<?xml version=""1.0"" encoding=""utf-8""?>
<Document>
  <SW.Tags.PlcTagTable ID=""0"">
    <AttributeList>
      <Name>VF6NP_StationTags</Name>
    </AttributeList>
    <ObjectList>
      <SW.Tags.PlcTag ID=""1"" CompositionName=""Tags"">
        <AttributeList>
          <DataTypeName>Bool</DataTypeName>
          <LogicalAddress>%I10.0</LogicalAddress>
          <Name>ST010_Clamp1_Closed</Name>
        </AttributeList>
        <ObjectList>
          <MultilingualText ID=""2"" CompositionName=""Comment"">
            <ObjectList>
              <MultilingualTextItem ID=""3"" CompositionName=""Items"">
                <AttributeList>
                  <Culture>en-US</Culture>
                  <Text>Clamp 1 closed sensor</Text>
                </AttributeList>
              </MultilingualTextItem>
            </ObjectList>
          </MultilingualText>
        </ObjectList>
      </SW.Tags.PlcTag>
      <SW.Tags.PlcTag ID=""4"" CompositionName=""Tags"">
        <AttributeList>
          <DataTypeName>Bool</DataTypeName>
          <LogicalAddress>%Q20.1</LogicalAddress>
          <Name>ST010_Clamp1_CloseCmd</Name>
        </AttributeList>
        <ObjectList>
          <MultilingualText ID=""5"" CompositionName=""Comment"">
            <ObjectList>
              <MultilingualTextItem ID=""6"" CompositionName=""Items"">
                <AttributeList>
                  <Culture>en-US</Culture>
                  <Text>Close clamp 1 valve</Text>
                </AttributeList>
              </MultilingualTextItem>
            </ObjectList>
          </MultilingualText>
        </ObjectList>
      </SW.Tags.PlcTag>
    </ObjectList>
  </SW.Tags.PlcTagTable>
</Document>", Encoding.UTF8);

                FormMain mainForm = new FormMain(new string[0]);
                var converter = new XML2AWLSDF(ref mainForm);
                string countStr = converter.GetTagsCount(sampleTagXml);
                Assert(countStr == "2", $"Expected GetTagsCount=2, got '{countStr}'");

                generatedSdfPath = Path.Combine(tempDir, "Generated_VF6NP.sdf");
                string infoPath = Path.Combine(tempDir, "Info.txt");
                var sdfWriter = new StreamWriter(generatedSdfPath, false, Encoding.Default);
                var infoWriter = new StreamWriter(infoPath, false, Encoding.Default);

                var fileList = new ReadOnlyCollection<string>(new List<string> { sampleTagXml });
                string[] udtNames = new string[5]; udtNames[0] = "0";
                string[] udtFiles = new string[5];
                string[] keywords = new string[45];
                keywords[1] = "typeMessage";
                keywords[2] = "typeSeq";
                string[] symAbs = new string[100];
                string[] symName = new string[100];
                string[] symCom = new string[100];
                long symTotal = 0;
                string[,] symE = new string[25, 100]; symE[0, 0] = "0"; symE[0, 1] = "24";
                string[,] symA = new string[25, 100]; symA[0, 0] = "0"; symA[0, 1] = "24";
                string[,] symM = new string[25, 100]; symM[0, 0] = "0"; symM[0, 1] = "24";
                string[,] symT = new string[25, 100]; symT[0, 0] = "0"; symT[0, 1] = "24";
                string[,] symZ = new string[25, 100]; symZ[0, 0] = "0"; symZ[0, 1] = "24";
                string[,] symDB = new string[25, 100]; symDB[0, 0] = "0"; symDB[0, 1] = "24";
                string[,] symBlk = new string[25, 100]; symBlk[0, 0] = "0"; symBlk[0, 1] = "24";
                string[] langs = { "", "en-US", "de-DE", "pt-PT", "es-ES", "it-IT", "nl-BE", "fr-FR", "bg-BG", "tr-TR", "pl-PL" };

                string ok = converter.Tags_XML2SDF(
                    ref sdfWriter, ref infoWriter, ref fileList, ref udtNames, ref udtFiles,
                    sampleTagXml, "New", ref keywords, ref symAbs, ref symName, ref symCom, ref symTotal,
                    ref symE, ref symA, ref symM, ref symT, ref symZ, ref symDB, ref symBlk, ref langs);

                sdfWriter.Close();
                infoWriter.Close();
                mainForm.Dispose();

                Assert(ok == "True", "Tags_XML2SDF returned: " + ok);
                string sdfContent = File.ReadAllText(generatedSdfPath, Encoding.Default);
                Assert(sdfContent.Contains("ST010_Clamp1_Closed"), "Generated SDF missing ST010_Clamp1_Closed");
                Assert(sdfContent.Contains("ST010_Clamp1_CloseCmd"), "Generated SDF missing ST010_Clamp1_CloseCmd");
                Assert(sdfContent.Contains("UDT 998") || sdfContent.Contains("typeMessage"), "Generated SDF missing UDT998");
                Console.WriteLine($"      -> Generated {new FileInfo(generatedSdfPath).Length} bytes STEP 7 .SDF with {symTotal} symbols");
            });

            RunTest("2.1 [SICAR_DiagAddOn] Native x86 C++ Interop (S7Trans.dll & S7Symbolik.dll)", () =>
            {
                string s7lPath = Path.Combine(sicarOutDir, @"Lp_Projects\==RU=BSAC1_1\==RU=BSAC1_1.s7l");
                var probe = S7NativeInterop.ProbeNativeEngines(sicarOutDir, s7lPath);
                Assert(probe.Loaded, "Native DLL load failed: " + probe.Detail);
                Assert(probe.SymInitCode == 0, $"Expected S7Symbolik.InitS7Structure() == 0, got {probe.SymInitCode}");
                Console.WriteLine($"      -> {probe.Detail}");
            });

            RunTest("2.2 [SICAR_DiagAddOn] Jet OLEDB Access Across All MDB Databases", () =>
            {
                var repo = new SicarDatabaseRepository(sicarOutDir);
                string activeRel = repo.GetConfiguredProjectMdbRelativePath();
                var symbolsEn = repo.LoadUiSymbols("Englisch_kurz");
                var symbolsDe = repo.LoadUiSymbols("Deutsch_kurz");
                var commParams = repo.LoadCommunicationParameters();
                var alarms = repo.LoadAlarmTemplates();

                string bsacMdb = Path.Combine(sicarOutDir, @"Lp_Projects\==RU=BSAC1_1\==RU=BSAC1_1.mdb");
                var seqBlocks = repo.LoadStationSequenceBlocks(bsacMdb);
                var movements = repo.LoadStationMovements(bsacMdb);
                var sysSettings = repo.LoadStationSystemSettings(bsacMdb);

                Assert(symbolsEn.Count == 485 && symbolsDe.Count == 485, $"Expected 485 UI symbols, got {symbolsEn.Count}");
                Assert(commParams.Count == 103, $"Expected 103 Kommunikation params, got {commParams.Count}");
                Assert(alarms.Count >= 260, $"Expected >=260 alarm templates, got {alarms.Count}");
                Assert(seqBlocks.Count >= 300, $"Expected >=300 sequence/message blocks in BSAC1_1, got {seqBlocks.Count}");

                PlcTelegramConfig tcpCfg = PlcTelegramConfig.FromDatabase(commParams, useTiaNumbering: true);
                Assert(tcpCfg.SendDbNumber == 997 && tcpCfg.SendBufferLength == 512 && tcpCfg.HeaderLengthBytes == 15,
                    $"Unexpected DB997 config: DB={tcpCfg.SendDbNumber}, Len={tcpCfg.SendBufferLength}, Hdr={tcpCfg.HeaderLengthBytes}");

                Console.WriteLine($"      -> Loaded {symbolsEn.Count} UI symbols, {commParams.Count} comm params (DB{tcpCfg.SendDbNumber}/512B), {alarms.Count} alarms, {seqBlocks.Count} BSAC1_1 blocks");
            });

            RunTest("2.3 [SICAR_DiagAddOn] Body Shop Station ==RU=BSAC1_1 (.S7L/.SDF/.INI) & RLO Missing-Condition Engine", () =>
            {
                string stationDir = Path.Combine(sicarOutDir, @"Lp_Projects\==RU=BSAC1_1");
                S7StationPackage pkg = S7ProjectParser.LoadStationPackage(stationDir);

                Assert(pkg.Keywords.Count >= 35, $"Expected >=35 keywords, got {pkg.Keywords.Count}");
                Assert(pkg.Symbols.Count >= 200, $"Expected >=200 SDF symbols, got {pkg.Symbols.Count}");
                Assert(pkg.Blocks.Count >= 10, $"Expected >=10 S7L blocks, got {pkg.Blocks.Count}");

                // Verify RLO / Missing-Condition evaluation on a controlled STL network
                var testNet = new S7StlNetwork
                {
                    NetworkNumber = 1,
                    Title = "Step 10 Auto Interlock Check"
                };
                testNet.Instructions.AddRange(new[]
                {
                    "A     I 10.0;",
                    "A     I 10.1;",
                    "AN    M 50.0;",
                    "=     #Sequence.ILOCK_Auto;"
                });

                var liveSignals = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
                {
                    ["I 10.0"] = true,
                    ["I 10.1"] = false, // <-- Missing sensor!
                    ["M 50.0"] = false
                };

                List<EvaluatedConditionLine> evaluated = S7ProjectParser.EvaluateNetworkRlo(testNet, pkg, liveSignals);
                Assert(evaluated.Count == 4, $"Expected 4 evaluated STL lines, got {evaluated.Count}");
                Assert(!evaluated[0].IsMissingCondition, "I 10.0 should be satisfied");
                Assert(evaluated[1].IsMissingCondition, "I 10.1 should be flagged as MISSING CONDITION");
                Assert(!evaluated[2].IsMissingCondition, "AN M 50.0 (false) should be satisfied");
                Assert(!evaluated[3].CurrentRlo, "Final RLO for #Sequence.ILOCK_Auto must be FALSE");

                Console.WriteLine($"      -> Parsed BSAC1_1 ({pkg.Blocks.Count} blocks, {pkg.Symbols.Count} symbols) & verified RLO missing-condition detector");
            });

            RunTest("2.4 [End-to-End Integration] DiagGen Generated .SDF -> SICAR_DiagAddOn S7ProjectParser", () =>
            {
                Assert(!string.IsNullOrEmpty(generatedSdfPath) && File.Exists(generatedSdfPath), "Generated SDF from Test 1.3 missing");
                var pkg = new S7StationPackage { StationName = "VF6NP_E2E" };
                S7ProjectParser.ParseSdf(generatedSdfPath, pkg);
                Assert(pkg.Symbols.Any(s => s.Symbol == "ST010_Clamp1_Closed"), "SICAR parser did not find ST010_Clamp1_Closed from DiagGen SDF");
                Assert(pkg.Symbols.Any(s => s.Symbol == "typeMessage"), "SICAR parser did not find UDT998 typeMessage from DiagGen SDF");
                Console.WriteLine($"      -> End-to-End DiagGen -> SICAR_DiagAddOn parsed {pkg.Symbols.Count} symbols seamlessly");
            });

            RunTest("2.5 [SICAR_DiagAddOn] PLC TCP/IP 512-Byte DB997 Telegram Exchange (Loopback Socket)", () =>
            {
                var cfg = new PlcTelegramConfig();
                using (var sim = new PlcTcpLoopbackSimulator(cfg) { SimulatedActiveSequence = 1006, SimulatedActiveStep = 25 })
                using (var client = new PlcTcpClient(cfg))
                {
                    client.Connect("127.0.0.1", sim.Port);
                    byte[] rx = client.ExchangeTelegram(0x09, 995, 0, new byte[] { 0x01, 0x02, 0x03, 0x04 });
                    Assert(rx.Length == 512, $"Expected 512-byte response, got {rx.Length}");
                    int h = cfg.HeaderLengthBytes;
                    int seq = (rx[h] << 8) | rx[h + 1];
                    int step = (rx[h + 2] << 8) | rx[h + 3];
                    Assert(seq == 1006 && step == 25 && rx[h + 4] == 0xA5, $"Unexpected payload: seq={seq}, step={step}");
                    Console.WriteLine($"      -> Exchanged 512-byte DB995/DB997 TCP telegram on 127.0.0.1:{sim.Port} -> Seq=FB{seq}, Step={step}");
                }
            });

            RunTest("2.6 [SICAR_DiagAddOn] Authentic Shopfloor HMI Screens (2, 6, 3, 4, 40, 21, 39, 35) & OM1/OM2 Filtering", () =>
            {
                string screenshotDir = null;
                for (int i = 0; i < args.Length - 1; i++)
                {
                    if (args[i] == "--screenshots")
                        screenshotDir = args[i + 1];
                }

                using (var frm = new Frm00Basis(sicarOutDir))
                {
                    frm.Show();
                    Application.DoEvents();

                    Assert(frm.ActivePackage != null, "Frm00Basis failed to load active station package");
                    Assert(frm.LoadedCommParamCount == 103, "Frm00Basis did not load 103 communication parameters");
                    Assert(frm.LoadedSequenceBlockCount >= 300, "Frm00Basis did not load BSAC1_1 sequence blocks");
                    Assert(frm.CurrentScreenNumber == Frm00Basis.ScreenDiagnosis, "Default screen must be Screen 2 (Diagnosis)");
                    Assert(frm.VisibleDiagnosisBlocks.Count >= 10, $"Expected >=10 OM1 diagnosis blocks, got {frm.VisibleDiagnosisBlocks.Count}");
                    Assert(frm.CurrentEvaluatedConditions.Count > 0, "Expected evaluated STL conditions in selected sequence step");

                    // Test OM1 / OM2 Operating Mode filtering
                    int om1Count = frm.VisibleDiagnosisBlocks.Count;
                    frm.ToggleOperatingMode(2); // OM1 + OM2 both active -> shows all modes
                    int bothCount = frm.VisibleDiagnosisBlocks.Count;
                    Assert(bothCount > om1Count, $"Expected OM1+OM2 ({bothCount}) > OM1-only ({om1Count})");
                    frm.ToggleOperatingMode(2); // Back to OM1 active for screenshot

                    if (!string.IsNullOrEmpty(screenshotDir))
                    {
                        Directory.CreateDirectory(screenshotDir);
                        SaveScreenCapture(frm, Path.Combine(screenshotDir, "ui_01_diagnosis_stl.png"));

                        // Also capture Message Block fault view on Screen 2
                        frm.SelectDiagnosisBlock(0);
                        SaveScreenCapture(frm, Path.Combine(screenshotDir, "ui_02_diagnosis_messages.png"));
                        int runningIdx = frm.VisibleDiagnosisBlocks.ToList().FindIndex(b => !b.IsMessageBlock && b.Status == DiagRowStatus.RunningGreen);
                        if (runningIdx >= 0) frm.SelectDiagnosisBlock(runningIdx);
                    }

                    // Navigate across every shopfloor screen from the video and verify state + optional PNG capture
                    (int ScreenNo, string FileName)[] screens =
                    {
                        (Frm00Basis.ScreenLadDiagnosis, "ui_03_lad_diagnosis.png"),
                        (Frm00Basis.ScreenOverviewMovements, "ui_04_overview_movements.png"),
                        (Frm00Basis.ScreenMovements, "ui_05_movements_detail.png"),
                        (Frm00Basis.ScreenParaSystem, "ui_06_para_system.png"),
                        (Frm00Basis.ScreenMessageHistory, "ui_07_message_history.png"),
                        (Frm00Basis.ScreenTopTen, "ui_08_top_ten.png"),
                        (Frm00Basis.ScreenVersion, null)
                    };

                    foreach (var sc in screens)
                    {
                        frm.NavigateToScreen(sc.ScreenNo);
                        Application.DoEvents();
                        Assert(frm.CurrentScreenNumber == sc.ScreenNo, $"Failed navigating to screen {sc.ScreenNo}");
                        if (!string.IsNullOrEmpty(screenshotDir) && !string.IsNullOrEmpty(sc.FileName))
                            SaveScreenCapture(frm, Path.Combine(screenshotDir, sc.FileName));
                    }

                    // Multi-station live switch check
                    frm.LoadStation("sample");
                    Assert(frm.ActivePackage.StationName == "sample" && frm.ActivePackage.Symbols.Count >= 100, "Failed switching to sample station");

                    frm.LoadStation("==RU=BSAC1_1");
                    Assert(frm.ActivePackage.StationName == "==RU=BSAC1_1", "Failed switching back to ==RU=BSAC1_1");

                    frm.Close();
                    Console.WriteLine($"      -> Verified all 8 shopfloor screens, OM1/OM2 filters ({om1Count} -> {bothCount} blocks), LAD canvas & station switcher");
                }
            });

            Console.WriteLine("========================================================================");
            Console.WriteLine($"  TEST SUMMARY: {_passed} PASSED, {_failed} FAILED");
            Console.WriteLine("========================================================================");
            return _failed == 0 ? 0 : 1;
        }

        private static void RunTest(string name, Action body)
        {
            try
            {
                body();
                _passed++;
                Console.WriteLine($"[PASS] {name}");
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine($"[FAIL] {name}");
                Console.WriteLine($"       {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void SaveScreenCapture(Frm00Basis frm, string path)
        {
            Application.DoEvents();
            using (Bitmap bmp = frm.CaptureScreenBitmap())
            {
                bmp.Save(path, ImageFormat.Png);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
