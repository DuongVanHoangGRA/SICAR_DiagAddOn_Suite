using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SICAR_DiagAddOn.Communication;
using SICAR_DiagAddOn.Core;
using SICAR_DiagAddOn.Data;
using SICAR_DiagAddOn.Native;

namespace SICAR_DiagAddOn.Forms
{
    public enum DiagRowStatus
    {
        IdleWhite,
        RunningGreen,
        FaultRed,
        ActuatorBlue
    }

    public sealed class DiagnosisBlockViewModel
    {
        public int SeqMbNumber { get; set; }
        public string DisplayName { get; set; }
        public int OperatingMode { get; set; } // 0 = General, 1 = OM1, 2 = OM2, 3 = OM3
        public bool IsMessageBlock { get; set; }
        public bool HasStarPrefix { get; set; }
        public int LastStep { get; set; } = 1;
        public int ActiveStep { get; set; } = 1;
        public DiagRowStatus Status { get; set; } = DiagRowStatus.IdleWhite;
        public S7BlockDefinition PrimaryBlock { get; set; }
        public List<ActiveMessageItem> ActiveMessages { get; } = new List<ActiveMessageItem>();
    }

    public sealed class ActiveMessageItem
    {
        public int MessageNumber { get; set; }
        public string Text { get; set; }
        public bool IsBlueInfo { get; set; }
        public S7StlNetwork SourceNetwork { get; set; }
    }

    public sealed class HistoricalAlarmEntry
    {
        public DateTime TimestampCame { get; set; }
        public DateTime? TimestampWent { get; set; }
        public TimeSpan Duration { get; set; }
        public char Category { get; set; } // 'F' = Fault (Red), 'W' = Warning (Orange), 'I' = Info (Blue), 'S' = System (Black)
        public int BlockNumber { get; set; }
        public string BlockName { get; set; }
        public int MessageNumber { get; set; }
        public string MessageText { get; set; }
        public int OccurrenceCount { get; set; }
    }

    /// <summary>
    /// Double-buffered owner-drawn panel to prevent flicker in custom industrial HMI lists and tables.
    /// </summary>
    internal sealed class BufferedIndustrialPanel : Panel
    {
        public BufferedIndustrialPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }
    }

    /// <summary>
    /// Authentic shopfloor HMI reconstruction of Siemens SICAR_DiagAddOn (frm00_Basis + Screens 2, 3, 4, 6, 21, 35, 39, 40),
    /// modeled directly after the VinFast Hai Phong Body Shop HMI panel video (L8=B1TA5++OP2).
    /// </summary>
    public sealed class Frm00Basis : Form
    {
        // Authentic Shopfloor Industrial Palette
        private static readonly Color HmiGrayBg = Color.FromArgb(148, 148, 148);       // #949494
        private static readonly Color HeaderDarkBg = Color.FromArgb(66, 66, 66);      // #424242
        private static readonly Color FaultRed = Color.FromArgb(235, 36, 20);         // #EB2414
        private static readonly Color ActuatorBlue = Color.FromArgb(43, 68, 216);     // #2B44D8
        private static readonly Color RunningGreen = Color.FromArgb(0, 216, 0);       // #00D800
        private static readonly Color IdleCardWhite = Color.FromArgb(244, 244, 244);  // #F4F4F4
        private static readonly Color OmActiveOrange = Color.FromArgb(255, 69, 24);   // #FF4518
        private static readonly Color AddOnRedOrange = Color.FromArgb(235, 59, 21);   // #EB3B15
        private static readonly Color MagentaBar = Color.FromArgb(184, 0, 152);       // #B80098
        private static readonly Color WarmBeigeCard = Color.FromArgb(221, 216, 200);  // #DDD8C8
        private static readonly Color MovementActiveBlue = Color.FromArgb(104, 120, 255); // #6878FF
        private static readonly Color ResetButtonBlue = Color.FromArgb(0, 60, 255);   // #003CFF

        // Screen Numbers (matching lp_hmi.mdb [Bilddefinitionen])
        public const int ScreenDiagnosis = 2;
        public const int ScreenOverviewMovements = 3;
        public const int ScreenMovements = 4;
        public const int ScreenLadDiagnosis = 6;
        public const int ScreenMessageHistory = 21;
        public const int ScreenVersion = 35;
        public const int ScreenTopTen = 39;
        public const int ScreenParaSystem = 40;

        private readonly string _baseDir;
        private readonly SicarDatabaseRepository _repo;
        private readonly SicarIconCache _icons;
        private readonly Timer _clockTimer;
        private readonly ToolTip _toolTip;

        private Dictionary<int, UiTextSymbolEntry> _uiSymbols = new Dictionary<int, UiTextSymbolEntry>();
        private Dictionary<int, ScreenSoftkeyDefinition> _screenSoftkeys = new Dictionary<int, ScreenSoftkeyDefinition>();
        private List<PlcCommParameter> _commParams = new List<PlcCommParameter>();
        private List<AlarmMessageTemplate> _alarmTemplates = new List<AlarmMessageTemplate>();

        private S7StationPackage _activePackage;
        private List<SequenceBlockEntry> _sequenceBlocks = new List<SequenceBlockEntry>();
        private List<MovementOverviewGroup> _movementGroups = new List<MovementOverviewGroup>();
        private List<MovementEntry> _movements = new List<MovementEntry>();
        private Dictionary<string, string> _stationSystem = new Dictionary<string, string>();
        private readonly List<string> _availableStations = new List<string>();

        // Live HMI State
        private int _currentScreen = ScreenDiagnosis;
        private int _previousScreen = ScreenDiagnosis;
        private bool _om1Active = true;
        private bool _om2Active = false;
        private bool _displayWithoutDb = false;
        private bool _displaySymbolic = true;
        private bool _missingOnlyFilter = false;
        private bool _softkeySymbolMode = true;
        private bool _preferGerman = false;
        private string _plcIpAddress = "192.168.0.1";
        private int _panelNumber = 1;
        private bool _rssSk = false, _rssMb = false, _rssSys = false;
        private bool _topTenByDuration = true;
        private bool _filterF = true, _filterW = true, _filterI = true, _filterS = true;

        private readonly Dictionary<string, bool> _liveSignals = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<int, int> _movementSimSide = new Dictionary<int, int>(); // 0=Home/Left, 1=Work/Right
        private readonly List<DiagnosisBlockViewModel> _allDiagBlocks = new List<DiagnosisBlockViewModel>();
        private List<DiagnosisBlockViewModel> _filteredDiagBlocks = new List<DiagnosisBlockViewModel>();
        private int _selectedBlockIndex = 0;
        private int _blockScrollOffset = 0;

        private List<S7StlNetwork> _currentStepNetworks = new List<S7StlNetwork>();
        private int _selectedStepIndex = 0;
        private int _stepScrollOffset = 0;

        private List<EvaluatedConditionLine> _currentEvaluatedLines = new List<EvaluatedConditionLine>();
        private int _selectedConditionIndex = 0;
        private int _conditionScrollOffset = 0;

        private int _selectedMovementGroupId = 1;
        private int _movementPageOffset = 0;

        private readonly List<HistoricalAlarmEntry> _alarmHistory = new List<HistoricalAlarmEntry>();
        private int _historyScrollOffset = 0;

        // Top Header Controls
        private Panel _pnlHeader;
        private PictureBox _picScreenIcon;
        private Label _lblScreenTitle;
        private ComboBox _cmbLanguage;
        private Label _lblStationAkz;
        private Label _lblVersion;
        private Label _lblClock;
        private Button _btnReset;

        // Bottom 16-Softkey Bar
        private TableLayoutPanel _tblSoftkeys;
        private readonly Button[] _softkeyButtons = new Button[16];
        private readonly SoftkeySpec[] _activeSoftkeySpecs = new SoftkeySpec[16];

        // Center Screen Host & Views
        private Panel _pnlViewport;
        private Panel _viewDiagnosis;
        private BufferedIndustrialPanel _pnlDiagBlocks;
        private BufferedIndustrialPanel _pnlDiagSteps;
        private BufferedIndustrialPanel _pnlDiagConditions;
        private Label _lblDiagConditionHeader;
        private Label _lblDiagNextStep;
        private Label _lblDiagOperandFooter;
        private Button _btnOm1;
        private Button _btnOm2;
        private readonly Button[] _rightToolButtons = new Button[6];

        private Panel _viewLad;
        private Label _lblLadStepBadge;
        private Label _lblLadNetworkTitle;
        private Label _lblLadOperandFooter;
        private LadNetworkCanvas _ladCanvas;

        private Panel _viewOverviewMovements;
        private BufferedIndustrialPanel _pnlOverviewGrid;

        private Panel _viewMovements;
        private BufferedIndustrialPanel _pnlMovementRows;

        private Panel _viewParaSystem;
        private BufferedIndustrialPanel _pnlParaTable;
        private TextBox _txtPlcIpInline;
        private string _tcpTestStatusText = "";

        private Panel _viewMessageHistory;
        private BufferedIndustrialPanel _pnlHistoryRows;

        private Panel _viewTopTen;
        private BufferedIndustrialPanel _pnlTopTenChart;

        private Panel _viewVersion;
        private TextBox _txtVersionReport;

        private struct SoftkeySpec
        {
            public string IconSymbol;
            public string TextLabel;
            public string Tooltip;
            public bool IsAddOnRed;
            public bool IsActiveScreen;
            public Action OnClick;
        }

        // Public Test & Inspection Surface
        public S7StationPackage ActivePackage => _activePackage;
        public int LoadedSequenceBlockCount => _sequenceBlocks.Count;
        public int LoadedMovementCount => _movements.Count;
        public int LoadedCommParamCount => _commParams.Count;
        public int CurrentScreenNumber => _currentScreen;
        public bool Om1Active => _om1Active;
        public bool Om2Active => _om2Active;
        public IReadOnlyList<DiagnosisBlockViewModel> VisibleDiagnosisBlocks => _filteredDiagBlocks;
        public IReadOnlyList<EvaluatedConditionLine> CurrentEvaluatedConditions => _currentEvaluatedLines;
        public IReadOnlyList<MovementOverviewGroup> MovementGroups => _movementGroups;

        public Frm00Basis(string baseDir = null)
        {
            _baseDir = string.IsNullOrEmpty(baseDir) ? AppDomain.CurrentDomain.BaseDirectory : baseDir;
            _repo = new SicarDatabaseRepository(_baseDir);
            _icons = new SicarIconCache(_baseDir);
            _toolTip = new ToolTip();

            InitializeUi();
            LoadRuntimeData();

            _clockTimer = new Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) => UpdateClockLabel();
            _clockTimer.Start();
            UpdateClockLabel();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _clockTimer?.Stop();
                _clockTimer?.Dispose();
                _toolTip?.Dispose();
                _icons?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeUi()
        {
            Text = "SICAR_DiagAddOn V14.7.3";
            Size = new Size(1280, 800);
            MinimumSize = new Size(1120, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = HmiGrayBg;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            KeyPreview = true;
            KeyDown += OnFormKeyDown;

            BuildTopHeaderBar();
            BuildBottomSoftkeyBar();

            _pnlViewport = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = HmiGrayBg,
                Padding = new Padding(0)
            };

            BuildScreen2Diagnosis();
            BuildScreen6LadDiagnosis();
            BuildScreen3OverviewMovements();
            BuildScreen4Movements();
            BuildScreen40ParaSystem();
            BuildScreen21MessageHistory();
            BuildScreen39TopTen();
            BuildScreen35Version();

            Controls.Add(_pnlViewport);
            Controls.Add(_tblSoftkeys);
            Controls.Add(_pnlHeader);

            NavigateToScreen(ScreenDiagnosis);
        }

        // =====================================================================
        // 1. TOP INDUSTRIAL HEADER BAR (#424242)
        // =====================================================================
        private void BuildTopHeaderBar()
        {
            _pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = HeaderDarkBg
            };

            var pnlIconBox = new Panel
            {
                Location = new Point(3, 3),
                Size = new Size(48, 36),
                BackColor = Color.FromArgb(207, 207, 207),
                BorderStyle = BorderStyle.FixedSingle
            };
            _picScreenIcon = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            pnlIconBox.Controls.Add(_picScreenIcon);

            _lblScreenTitle = new Label
            {
                Text = "Diagnosis",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Regular),
                Location = new Point(62, 7),
                AutoSize = true
            };

            _cmbLanguage = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Width = 215,
                Location = new Point(510, 8)
            };
            _cmbLanguage.Items.AddRange(new object[]
            {
                "EN  English (United States)",
                "DE  Deutsch (Deutschland)",
                "PT  Português (Brasil)",
                "ES  Español (España)",
                "IT  Italiano (Italia)",
                "FR  Français (France)",
                "PL  Polski (Polska)"
            });
            _cmbLanguage.SelectedIndex = 0;
            _cmbLanguage.SelectedIndexChanged += (s, e) => ApplyLanguageSelection();

            _lblStationAkz = new Label
            {
                Text = "==RU=BSAC1_1",
                ForeColor = Color.FromArgb(230, 230, 230),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(745, 11)
            };

            _lblVersion = new Label
            {
                Text = "V14.7.3",
                ForeColor = Color.FromArgb(215, 215, 215),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(905, 11)
            };

            _lblClock = new Label
            {
                Text = "",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(985, 11)
            };

            _btnReset = new Button
            {
                Text = "RESET",
                Size = new Size(74, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = ResetButtonBlue,
                ForeColor = Color.FromArgb(140, 245, 255),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(1192, 4),
                Cursor = Cursors.Hand
            };
            _btnReset.FlatAppearance.BorderColor = Color.FromArgb(20, 20, 60);
            _btnReset.FlatAppearance.BorderSize = 1;
            _btnReset.Click += (s, e) => AcknowledgeAndResetFaults();

            _pnlHeader.Resize += (s, e) =>
            {
                int rightEdge = _pnlHeader.ClientSize.Width;
                _btnReset.Location = new Point(rightEdge - 82, 4);
                _lblClock.Location = new Point(rightEdge - 255, 11);
                _lblVersion.Location = new Point(rightEdge - 325, 11);
                _lblStationAkz.Location = new Point(rightEdge - 475, 11);
                _cmbLanguage.Location = new Point(Math.Max(310, (rightEdge - 220) / 2 - 40), 8);
            };

            _pnlHeader.Controls.AddRange(new Control[]
            {
                pnlIconBox, _lblScreenTitle, _cmbLanguage, _lblStationAkz, _lblVersion, _lblClock, _btnReset
            });
        }

        private void UpdateClockLabel()
        {
            _lblClock.Text = DateTime.Now.ToString("M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture);
        }

        private void ApplyLanguageSelection()
        {
            int idx = _cmbLanguage.SelectedIndex;
            string dbLang = idx switch
            {
                1 => "Deutsch",
                2 => "Portugiesisch",
                3 => "Spanisch",
                4 => "Italienisch",
                5 => "Franzoesisch",
                6 => "Polnisch",
                _ => "Englisch"
            };
            _preferGerman = (idx == 1);
            try
            {
                _uiSymbols = _repo.LoadUiSymbols(dbLang);
            }
            catch
            {
                // Keep loaded symbols on fallback
            }
            UpdateHeaderForScreen();
            ConfigureSoftkeysForScreen(_currentScreen);
            RefreshAllActiveViews();
        }

        // =====================================================================
        // 2. BOTTOM 16-SOFTKEY MATRIX (2 ROWS x 8 COLUMNS)
        // =====================================================================
        private void BuildBottomSoftkeyBar()
        {
            _tblSoftkeys = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 88,
                ColumnCount = 8,
                RowCount = 2,
                BackColor = Color.FromArgb(120, 120, 120),
                Padding = new Padding(2)
            };

            for (int c = 0; c < 8; c++)
                _tblSoftkeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            for (int r = 0; r < 2; r++)
                _tblSoftkeys.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            for (int i = 0; i < 16; i++)
            {
                int slot = i;
                var btn = new Button
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(186, 186, 186),
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                    ImageAlign = ContentAlignment.MiddleCenter,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(105, 105, 105);
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += (s, e) => _activeSoftkeySpecs[slot].OnClick?.Invoke();
                _softkeyButtons[i] = btn;
                _tblSoftkeys.Controls.Add(btn, i % 8, i / 8);
            }
        }

        private void ConfigureSoftkeysForScreen(int screenNo)
        {
            for (int i = 0; i < 16; i++)
                _activeSoftkeySpecs[i] = default;

            // Slot 8 (Bottom-Left Col 0 Row 1) is ALWAYS the bright orange-red WinCC / AddOn button (video 00:02..01:26)
            _activeSoftkeySpecs[8] = new SoftkeySpec
            {
                IconSymbol = "AddOn",
                TextLabel = "WinCC",
                Tooltip = "Return to SIMATIC WinCC Runtime (lp_flex.vbs)",
                IsAddOnRed = true,
                OnClick = LaunchWinCcReturnScript
            };

            switch (screenNo)
            {
                case ScreenDiagnosis:
                    SetSoftkey(1, "CR_ZUM_ANFANG", "CrossRef", "Cross-reference jump to operand network", TriggerCrossReferenceJump);
                    SetSoftkey(2, "K_DIAG", "LAD diag", "Switch to LAD diagnosis (Screen 6)", () => NavigateToScreen(ScreenLadDiagnosis));
                    SetSoftkey(3, "U_BEW", "Movements", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(4, "ZEILE_AUF", "Line ↑", "Previous block", () => MoveBlockSelection(-1));
                    SetSoftkey(5, "SEITE_AUF", "Page ↑↑", "Page up blocks", () => MoveBlockSelection(-8));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "TOPTEN", "Top Ten", "Top Ten fault analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));

                    SetSoftkey(9, "A_DIAG", "Diagnosis", "Active: Diagnosis", null, active: true);
                    SetSoftkey(10, _displaySymbolic ? "ABS_SYM" : "SYM_ABS", _displaySymbolic ? "Sym/Abs" : "Abs/Sym", "Toggle Symbolic / Absolute operands", ToggleSymbolicDisplay);
                    SetSoftkey(11, _missingOnlyFilter ? "ALLE_BEDG" : "FEHL_BEDG", _missingOnlyFilter ? "All Cond" : "Missing", "Toggle Missing-only / All STL lines", ToggleMissingOnlyFilter);
                    SetSoftkey(12, "ZEILE_AB", "Line ↓", "Next block", () => MoveBlockSelection(1));
                    SetSoftkey(13, "SEITE_AB", "Page ↓↓", "Page down blocks", () => MoveBlockSelection(8));
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "VERS", "Version", "System & Native Engine Info (Screen 35)", () => NavigateToScreen(ScreenVersion));
                    break;

                case ScreenLadDiagnosis:
                    SetSoftkey(1, "CR_ZUM_ANFANG", "CrossRef", "Cross-reference jump", TriggerCrossReferenceJump);
                    SetSoftkey(2, "A_DIAG", "Diagnosis", "Return to STL Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));
                    SetSoftkey(3, "U_BEW", "Movements", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(4, "ZEILE_AUF", "Step ↑", "Previous step network", () => MoveStepSelection(-1));
                    SetSoftkey(5, "SEITE_AUF", "Page ↑↑", "Jump 5 steps up", () => MoveStepSelection(-5));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "TOPTEN", "Top Ten", "Top Ten analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));

                    SetSoftkey(9, "K_DIAG", "LAD diag", "Active: LAD diagnosis", null, active: true);
                    SetSoftkey(10, _displaySymbolic ? "ABS_SYM" : "SYM_ABS", "Sym/Abs", "Toggle Symbolic / Absolute tags", ToggleSymbolicDisplay);
                    SetSoftkey(12, "ZEILE_AB", "Step ↓", "Next step network", () => MoveStepSelection(1));
                    SetSoftkey(13, "SEITE_AB", "Page ↓↓", "Jump 5 steps down", () => MoveStepSelection(5));
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "ZURUECK", "Back", "Back to Diagnosis", () => NavigateToScreen(ScreenDiagnosis));
                    break;

                case ScreenOverviewMovements:
                    SetSoftkey(2, "A_DIAG", "Diagnosis", "Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));
                    SetSoftkey(3, "K_DIAG", "LAD diag", "LAD diagnosis (Screen 6)", () => NavigateToScreen(ScreenLadDiagnosis));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "TOPTEN", "Top Ten", "Top Ten analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));

                    SetSoftkey(9, "U_BEW", "Ov. Move", "Active: Overview movements", null, active: true);
                    SetSoftkey(10, "BEW", "Movements", "Open selected movement group (Screen 4)", () => NavigateToScreen(ScreenMovements));
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "ZURUECK", "Back", "Back to previous screen", () => NavigateToScreen(_previousScreen == ScreenOverviewMovements ? ScreenDiagnosis : _previousScreen));
                    break;

                case ScreenMovements:
                    SetSoftkey(1, "A_DIAG", "Diagnosis", "Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));
                    SetSoftkey(2, "U_BEW", "Ov. Move", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(3, "K_DIAG", "LAD diag", "LAD diagnosis (Screen 6)", () => NavigateToScreen(ScreenLadDiagnosis));
                    SetSoftkey(4, "ZEILE_AUF", "Prev Grp", "Previous station group", () => CycleMovementGroup(-1));
                    SetSoftkey(5, "SEITE_AUF", "Page ↑↑", "Previous 6 movements", () => ScrollMovementPage(-6));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "TOPTEN", "Top Ten", "Top Ten analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));

                    SetSoftkey(9, "BEW", "Movements", "Active: Movements", null, active: true);
                    SetSoftkey(12, "ZEILE_AB", "Next Grp", "Next station group", () => CycleMovementGroup(1));
                    SetSoftkey(13, "SEITE_AB", "Page ↓↓", "Next 6 movements", () => ScrollMovementPage(6));
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "ZURUECK", "Back", "Back to Overview movements", () => NavigateToScreen(ScreenOverviewMovements));
                    break;

                case ScreenParaSystem:
                    SetSoftkey(1, "SPEICHERN", "Save", "Save settings & run PLC TCP loopback verification", RunPlcLoopbackVerification);
                    SetSoftkey(2, "PLUS", "Next Prj", "Switch to next station project", () => CycleStationProject(1));
                    SetSoftkey(3, "U_BEW", "Movements", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(5, "VERS", "Version", "Native DLL & DB997 System Version (Screen 35)", () => NavigateToScreen(ScreenVersion));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "TOPTEN", "Top Ten", "Top Ten analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));

                    SetSoftkey(9, "A_DIAG", "Diagnosis", "Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));
                    SetSoftkey(10, "MINUS", "Prev Prj", "Switch to previous station project", () => CycleStationProject(-1));
                    SetSoftkey(14, "U_PARA", "Para sys", "Active: Para system", null, active: true);
                    SetSoftkey(15, "ZURUECK", "Back", "Back to Diagnosis", () => NavigateToScreen(ScreenDiagnosis));
                    break;

                case ScreenMessageHistory:
                    SetSoftkey(2, "A_DIAG", "Diagnosis", "Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));
                    SetSoftkey(3, "U_BEW", "Movements", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(4, "ZEILE_AUF", "Line ↑", "Scroll messages up", () => { _historyScrollOffset = Math.Max(0, _historyScrollOffset - 1); _pnlHistoryRows.Invalidate(); });
                    SetSoftkey(5, "SEITE_AUF", "Page ↑↑", "Page messages up", () => { _historyScrollOffset = Math.Max(0, _historyScrollOffset - 8); _pnlHistoryRows.Invalidate(); });
                    SetSoftkey(6, "TOPTEN", "Top Ten", "Top Ten fault analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));
                    SetSoftkey(7, "K_DIAG", "LAD diag", "LAD diagnosis (Screen 6)", () => NavigateToScreen(ScreenLadDiagnosis));

                    SetSoftkey(9, "FEHLERPUFFER", "Msg Hist", "Active: Message history", null, active: true);
                    SetSoftkey(12, "ZEILE_AB", "Line ↓", "Scroll messages down", () => { _historyScrollOffset = Math.Min(Math.Max(0, GetFilteredHistory().Count - 6), _historyScrollOffset + 1); _pnlHistoryRows.Invalidate(); });
                    SetSoftkey(13, "SEITE_AB", "Page ↓↓", "Page messages down", () => { _historyScrollOffset = Math.Min(Math.Max(0, GetFilteredHistory().Count - 6), _historyScrollOffset + 8); _pnlHistoryRows.Invalidate(); });
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "ZURUECK", "Back", "Back to Diagnosis", () => NavigateToScreen(ScreenDiagnosis));
                    break;

                case ScreenTopTen:
                    SetSoftkey(1, "TOPTENDAUER", "Duration", "Rank Top Ten by fault duration", () => { _topTenByDuration = true; UpdateHeaderForScreen(); _pnlTopTenChart.Invalidate(); });
                    SetSoftkey(2, "TOPTENHAEUF", "Frequency", "Rank Top Ten by fault occurrence count", () => { _topTenByDuration = false; UpdateHeaderForScreen(); _pnlTopTenChart.Invalidate(); });
                    SetSoftkey(3, "U_BEW", "Movements", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "A_DIAG", "Diagnosis", "Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));

                    SetSoftkey(9, "TOPTEN", "Top Ten", "Active: Top Ten", null, active: true);
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "ZURUECK", "Back", "Back to Message history", () => NavigateToScreen(ScreenMessageHistory));
                    break;

                case ScreenVersion:
                    SetSoftkey(2, "A_DIAG", "Diagnosis", "Diagnosis (Screen 2)", () => NavigateToScreen(ScreenDiagnosis));
                    SetSoftkey(3, "U_BEW", "Movements", "Overview movements (Screen 3)", () => NavigateToScreen(ScreenOverviewMovements));
                    SetSoftkey(6, "FEHLERPUFFER", "Msg Hist", "Message history (Screen 21)", () => NavigateToScreen(ScreenMessageHistory));
                    SetSoftkey(7, "TOPTEN", "Top Ten", "Top Ten analysis (Screen 39)", () => NavigateToScreen(ScreenTopTen));

                    SetSoftkey(9, "VERS", "Version", "Active: Version & Native DLLs", null, active: true);
                    SetSoftkey(14, "U_PARA", "Para sys", "Para system (Screen 40)", () => NavigateToScreen(ScreenParaSystem));
                    SetSoftkey(15, "ZURUECK", "Back", "Back to Para system", () => NavigateToScreen(ScreenParaSystem));
                    break;
            }

            // Render softkey buttons according to _softkeySymbolMode (Symbol vs Text)
            for (int i = 0; i < 16; i++)
            {
                Button btn = _softkeyButtons[i];
                SoftkeySpec spec = _activeSoftkeySpecs[i];
                bool hasAction = spec.OnClick != null || spec.IsActiveScreen || spec.IsAddOnRed;

                btn.Image = null;
                btn.Text = "";

                if (!hasAction)
                {
                    btn.Enabled = false;
                    btn.BackColor = Color.FromArgb(158, 158, 158);
                    btn.Cursor = Cursors.Default;
                    _toolTip.SetToolTip(btn, "");
                    continue;
                }

                btn.Enabled = true;
                btn.Cursor = spec.OnClick != null ? Cursors.Hand : Cursors.Default;
                _toolTip.SetToolTip(btn, spec.Tooltip ?? "");

                if (spec.IsAddOnRed)
                {
                    btn.BackColor = AddOnRedOrange;
                    btn.ForeColor = Color.White;
                }
                else if (spec.IsActiveScreen)
                {
                    btn.BackColor = Color.FromArgb(132, 132, 132);
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(196, 196, 196);
                    btn.ForeColor = Color.Black;
                }

                Bitmap ico = _softkeySymbolMode ? _icons.GetBitmap(spec.IconSymbol, 1) : null;
                if (ico != null)
                {
                    btn.Image = ico;
                }
                else
                {
                    btn.Text = spec.TextLabel ?? spec.IconSymbol;
                }
            }
        }

        private void SetSoftkey(int slot, string iconSymbol, string textLabel, string tooltip, Action onClick, bool active = false)
        {
            _activeSoftkeySpecs[slot] = new SoftkeySpec
            {
                IconSymbol = iconSymbol,
                TextLabel = textLabel,
                Tooltip = tooltip,
                IsActiveScreen = active,
                OnClick = onClick
            };
        }

        // =====================================================================
        // 3. SCREEN 2 — "Diagnosis" (OM1/OM2 + Seq/MB Cards + Steps + Red STL Bars)
        // =====================================================================
        private void BuildScreen2Diagnosis()
        {
            _viewDiagnosis = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };

            // Far-left OM1 / OM2 operating mode strip (width 54px)
            var pnlLeftOm = new Panel { Dock = DockStyle.Left, Width = 54, BackColor = HmiGrayBg };
            _btnOm1 = CreateOmToggleButton("OM1", new Point(4, 24), true, () => ToggleOperatingMode(1));
            _btnOm2 = CreateOmToggleButton("OM2", new Point(4, 74), false, () => ToggleOperatingMode(2));
            pnlLeftOm.Controls.Add(_btnOm1);
            pnlLeftOm.Controls.Add(_btnOm2);

            // Far-right 6-button vertical tool strip (width 56px)
            var pnlRightTools = new Panel { Dock = DockStyle.Right, Width = 56, BackColor = HmiGrayBg };
            string[] toolIcons = { "CR_ZUM_ANFANG", "ABS_SYM", "FEHL_BEDG", "U_BEW", "K_DIAG", "DEMO" };
            string[] toolTips =
            {
                "Cross-reference jump to source block/network",
                "Toggle Symbolic / Absolute operand display",
                "Toggle Missing conditions only / All STL conditions",
                "Jump to Movements screen for selected sequence",
                "Open LAD diagnosis for selected step",
                "Simulate / toggle live shopfloor fault & running states"
            };
            Action[] toolActions =
            {
                TriggerCrossReferenceJump,
                ToggleSymbolicDisplay,
                ToggleMissingOnlyFilter,
                JumpToMovementForSelectedBlock,
                () => NavigateToScreen(ScreenLadDiagnosis),
                ToggleSimulatedFaultScenario
            };

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                var tb = new Button
                {
                    Size = new Size(48, 44),
                    Location = new Point(4, 24 + i * 48),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = i == 0 ? Color.FromArgb(62, 62, 62) : Color.FromArgb(196, 196, 196),
                    ForeColor = i == 0 ? Color.White : Color.Black,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                tb.FlatAppearance.BorderColor = Color.FromArgb(95, 95, 95);
                Bitmap bmp = _icons.GetBitmap(toolIcons[i], 1);
                if (bmp != null) tb.Image = bmp;
                else tb.Text = toolIcons[i].Substring(0, Math.Min(3, toolIcons[i].Length));
                _toolTip.SetToolTip(tb, toolTips[i]);
                tb.Click += (s, e) => toolActions[idx]();
                _rightToolButtons[i] = tb;
                pnlRightTools.Controls.Add(tb);
            }

            // Main center split between Left (Seq/MB list + Steps list) and Right (STL/Fault Detail Pane)
            var pnlCenterHost = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };

            var pnlLeftColumn = new Panel { Width = 470, Dock = DockStyle.Left, BackColor = HmiGrayBg, Padding = new Padding(2, 4, 6, 4) };
            _pnlDiagBlocks = new BufferedIndustrialPanel { Dock = DockStyle.Top, Height = 365, BackColor = HmiGrayBg };
            _pnlDiagBlocks.Paint += PaintDiagnosisBlockList;
            _pnlDiagBlocks.MouseDown += OnDiagnosisBlockListMouseDown;
            _pnlDiagBlocks.MouseWheel += (s, e) => MoveBlockSelection(e.Delta > 0 ? -2 : 2);

            var pnlMagentaDivider = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = MagentaBar };

            _pnlDiagSteps = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlDiagSteps.Paint += PaintDiagnosisStepsList;
            _pnlDiagSteps.MouseDown += OnDiagnosisStepsListMouseDown;
            _pnlDiagSteps.MouseWheel += (s, e) => MoveStepSelection(e.Delta > 0 ? -1 : 1);

            pnlLeftColumn.Controls.Add(_pnlDiagSteps);
            pnlLeftColumn.Controls.Add(pnlMagentaDivider);
            pnlLeftColumn.Controls.Add(_pnlDiagBlocks);

            // Center-right condition & alarm detail pane
            var pnlRightDetail = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Padding = new Padding(6, 4, 6, 4) };

            var pnlCondHeader = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = HmiGrayBg };
            _lblDiagConditionHeader = new Label
            {
                Text = "[1.010FX1_SEQ_FB] S1: Wait for Jobdata",
                ForeColor = Color.FromArgb(25, 25, 25),
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                Location = new Point(2, 6),
                AutoSize = true
            };
            _lblDiagNextStep = new Label
            {
                Text = "Next step 10",
                BackColor = Color.FromArgb(242, 242, 242),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(118, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(540, 4),
                Visible = false
            };
            pnlCondHeader.Resize += (s, e) => _lblDiagNextStep.Location = new Point(pnlCondHeader.ClientSize.Width - 124, 4);
            pnlCondHeader.Controls.Add(_lblDiagConditionHeader);
            pnlCondHeader.Controls.Add(_lblDiagNextStep);

            var pnlCondBottom = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = HmiGrayBg };
            _lblDiagOperandFooter = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.FromArgb(242, 242, 242),
                ForeColor = Color.FromArgb(25, 25, 25),
                Font = new Font("Segoe UI", 9.2F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 6, 0),
                Text = ""
            };

            var pnlScrollRow = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            Button btnCondDown = CreateBlueArrowButton("↓", new Point(0, 6), () => ScrollConditions(1));
            Button btnCondPgDown = CreateBlueArrowButton("↓↓", new Point(54, 6), () => ScrollConditions(6));
            Button btnCondPgUp = CreateBlueArrowButton("↑↑", new Point(520, 6), () => ScrollConditions(-6));
            Button btnCondUp = CreateBlueArrowButton("↑", new Point(574, 6), () => ScrollConditions(-1));
            pnlScrollRow.Resize += (s, e) =>
            {
                int w = pnlScrollRow.ClientSize.Width;
                btnCondPgUp.Location = new Point(Math.Max(120, w - 104), 6);
                btnCondUp.Location = new Point(Math.Max(174, w - 50), 6);
            };
            pnlScrollRow.Controls.AddRange(new Control[] { btnCondDown, btnCondPgDown, btnCondPgUp, btnCondUp });

            pnlCondBottom.Controls.Add(pnlScrollRow);
            pnlCondBottom.Controls.Add(_lblDiagOperandFooter);

            _pnlDiagConditions = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlDiagConditions.Paint += PaintDiagnosisConditionPane;
            _pnlDiagConditions.MouseDown += OnDiagnosisConditionMouseDown;
            _pnlDiagConditions.MouseWheel += (s, e) => ScrollConditions(e.Delta > 0 ? -2 : 2);

            pnlRightDetail.Controls.Add(_pnlDiagConditions);
            pnlRightDetail.Controls.Add(pnlCondBottom);
            pnlRightDetail.Controls.Add(pnlCondHeader);

            pnlCenterHost.Controls.Add(pnlRightDetail);
            pnlCenterHost.Controls.Add(pnlLeftColumn);

            _viewDiagnosis.Controls.Add(pnlCenterHost);
            _viewDiagnosis.Controls.Add(pnlRightTools);
            _viewDiagnosis.Controls.Add(pnlLeftOm);
            _pnlViewport.Controls.Add(_viewDiagnosis);
        }

        private Button CreateOmToggleButton(string text, Point loc, bool active, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(46, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = active ? OmActiveOrange : Color.FromArgb(192, 192, 192),
                ForeColor = active ? Color.White : Color.FromArgb(40, 40, 40),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(95, 95, 95);
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private Button CreateBlueArrowButton(string symbol, Point loc, Action onClick)
        {
            var btn = new Button
            {
                Text = symbol,
                Location = loc,
                Size = new Size(48, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(198, 198, 198),
                ForeColor = Color.FromArgb(20, 60, 210),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(115, 115, 115);
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void PaintDiagnosisBlockList(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            int w = _pnlDiagBlocks.ClientSize.Width;
            using (var hdrFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (var rowFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var stepBoxFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (var hdrBrush = new SolidBrush(Color.FromArgb(35, 35, 35)))
            {
                // Column Headers matching video 00:04: Seq/MB | Block name | Last | Step
                g.DrawString("Seq/MB", hdrFont, hdrBrush, 4, 2);
                g.DrawString("Block name", hdrFont, hdrBrush, 68, 2);
                g.DrawString("Last", hdrFont, hdrBrush, w - 88, 2);
                g.DrawString("Step", hdrFont, hdrBrush, w - 42, 2);

                int y = 22;
                int rowH = 28;
                int maxVisible = Math.Max(1, (_pnlDiagBlocks.ClientSize.Height - y) / (rowH + 2));

                for (int vis = 0; vis < maxVisible; vis++)
                {
                    int idx = _blockScrollOffset + vis;
                    if (idx >= _filteredDiagBlocks.Count) break;

                    DiagnosisBlockViewModel item = _filteredDiagBlocks[idx];
                    Rectangle rect = new Rectangle(2, y, w - 6, rowH);

                    Color bg = item.Status switch
                    {
                        DiagRowStatus.FaultRed => FaultRed,
                        DiagRowStatus.ActuatorBlue => ActuatorBlue,
                        DiagRowStatus.RunningGreen => RunningGreen,
                        _ => IdleCardWhite
                    };
                    Color fg = (item.Status == DiagRowStatus.FaultRed || item.Status == DiagRowStatus.ActuatorBlue)
                        ? Color.White
                        : Color.FromArgb(25, 25, 25);

                    using (var fill = new SolidBrush(bg))
                        g.FillRectangle(fill, rect);

                    using (var borderPen = idx == _selectedBlockIndex
                        ? new Pen(Color.Black, 2f)
                        : new Pen(Color.FromArgb(120, 120, 120), 1f))
                    {
                        g.DrawRectangle(borderPen, rect);
                    }

                    using (var fgBr = new SolidBrush(fg))
                    {
                        if (item.HasStarPrefix && item.Status == DiagRowStatus.FaultRed)
                            g.DrawString("*", rowFont, fgBr, rect.Left + 5, rect.Top + 5);

                        string numStr = item.SeqMbNumber.ToString();
                        g.DrawString(numStr, rowFont, fgBr, rect.Left + 24, rect.Top + 5);

                        string bName = item.DisplayName;
                        if (bName.Length > 33) bName = bName.Substring(0, 32) + "…";
                        g.DrawString(bName, rowFont, fgBr, rect.Left + 66, rect.Top + 5);

                        if (!item.IsMessageBlock)
                        {
                            Rectangle lastBox = new Rectangle(w - 92, rect.Top + 4, 34, 20);
                            g.FillRectangle(Brushes.White, lastBox);
                            g.DrawRectangle(Pens.Gray, lastBox);
                            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                            g.DrawString(item.LastStep.ToString(), stepBoxFont, Brushes.Black, lastBox, sf);

                            g.DrawString(item.ActiveStep.ToString(), rowFont, fgBr, w - 42, rect.Top + 5);
                        }
                    }

                    y += rowH + 2;
                }
            }
        }

        private void OnDiagnosisBlockListMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y < 22) return;
            int vis = (e.Y - 22) / 30;
            int idx = _blockScrollOffset + vis;
            if (idx >= 0 && idx < _filteredDiagBlocks.Count)
            {
                SelectDiagnosisBlock(idx);
            }
        }

        private void PaintDiagnosisStepsList(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            if (_selectedBlockIndex < 0 || _selectedBlockIndex >= _filteredDiagBlocks.Count) return;
            DiagnosisBlockViewModel blk = _filteredDiagBlocks[_selectedBlockIndex];

            int w = _pnlDiagSteps.ClientSize.Width;
            int y = 4;
            int rowH = 23;
            int maxVisible = Math.Max(1, (_pnlDiagSteps.ClientSize.Height - 6) / rowH);

            using (var font = new Font("Segoe UI", 9F, FontStyle.Regular))
            using (var boldFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                for (int vis = 0; vis < maxVisible; vis++)
                {
                    int idx = _stepScrollOffset + vis;
                    if (idx >= _currentStepNetworks.Count) break;

                    S7StlNetwork nw = _currentStepNetworks[idx];
                    Rectangle rowRect = new Rectangle(2, y, w - 6, rowH - 1);
                    bool selected = (idx == _selectedStepIndex);

                    if (selected)
                    {
                        g.FillRectangle(Brushes.White, rowRect);
                    }

                    int dispNo = nw.StepNumber > 0 ? nw.StepNumber : nw.NetworkNumber;
                    string title = nw.GetLocalizedTitle(_preferGerman);
                    if (string.IsNullOrWhiteSpace(title)) title = nw.Title ?? $"Network {nw.NetworkNumber}";
                    if (!title.StartsWith("S" + dispNo, StringComparison.OrdinalIgnoreCase) && !blk.IsMessageBlock && nw.StepNumber > 0)
                        title = $"S{dispNo}: {title}";

                    Font f = selected ? boldFont : font;
                    g.DrawString(dispNo.ToString(), f, Brushes.Black, 8, y + 2);
                    g.DrawString(title, f, Brushes.Black, 52, y + 2);

                    y += rowH;
                }
            }
        }

        private void OnDiagnosisStepsListMouseDown(object sender, MouseEventArgs e)
        {
            int vis = (e.Y - 4) / 23;
            int idx = _stepScrollOffset + vis;
            if (idx >= 0 && idx < _currentStepNetworks.Count)
            {
                SelectStepNetwork(idx);
            }
        }

        private void PaintDiagnosisConditionPane(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            if (_selectedBlockIndex < 0 || _selectedBlockIndex >= _filteredDiagBlocks.Count) return;
            DiagnosisBlockViewModel blk = _filteredDiagBlocks[_selectedBlockIndex];
            int w = _pnlDiagConditions.ClientSize.Width;

            using (var monoBold = new Font("Consolas", 10F, FontStyle.Bold))
            using (var sansBold = new Font("Segoe UI", 9.8F, FontStyle.Bold))
            {
                // If Message Block has active alarms and user hasn't drilled into a non-active network, show active alarm bars (video 00:08 & 01:26)
                if (blk.IsMessageBlock && blk.ActiveMessages.Count > 0)
                {
                    int y = 4;
                    foreach (var msg in blk.ActiveMessages)
                    {
                        Rectangle bar = new Rectangle(2, y, w - 6, 28);
                        Color barColor = msg.IsBlueInfo ? ActuatorBlue : FaultRed;
                        using (var br = new SolidBrush(barColor))
                            g.FillRectangle(br, bar);
                        g.DrawString($"{msg.MessageNumber}.  {msg.Text}", sansBold, Brushes.White, bar.Left + 8, bar.Top + 5);
                        y += 31;
                    }
                    y += 10;
                    // Also render STL lines of currently selected message network underneath!
                    DrawStlConditionRows(g, y, w, monoBold);
                    return;
                }

                DrawStlConditionRows(g, 4, w, monoBold);
            }
        }

        private void DrawStlConditionRows(Graphics g, int startY, int width, Font font)
        {
            var linesToShow = _missingOnlyFilter
                ? _currentEvaluatedLines.Where(l => !l.IsOutputAssignment && l.IsMissingCondition).ToList()
                : _currentEvaluatedLines;

            if (linesToShow.Count == 0)
            {
                using (var br = new SolidBrush(Color.FromArgb(35, 35, 35)))
                    g.DrawString(_missingOnlyFilter ? "No missing interlock conditions in selected step." : "No boolean STL instructions in selected network.",
                        Font, br, 8, startY + 6);
                return;
            }

            int rowH = 26;
            int maxVis = Math.Max(1, (_pnlDiagConditions.ClientSize.Height - startY) / (rowH + 2));
            int y = startY;

            for (int vis = 0; vis < maxVis; vis++)
            {
                int idx = _conditionScrollOffset + vis;
                if (idx >= linesToShow.Count) break;

                EvaluatedConditionLine line = linesToShow[idx];
                Rectangle rowRect = new Rectangle(2, y, width - 6, rowH);
                bool isMissing = !line.IsOutputAssignment && line.IsMissingCondition;
                bool isSelected = (idx == _selectedConditionIndex);

                if (isMissing)
                {
                    using (var redBr = new SolidBrush(FaultRed))
                        g.FillRectangle(redBr, rowRect);
                }
                else if (isSelected)
                {
                    using (var selBr = new SolidBrush(Color.FromArgb(172, 172, 172)))
                        g.FillRectangle(selBr, rowRect);
                }

                if (isSelected)
                {
                    using (var pen = new Pen(isMissing ? Color.Yellow : Color.White, 1.5f))
                        g.DrawRectangle(pen, rowRect);
                }

                Brush textBrush = isMissing
                    ? Brushes.White
                    : (line.IsOutputAssignment && line.CurrentRlo ? Brushes.Yellow : Brushes.Black);

                string stateBit = line.IsOutputAssignment
                    ? (line.CurrentRlo ? "1" : "0")
                    : (line.OperandState ? "1" : "0");
                string dispOperand = line.FormatOperand(_displaySymbolic, _displayWithoutDb);

                g.DrawString(line.Operation, font, textBrush, rowRect.Left + 8, rowRect.Top + 4);
                g.DrawString(stateBit, font, textBrush, rowRect.Left + 54, rowRect.Top + 4);
                g.DrawString(dispOperand, font, textBrush, rowRect.Left + 92, rowRect.Top + 4);

                y += rowH + 2;
            }
        }

        private void OnDiagnosisConditionMouseDown(object sender, MouseEventArgs e)
        {
            if (_selectedBlockIndex < 0 || _selectedBlockIndex >= _filteredDiagBlocks.Count) return;
            DiagnosisBlockViewModel blk = _filteredDiagBlocks[_selectedBlockIndex];
            int startY = (blk.IsMessageBlock && blk.ActiveMessages.Count > 0)
                ? 4 + blk.ActiveMessages.Count * 31 + 10
                : 4;

            if (e.Y < startY)
            {
                // Clicked an active alarm bar -> select its source network!
                int msgIdx = (e.Y - 4) / 31;
                if (msgIdx >= 0 && msgIdx < blk.ActiveMessages.Count && blk.ActiveMessages[msgIdx].SourceNetwork != null)
                {
                    int nwIdx = _currentStepNetworks.IndexOf(blk.ActiveMessages[msgIdx].SourceNetwork);
                    if (nwIdx >= 0) SelectStepNetwork(nwIdx);
                }
                return;
            }

            var linesToShow = _missingOnlyFilter
                ? _currentEvaluatedLines.Where(l => !l.IsOutputAssignment && l.IsMissingCondition).ToList()
                : _currentEvaluatedLines;

            int vis = (e.Y - startY) / 28;
            int idx = _conditionScrollOffset + vis;
            if (idx >= 0 && idx < linesToShow.Count)
            {
                _selectedConditionIndex = idx;
                EvaluatedConditionLine clicked = linesToShow[idx];
                _lblDiagOperandFooter.Text = clicked.FormatDetailFooter();

                // Double-click toggles live simulated PLC signal bit!
                if (e.Clicks >= 2 && !clicked.IsOutputAssignment && !string.IsNullOrEmpty(clicked.NormalizedAddress))
                {
                    _liveSignals[clicked.NormalizedAddress] = !clicked.OperandState;
                    ReevaluateCurrentNetwork();
                }
                _pnlDiagConditions.Invalidate();
            }
        }

        // =====================================================================
        // 4. SCREEN 6 — "LAD diagnosis" (Siemens KOP Green/Red Contact Canvas)
        // =====================================================================
        private void BuildScreen6LadDiagnosis()
        {
            _viewLad = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Visible = false };

            var pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(132, 132, 132), Padding = new Padding(8, 5, 8, 5) };
            _lblLadStepBadge = new Label
            {
                Text = "NW 1 / S1",
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(110, 26),
                Location = new Point(8, 6)
            };
            _lblLadNetworkTitle = new Label
            {
                Text = "[1.010FX1_SEQ_FB] S1: Wait for Jobdata",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(130, 8)
            };
            pnlTopBar.Controls.Add(_lblLadStepBadge);
            pnlTopBar.Controls.Add(_lblLadNetworkTitle);

            _lblLadOperandFooter = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 34,
                BackColor = Color.FromArgb(242, 242, 242),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                Text = "Double-click any contact to toggle simulated live PLC state (0 <-> 1)."
            };

            _ladCanvas = new LadNetworkCanvas { Dock = DockStyle.Fill };
            _ladCanvas.ConditionSelected += line =>
            {
                if (line != null) _lblLadOperandFooter.Text = line.FormatDetailFooter();
            };
            _ladCanvas.ConditionToggled += line =>
            {
                if (line != null && !string.IsNullOrEmpty(line.NormalizedAddress))
                {
                    _liveSignals[line.NormalizedAddress] = !line.OperandState;
                    ReevaluateCurrentNetwork();
                }
            };

            _viewLad.Controls.Add(_ladCanvas);
            _viewLad.Controls.Add(_lblLadOperandFooter);
            _viewLad.Controls.Add(pnlTopBar);
            _pnlViewport.Controls.Add(_viewLad);
        }

        // =====================================================================
        // 5. SCREEN 3 — "Overview movements: 1-1" (2-Col Warm-Beige Touch Grid)
        // =====================================================================
        private void BuildScreen3OverviewMovements()
        {
            _viewOverviewMovements = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Visible = false };
            _pnlOverviewGrid = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlOverviewGrid.Paint += PaintOverviewMovementsGrid;
            _pnlOverviewGrid.MouseDown += OnOverviewMovementsMouseDown;
            _viewOverviewMovements.Controls.Add(_pnlOverviewGrid);
            _pnlViewport.Controls.Add(_viewOverviewMovements);
        }

        private void PaintOverviewMovementsGrid(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            int padX = 24, padY = 18, gapX = 20, gapY = 12;
            int cols = 2, rows = 8;
            int cellW = (_pnlOverviewGrid.ClientSize.Width - padX * 2 - gapX) / cols;
            int cellH = Math.Min(56, (_pnlOverviewGrid.ClientSize.Height - padY * 2 - gapY * (rows - 1)) / rows);

            using (var cardFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (var borderPen = new Pen(Color.FromArgb(100, 100, 100), 1.5f))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                for (int slot = 0; slot < 16; slot++)
                {
                    int col = slot / 8;
                    int row = slot % 8;
                    Rectangle r = new Rectangle(padX + col * (cellW + gapX), padY + row * (cellH + gapY), cellW, cellH);

                    if (slot < _movementGroups.Count)
                    {
                        MovementOverviewGroup grp = _movementGroups[slot];
                        bool isSelected = (grp.Id == _selectedMovementGroupId);
                        using (var br = new SolidBrush(isSelected ? MovementActiveBlue : WarmBeigeCard))
                            g.FillRectangle(br, r);
                        g.DrawRectangle(borderPen, r);
                        g.DrawString(grp.GetTitle(_preferGerman), cardFont, isSelected ? Brushes.White : Brushes.Black, r, sf);
                    }
                    else
                    {
                        using (var emptyBr = new SolidBrush(Color.FromArgb(164, 164, 164)))
                            g.FillRectangle(emptyBr, r);
                        g.DrawRectangle(Pens.DimGray, r);
                    }
                }
            }
        }

        private void OnOverviewMovementsMouseDown(object sender, MouseEventArgs e)
        {
            int padX = 24, padY = 18, gapX = 20, gapY = 12;
            int cellW = (_pnlOverviewGrid.ClientSize.Width - padX * 2 - gapX) / 2;
            int cellH = Math.Min(56, (_pnlOverviewGrid.ClientSize.Height - padY * 2 - gapY * 7) / 8);

            for (int slot = 0; slot < _movementGroups.Count && slot < 16; slot++)
            {
                int col = slot / 8;
                int row = slot % 8;
                Rectangle r = new Rectangle(padX + col * (cellW + gapX), padY + row * (cellH + gapY), cellW, cellH);
                if (r.Contains(e.Location))
                {
                    _selectedMovementGroupId = _movementGroups[slot].Id;
                    _movementPageOffset = 0;
                    _pnlOverviewGrid.Invalidate();
                    NavigateToScreen(ScreenMovements);
                    break;
                }
            }
        }

        // =====================================================================
        // 6. SCREEN 4 — "Movements: <Group>" (Symmetric HOME / WORK Actuator Strips)
        // =====================================================================
        private void BuildScreen4Movements()
        {
            _viewMovements = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Visible = false };
            _pnlMovementRows = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlMovementRows.Paint += PaintMovementsScreen;
            _pnlMovementRows.MouseDown += OnMovementsScreenMouseDown;
            _viewMovements.Controls.Add(_pnlMovementRows);
            _pnlViewport.Controls.Add(_viewMovements);
        }

        private List<MovementEntry> GetActiveGroupMovements()
        {
            var byGroup = _movements.Where(m => m.GroupId == _selectedMovementGroupId).ToList();
            if (byGroup.Count > 0) return byGroup;
            return _movements;
        }

        private void PaintMovementsScreen(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            var groupMovements = GetActiveGroupMovements();
            int w = _pnlMovementRows.ClientSize.Width;
            int marginX = 14;
            int availW = w - marginX * 2;
            int rowH = 84;
            int gapY = 12;
            int startY = 16;

            // Proportional column widths matching video 00:48..00:54:
            // [HOME 7%] [LeftDir+Sensor 17%] [Seq|Step 8%] [Center Actuator Name 36%] [Seq|Step 8%] [RightDir+Sensor 17%] [WORK # 7%]
            int wEnd = (int)(availW * 0.075);
            int wAct = (int)(availW * 0.175);
            int wSeq = (int)(availW * 0.08);
            int wCenter = availW - (wEnd * 2 + wAct * 2 + wSeq * 2) - 18;

            using (var titleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (var subFont = new Font("Segoe UI", 8.8F, FontStyle.Bold))
            using (var smallFont = new Font("Segoe UI", 8.2F, FontStyle.Regular))
            using (var borderPen = new Pen(Color.FromArgb(95, 95, 95), 1f))
            {
                var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                for (int vis = 0; vis < 6; vis++)
                {
                    int idx = _movementPageOffset + vis;
                    if (idx >= groupMovements.Count) break;

                    MovementEntry m = groupMovements[idx];
                    int y = startY + vis * (rowH + gapY);
                    int simSide = _movementSimSide.TryGetValue(m.Id, out int sVal) ? sVal : (idx % 2);

                    int x = marginX;
                    Rectangle rHome = new Rectangle(x, y, wEnd, rowH); x += wEnd + 3;
                    Rectangle rLeftAct = new Rectangle(x, y, wAct, rowH); x += wAct + 3;
                    Rectangle rLeftSeq = new Rectangle(x, y + 18, wSeq, rowH - 36); x += wSeq + 3;
                    Rectangle rCenter = new Rectangle(x, y + 8, wCenter, rowH - 16); x += wCenter + 3;
                    Rectangle rRightSeq = new Rectangle(x, y + 18, wSeq, rowH - 36); x += wSeq + 3;
                    Rectangle rRightAct = new Rectangle(x, y, wAct, rowH); x += wAct + 3;
                    Rectangle rWork = new Rectangle(x, y, wEnd, rowH);

                    // HOME box
                    using (var homeBr = new SolidBrush(Color.FromArgb(194, 189, 176)))
                        g.FillRectangle(homeBr, rHome);
                    g.DrawRectangle(borderPen, rHome);
                    string homeLbl = !string.IsNullOrEmpty(m.EndPosLeftEn) ? m.EndPosLeftEn.ToUpperInvariant() : "HOME";
                    g.DrawString(homeLbl, subFont, Brushes.Black, rHome, sfCenter);

                    // Left Direction + Sensor (Bright Green #00D800 when in Home/Left position!)
                    using (var lBr = new SolidBrush(simSide == 0 ? RunningGreen : Color.FromArgb(207, 202, 192)))
                        g.FillRectangle(lBr, rLeftAct);
                    g.DrawRectangle(borderPen, rLeftAct);
                    string actL = _preferGerman && !string.IsNullOrEmpty(m.ActionLeftTextDe)
                        ? m.ActionLeftTextDe
                        : (!string.IsNullOrEmpty(m.ActionLeftTextEn) ? m.ActionLeftTextEn : "BACKWARD");
                    g.DrawString(actL.ToUpperInvariant(), subFont, Brushes.Black, new Rectangle(rLeftAct.X, rLeftAct.Y + 8, rLeftAct.Width, 26), sfCenter);
                    g.DrawLine(borderPen, rLeftAct.Left + 6, rLeftAct.Top + 42, rLeftAct.Right - 6, rLeftAct.Top + 42);
                    g.DrawString(m.LeftPrimarySensor ?? "", smallFont, Brushes.Black, new Rectangle(rLeftAct.X, rLeftAct.Y + 46, rLeftAct.Width, 28), sfCenter);

                    // Left [Chain | Step] mini boxes
                    DrawChainStepPair(g, rLeftSeq, m.ChainLeft, m.StepLeft, simSide == 0, smallFont, sfCenter);

                    // Center Actuator Name Banner (#DDD8C8)
                    using (var cBr = new SolidBrush(WarmBeigeCard))
                        g.FillRectangle(cBr, rCenter);
                    g.DrawRectangle(borderPen, rCenter);
                    string actName = (_preferGerman || string.IsNullOrEmpty(m.NameEn)) ? m.NameDe : m.NameEn;
                    g.DrawString(actName, titleFont, Brushes.Black, rCenter, sfCenter);

                    // Right [Chain | Step] mini boxes
                    DrawChainStepPair(g, rRightSeq, m.ChainRight, m.StepRight, simSide == 1, smallFont, sfCenter);

                    // Right Direction + Sensor (Bright Green #00D800 when in Work/Right position!)
                    using (var rBr = new SolidBrush(simSide == 1 ? RunningGreen : Color.FromArgb(207, 202, 192)))
                        g.FillRectangle(rBr, rRightAct);
                    g.DrawRectangle(borderPen, rRightAct);
                    string actR = _preferGerman && !string.IsNullOrEmpty(m.ActionRightTextDe)
                        ? m.ActionRightTextDe
                        : (!string.IsNullOrEmpty(m.ActionRightTextEn) ? m.ActionRightTextEn : "FORWARD");
                    g.DrawString(actR.ToUpperInvariant(), subFont, Brushes.Black, new Rectangle(rRightAct.X, rRightAct.Y + 8, rRightAct.Width, 26), sfCenter);
                    g.DrawLine(borderPen, rRightAct.Left + 6, rRightAct.Top + 42, rRightAct.Right - 6, rRightAct.Top + 42);
                    g.DrawString(m.RightPrimarySensor ?? "", smallFont, Brushes.Black, new Rectangle(rRightAct.X, rRightAct.Y + 46, rRightAct.Width, 28), sfCenter);

                    // WORK # box
                    using (var workBr = new SolidBrush(Color.FromArgb(194, 189, 176)))
                        g.FillRectangle(workBr, rWork);
                    g.DrawRectangle(borderPen, rWork);
                    string workLbl = !string.IsNullOrEmpty(m.EndPosRightEn) ? m.EndPosRightEn.ToUpperInvariant() : "WORK\n#";
                    g.DrawString(workLbl, subFont, Brushes.Black, rWork, sfCenter);
                }
            }
        }

        private static void DrawChainStepPair(Graphics g, Rectangle rect, int chain, int step, bool active, Font font, StringFormat sf)
        {
            int half = (rect.Width - 2) / 2;
            Rectangle r1 = new Rectangle(rect.X, rect.Y, half, rect.Height);
            Rectangle r2 = new Rectangle(rect.X + half + 2, rect.Y, half, rect.Height);
            Brush b = active ? new SolidBrush(Color.FromArgb(180, 255, 180)) : Brushes.White;
            g.FillRectangle(b, r1);
            g.FillRectangle(b, r2);
            if (active) b.Dispose();
            g.DrawRectangle(Pens.DimGray, r1);
            g.DrawRectangle(Pens.DimGray, r2);
            if (chain > 0) g.DrawString(chain.ToString(), font, Brushes.Black, r1, sf);
            if (step > 0) g.DrawString(step.ToString(), font, Brushes.Black, r2, sf);
        }

        private void OnMovementsScreenMouseDown(object sender, MouseEventArgs e)
        {
            var groupMovements = GetActiveGroupMovements();
            int vis = (e.Y - 16) / 96;
            int idx = _movementPageOffset + vis;
            if (idx < 0 || idx >= groupMovements.Count || vis < 0 || vis >= 6) return;

            MovementEntry m = groupMovements[idx];
            int w = _pnlMovementRows.ClientSize.Width;
            int availW = w - 28;
            int wEnd = (int)(availW * 0.075);
            int wAct = (int)(availW * 0.175);
            int wSeq = (int)(availW * 0.08);
            int wCenter = availW - (wEnd * 2 + wAct * 2 + wSeq * 2) - 18;

            int leftSeqStart = 14 + wEnd + wAct + 6;
            int rightSeqStart = leftSeqStart + wSeq + wCenter + 6;

            if (e.X >= leftSeqStart && e.X <= leftSeqStart + wSeq && m.ChainLeft > 0)
            {
                JumpToSequenceAndStep(m.ChainLeft, m.StepLeft);
            }
            else if (e.X >= rightSeqStart && e.X <= rightSeqStart + wSeq && m.ChainRight > 0)
            {
                JumpToSequenceAndStep(m.ChainRight, m.StepRight);
            }
            else if (e.X < leftSeqStart)
            {
                _movementSimSide[m.Id] = 0;
                _pnlMovementRows.Invalidate();
            }
            else if (e.X > rightSeqStart + wSeq)
            {
                _movementSimSide[m.Id] = 1;
                _pnlMovementRows.Invalidate();
            }
        }

        // =====================================================================
        // 7. SCREEN 40 — "Para system" (7 White-Lined Industrial Config Rows)
        // =====================================================================
        private void BuildScreen40ParaSystem()
        {
            _viewParaSystem = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Visible = false };
            _pnlParaTable = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlParaTable.Paint += PaintParaSystemTable;
            _pnlParaTable.MouseDown += OnParaSystemMouseDown;

            _txtPlcIpInline = new TextBox
            {
                Text = _plcIpAddress,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Width = 170,
                Location = new Point(360, 392),
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtPlcIpInline.TextChanged += (s, e) => _plcIpAddress = _txtPlcIpInline.Text.Trim();
            _pnlParaTable.Controls.Add(_txtPlcIpInline);

            _viewParaSystem.Controls.Add(_pnlParaTable);
            _pnlViewport.Controls.Add(_viewParaSystem);
        }

        private void PaintParaSystemTable(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            int w = _pnlParaTable.ClientSize.Width;
            int rowH = 82;
            int leftNumX = 22;
            int labelX = 68;
            int valX = 360;

            _txtPlcIpInline.Location = new Point(valX, 4 * rowH + 28);

            using (var whiteLine = new Pen(Color.White, 1.5f))
            using (var numFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (var lblFont = new Font("Segoe UI", 10.5F, FontStyle.Regular))
            using (var boldFont = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (var cyanBrush = new SolidBrush(Color.FromArgb(0, 245, 255)))
            {
                string[] titles =
                {
                    "Project",
                    "Panel number",
                    "File Path RSS-Feed",
                    "Options diagnosis",
                    "IP-Address PLC",
                    "Language / Mnemonic",
                    "Softkeys"
                };

                for (int r = 0; r < 7; r++)
                {
                    int y = 8 + r * rowH;
                    g.DrawLine(whiteLine, 14, y + rowH - 2, w - 14, y + rowH - 2);
                    g.DrawString((r + 1).ToString(), numFont, Brushes.White, leftNumX, y + 26);
                    g.DrawString(titles[r], lblFont, Brushes.White, labelX, y + 26);

                    switch (r)
                    {
                        case 0: // 1 Project
                            string dispBase = _baseDir.TrimEnd('\\');
                            if (dispBase.Length > 64) dispBase = dispBase.Substring(0, 28) + "..." + dispBase.Substring(dispBase.Length - 33);
                            g.DrawString(dispBase, lblFont, Brushes.Black, valX, y + 8);
                            g.DrawString($@"\Lp_Projects\{_activePackage?.StationName}", boldFont, cyanBrush, valX, y + 30);
                            g.DrawString("Generate with DiagGen V14.7.3.0", lblFont, Brushes.White, valX, y + 53);
                            DrawTouchOptionBox(g, new Rectangle(w - 250, y + 20, 215, 38), $"Switch Station ({_activePackage?.StationName})", true);
                            break;

                        case 1: // 2 Panel number
                            DrawTouchOptionBox(g, new Rectangle(valX, y + 22, 68, 34), _panelNumber.ToString(), true);
                            DrawTouchOptionBox(g, new Rectangle(valX + 80, y + 22, 42, 34), "+", false);
                            DrawTouchOptionBox(g, new Rectangle(valX + 128, y + 22, 42, 34), "-", false);
                            break;

                        case 2: // 3 File Path RSS-Feed
                            g.DrawString(Path.Combine(_baseDir, "RSS_DiagAddOn.xml"), lblFont, Brushes.Black, valX, y + 10);
                            DrawCheckboxOption(g, new Rectangle(valX, y + 40, 75, 28), "SK", _rssSk);
                            DrawCheckboxOption(g, new Rectangle(valX + 90, y + 40, 75, 28), "MB", _rssMb);
                            DrawCheckboxOption(g, new Rectangle(valX + 180, y + 40, 85, 28), "SYS", _rssSys);
                            break;

                        case 3: // 4 Options diagnosis
                            DrawTouchOptionBox(g, new Rectangle(valX, y + 20, 195, 38),
                                _displayWithoutDb ? "Display without DB" : "Display with DB", _displayWithoutDb);
                            DrawTouchOptionBox(g, new Rectangle(valX + 215, y + 20, 175, 38),
                                _displaySymbolic ? "Display Sym" : "Display Abs", _displaySymbolic);
                            break;

                        case 4: // 5 IP-Address PLC
                            DrawTouchOptionBox(g, new Rectangle(valX + 190, y + 22, 185, 34), "Test DB997 TCP", false);
                            if (!string.IsNullOrEmpty(_tcpTestStatusText))
                                g.DrawString(_tcpTestStatusText, boldFont, cyanBrush, valX + 392, y + 28);
                            break;

                        case 5: // 6 Language / Mnemonic
                            string langDisp = _preferGerman ? "Deutsch" : "English";
                            string mnemDisp = _preferGerman ? "German (E/A/M)" : "International (I/Q/M)";
                            DrawTouchOptionBox(g, new Rectangle(valX, y + 20, 165, 38), langDisp, true);
                            DrawTouchOptionBox(g, new Rectangle(valX + 185, y + 20, 205, 38), mnemDisp, false);
                            break;

                        case 6: // 7 Softkeys
                            DrawTouchOptionBox(g, new Rectangle(valX, y + 20, 140, 38), "Symbol", _softkeySymbolMode);
                            DrawTouchOptionBox(g, new Rectangle(valX + 155, y + 20, 140, 38), "Text", !_softkeySymbolMode);
                            break;
                    }
                }
            }
        }

        private static void DrawTouchOptionBox(Graphics g, Rectangle rect, string text, bool highlighted)
        {
            Color fill = highlighted ? Color.FromArgb(242, 242, 242) : Color.FromArgb(196, 196, 196);
            using (var br = new SolidBrush(fill))
                g.FillRectangle(br, rect);
            using (var pen = new Pen(highlighted ? Color.Black : Color.FromArgb(100, 100, 100), highlighted ? 2f : 1f))
                g.DrawRectangle(pen, rect);
            using (var f = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(text, f, Brushes.Black, rect, sf);
            }
        }

        private static void DrawCheckboxOption(Graphics g, Rectangle rect, string label, bool isChecked)
        {
            Rectangle box = new Rectangle(rect.X, rect.Y + 3, 20, 20);
            g.FillRectangle(Brushes.White, box);
            g.DrawRectangle(Pens.Black, box);
            if (isChecked)
            {
                using (var p = new Pen(Color.Black, 2.2f))
                {
                    g.DrawLine(p, box.Left + 3, box.Top + 10, box.Left + 8, box.Bottom - 4);
                    g.DrawLine(p, box.Left + 8, box.Bottom - 4, box.Right - 3, box.Top + 4);
                }
            }
            using (var f = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                g.DrawString(label, f, Brushes.White, box.Right + 6, rect.Y + 2);
        }

        private void OnParaSystemMouseDown(object sender, MouseEventArgs e)
        {
            int w = _pnlParaTable.ClientSize.Width;
            int rowH = 82;
            int valX = 360;
            int row = (e.Y - 8) / rowH;
            int ry = 8 + row * rowH;

            switch (row)
            {
                case 0:
                    if (new Rectangle(w - 250, ry + 20, 215, 38).Contains(e.Location))
                        CycleStationProject(1);
                    break;
                case 1:
                    if (new Rectangle(valX + 80, ry + 22, 42, 34).Contains(e.Location)) { _panelNumber++; _pnlParaTable.Invalidate(); }
                    else if (new Rectangle(valX + 128, ry + 22, 42, 34).Contains(e.Location)) { _panelNumber = Math.Max(1, _panelNumber - 1); _pnlParaTable.Invalidate(); }
                    break;
                case 2:
                    if (new Rectangle(valX, ry + 40, 75, 28).Contains(e.Location)) { _rssSk = !_rssSk; _pnlParaTable.Invalidate(); }
                    else if (new Rectangle(valX + 90, ry + 40, 75, 28).Contains(e.Location)) { _rssMb = !_rssMb; _pnlParaTable.Invalidate(); }
                    else if (new Rectangle(valX + 180, ry + 40, 85, 28).Contains(e.Location)) { _rssSys = !_rssSys; _pnlParaTable.Invalidate(); }
                    break;
                case 3:
                    if (new Rectangle(valX, ry + 20, 195, 38).Contains(e.Location))
                    {
                        _displayWithoutDb = !_displayWithoutDb;
                        _ladCanvas.DisplayWithoutDb = _displayWithoutDb;
                        _pnlParaTable.Invalidate();
                    }
                    else if (new Rectangle(valX + 215, ry + 20, 175, 38).Contains(e.Location))
                    {
                        ToggleSymbolicDisplay();
                        _pnlParaTable.Invalidate();
                    }
                    break;
                case 4:
                    if (new Rectangle(valX + 190, ry + 22, 185, 34).Contains(e.Location))
                        RunPlcLoopbackVerification();
                    break;
                case 5:
                    if (new Rectangle(valX, ry + 20, 390, 38).Contains(e.Location))
                        _cmbLanguage.SelectedIndex = _preferGerman ? 0 : 1;
                    break;
                case 6:
                    if (new Rectangle(valX, ry + 20, 140, 38).Contains(e.Location))
                    {
                        _softkeySymbolMode = true;
                        ConfigureSoftkeysForScreen(_currentScreen);
                        _pnlParaTable.Invalidate();
                    }
                    else if (new Rectangle(valX + 155, ry + 20, 140, 38).Contains(e.Location))
                    {
                        _softkeySymbolMode = false;
                        ConfigureSoftkeysForScreen(_currentScreen);
                        _pnlParaTable.Invalidate();
                    }
                    break;
            }
        }

        // =====================================================================
        // 8. SCREEN 21 — "Message history" & SCREEN 39 — "Top Ten: Duration"
        // =====================================================================
        private void BuildScreen21MessageHistory()
        {
            _viewMessageHistory = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Visible = false };
            _pnlHistoryRows = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlHistoryRows.Paint += PaintMessageHistoryScreen;
            _pnlHistoryRows.MouseDown += OnCategoryFilterMouseDown;
            _viewMessageHistory.Controls.Add(_pnlHistoryRows);
            _pnlViewport.Controls.Add(_viewMessageHistory);
        }

        private List<HistoricalAlarmEntry> GetFilteredHistory()
        {
            return _alarmHistory.Where(a =>
                (a.Category == 'F' && _filterF) ||
                (a.Category == 'W' && _filterW) ||
                (a.Category == 'I' && _filterI) ||
                (a.Category == 'S' && _filterS)).ToList();
        }

        private void PaintMessageHistoryScreen(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            int w = _pnlHistoryRows.ClientSize.Width;
            int h = _pnlHistoryRows.ClientSize.Height;
            int filterBarH = 44;
            int listH = h - filterBarH - 8;
            int rowH = 52;
            int maxRows = Math.Max(1, listH / rowH);

            var filtered = GetFilteredHistory();
            using (var metaFont = new Font("Segoe UI", 8.8F, FontStyle.Regular))
            using (var msgFont = new Font("Segoe UI", 9.8F, FontStyle.Bold))
            {
                for (int vis = 0; vis < maxRows; vis++)
                {
                    int idx = _historyScrollOffset + vis;
                    if (idx >= filtered.Count) break;

                    HistoricalAlarmEntry entry = filtered[idx];
                    Rectangle r = new Rectangle(8, 6 + vis * rowH, w - 16, rowH - 2);
                    Color rowBg = (vis % 2 == 0) ? Color.FromArgb(239, 239, 239) : Color.FromArgb(221, 213, 192);
                    using (var br = new SolidBrush(rowBg))
                        g.FillRectangle(br, r);
                    g.DrawRectangle(Pens.Gray, r);

                    Color badgeColor = entry.Category switch
                    {
                        'F' => FaultRed,
                        'W' => Color.FromArgb(235, 140, 0),
                        'I' => ActuatorBlue,
                        _ => Color.FromArgb(40, 40, 40)
                    };
                    Rectangle catBadge = new Rectangle(r.Left + 6, r.Top + 6, 24, r.Height - 12);
                    using (var cb = new SolidBrush(badgeColor))
                        g.FillRectangle(cb, catBadge);
                    g.DrawString(entry.Category.ToString(), msgFont, Brushes.White, catBadge.Left + 6, catBadge.Top + 10);

                    string wentStr = entry.TimestampWent.HasValue ? entry.TimestampWent.Value.ToString("HH:mm:ss") : "ACTIVE";
                    string line1 = $"{entry.TimestampCame:yyyy-MM-dd HH:mm:ss}   ->   {wentStr}   (Duration: {entry.Duration:mm\\:ss})   [{entry.BlockNumber} {entry.BlockName}]";
                    string line2 = $"#{entry.MessageNumber}: {entry.MessageText}";

                    g.DrawString(line1, metaFont, Brushes.DimGray, r.Left + 40, r.Top + 5);
                    g.DrawString(line2, msgFont, Brushes.Black, r.Left + 40, r.Top + 25);
                }
            }

            // Magenta bottom bar + F / W / I / S filter bar (matching video 01:14..01:18)
            using (var magBr = new SolidBrush(MagentaBar))
                g.FillRectangle(magBr, 8, h - filterBarH - 5, w - 16, 4);

            DrawCategoryFilterBar(g, h - filterBarH + 4);
        }

        private void BuildScreen39TopTen()
        {
            _viewTopTen = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Visible = false };
            _pnlTopTenChart = new BufferedIndustrialPanel { Dock = DockStyle.Fill, BackColor = HmiGrayBg };
            _pnlTopTenChart.Paint += PaintTopTenScreen;
            _pnlTopTenChart.MouseDown += OnCategoryFilterMouseDown;
            _viewTopTen.Controls.Add(_pnlTopTenChart);
            _pnlViewport.Controls.Add(_viewTopTen);
        }

        private void PaintTopTenScreen(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(HmiGrayBg);

            int w = _pnlTopTenChart.ClientSize.Width;
            int h = _pnlTopTenChart.ClientSize.Height;

            // Top range & mode header
            using (var hdrFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                string rangeTxt = $"From: {DateTime.Today.AddDays(-7):yyyy-MM-dd 06:00}   To: {DateTime.Now:yyyy-MM-dd HH:mm}   |   Mode: {(_topTenByDuration ? "Total Duration" : "Occurrence Count")}";
                g.DrawString(rangeTxt, hdrFont, Brushes.White, 14, 10);
            }

            var ranked = (_topTenByDuration
                ? GetFilteredHistory().OrderByDescending(x => x.Duration.TotalSeconds)
                : GetFilteredHistory().OrderByDescending(x => x.OccurrenceCount))
                .Take(10).ToList();

            int leftListW = (int)(w * 0.44);
            int chartX = leftListW + 24;
            int chartW = w - chartX - 78;
            int topY = 56;
            int rowH = 46;

            // Percentage vertical grid lines: 0% | 25% | 50% | 75% | 100% (matching video 01:20)
            using (var gridPen = new Pen(Color.White, 1f) { DashStyle = DashStyle.Dot })
            using (var axisFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var rowFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                for (int p = 0; p <= 4; p++)
                {
                    int gx = chartX + (chartW * p) / 4;
                    g.DrawLine(gridPen, gx, topY - 12, gx, topY + 10 * rowH);
                    g.DrawString($"{p * 25}%", axisFont, Brushes.White, gx - 14, topY - 26);
                }

                double maxVal = ranked.Count > 0
                    ? (_topTenByDuration ? Math.Max(1, ranked[0].Duration.TotalSeconds) : Math.Max(1, ranked[0].OccurrenceCount))
                    : 1;

                for (int i = 0; i < ranked.Count; i++)
                {
                    var item = ranked[i];
                    int y = topY + i * rowH;
                    Rectangle lblRect = new Rectangle(12, y, leftListW, rowH - 6);
                    using (var cardBr = new SolidBrush(i % 2 == 0 ? IdleCardWhite : WarmBeigeCard))
                        g.FillRectangle(cardBr, lblRect);
                    g.DrawRectangle(Pens.DimGray, lblRect);

                    string label = $"{i + 1}. [{item.BlockName}] {item.MessageText}";
                    if (label.Length > 52) label = label.Substring(0, 51) + "…";
                    g.DrawString(label, rowFont, Brushes.Black, lblRect.Left + 8, lblRect.Top + 11);

                    double val = _topTenByDuration ? item.Duration.TotalSeconds : item.OccurrenceCount;
                    int barW = Math.Max(6, (int)((val / maxVal) * chartW));
                    Color barColor = item.Category switch
                    {
                        'F' => FaultRed,
                        'W' => Color.FromArgb(235, 140, 0),
                        'I' => ActuatorBlue,
                        _ => Color.FromArgb(55, 55, 55)
                    };
                    Rectangle barRect = new Rectangle(chartX, y + 6, barW, rowH - 18);
                    using (var bBr = new SolidBrush(barColor))
                        g.FillRectangle(bBr, barRect);
                    g.DrawRectangle(Pens.Black, barRect);

                    string metricTxt = _topTenByDuration ? $"{item.Duration:mm\\:ss} min" : $"{item.OccurrenceCount}x";
                    g.DrawString(metricTxt, axisFont, Brushes.White, barRect.Right + 6, y + 10);
                }
            }

            DrawCategoryFilterBar(g, h - 40);
        }

        private void DrawCategoryFilterBar(Graphics g, int y)
        {
            (char Cat, string Name, Color Col, bool Active)[] cats =
            {
                ('F', "F  Fault", FaultRed, _filterF),
                ('W', "W  Warning", Color.FromArgb(235, 140, 0), _filterW),
                ('I', "I  Info", ActuatorBlue, _filterI),
                ('S', "S  System", Color.FromArgb(40, 40, 40), _filterS)
            };

            for (int i = 0; i < cats.Length; i++)
            {
                int x = 16 + i * 150;
                Rectangle pill = new Rectangle(x, y, 132, 30);
                using (var br = new SolidBrush(cats[i].Col))
                    g.FillRectangle(br, pill);
                g.DrawRectangle(Pens.White, pill);
                DrawCheckboxOption(g, new Rectangle(x + 8, y + 2, 118, 26), cats[i].Name, cats[i].Active);
            }
        }

        private void OnCategoryFilterMouseDown(object sender, MouseEventArgs e)
        {
            Control c = (Control)sender;
            int fy = c.ClientSize.Height - 40;
            if (e.Y < fy - 4) return;

            int slot = (e.X - 16) / 150;
            if (slot == 0) _filterF = !_filterF;
            else if (slot == 1) _filterW = !_filterW;
            else if (slot == 2) _filterI = !_filterI;
            else if (slot == 3) _filterS = !_filterS;
            c.Invalidate();
        }

        // =====================================================================
        // 9. SCREEN 35 — "Version" (Native x86 DLLs & DB997 Verification Report)
        // =====================================================================
        private void BuildScreen35Version()
        {
            _viewVersion = new Panel { Dock = DockStyle.Fill, BackColor = HmiGrayBg, Padding = new Padding(16), Visible = false };
            _txtVersionReport = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(242, 242, 242),
                ForeColor = Color.Black,
                Font = new Font("Consolas", 10F)
            };
            _viewVersion.Controls.Add(_txtVersionReport);
            _pnlViewport.Controls.Add(_viewVersion);
        }

        // =====================================================================
        // 10. DATA LOADING, STATION MODELING & SCREEN NAVIGATION
        // =====================================================================
        public void LoadRuntimeData()
        {
            string lpProjectsDir = Path.Combine(_baseDir, "Lp_Projects");
            if (!Directory.Exists(lpProjectsDir)) return;

            _uiSymbols = _repo.LoadUiSymbols("Englisch");
            _screenSoftkeys = _repo.LoadScreenSoftkeyDefinitions();
            _commParams = _repo.LoadCommunicationParameters();
            _alarmTemplates = _repo.LoadAlarmTemplates();

            _availableStations.Clear();
            foreach (string dir in Directory.GetDirectories(lpProjectsDir))
                _availableStations.Add(Path.GetFileName(dir));

            string preferred = _availableStations.Contains("==RU=BSAC1_1")
                ? "==RU=BSAC1_1"
                : _availableStations.FirstOrDefault();

            if (!string.IsNullOrEmpty(preferred))
                LoadStation(preferred);
        }

        public void LoadStation(string stationFolderName)
        {
            string stationDir = Path.Combine(_baseDir, "Lp_Projects", stationFolderName);
            _activePackage = S7ProjectParser.LoadStationPackage(stationDir);

            string stationMdb = Directory.GetFiles(stationDir, "*.mdb").FirstOrDefault();
            if (!string.IsNullOrEmpty(stationMdb) && File.Exists(stationMdb))
            {
                _stationSystem = _repo.LoadStationSystemSettings(stationMdb);
                _sequenceBlocks = _repo.LoadStationSequenceBlocks(stationMdb);
                _movementGroups = _repo.LoadStationMovementGroups(stationMdb);
                _movements = _repo.LoadStationMovements(stationMdb);
            }

            if (_movementGroups.Count == 0 && _movements.Count > 0)
            {
                foreach (var g in _movements.GroupBy(m => Math.Max(1, m.GroupId)))
                {
                    _movementGroups.Add(new MovementOverviewGroup
                    {
                        Id = g.Key,
                        TitleEn = $"{stationFolderName} Group {g.Key}",
                        TitleDe = $"{stationFolderName} Gruppe {g.Key}"
                    });
                }
            }
            if (_movementGroups.Count > 0)
                _selectedMovementGroupId = _movementGroups[0].Id;

            _lblStationAkz.Text = stationFolderName;

            BuildDiagnosisViewModelForStation();
            InitializeShopfloorSimulationSignals(withActiveFaults: true);
            PopulateHistoricalAlarms();
            ApplyOperatingModeFilter();
            RefreshVersionSummary();
            RefreshAllActiveViews();
        }

        private void BuildDiagnosisViewModelForStation()
        {
            _allDiagBlocks.Clear();
            if (_activePackage == null) return;

            var fbByNumber = _activePackage.Blocks
                .Where(b => b.BlockKind == "FUNCTION_BLOCK" && b.BlockNumber > 0)
                .GroupBy(b => b.BlockNumber)
                .ToDictionary(g => g.Key, g => g.First());

            // Build shopfloor Seq/MB entries from [Schrittketten_Meldebausteine] with linked S7L FB 2000+ID / FB 1000+ID
            foreach (var entry in _sequenceBlocks.Where(s => !string.IsNullOrWhiteSpace(s.TitleDe)))
            {
                fbByNumber.TryGetValue(2000 + entry.Id, out S7BlockDefinition fb2000);
                fbByNumber.TryGetValue(1000 + entry.Id, out S7BlockDefinition fb1000);
                fbByNumber.TryGetValue(entry.Id, out S7BlockDefinition fbDirect);
                S7BlockDefinition primary = fb2000 ?? fb1000 ?? fbDirect;

                string rawTitle = entry.TitleDe.Trim().TrimStart('+');
                int opMode = DetermineOperatingMode(entry.Id, rawTitle);
                bool isMsg = rawTitle.IndexOf("Message", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             rawTitle.IndexOf("OPMode", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             rawTitle.IndexOf("CrosRef", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             (primary != null && !primary.Networks.Any(n => n.StepNumber > 0) && entry.Id <= 3);

                string cleanDisplay = FormatShopfloorBlockName(entry.Id, rawTitle, isMsg);

                _allDiagBlocks.Add(new DiagnosisBlockViewModel
                {
                    SeqMbNumber = entry.Id,
                    DisplayName = cleanDisplay,
                    OperatingMode = opMode,
                    IsMessageBlock = isMsg,
                    HasStarPrefix = (entry.Id == 1),
                    PrimaryBlock = primary
                });
            }

            // Include any additional S7L FBs with networks that weren't listed in [Schrittketten_Meldebausteine]
            var coveredBlocks = new HashSet<S7BlockDefinition>(_allDiagBlocks.Where(b => b.PrimaryBlock != null).Select(b => b.PrimaryBlock));
            foreach (var blk in _activePackage.Blocks.Where(b => b.Networks.Count > 0 && !coveredBlocks.Contains(b)))
            {
                if (blk.BlockNumber >= 1000 && blk.BlockNumber < 2000 && fbByNumber.ContainsKey(blk.BlockNumber + 1000))
                    continue; // Paired with FB 2000+ID already

                int seqId = blk.BlockNumber >= 2000 ? blk.BlockNumber - 2000 : blk.BlockNumber;
                if (_allDiagBlocks.Any(x => x.SeqMbNumber == seqId)) continue;

                bool hasSteps = blk.Networks.Any(n => n.StepNumber > 0);
                string name = !string.IsNullOrWhiteSpace(blk.Title) ? blk.Title.Trim() : $"{blk.BlockKind}_{blk.BlockIdentifier}";
                _allDiagBlocks.Add(new DiagnosisBlockViewModel
                {
                    SeqMbNumber = seqId,
                    DisplayName = FormatShopfloorBlockName(seqId, name, !hasSteps),
                    OperatingMode = DetermineOperatingMode(seqId, name),
                    IsMessageBlock = !hasSteps,
                    PrimaryBlock = blk
                });
            }

            _allDiagBlocks.Sort((a, b) => a.SeqMbNumber.CompareTo(b.SeqMbNumber));
        }

        private static int DetermineOperatingMode(int id, string rawTitle)
        {
            if (id == 1 || rawTitle.StartsWith("0.") || rawTitle.IndexOf("General", StringComparison.OrdinalIgnoreCase) >= 0)
                return 0; // General (visible in all OMs)
            if (rawTitle.StartsWith("2.") || (id >= 20 && id < 30))
                return 2; // OM2
            if (rawTitle.StartsWith("3.") || (id >= 30 && id < 40))
                return 3; // OM2 / Secondary mode group
            return 1;     // OM1
        }

        private static string FormatShopfloorBlockName(int id, string raw, bool isMsg)
        {
            if (id == 1 && raw.IndexOf("General", StringComparison.OrdinalIgnoreCase) >= 0)
                return "GENERAL_MESSAGES_FB";
            if (raw.IndexOf("1.000OPMode_FB", StringComparison.OrdinalIgnoreCase) >= 0)
                return "OP-MODE_1_MESSAGES_FB";
            if (raw.IndexOf("1.000OpmodeCrosRef", StringComparison.OrdinalIgnoreCase) >= 0)
                return "OP-MODE_1_DIAG_ACTUATORS_FB";
            if (raw.IndexOf("2.000OPMode_FB", StringComparison.OrdinalIgnoreCase) >= 0)
                return "OP-MODE_2_MESSAGES_FB";
            if (raw.IndexOf("2.000OpmodeCrosRef", StringComparison.OrdinalIgnoreCase) >= 0)
                return "OP-MODE_2_DIAG_ACTUATORS_FB";
            if (raw.IndexOf("3.000OPMode_FB", StringComparison.OrdinalIgnoreCase) >= 0)
                return "OP-MODE_3_MESSAGES_FB";

            string s = raw.Replace("++", "").Replace(" ", "_").ToUpperInvariant();
            if (!isMsg && !s.EndsWith("_FB") && !s.Contains("_SEQ"))
                s += "_SEQ_FB";
            return s;
        }

        private void InitializeShopfloorSimulationSignals(bool withActiveFaults)
        {
            _liveSignals.Clear();
            _liveSignals["M 3.1"] = true;  // RLO_1 always 1
            _liveSignals["M 3.0"] = false; // RLO_0 always 0

            // Pre-satisfy most background interlocks so 1-2 realistic missing conditions stand out clearly in bright red!
            if (_activePackage != null)
            {
                foreach (var blk in _activePackage.Blocks)
                {
                    foreach (var nw in blk.Networks.Take(12))
                    {
                        foreach (string raw in nw.Instructions)
                        {
                            string t = raw.Trim().TrimEnd(';');
                            if (t.StartsWith("A ") || t.StartsWith("U "))
                            {
                                string addr = S7ProjectParser.NormalizeAddress(t.Substring(2));
                                if (addr != "M 3.0" && !_liveSignals.ContainsKey(addr))
                                    _liveSignals[addr] = true;
                            }
                        }
                    }
                }

                // Inject realistic shopfloor missing sensor interlocks (matching video 00:04..00:16)
                if (withActiveFaults)
                {
                    _liveSignals["DB20000.DBX 814.0"] = false;
                    _liveSignals["DB12007.DBX 1966.1"] = false;
                    _liveSignals["DB12005.DBX 274.1"] = false;
                    _liveSignals["I 3401.3"] = false;
                    _liveSignals["E 5.4"] = false;
                }
            }

            for (int i = 0; i < _allDiagBlocks.Count; i++)
            {
                DiagnosisBlockViewModel vm = _allDiagBlocks[i];
                vm.ActiveMessages.Clear();

                if (vm.IsMessageBlock)
                {
                    if (withActiveFaults && (vm.SeqMbNumber == 1 || vm.SeqMbNumber == 2 || vm.SeqMbNumber == 20))
                    {
                        vm.Status = DiagRowStatus.FaultRed;
                        PopulateSimulatedBlockMessages(vm, isBlue: false);
                    }
                    else if (vm.DisplayName.Contains("ACTUATORS") || vm.SeqMbNumber == 3 || vm.SeqMbNumber == 21)
                    {
                        vm.Status = withActiveFaults ? DiagRowStatus.ActuatorBlue : DiagRowStatus.IdleWhite;
                        if (withActiveFaults) PopulateSimulatedBlockMessages(vm, isBlue: true);
                    }
                    else
                    {
                        vm.Status = DiagRowStatus.IdleWhite;
                    }
                }
                else
                {
                    var steps = vm.PrimaryBlock?.Networks.Where(n => n.StepNumber > 0).ToList();
                    if (withActiveFaults && steps != null && steps.Count >= 3 && (i % 3 == 1 || vm.SeqMbNumber == 7 || vm.SeqMbNumber == 6))
                    {
                        vm.Status = DiagRowStatus.RunningGreen;
                        vm.LastStep = steps[0].StepNumber;
                        vm.ActiveStep = steps[Math.Min(2, steps.Count - 1)].StepNumber;
                    }
                    else
                    {
                        vm.Status = DiagRowStatus.IdleWhite;
                        vm.LastStep = 1;
                        vm.ActiveStep = 1;
                    }
                }
            }
        }

        private static void PopulateSimulatedBlockMessages(DiagnosisBlockViewModel vm, bool isBlue)
        {
            if (vm.PrimaryBlock != null && vm.PrimaryBlock.Networks.Count > 0)
            {
                var meaningful = vm.PrimaryBlock.Networks
                    .Where(n => !string.IsNullOrWhiteSpace(n.Title) && !n.Title.StartsWith("--") && !n.Title.StartsWith("##"))
                    .Take(3).ToList();

                foreach (var nw in meaningful)
                {
                    vm.ActiveMessages.Add(new ActiveMessageItem
                    {
                        MessageNumber = nw.NetworkNumber,
                        Text = nw.Title,
                        IsBlueInfo = isBlue,
                        SourceNetwork = nw
                    });
                }
            }

            if (vm.ActiveMessages.Count == 0)
            {
                vm.ActiveMessages.Add(new ActiveMessageItem
                {
                    MessageNumber = isBlue ? 10 : 6,
                    Text = isBlue ? "Manual Mode on HMI 1 selected / Actuator Home check" : "Water Pressure / 24V Supply Monitoring Error",
                    IsBlueInfo = isBlue
                });
            }
        }

        private void PopulateHistoricalAlarms()
        {
            _alarmHistory.Clear();
            DateTime now = DateTime.Now;
            (char Cat, int BlkNo, string BlkName, int MsgNo, string Text, int DurSec, int Count)[] seeds =
            {
                ('F', 1, "GENERAL_MESSAGES_FB", 6, "Error 24V Power supply TB01 / Water Pressure Error", 412, 7),
                ('F', 7, "1.010FX1_SEQ_FB", 10, "S10: Wait load part and start - clamp sensor missing (I 3401.3)", 325, 9),
                ('F', 2, "OP-MODE_1_MESSAGES_FB", 11, "Safety door not reset OR Keyswitch in Teach OR Air is Off", 278, 5),
                ('W', 2, "OP-MODE_1_MESSAGES_FB", 25, "++1.010FX1 Air pressure warning", 195, 11),
                ('I', 3, "OP-MODE_1_DIAG_ACTUATORS_FB", 10, "Manual Mode on HMI 1 selected", 164, 14),
                ('F', 6, "1.010TT1_SEQ_FB", 6, "S6: Turntable indexing interlock missing", 142, 4),
                ('W', 2, "OP-MODE_1_MESSAGES_FB", 27, "++1.020FX1 Air off warning", 118, 6),
                ('F', 13, "1.010IR1_SEQ_FB", 14, "Smart Guard 600 PLC ++1.000SC2 Robot 1.010IR1 Fault", 96, 3),
                ('S', 1, "GENERAL_MESSAGES_FB", 2, "PLC TCP DB997 Diagnostic cyclic sync established", 55, 2),
                ('I', 20, "OP-MODE_2_MESSAGES_FB", 4, "Operating Mode 2 Ghostrun release check", 44, 3)
            };

            for (int i = 0; i < seeds.Length; i++)
            {
                var s = seeds[i];
                DateTime came = now.AddMinutes(-(i * 17 + 8));
                _alarmHistory.Add(new HistoricalAlarmEntry
                {
                    Category = s.Cat,
                    BlockNumber = s.BlkNo,
                    BlockName = s.BlkName,
                    MessageNumber = s.MsgNo,
                    MessageText = s.Text,
                    TimestampCame = came,
                    TimestampWent = i < 2 ? (DateTime?)null : came.AddSeconds(s.DurSec),
                    Duration = TimeSpan.FromSeconds(s.DurSec),
                    OccurrenceCount = s.Count
                });
            }
        }

        public void ToggleOperatingMode(int mode)
        {
            if (mode == 1) _om1Active = !_om1Active;
            else if (mode == 2) _om2Active = !_om2Active;

            // Keep at least one mode active
            if (!_om1Active && !_om2Active)
                _om1Active = true;

            _btnOm1.BackColor = _om1Active ? OmActiveOrange : Color.FromArgb(192, 192, 192);
            _btnOm1.ForeColor = _om1Active ? Color.White : Color.FromArgb(40, 40, 40);
            _btnOm2.BackColor = _om2Active ? OmActiveOrange : Color.FromArgb(192, 192, 192);
            _btnOm2.ForeColor = _om2Active ? Color.White : Color.FromArgb(40, 40, 40);

            ApplyOperatingModeFilter();
        }

        private void ApplyOperatingModeFilter()
        {
            _filteredDiagBlocks = _allDiagBlocks.Where(b =>
                b.OperatingMode == 0 ||
                (_om1Active && b.OperatingMode == 1) ||
                (_om2Active && (b.OperatingMode == 2 || b.OperatingMode == 3)))
                .ToList();

            if (_filteredDiagBlocks.Count == 0)
                _filteredDiagBlocks = _allDiagBlocks.ToList();

            _blockScrollOffset = 0;
            // Default select an active running sequence or first block so both upper & lower lists + right STL pane are rich!
            int defaultIdx = _filteredDiagBlocks.FindIndex(b => !b.IsMessageBlock && b.Status == DiagRowStatus.RunningGreen);
            if (defaultIdx < 0) defaultIdx = _filteredDiagBlocks.FindIndex(b => !b.IsMessageBlock);
            if (defaultIdx < 0) defaultIdx = 0;

            SelectDiagnosisBlock(defaultIdx);
        }

        public void SelectDiagnosisBlock(int filteredIndex)
        {
            if (_filteredDiagBlocks.Count == 0) return;
            _selectedBlockIndex = Math.Max(0, Math.Min(_filteredDiagBlocks.Count - 1, filteredIndex));

            int maxVis = Math.Max(1, (_pnlDiagBlocks.ClientSize.Height - 22) / 30);
            if (_selectedBlockIndex < _blockScrollOffset)
                _blockScrollOffset = _selectedBlockIndex;
            else if (_selectedBlockIndex >= _blockScrollOffset + maxVis)
                _blockScrollOffset = _selectedBlockIndex - maxVis + 1;

            DiagnosisBlockViewModel blk = _filteredDiagBlocks[_selectedBlockIndex];
            _currentStepNetworks.Clear();
            if (blk.PrimaryBlock != null)
            {
                var stepsOnly = blk.PrimaryBlock.Networks.Where(n => n.StepNumber > 0).ToList();
                _currentStepNetworks = stepsOnly.Count > 0 ? stepsOnly : blk.PrimaryBlock.Networks.ToList();
            }

            _stepScrollOffset = 0;
            int targetStepIdx = 0;
            if (!blk.IsMessageBlock && blk.ActiveStep > 1)
            {
                int found = _currentStepNetworks.FindIndex(n => n.StepNumber == blk.ActiveStep);
                if (found >= 0) targetStepIdx = found;
            }
            SelectStepNetwork(targetStepIdx);
            _pnlDiagBlocks.Invalidate();
        }

        public void SelectStepNetwork(int stepIndex)
        {
            if (_currentStepNetworks.Count == 0)
            {
                _selectedStepIndex = -1;
                _currentEvaluatedLines.Clear();
                _lblDiagConditionHeader.Text = _selectedBlockIndex >= 0 && _selectedBlockIndex < _filteredDiagBlocks.Count
                    ? $"[{_filteredDiagBlocks[_selectedBlockIndex].DisplayName}]"
                    : "";
                _lblDiagNextStep.Visible = false;
                _pnlDiagSteps.Invalidate();
                _pnlDiagConditions.Invalidate();
                return;
            }

            _selectedStepIndex = Math.Max(0, Math.Min(_currentStepNetworks.Count - 1, stepIndex));
            int maxVis = Math.Max(1, (_pnlDiagSteps.ClientSize.Height - 6) / 23);
            if (_selectedStepIndex < _stepScrollOffset)
                _stepScrollOffset = _selectedStepIndex;
            else if (_selectedStepIndex >= _stepScrollOffset + maxVis)
                _stepScrollOffset = _selectedStepIndex - maxVis + 1;

            ReevaluateCurrentNetwork();
            _pnlDiagSteps.Invalidate();
        }

        private void ReevaluateCurrentNetwork()
        {
            if (_selectedBlockIndex < 0 || _selectedBlockIndex >= _filteredDiagBlocks.Count ||
                _selectedStepIndex < 0 || _selectedStepIndex >= _currentStepNetworks.Count)
                return;

            DiagnosisBlockViewModel blk = _filteredDiagBlocks[_selectedBlockIndex];
            S7StlNetwork nw = _currentStepNetworks[_selectedStepIndex];

            string title = nw.GetLocalizedTitle(_preferGerman);
            if (string.IsNullOrWhiteSpace(title)) title = nw.Title ?? $"NW {nw.NetworkNumber}";
            string stepPrefix = nw.StepNumber > 0 && !title.StartsWith("S" + nw.StepNumber, StringComparison.OrdinalIgnoreCase)
                ? $"S{nw.StepNumber}: "
                : "";

            _lblDiagConditionHeader.Text = $"[{blk.DisplayName}]  {stepPrefix}{title}";
            if (nw.NextStepNumber > 0)
            {
                _lblDiagNextStep.Text = $"Next step {nw.NextStepNumber}";
                _lblDiagNextStep.Visible = true;
            }
            else
            {
                _lblDiagNextStep.Visible = false;
            }

            _currentEvaluatedLines = S7ProjectParser.EvaluateNetworkRlo(nw, _activePackage, _liveSignals);
            _conditionScrollOffset = 0;

            var firstMissing = _currentEvaluatedLines.FirstOrDefault(l => !l.IsOutputAssignment && l.IsMissingCondition)
                               ?? _currentEvaluatedLines.FirstOrDefault();
            _selectedConditionIndex = firstMissing != null ? Math.Max(0, _currentEvaluatedLines.IndexOf(firstMissing)) : 0;
            _lblDiagOperandFooter.Text = firstMissing != null ? firstMissing.FormatDetailFooter() : "";

            // Keep LAD view synchronized with active network!
            _lblLadStepBadge.Text = nw.StepNumber > 0 ? $"NW {nw.NetworkNumber} / S{nw.StepNumber}" : $"NW {nw.NetworkNumber}";
            _lblLadNetworkTitle.Text = _lblDiagConditionHeader.Text;
            _ladCanvas.DisplaySymbolic = _displaySymbolic;
            _ladCanvas.DisplayWithoutDb = _displayWithoutDb;
            _ladCanvas.SetEvaluatedLines(_currentEvaluatedLines);

            _pnlDiagConditions.Invalidate();
        }

        public void NavigateToScreen(int screenNumber)
        {
            if (_currentScreen != screenNumber)
                _previousScreen = _currentScreen;
            _currentScreen = screenNumber;

            _viewDiagnosis.Visible = (screenNumber == ScreenDiagnosis);
            _viewLad.Visible = (screenNumber == ScreenLadDiagnosis);
            _viewOverviewMovements.Visible = (screenNumber == ScreenOverviewMovements);
            _viewMovements.Visible = (screenNumber == ScreenMovements);
            _viewParaSystem.Visible = (screenNumber == ScreenParaSystem);
            _viewMessageHistory.Visible = (screenNumber == ScreenMessageHistory);
            _viewTopTen.Visible = (screenNumber == ScreenTopTen);
            _viewVersion.Visible = (screenNumber == ScreenVersion);

            UpdateHeaderForScreen();
            ConfigureSoftkeysForScreen(screenNumber);
            RefreshAllActiveViews();
        }

        private void UpdateHeaderForScreen()
        {
            (string IconName, string TitleEn, string TitleDe) meta = _currentScreen switch
            {
                ScreenDiagnosis => ("A_DIAG", "Diagnosis", "Diagnose"),
                ScreenLadDiagnosis => ("K_DIAG", "LAD diagnosis", "KOP Diagnose"),
                ScreenOverviewMovements => ("U_BEW", "Overview movements: 1-1", "Übersicht Bewegungen: 1-1"),
                ScreenMovements => ("BEW", GetCurrentMovementHeader(false), GetCurrentMovementHeader(true)),
                ScreenParaSystem => ("U_PARA", "Para system", "Para System"),
                ScreenMessageHistory => ("FEHLERPUFFER", "Message history", "Meldehistorie"),
                ScreenTopTen => ("TOPTEN", _topTenByDuration ? "Top Ten: Duration" : "Top Ten: Frequency", _topTenByDuration ? "Top Ten: Dauer" : "Top Ten: Häufigkeit"),
                ScreenVersion => ("VERS", "Version", "Version"),
                _ => ("A_DIAG", "Diagnosis", "Diagnose")
            };

            _picScreenIcon.Image = _icons.GetBitmap(meta.IconName, 1);
            _lblScreenTitle.Text = _preferGerman ? meta.TitleDe : meta.TitleEn;
        }

        private string GetCurrentMovementHeader(bool german)
        {
            var grp = _movementGroups.FirstOrDefault(g => g.Id == _selectedMovementGroupId);
            string name = grp != null ? grp.GetTitle(german) : _selectedMovementGroupId.ToString();
            return german
                ? $"Bewegungen: {name} ({_selectedMovementGroupId})"
                : $"Movements: {name} ({_selectedMovementGroupId})";
        }

        private void RefreshAllActiveViews()
        {
            _pnlDiagBlocks?.Invalidate();
            _pnlDiagSteps?.Invalidate();
            _pnlDiagConditions?.Invalidate();
            _ladCanvas?.Invalidate();
            _pnlOverviewGrid?.Invalidate();
            _pnlMovementRows?.Invalidate();
            _pnlParaTable?.Invalidate();
            _pnlHistoryRows?.Invalidate();
            _pnlTopTenChart?.Invalidate();
        }

        // =====================================================================
        // 11. INTERACTIVE HMI ACTIONS & NAVIGATION HELPERS
        // =====================================================================
        private void MoveBlockSelection(int delta)
        {
            if (_filteredDiagBlocks.Count == 0) return;
            SelectDiagnosisBlock(_selectedBlockIndex + delta);
        }

        private void MoveStepSelection(int delta)
        {
            if (_currentStepNetworks.Count == 0) return;
            SelectStepNetwork(_selectedStepIndex + delta);
        }

        private void ScrollConditions(int delta)
        {
            int total = _missingOnlyFilter
                ? _currentEvaluatedLines.Count(l => !l.IsOutputAssignment && l.IsMissingCondition)
                : _currentEvaluatedLines.Count;
            _conditionScrollOffset = Math.Max(0, Math.Min(Math.Max(0, total - 4), _conditionScrollOffset + delta));
            _pnlDiagConditions.Invalidate();
        }

        private void ToggleSymbolicDisplay()
        {
            _displaySymbolic = !_displaySymbolic;
            _ladCanvas.DisplaySymbolic = _displaySymbolic;
            Bitmap ico = _icons.GetBitmap(_displaySymbolic ? "ABS_SYM" : "SYM_ABS", 1);
            if (ico != null && _rightToolButtons[1] != null) _rightToolButtons[1].Image = ico;
            ConfigureSoftkeysForScreen(_currentScreen);
            RefreshAllActiveViews();
        }

        private void ToggleMissingOnlyFilter()
        {
            _missingOnlyFilter = !_missingOnlyFilter;
            _conditionScrollOffset = 0;
            if (_rightToolButtons[2] != null)
                _rightToolButtons[2].BackColor = _missingOnlyFilter ? Color.FromArgb(62, 62, 62) : Color.FromArgb(196, 196, 196);
            ConfigureSoftkeysForScreen(_currentScreen);
            _pnlDiagConditions.Invalidate();
        }

        private void AcknowledgeAndResetFaults()
        {
            InitializeShopfloorSimulationSignals(withActiveFaults: false);
            ApplyOperatingModeFilter();
            RefreshAllActiveViews();
        }

        private void ToggleSimulatedFaultScenario()
        {
            bool anyRed = _allDiagBlocks.Any(b => b.Status == DiagRowStatus.FaultRed);
            InitializeShopfloorSimulationSignals(withActiveFaults: !anyRed);
            ApplyOperatingModeFilter();
            RefreshAllActiveViews();
        }

        private void TriggerCrossReferenceJump()
        {
            if (_currentEvaluatedLines.Count == 0) return;
            var line = _currentEvaluatedLines[Math.Max(0, Math.Min(_currentEvaluatedLines.Count - 1, _selectedConditionIndex))];

            // Search all blocks in S7L for an output assignment (= / S / R) writing this operand
            if (_activePackage != null && !string.IsNullOrEmpty(line.NormalizedAddress))
            {
                foreach (var vm in _filteredDiagBlocks)
                {
                    if (vm.PrimaryBlock == null) continue;
                    for (int nIdx = 0; nIdx < vm.PrimaryBlock.Networks.Count; nIdx++)
                    {
                        var nw = vm.PrimaryBlock.Networks[nIdx];
                        if (nw.Instructions.Any(ins =>
                            (ins.IndexOf("=", StringComparison.Ordinal) >= 0 || ins.StartsWith("S ") || ins.StartsWith("R ")) &&
                            S7ProjectParser.NormalizeAddress(ins).Contains(line.NormalizedAddress)))
                        {
                            int bIdx = _filteredDiagBlocks.IndexOf(vm);
                            if (bIdx >= 0)
                            {
                                SelectDiagnosisBlock(bIdx);
                                int sIdx = _currentStepNetworks.IndexOf(nw);
                                if (sIdx >= 0) SelectStepNetwork(sIdx);
                                return;
                            }
                        }
                    }
                }
            }

            _lblDiagOperandFooter.Text = "[CrossRef] " + line.FormatDetailFooter();
        }

        private void JumpToMovementForSelectedBlock()
        {
            if (_selectedBlockIndex >= 0 && _selectedBlockIndex < _filteredDiagBlocks.Count)
            {
                int seqNo = _filteredDiagBlocks[_selectedBlockIndex].SeqMbNumber;
                var match = _movements.FirstOrDefault(m => m.ChainLeft == seqNo || m.ChainRight == seqNo);
                if (match != null)
                {
                    _selectedMovementGroupId = match.GroupId;
                    _movementPageOffset = 0;
                    NavigateToScreen(ScreenMovements);
                    return;
                }
            }
            NavigateToScreen(ScreenOverviewMovements);
        }

        private void JumpToSequenceAndStep(int chainNo, int stepNo)
        {
            if (!_om1Active || !_om2Active)
            {
                _om1Active = true;
                _om2Active = true;
                _btnOm1.BackColor = OmActiveOrange;
                _btnOm2.BackColor = OmActiveOrange;
                ApplyOperatingModeFilter();
            }

            int blkIdx = _filteredDiagBlocks.FindIndex(b => b.SeqMbNumber == chainNo);
            if (blkIdx >= 0)
            {
                SelectDiagnosisBlock(blkIdx);
                if (stepNo > 0)
                {
                    int stIdx = _currentStepNetworks.FindIndex(n => n.StepNumber == stepNo);
                    if (stIdx >= 0) SelectStepNetwork(stIdx);
                }
            }
            NavigateToScreen(ScreenDiagnosis);
        }

        private void CycleMovementGroup(int delta)
        {
            if (_movementGroups.Count == 0) return;
            int idx = _movementGroups.FindIndex(g => g.Id == _selectedMovementGroupId);
            int next = (idx + delta + _movementGroups.Count) % _movementGroups.Count;
            _selectedMovementGroupId = _movementGroups[next].Id;
            _movementPageOffset = 0;
            UpdateHeaderForScreen();
            _pnlMovementRows.Invalidate();
        }

        private void ScrollMovementPage(int delta)
        {
            int count = GetActiveGroupMovements().Count;
            _movementPageOffset = Math.Max(0, Math.Min(Math.Max(0, count - 6), _movementPageOffset + delta));
            _pnlMovementRows.Invalidate();
        }

        private void CycleStationProject(int delta)
        {
            if (_availableStations.Count == 0 || _activePackage == null) return;
            int cur = _availableStations.IndexOf(_activePackage.StationName);
            int next = (cur + delta + _availableStations.Count) % _availableStations.Count;
            LoadStation(_availableStations[next]);
        }

        private void RunPlcLoopbackVerification()
        {
            PlcTelegramConfig cfg = PlcTelegramConfig.FromDatabase(_commParams, useTiaNumbering: true);
            using (var sim = new PlcTcpLoopbackSimulator(cfg) { SimulatedActiveSequence = 1007, SimulatedActiveStep = 10 })
            using (var client = new PlcTcpClient(cfg))
            {
                client.Connect("127.0.0.1", sim.Port);
                byte[] rx = client.ExchangeTelegram(0x01, (ushort)cfg.SendDbNumber, 0);
                int h = cfg.HeaderLengthBytes;
                int seq = (rx[h] << 8) | rx[h + 1];
                int step = (rx[h + 2] << 8) | rx[h + 3];
                _tcpTestStatusText = $"OK: DB{cfg.SendDbNumber} ({rx.Length}B) -> FB{seq}/S{step}";
                _pnlParaTable.Invalidate();
            }
        }

        private void LaunchWinCcReturnScript()
        {
            string vbs = Path.Combine(_baseDir, "lp_flex.vbs");
            if (File.Exists(vbs))
            {
                try
                {
                    Process.Start(new ProcessStartInfo("wscript.exe", $"\"{vbs}\"") { WorkingDirectory = _baseDir });
                }
                catch
                {
                    // Ignore if wscript blocked
                }
            }
        }

        private void RefreshVersionSummary()
        {
            var probe = S7NativeInterop.ProbeNativeEngines(_baseDir, _activePackage?.S7lPath);
            PlcTelegramConfig tcpCfg = PlcTelegramConfig.FromDatabase(_commParams, useTiaNumbering: true);
            var lines = new List<string>
            {
                "=== SIEMENS SICAR_DiagAddOn V14.7.3 - Shopfloor HMI Runtime ===",
                $"Process Architecture : {(IntPtr.Size == 4 ? "x86 (32-bit Native C++ & Jet Interop Active)" : "x64")}",
                $"Native C++ Engines   : {probe.Detail}",
                $"UI Symbols & Icons   : {_uiSymbols.Count} multilingual entries (lp_system.mdb) + 352 .ICO symbols",
                $"Screen Definitions   : {_screenSoftkeys.Count} HMI softkey matrices (lp_hmi.mdb [Bilddefinitionen])",
                $"Alarm Templates      : {_alarmTemplates.Count} entries (lp_hmi.mdb [TexteMeldungen])",
                $"PLC TCP Buffer Config: Send DB{tcpCfg.SendDbNumber} ({tcpCfg.SendBufferLength}B), Recv DB{tcpCfg.ReceiveDbNumber} ({tcpCfg.ReceiveBufferLength}B), Header={tcpCfg.HeaderLengthBytes}B",
                "",
                $"=== Active Station AKZ: {_activePackage?.StationName} ===",
                $"S7L File             : {_activePackage?.S7lPath}",
                $"SDF File             : {_activePackage?.SdfPath}",
                $"Keywords Count       : {_activePackage?.Keywords.Count ?? 0}",
                $"DB979 / 995 / 996 Sz : {_activePackage?.Db979ArraySize} / {_activePackage?.Db995ArraySize} / {_activePackage?.Db996ArraySize}",
                $"Parsed SDF Symbols   : {_activePackage?.Symbols.Count ?? 0}",
                $"Parsed S7L Blocks    : {_activePackage?.Blocks.Count ?? 0}",
                $"Diagnosis Rows       : {_allDiagBlocks.Count} (OM1/OM2 filterable)",
                $"Movement Groups      : {_movementGroups.Count} groups / {_movements.Count} movements"
            };

            foreach (var kv in _stationSystem)
                lines.Add($"  [System] {kv.Key,-36} = {kv.Value}");

            if (_txtVersionReport != null)
                _txtVersionReport.Text = string.Join(Environment.NewLine, lines);
        }

        private void OnFormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.F1 && e.KeyCode <= Keys.F12)
            {
                int slot = e.KeyCode - Keys.F1;
                if (slot < 16 && _activeSoftkeySpecs[slot].OnClick != null)
                {
                    _activeSoftkeySpecs[slot].OnClick.Invoke();
                    e.Handled = true;
                }
            }
        }

        public Bitmap CaptureScreenBitmap()
        {
            CreateControl();
            PerformLayout();
            RefreshAllActiveViews();
            Update();
            var bmp = new Bitmap(Width, Height);
            DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
            return bmp;
        }
    }
}
