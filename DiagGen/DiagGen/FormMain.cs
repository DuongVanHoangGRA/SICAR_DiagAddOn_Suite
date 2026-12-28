using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DiagGen.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Siemens.Engineering;

namespace DiagGen;

[DesignerGenerated]
public class FormMain : Form
{
	public string strXMLNameUDT998alt;

	public string strXMLNameUDT998neu;

	public string strXMLNameUDT999alt;

	public string strXMLNameUDT999neu;

	public string strNameUDTStepCommentAlt;

	public string strNameUDTStepCommentNeu;

	public string strNameDB955alt;

	public string strNameDB955neu;

	public string strNameDB956alt;

	public string strNameDB956neu;

	public string strNameDB957alt;

	public string strNameDB957neu;

	public string strNameDB958alt;

	public string strNameDB958neu;

	public string strNameDB979alt;

	public string strNameDB979neu;

	public string strNameDB992alt;

	public string strNameDB992neu;

	public string strNameDB995alt;

	public string strNameDB995neu;

	public string strNameDB996alt;

	public string strNameDB996neu;

	public string strOverviewFbsPath;

	public string strInfoUBound;

	public string strMessagebox1;

	public string strMessagebox2;

	public string strMessagebox3;

	public string strMessagebox4;

	public string strApplicationProductNameVersion;

	public bool blnExportDBsFinished;

	public bool blnExportTextlistFinished;

	public long lngNoOfMaxPartsPerLADNetwork;

	public long lngNoOfMaxWiresPerLADNetwork;

	public long lngNoOfMaxSTLLinesPerNetwork;

	public long lngNoOfMaxSTLLinesPerCrossReference;

	public string strS7lDateiFormat;

	private bool _bMneGer;

	private bool _bMneInt;

	private bool _bExpNone;

	private bool _bExpWD;

	private bool _bExpWRO;

	private bool _bPlnGer;

	private bool _bPlnEng;

	private bool _bPlnSpa;

	private bool _bPlnPor;

	private bool _bPlnIta;

	private bool _bPlnFle;

	private bool _bPlnFre;

	private bool _bPlnOth;

	private bool _bPlnTur;

	private bool _bPlnBul;

	private string _sTextLng;

	private bool _bConversionAuto;

	private bool _bDelXMLae;

	private bool _bExportDone;

	private bool _bPMCNo;

	private bool _bPMCYes;

	private bool _bPMCGer;

	private bool _bPMCEng;

	private bool _bPMCSpa;

	private bool _bPMCPor;

	private bool _bPMCIta;

	private bool _bPMCFle;

	private bool _bPMCFre;

	private bool _bPMCOth;

	private bool _bPMCTur;

	private bool _bPMCBul;

	private bool _bSeq_CatNo;

	private bool _bSeq_CatYes;

	private bool _bEXT_SYNCNo;

	private bool _bEXT_SYNCYes;

	private bool _bCrossRefNo;

	private bool _bCrossRefYes;

	private bool _bTextlistNo;

	private bool _bTextlistYes;

	private string MyProjectPath;

	private TIA2XML MyExportTIA;

	private XML2AWLSDF MyConvertClassic;

	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("SplitContainerMain")]
	private SplitContainer _SplitContainerMain;

	[CompilerGenerated]
	[AccessedThroughProperty("PictureBoxExportClassic")]
	private PictureBox _PictureBoxExportClassic;

	[CompilerGenerated]
	[AccessedThroughProperty("buttonExportTIAXML")]
	private Button _buttonExportTIAXML;

	[CompilerGenerated]
	[AccessedThroughProperty("buttonOpenProject")]
	private Button _buttonOpenProject;

	[CompilerGenerated]
	[AccessedThroughProperty("MenuStripMain")]
	private MenuStrip _MenuStripMain;

	[CompilerGenerated]
	[AccessedThroughProperty("DateiToolStripMenuItem")]
	private ToolStripMenuItem _DateiToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("BeendenToolStripMenuItem")]
	private ToolStripMenuItem _BeendenToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("ExtrasToolStripMenuItem")]
	private ToolStripMenuItem _ExtrasToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("OptionenToolStripMenuItem")]
	private ToolStripMenuItem _OptionenToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("HilfeToolStripMenuItem")]
	private ToolStripMenuItem _HilfeToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("InhaltToolStripMenuItem")]
	private ToolStripMenuItem _InhaltToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("IndexToolStripMenuItem")]
	private ToolStripMenuItem _IndexToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("SuchenToolStripMenuItem")]
	private ToolStripMenuItem _SuchenToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("toolStripSeparator5")]
	private ToolStripSeparator _toolStripSeparator5;

	[CompilerGenerated]
	[AccessedThroughProperty("InfoToolStripMenuItem")]
	private ToolStripMenuItem _InfoToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("gbExportPath")]
	private GroupBox _gbExportPath;

	[CompilerGenerated]
	[AccessedThroughProperty("tbExportPath")]
	private TextBox _tbExportPath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFolderBrowserExportPath")]
	private Button _btnFolderBrowserExportPath;

	[CompilerGenerated]
	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[CompilerGenerated]
	[AccessedThroughProperty("gbTIAXML")]
	private GroupBox _gbTIAXML;

	[CompilerGenerated]
	[AccessedThroughProperty("lblXMLFolder")]
	private Label _lblXMLFolder;

	[CompilerGenerated]
	[AccessedThroughProperty("btnStartTIAtoClassic")]
	private Button _btnStartTIAtoClassic;

	[CompilerGenerated]
	[AccessedThroughProperty("ListBoxStatus")]
	private ListBox _ListBoxStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("ListBoxDetail")]
	private ListBox _ListBoxDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFileTags")]
	private Label _lblFileTags;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFileFB")]
	private Label _lblFileFB;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUDTsXMLtoAWL")]
	private Button _btnUDTsXMLtoAWL;

	[CompilerGenerated]
	[AccessedThroughProperty("btnDBsXMLtoAWL")]
	private Button _btnDBsXMLtoAWL;

	[CompilerGenerated]
	[AccessedThroughProperty("cbExtOutput")]
	private CheckBox _cbExtOutput;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTagsXMLtoSDFAdd")]
	private Button _btnTagsXMLtoSDFAdd;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSelectXMLFileTags")]
	private Button _btnSelectXMLFileTags;

	[CompilerGenerated]
	[AccessedThroughProperty("txtboxXMLFileTags")]
	private TextBox _txtboxXMLFileTags;

	[CompilerGenerated]
	[AccessedThroughProperty("lblXMLFileTags")]
	private Label _lblXMLFileTags;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTagsXMLtoSDFNew")]
	private Button _btnTagsXMLtoSDFNew;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSelectXMLFileFB")]
	private Button _btnSelectXMLFileFB;

	[CompilerGenerated]
	[AccessedThroughProperty("txtboxXMLFileFB")]
	private TextBox _txtboxXMLFileFB;

	[CompilerGenerated]
	[AccessedThroughProperty("lblXMLFileFB")]
	private Label _lblXMLFileFB;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFBsXMLtoAWL")]
	private Button _btnFBsXMLtoAWL;

	[CompilerGenerated]
	[AccessedThroughProperty("StatusStripMain")]
	private StatusStrip _StatusStripMain;

	[CompilerGenerated]
	[AccessedThroughProperty("ToolStripProgressBarMain")]
	private ToolStripProgressBar _ToolStripProgressBarMain;

	[CompilerGenerated]
	[AccessedThroughProperty("ToolStripStatusLabel")]
	private ToolStripStatusLabel _ToolStripStatusLabel;

	[CompilerGenerated]
	[AccessedThroughProperty("BackgroundWorkerExportTIA")]
	private BackgroundWorker _BackgroundWorkerExportTIA;

	[CompilerGenerated]
	[AccessedThroughProperty("treeViewTIA")]
	private TreeView _treeViewTIA;

	[CompilerGenerated]
	[AccessedThroughProperty("BackgroundWorkerExportXML")]
	private BackgroundWorker _BackgroundWorkerExportXML;

	[CompilerGenerated]
	[AccessedThroughProperty("BackgroundWorkerConvert")]
	private BackgroundWorker _BackgroundWorkerConvert;

	[CompilerGenerated]
	[AccessedThroughProperty("ExpertModeToolStripMenuItem")]
	private ToolStripMenuItem _ExpertModeToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("ProjektÖffnenToolStripMenuItem")]
	private ToolStripMenuItem _ProjektÖffnenToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOpenExportFolder")]
	private Button _btnOpenExportFolder;

	[CompilerGenerated]
	[AccessedThroughProperty("CloseProjectToolStripMenuItem")]
	private ToolStripMenuItem _CloseProjectToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("DelXMLaeToolStripMenuItem")]
	private ToolStripMenuItem _DelXMLaeToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("ConversionAutoToolStripMenuItem")]
	private ToolStripMenuItem _ConversionAutoToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("PictureBoxReadTIA")]
	private PictureBox _PictureBoxReadTIA;

	[CompilerGenerated]
	[AccessedThroughProperty("GeneratePMCMessagesToolStripMenuItem")]
	private ToolStripMenuItem _GeneratePMCMessagesToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("BackgroundWorkerGenerateDB")]
	private BackgroundWorker _BackgroundWorkerGenerateDB;

	[CompilerGenerated]
	[AccessedThroughProperty("BackgroundWorkerGenerateTextLists")]
	private BackgroundWorker _BackgroundWorkerGenerateTextLists;

	[CompilerGenerated]
	[AccessedThroughProperty("SeqCategoryToolStripMenuItem")]
	private ToolStripMenuItem _SeqCategoryToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("EvaluateEXTSYNCToolStripMenuItem")]
	private ToolStripMenuItem _EvaluateEXTSYNCToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("GenerateCrossReferenceToolStripMenuItem")]
	private ToolStripMenuItem _GenerateCrossReferenceToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("ShowHMITreeToolStripMenuItem")]
	private ToolStripMenuItem _ShowHMITreeToolStripMenuItem;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOptions")]
	private Label _lblOptions;

	[CompilerGenerated]
	[AccessedThroughProperty("GenerateTextlistToolStripMenuItem")]
	private ToolStripMenuItem _GenerateTextlistToolStripMenuItem;

	public TreeView tvTIA
	{
		get
		{
			return treeViewTIA;
		}
		set
		{
			treeViewTIA = value;
		}
	}

	public string ExportPath => tbExportPath.Text + "\\" + MySettings.Default.ExportFolderName;

	public bool bMneGer
	{
		get
		{
			return _bMneGer;
		}
		set
		{
			_bMneGer = value;
		}
	}

	public bool bMneInt
	{
		get
		{
			return _bMneInt;
		}
		set
		{
			_bMneInt = value;
		}
	}

	public bool bExpNone
	{
		get
		{
			return _bExpNone;
		}
		set
		{
			_bExpNone = value;
		}
	}

	public bool bExpWD
	{
		get
		{
			return _bExpWD;
		}
		set
		{
			_bExpWD = value;
		}
	}

	public bool bExpWRO
	{
		get
		{
			return _bExpWRO;
		}
		set
		{
			_bExpWRO = value;
		}
	}

	public bool bPlnGer
	{
		get
		{
			return _bPlnGer;
		}
		set
		{
			_bPlnGer = value;
		}
	}

	public bool bPlnEng
	{
		get
		{
			return _bPlnEng;
		}
		set
		{
			_bPlnEng = value;
		}
	}

	public bool bPlnSpa
	{
		get
		{
			return _bPlnSpa;
		}
		set
		{
			_bPlnSpa = value;
		}
	}

	public bool bPlnPor
	{
		get
		{
			return _bPlnPor;
		}
		set
		{
			_bPlnPor = value;
		}
	}

	public bool bPlnIta
	{
		get
		{
			return _bPlnIta;
		}
		set
		{
			_bPlnIta = value;
		}
	}

	public bool bPlnFle
	{
		get
		{
			return _bPlnFle;
		}
		set
		{
			_bPlnFle = value;
		}
	}

	public bool bPlnFre
	{
		get
		{
			return _bPlnFre;
		}
		set
		{
			_bPlnFre = value;
		}
	}

	public bool bPlnOth
	{
		get
		{
			return _bPlnOth;
		}
		set
		{
			_bPlnOth = value;
		}
	}

	public bool bPlnTur
	{
		get
		{
			return _bPlnTur;
		}
		set
		{
			_bPlnTur = value;
		}
	}

	public bool bPlnBul
	{
		get
		{
			return _bPlnBul;
		}
		set
		{
			_bPlnBul = value;
		}
	}

	public string sTextLng => _sTextLng;

	public bool bConversionAuto
	{
		get
		{
			return _bConversionAuto;
		}
		set
		{
			_bConversionAuto = value;
		}
	}

	public bool bDelXMLae
	{
		get
		{
			return _bDelXMLae;
		}
		set
		{
			_bDelXMLae = value;
		}
	}

	public bool bExportDone => _bExportDone;

	public bool bPMCNo
	{
		get
		{
			return _bPMCNo;
		}
		set
		{
			_bPMCNo = value;
		}
	}

	public bool bPMCYes
	{
		get
		{
			return _bPMCYes;
		}
		set
		{
			_bPMCYes = value;
		}
	}

	public bool bPMCGer
	{
		get
		{
			return _bPMCGer;
		}
		set
		{
			_bPMCGer = value;
		}
	}

	public bool bPMCEng
	{
		get
		{
			return _bPMCEng;
		}
		set
		{
			_bPMCEng = value;
		}
	}

	public bool bPMCSpa
	{
		get
		{
			return _bPMCSpa;
		}
		set
		{
			_bPMCSpa = value;
		}
	}

	public bool bPMCPor
	{
		get
		{
			return _bPMCPor;
		}
		set
		{
			_bPMCPor = value;
		}
	}

	public bool bPMCIta
	{
		get
		{
			return _bPMCIta;
		}
		set
		{
			_bPMCIta = value;
		}
	}

	public bool bPMCFle
	{
		get
		{
			return _bPMCFle;
		}
		set
		{
			_bPMCFle = value;
		}
	}

	public bool bPMCFre
	{
		get
		{
			return _bPMCFre;
		}
		set
		{
			_bPMCFre = value;
		}
	}

	public bool bPMCOth
	{
		get
		{
			return _bPMCOth;
		}
		set
		{
			_bPMCOth = value;
		}
	}

	public bool bPMCTur
	{
		get
		{
			return _bPMCTur;
		}
		set
		{
			_bPMCTur = value;
		}
	}

	public bool bPMCBul
	{
		get
		{
			return _bPMCBul;
		}
		set
		{
			_bPMCBul = value;
		}
	}

	public bool bSeq_CatNo
	{
		get
		{
			return _bSeq_CatNo;
		}
		set
		{
			_bSeq_CatNo = value;
		}
	}

	public bool bSeq_CatYes
	{
		get
		{
			return _bSeq_CatYes;
		}
		set
		{
			_bSeq_CatYes = value;
		}
	}

	public bool bEXT_SYNCNo
	{
		get
		{
			return _bEXT_SYNCNo;
		}
		set
		{
			_bEXT_SYNCNo = value;
		}
	}

	public bool bEXT_SYNCYes
	{
		get
		{
			return _bEXT_SYNCYes;
		}
		set
		{
			_bEXT_SYNCYes = value;
		}
	}

	public bool bCrossRefNo
	{
		get
		{
			return _bCrossRefNo;
		}
		set
		{
			_bCrossRefNo = value;
		}
	}

	public bool bCrossRefYes
	{
		get
		{
			return _bCrossRefYes;
		}
		set
		{
			_bCrossRefYes = value;
		}
	}

	public bool bTextlistNo
	{
		get
		{
			return _bTextlistNo;
		}
		set
		{
			_bTextlistNo = value;
		}
	}

	public bool bTextlistYes
	{
		get
		{
			return _bTextlistYes;
		}
		set
		{
			_bTextlistYes = value;
		}
	}

	internal virtual SplitContainer SplitContainerMain
	{
		[CompilerGenerated]
		get
		{
			return _SplitContainerMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SplitContainerMain = value;
		}
	}

	internal virtual PictureBox PictureBoxExportClassic
	{
		[CompilerGenerated]
		get
		{
			return _PictureBoxExportClassic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBoxExportClassic = value;
		}
	}

	protected virtual Button buttonExportTIAXML
	{
		[CompilerGenerated]
		get
		{
			return _buttonExportTIAXML;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = buttonExportTIAXML_Click;
			Button button = _buttonExportTIAXML;
			if (button != null)
			{
				button.Click -= value2;
			}
			_buttonExportTIAXML = value;
			button = _buttonExportTIAXML;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button buttonOpenProject
	{
		[CompilerGenerated]
		get
		{
			return _buttonOpenProject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = buttonOpenProject_Click;
			Button button = _buttonOpenProject;
			if (button != null)
			{
				button.Click -= value2;
			}
			_buttonOpenProject = value;
			button = _buttonOpenProject;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual MenuStrip MenuStripMain
	{
		[CompilerGenerated]
		get
		{
			return _MenuStripMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_MenuStripMain = value;
		}
	}

	internal virtual ToolStripMenuItem DateiToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _DateiToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DateiToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem BeendenToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _BeendenToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BeendenToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _BeendenToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_BeendenToolStripMenuItem = value;
			toolStripMenuItem = _BeendenToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ExtrasToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _ExtrasToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ExtrasToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem OptionenToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _OptionenToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = OptionenToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _OptionenToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_OptionenToolStripMenuItem = value;
			toolStripMenuItem = _OptionenToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem HilfeToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _HilfeToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_HilfeToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem InhaltToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _InhaltToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_InhaltToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem IndexToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _IndexToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_IndexToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem SuchenToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _SuchenToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SuchenToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator5
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator5 = value;
		}
	}

	internal virtual ToolStripMenuItem InfoToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _InfoToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_InfoToolStripMenuItem = value;
		}
	}

	protected virtual GroupBox gbExportPath
	{
		[CompilerGenerated]
		get
		{
			return _gbExportPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_gbExportPath = value;
		}
	}

	protected virtual TextBox tbExportPath
	{
		[CompilerGenerated]
		get
		{
			return _tbExportPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tbExportPath = value;
		}
	}

	protected virtual Button btnFolderBrowserExportPath
	{
		[CompilerGenerated]
		get
		{
			return _btnFolderBrowserExportPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = buttonExportPath_Click;
			Button button = _btnFolderBrowserExportPath;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFolderBrowserExportPath = value;
			button = _btnFolderBrowserExportPath;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[CompilerGenerated]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_FolderBrowserDialog1 = value;
		}
	}

	protected virtual GroupBox gbTIAXML
	{
		[CompilerGenerated]
		get
		{
			return _gbTIAXML;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_gbTIAXML = value;
		}
	}

	internal virtual Label lblXMLFolder
	{
		[CompilerGenerated]
		get
		{
			return _lblXMLFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblXMLFolder = value;
		}
	}

	internal virtual Button btnStartTIAtoClassic
	{
		[CompilerGenerated]
		get
		{
			return _btnStartTIAtoClassic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnStartTIAtoClassic_Click;
			Button button = _btnStartTIAtoClassic;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnStartTIAtoClassic = value;
			button = _btnStartTIAtoClassic;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual ListBox ListBoxStatus
	{
		[CompilerGenerated]
		get
		{
			return _ListBoxStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ListBoxStatus = value;
		}
	}

	internal virtual ListBox ListBoxDetail
	{
		[CompilerGenerated]
		get
		{
			return _ListBoxDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ListBoxDetail = value;
		}
	}

	internal virtual Label lblFileTags
	{
		[CompilerGenerated]
		get
		{
			return _lblFileTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFileTags = value;
		}
	}

	internal virtual Label lblFileFB
	{
		[CompilerGenerated]
		get
		{
			return _lblFileFB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFileFB = value;
		}
	}

	internal virtual Button btnUDTsXMLtoAWL
	{
		[CompilerGenerated]
		get
		{
			return _btnUDTsXMLtoAWL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUDTsXMLtoAWL_Click;
			Button button = _btnUDTsXMLtoAWL;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUDTsXMLtoAWL = value;
			button = _btnUDTsXMLtoAWL;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnDBsXMLtoAWL
	{
		[CompilerGenerated]
		get
		{
			return _btnDBsXMLtoAWL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDBsXMLtoAWL_Click;
			Button button = _btnDBsXMLtoAWL;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDBsXMLtoAWL = value;
			button = _btnDBsXMLtoAWL;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckBox cbExtOutput
	{
		[CompilerGenerated]
		get
		{
			return _cbExtOutput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cbExtOutput = value;
		}
	}

	internal virtual Button btnTagsXMLtoSDFAdd
	{
		[CompilerGenerated]
		get
		{
			return _btnTagsXMLtoSDFAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTagsXMLtoSDFAdd_Click;
			Button button = _btnTagsXMLtoSDFAdd;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTagsXMLtoSDFAdd = value;
			button = _btnTagsXMLtoSDFAdd;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnSelectXMLFileTags
	{
		[CompilerGenerated]
		get
		{
			return _btnSelectXMLFileTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSelectXMLFileTags_Click;
			Button button = _btnSelectXMLFileTags;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSelectXMLFileTags = value;
			button = _btnSelectXMLFileTags;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual TextBox txtboxXMLFileTags
	{
		[CompilerGenerated]
		get
		{
			return _txtboxXMLFileTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtboxXMLFileTags = value;
		}
	}

	internal virtual Label lblXMLFileTags
	{
		[CompilerGenerated]
		get
		{
			return _lblXMLFileTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblXMLFileTags = value;
		}
	}

	internal virtual Button btnTagsXMLtoSDFNew
	{
		[CompilerGenerated]
		get
		{
			return _btnTagsXMLtoSDFNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTagsXMLtoSDFNew_Click;
			Button button = _btnTagsXMLtoSDFNew;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTagsXMLtoSDFNew = value;
			button = _btnTagsXMLtoSDFNew;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnSelectXMLFileFB
	{
		[CompilerGenerated]
		get
		{
			return _btnSelectXMLFileFB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSelectXMLFileFB_Click;
			Button button = _btnSelectXMLFileFB;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSelectXMLFileFB = value;
			button = _btnSelectXMLFileFB;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual TextBox txtboxXMLFileFB
	{
		[CompilerGenerated]
		get
		{
			return _txtboxXMLFileFB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtboxXMLFileFB = value;
		}
	}

	internal virtual Label lblXMLFileFB
	{
		[CompilerGenerated]
		get
		{
			return _lblXMLFileFB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblXMLFileFB = value;
		}
	}

	internal virtual Button btnFBsXMLtoAWL
	{
		[CompilerGenerated]
		get
		{
			return _btnFBsXMLtoAWL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFBsXMLtoAWL_Click;
			Button button = _btnFBsXMLtoAWL;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFBsXMLtoAWL = value;
			button = _btnFBsXMLtoAWL;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual StatusStrip StatusStripMain
	{
		[CompilerGenerated]
		get
		{
			return _StatusStripMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ToolStripItemClickedEventHandler value2 = StatusStripMain_ItemClicked;
			StatusStrip statusStrip = _StatusStripMain;
			if (statusStrip != null)
			{
				statusStrip.ItemClicked -= value2;
			}
			_StatusStripMain = value;
			statusStrip = _StatusStripMain;
			if (statusStrip != null)
			{
				statusStrip.ItemClicked += value2;
			}
		}
	}

	internal virtual ToolStripProgressBar ToolStripProgressBarMain
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripProgressBarMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripProgressBarMain = value;
		}
	}

	internal virtual ToolStripStatusLabel ToolStripStatusLabel
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripStatusLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripStatusLabel = value;
		}
	}

	internal virtual BackgroundWorker BackgroundWorkerExportTIA
	{
		[CompilerGenerated]
		get
		{
			return _BackgroundWorkerExportTIA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorkerExportTIA_DoWork;
			RunWorkerCompletedEventHandler value3 = BackgroundWorkerExportTIA_RunWorkerCompleted;
			BackgroundWorker backgroundWorker = _BackgroundWorkerExportTIA;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork -= value2;
				backgroundWorker.RunWorkerCompleted -= value3;
			}
			_BackgroundWorkerExportTIA = value;
			backgroundWorker = _BackgroundWorkerExportTIA;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork += value2;
				backgroundWorker.RunWorkerCompleted += value3;
			}
		}
	}

	protected virtual TreeView treeViewTIA
	{
		[CompilerGenerated]
		get
		{
			return _treeViewTIA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			TreeViewEventHandler value2 = treeViewTIA_AfterCheck;
			TreeView treeView = _treeViewTIA;
			if (treeView != null)
			{
				treeView.AfterCheck -= value2;
			}
			_treeViewTIA = value;
			treeView = _treeViewTIA;
			if (treeView != null)
			{
				treeView.AfterCheck += value2;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorkerExportXML
	{
		[CompilerGenerated]
		get
		{
			return _BackgroundWorkerExportXML;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorkerExportXML_DoWork;
			RunWorkerCompletedEventHandler value3 = BackgroundWorkerExportXML_RunWorkerCompleted;
			BackgroundWorker backgroundWorker = _BackgroundWorkerExportXML;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork -= value2;
				backgroundWorker.RunWorkerCompleted -= value3;
			}
			_BackgroundWorkerExportXML = value;
			backgroundWorker = _BackgroundWorkerExportXML;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork += value2;
				backgroundWorker.RunWorkerCompleted += value3;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorkerConvert
	{
		[CompilerGenerated]
		get
		{
			return _BackgroundWorkerConvert;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorkerConvert_DoWork;
			RunWorkerCompletedEventHandler value3 = BackgroundWorkerConvert_RunWorkerCompleted;
			BackgroundWorker backgroundWorker = _BackgroundWorkerConvert;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork -= value2;
				backgroundWorker.RunWorkerCompleted -= value3;
			}
			_BackgroundWorkerConvert = value;
			backgroundWorker = _BackgroundWorkerConvert;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork += value2;
				backgroundWorker.RunWorkerCompleted += value3;
			}
		}
	}

	internal virtual ToolStripMenuItem ExpertModeToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _ExpertModeToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ExpertModeToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _ExpertModeToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ExpertModeToolStripMenuItem = value;
			toolStripMenuItem = _ExpertModeToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ProjektÖffnenToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _ProjektÖffnenToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ProjektÖffnenToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _ProjektÖffnenToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ProjektÖffnenToolStripMenuItem = value;
			toolStripMenuItem = _ProjektÖffnenToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	protected virtual Button btnOpenExportFolder
	{
		[CompilerGenerated]
		get
		{
			return _btnOpenExportFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOpenExportFolder_Click;
			Button button = _btnOpenExportFolder;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOpenExportFolder = value;
			button = _btnOpenExportFolder;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem CloseProjectToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _CloseProjectToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_CloseProjectToolStripMenuItem = value;
		}
	}

	internal virtual ToolStripMenuItem DelXMLaeToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _DelXMLaeToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = DelXMLaeToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _DelXMLaeToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_DelXMLaeToolStripMenuItem = value;
			toolStripMenuItem = _DelXMLaeToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ConversionAutoToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _ConversionAutoToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ConversionAutoToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _ConversionAutoToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ConversionAutoToolStripMenuItem = value;
			toolStripMenuItem = _ConversionAutoToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual PictureBox PictureBoxReadTIA
	{
		[CompilerGenerated]
		get
		{
			return _PictureBoxReadTIA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBoxReadTIA = value;
		}
	}

	internal virtual ToolStripMenuItem GeneratePMCMessagesToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _GeneratePMCMessagesToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = GeneratePMCMessagesToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _GeneratePMCMessagesToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_GeneratePMCMessagesToolStripMenuItem = value;
			toolStripMenuItem = _GeneratePMCMessagesToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorkerGenerateDB
	{
		[CompilerGenerated]
		get
		{
			return _BackgroundWorkerGenerateDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorkerGenerateDB_DoWork;
			RunWorkerCompletedEventHandler value3 = BackgroundWorkerGenerateDB_RunWorkerCompleted;
			BackgroundWorker backgroundWorker = _BackgroundWorkerGenerateDB;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork -= value2;
				backgroundWorker.RunWorkerCompleted -= value3;
			}
			_BackgroundWorkerGenerateDB = value;
			backgroundWorker = _BackgroundWorkerGenerateDB;
			if (backgroundWorker != null)
			{
				backgroundWorker.DoWork += value2;
				backgroundWorker.RunWorkerCompleted += value3;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorkerGenerateTextLists
	{
		[CompilerGenerated]
		get
		{
			return _BackgroundWorkerGenerateTextLists;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_BackgroundWorkerGenerateTextLists = value;
		}
	}

	internal virtual ToolStripMenuItem SeqCategoryToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _SeqCategoryToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Seq_CatToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _SeqCategoryToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_SeqCategoryToolStripMenuItem = value;
			toolStripMenuItem = _SeqCategoryToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem EvaluateEXTSYNCToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _EvaluateEXTSYNCToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = EXT_SYNCCatToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _EvaluateEXTSYNCToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_EvaluateEXTSYNCToolStripMenuItem = value;
			toolStripMenuItem = _EvaluateEXTSYNCToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem GenerateCrossReferenceToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _GenerateCrossReferenceToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = GenerateCrossReferenceToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _GenerateCrossReferenceToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_GenerateCrossReferenceToolStripMenuItem = value;
			toolStripMenuItem = _GenerateCrossReferenceToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ShowHMITreeToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _ShowHMITreeToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ShowHMITreeToolStripMenuItem = value;
		}
	}

	internal virtual Label lblOptions
	{
		[CompilerGenerated]
		get
		{
			return _lblOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOptions = value;
		}
	}

	internal virtual ToolStripMenuItem GenerateTextlistToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _GenerateTextlistToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = GenerateTextlistToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _GenerateTextlistToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_GenerateTextlistToolStripMenuItem = value;
			toolStripMenuItem = _GenerateTextlistToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	public FormMain(string[] args)
	{
		Load += FormMain_Load;
		Shown += FormMain_Shown;
		FormClosing += FormMain_FormClosing;
		strXMLNameUDT998alt = "User-IF message-FB";
		strXMLNameUDT998neu = "typeMessage";
		strXMLNameUDT999alt = "standard seq-DB";
		strXMLNameUDT999neu = "typeSeq";
		strNameUDTStepCommentAlt = "StepComment";
		strNameUDTStepCommentNeu = "typeStepComment";
		strNameDB955alt = "SEQ_Category";
		strNameDB955neu = "SeqCategory_DB";
		strNameDB956alt = "SEQ_AlarmClass";
		strNameDB956neu = "SeqAlarmClass_DB";
		strNameDB957alt = "SEQ_Comment";
		strNameDB957neu = "SeqComment_DB";
		strNameDB958alt = "SEQ_PointerComment";
		strNameDB958neu = "SeqPointerComment_DB";
		strNameDB979alt = "COMM_HMI_BUFFER_DB";
		strNameDB979neu = "CommHMIBuffer_DB";
		strNameDB992alt = "SEQ_INFO_DIAGADDON_DB";
		strNameDB992neu = "SeqInfoDiagAddOn_DB";
		strNameDB995alt = "SEQ_ANALYSIS_DIAGADDON_DB";
		strNameDB995neu = "SeqAnalysisDiagAddOn_DB";
		strNameDB996alt = "SEQ_ANALYSIS_DIAGADDON2_DB";
		strNameDB996neu = "SeqAnalysisDiagAddOn2_DB";
		_bExportDone = false;
		MyProjectPath = null;
		try
		{
			InitializeComponent();
			Text = $"{Application.ProductName} V{Application.ProductVersion}";
			strApplicationProductNameVersion = Text;
			tbExportPath.Text = Environment.ExpandEnvironmentVariables(MySettingsProperty.Settings.ExportPath);
			switch (MySettingsProperty.Settings.ExportOptions)
			{
			case 0:
				bExpNone = true;
				break;
			case 1:
				bExpWD = true;
				break;
			case 2:
				bExpWRO = true;
				break;
			}
			_bMneGer = MySettingsProperty.Settings.MneGer;
			_bMneInt = MySettingsProperty.Settings.MneInt;
			_sTextLng = MySettingsProperty.Settings.language;
			_bPlnGer = MySettingsProperty.Settings.PlnGer;
			_bPlnEng = MySettingsProperty.Settings.PlnEng;
			_bPlnSpa = MySettingsProperty.Settings.PlnSpa;
			_bPlnPor = MySettingsProperty.Settings.PlnPor;
			_bPlnIta = MySettingsProperty.Settings.PlnIta;
			_bPlnFle = MySettingsProperty.Settings.PlnFle;
			_bPlnFre = MySettingsProperty.Settings.PlnFre;
			_bPlnOth = MySettingsProperty.Settings.PlnOth;
			_bPlnTur = MySettingsProperty.Settings.PlnTur;
			_bPlnBul = MySettingsProperty.Settings.PlnBul;
			_bConversionAuto = true;
			MySettingsProperty.Settings.AutoConv = true;
			_bDelXMLae = true;
			DelXMLaeToolStripMenuItem.Checked = _bDelXMLae;
			_bPMCNo = MySettingsProperty.Settings.PMCNo;
			_bPMCYes = MySettingsProperty.Settings.PMCYes;
			_bPMCGer = MySettingsProperty.Settings.PMCGer;
			_bPMCEng = MySettingsProperty.Settings.PMCEng;
			_bPMCSpa = MySettingsProperty.Settings.PMCSpa;
			_bPMCPor = MySettingsProperty.Settings.PMCPor;
			_bPMCIta = MySettingsProperty.Settings.PMCIta;
			_bPMCFle = MySettingsProperty.Settings.PMCFle;
			_bPMCFre = MySettingsProperty.Settings.PMCFre;
			_bPMCOth = MySettingsProperty.Settings.PMCOth;
			_bPMCTur = MySettingsProperty.Settings.PMCTur;
			_bPMCBul = MySettingsProperty.Settings.PMCBul;
			_bSeq_CatNo = MySettingsProperty.Settings.Seq_CatNo;
			_bSeq_CatYes = MySettingsProperty.Settings.Seq_CatYes;
			_bEXT_SYNCNo = MySettingsProperty.Settings.EXT_SYNCNo;
			_bEXT_SYNCYes = MySettingsProperty.Settings.EXT_SYNCYes;
			_bCrossRefNo = MySettingsProperty.Settings.CrossRefNo;
			_bCrossRefYes = MySettingsProperty.Settings.CrossRefYes;
			_bTextlistNo = MySettingsProperty.Settings.TextlistNo;
			_bTextlistYes = MySettingsProperty.Settings.TextlistYes;
			if (args.Count() > 0 && File.Exists(args[0]))
			{
				MyProjectPath = args[0];
			}
			lngNoOfMaxPartsPerLADNetwork = MySettingsProperty.Settings.NoOfMaxPartsPerLADNetwork;
			lngNoOfMaxWiresPerLADNetwork = MySettingsProperty.Settings.NoOfMaxWiresPerLADNetwork;
			lngNoOfMaxSTLLinesPerNetwork = MySettingsProperty.Settings.NoOfMaxSTLLinesPerNetwork;
			lngNoOfMaxSTLLinesPerCrossReference = MySettingsProperty.Settings.NoOfMaxSTLLinesPerCrossReference;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void FormMain_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = Environment.ExpandEnvironmentVariables(tbExportPath.Text);
				string text2 = "";
				int num = Strings.Len(text) - 1;
				for (int i = 0; i <= num; i++)
				{
					string text3 = Strings.Mid(text, Strings.Len(text) - i, 1);
					if (Operators.CompareString(text3, "\\", TextCompare: false) == 0)
					{
						break;
					}
					text2 = text3 + text2;
				}
				lblXMLFolder.Text = "...\\" + text2;
				string text4 = txtboxXMLFileFB.Text;
				string text5 = "";
				int num2 = Strings.Len(text4) - 1;
				for (int i = 0; i <= num2; i++)
				{
					string text3 = Strings.Mid(text4, Strings.Len(text4) - i, 1);
					if (Operators.CompareString(text3, "\\", TextCompare: false) == 0)
					{
						break;
					}
					text5 = text3 + text5;
				}
				lblFileFB.Text = "...\\" + text5;
				text4 = txtboxXMLFileTags.Text;
				text5 = "";
				int num3 = Strings.Len(text4) - 1;
				for (int i = 0; i <= num3; i++)
				{
					string text3 = Strings.Mid(text4, Strings.Len(text4) - i, 1);
					if (Operators.CompareString(text3, "\\", TextCompare: false) == 0)
					{
						break;
					}
					text5 = text3 + text5;
				}
				lblFileTags.Text = "...\\" + text5;
				showOptions();
				ChangeUI_ManAuto();
				FormMain inGUI = this;
				MyExportTIA = new TIA2XML(ref inGUI);
				inGUI = this;
				MyConvertClassic = new XML2AWLSDF(ref inGUI);
				SetStatusStrip("Please Select FolderPath and Open project...");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void FormMain_Shown(object sender, EventArgs e)
	{
		if (MyProjectPath != null)
		{
			buttonExportTIAXML.Visible = false;
			object[] array = new object[1] { MyProjectPath };
			MySettingsProperty.Settings.ImportPath = Conversions.ToString(array[0]);
			BackgroundWorkerExportTIA.RunWorkerAsync(array);
		}
	}

	private void ChangeUI_ManAuto()
	{
		checked
		{
			if (_bConversionAuto)
			{
				SplitContainerMain.Panel2.Enabled = false;
				SplitContainerMain.SplitterDistance = SplitContainerMain.Height - 10;
				buttonExportTIAXML.Text = "Convert to Classic";
				return;
			}
			if (_bExportDone)
			{
				SplitContainerMain.Panel2.Enabled = true;
				if (SplitContainerMain.Height - 450 >= 0)
				{
					SplitContainerMain.SplitterDistance = SplitContainerMain.Height - 450;
				}
				else
				{
					Height += Math.Abs(SplitContainerMain.Height - 450);
					SplitContainerMain.SplitterDistance = 0;
				}
			}
			else
			{
				SplitContainerMain.Panel2.Enabled = false;
				SplitContainerMain.SplitterDistance = SplitContainerMain.Height - 10;
			}
			buttonExportTIAXML.Text = "Export TIA...";
		}
	}

	private void BeendenToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void OptionenToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormMnemonic_Languages formMnemonic_Languages = new FormMnemonic_Languages();
		if (formMnemonic_Languages.ShowDialog(this) == DialogResult.OK)
		{
			_bMneInt = formMnemonic_Languages.bMneInt;
			_bMneGer = formMnemonic_Languages.bMneGer;
			_bConversionAuto = formMnemonic_Languages.bAutoConv;
			_bExpNone = formMnemonic_Languages.bExpNone;
			_bExpWD = formMnemonic_Languages.bExpWD;
			_bExpWRO = formMnemonic_Languages.bExpWRO;
			_bPlnGer = formMnemonic_Languages.bPlnGer;
			_bPlnEng = formMnemonic_Languages.bPlnEng;
			_bPlnSpa = formMnemonic_Languages.bPlnSpa;
			_bPlnPor = formMnemonic_Languages.bPlnPor;
			_bPlnIta = formMnemonic_Languages.bPlnIta;
			_bPlnFle = formMnemonic_Languages.bPlnFle;
			_bPlnFre = formMnemonic_Languages.bPlnFre;
			_bPlnOth = formMnemonic_Languages.bPlnOth;
			_bPlnTur = formMnemonic_Languages.bPlnTur;
			_bPlnBul = formMnemonic_Languages.bPlnBul;
			MySettingsProperty.Settings.ExportOptions = GetSelectedExportOption();
			MySettingsProperty.Settings.MneInt = _bMneInt;
			MySettingsProperty.Settings.MneGer = _bMneGer;
			MySettingsProperty.Settings.AutoConv = _bConversionAuto;
			MySettingsProperty.Settings.PlnEng = _bPlnEng;
			MySettingsProperty.Settings.PlnGer = _bPlnGer;
			MySettingsProperty.Settings.PlnSpa = _bPlnSpa;
			MySettingsProperty.Settings.PlnFre = _bPlnFre;
			MySettingsProperty.Settings.PlnFle = _bPlnFle;
			MySettingsProperty.Settings.PlnIta = _bPlnIta;
			MySettingsProperty.Settings.PlnPor = _bPlnPor;
			MySettingsProperty.Settings.PlnOth = _bPlnOth;
			MySettingsProperty.Settings.PlnTur = _bPlnTur;
			MySettingsProperty.Settings.PlnBul = _bPlnBul;
			showOptions();
			ChangeUI_ManAuto();
		}
	}

	private void GeneratePMCMessagesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormPMC_Messages formPMC_Messages = new FormPMC_Messages();
		if (formPMC_Messages.ShowDialog(this) == DialogResult.OK)
		{
			_bPMCYes = formPMC_Messages.bPMCYes;
			_bPMCNo = formPMC_Messages.bPMCNo;
			_bPMCGer = formPMC_Messages.bPMCGer;
			_bPMCEng = formPMC_Messages.bPMCEng;
			_bPMCSpa = formPMC_Messages.bPMCSpa;
			_bPMCPor = formPMC_Messages.bPMCPor;
			_bPMCIta = formPMC_Messages.bPMCIta;
			_bPMCFle = formPMC_Messages.bPMCFle;
			_bPMCFre = formPMC_Messages.bPMCFre;
			_bPMCOth = formPMC_Messages.bPMCOth;
			_bPMCTur = formPMC_Messages.bPMCTur;
			_bPMCBul = formPMC_Messages.bPMCBul;
			MySettingsProperty.Settings.PMCGer = _bPMCGer;
			MySettingsProperty.Settings.PMCEng = _bPMCEng;
			MySettingsProperty.Settings.PMCSpa = _bPMCSpa;
			MySettingsProperty.Settings.PMCPor = _bPMCPor;
			MySettingsProperty.Settings.PMCIta = _bPMCIta;
			MySettingsProperty.Settings.PMCFle = _bPMCFle;
			MySettingsProperty.Settings.PMCFre = _bPMCFre;
			MySettingsProperty.Settings.PMCOth = _bPMCOth;
			MySettingsProperty.Settings.PMCTur = _bPMCTur;
			MySettingsProperty.Settings.PMCBul = _bPMCBul;
			MySettingsProperty.Settings.PMCYes = _bPMCYes;
			MySettingsProperty.Settings.PMCNo = _bPMCNo;
			showOptions();
			ChangeUI_ManAuto();
		}
	}

	private void ExpertModeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormPassword formPassword = new FormPassword();
		FormMnemonic_Languages formMnemonic_Languages = new FormMnemonic_Languages();
		if (ExpertModeToolStripMenuItem.Checked)
		{
			DelXMLaeToolStripMenuItem.Visible = false;
			ConversionAutoToolStripMenuItem.Visible = false;
			_bConversionAuto = true;
			_bExportDone = false;
			ChangeUI_ManAuto();
			ExpertModeToolStripMenuItem.Checked = false;
			ConversionAutoToolStripMenuItem.Checked = false;
		}
		else if (formPassword.ShowDialog(this) == DialogResult.OK)
		{
			if (Operators.CompareString(formPassword.tbPassword.Text, formPassword.sPassword, TextCompare: false) == 0)
			{
				formMnemonic_Languages.gpAutoConversion.Visible = true;
				formMnemonic_Languages.gbExportOptions.Visible = true;
				ConversionAutoToolStripMenuItem.Visible = true;
				DelXMLaeToolStripMenuItem.Visible = true;
				ExpertModeToolStripMenuItem.Checked = true;
			}
			else
			{
				Interaction.MsgBox("wrong password!");
			}
		}
	}

	private void Seq_CatToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormSeq_Cat formSeq_Cat = new FormSeq_Cat();
		if (formSeq_Cat.ShowDialog(this) == DialogResult.OK)
		{
			_bSeq_CatYes = formSeq_Cat.bSeq_CatYes;
			_bSeq_CatNo = formSeq_Cat.bSeq_CatNo;
			MySettingsProperty.Settings.Seq_CatYes = _bSeq_CatYes;
			MySettingsProperty.Settings.Seq_CatNo = _bSeq_CatNo;
			showOptions();
			ChangeUI_ManAuto();
		}
	}

	private void EXT_SYNCCatToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormEXT_SYNC formEXT_SYNC = new FormEXT_SYNC();
		if (formEXT_SYNC.ShowDialog(this) == DialogResult.OK)
		{
			_bEXT_SYNCYes = formEXT_SYNC.bEXT_SYNCYes;
			_bEXT_SYNCNo = formEXT_SYNC.bEXT_SYNCNo;
			MySettingsProperty.Settings.EXT_SYNCYes = _bEXT_SYNCYes;
			MySettingsProperty.Settings.EXT_SYNCNo = _bEXT_SYNCNo;
			showOptions();
			ChangeUI_ManAuto();
		}
	}

	private void GenerateCrossReferenceToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormCrossRef formCrossRef = new FormCrossRef();
		if (formCrossRef.ShowDialog(this) == DialogResult.OK)
		{
			_bCrossRefYes = formCrossRef.bCrossRefYes;
			_bCrossRefNo = formCrossRef.bCrossRefNo;
			MySettingsProperty.Settings.CrossRefYes = _bCrossRefYes;
			MySettingsProperty.Settings.CrossRefNo = _bCrossRefNo;
			MySettingsProperty.Settings.NoOfMaxPartsPerLADNetwork = lngNoOfMaxPartsPerLADNetwork;
			MySettingsProperty.Settings.NoOfMaxWiresPerLADNetwork = lngNoOfMaxWiresPerLADNetwork;
			MySettingsProperty.Settings.NoOfMaxSTLLinesPerNetwork = lngNoOfMaxSTLLinesPerNetwork;
			MySettingsProperty.Settings.NoOfMaxSTLLinesPerCrossReference = lngNoOfMaxSTLLinesPerCrossReference;
			showOptions();
			ChangeUI_ManAuto();
		}
	}

	private void GenerateTextlistToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FormTextlist formTextlist = new FormTextlist();
		_bTextlistNo = true;
		MySettingsProperty.Settings.TextlistNo = _bTextlistNo;
		if (formTextlist.ShowDialog(this) == DialogResult.OK)
		{
			_bTextlistYes = formTextlist.bTextlistYes;
			_bTextlistNo = formTextlist.bTextlistNo;
			MySettingsProperty.Settings.TextlistYes = _bTextlistYes;
			MySettingsProperty.Settings.TextlistNo = _bTextlistNo;
			showOptions();
			ChangeUI_ManAuto();
		}
	}

	private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		MySettingsProperty.Settings.ExportOptions = GetSelectedExportOption();
		MySettingsProperty.Settings.MneInt = _bMneInt;
		MySettingsProperty.Settings.MneGer = _bMneGer;
		MySettingsProperty.Settings.AutoConv = _bConversionAuto;
		MySettingsProperty.Settings.PlnGer = _bPlnGer;
		MySettingsProperty.Settings.PlnEng = _bPlnEng;
		MySettingsProperty.Settings.PlnSpa = _bPlnSpa;
		MySettingsProperty.Settings.PlnPor = _bPlnPor;
		MySettingsProperty.Settings.PlnIta = _bPlnIta;
		MySettingsProperty.Settings.PlnFle = _bPlnFle;
		MySettingsProperty.Settings.PlnFre = _bPlnFre;
		MySettingsProperty.Settings.PlnOth = _bPlnOth;
		MySettingsProperty.Settings.PlnTur = _bPlnTur;
		MySettingsProperty.Settings.PlnBul = _bPlnBul;
		MySettingsProperty.Settings.PMCYes = _bPMCYes;
		MySettingsProperty.Settings.PMCNo = _bPMCNo;
		MySettingsProperty.Settings.PMCGer = _bPMCGer;
		MySettingsProperty.Settings.PMCEng = _bPMCEng;
		MySettingsProperty.Settings.PMCSpa = _bPMCSpa;
		MySettingsProperty.Settings.PMCPor = _bPMCPor;
		MySettingsProperty.Settings.PMCIta = _bPMCIta;
		MySettingsProperty.Settings.PMCFle = _bPMCFle;
		MySettingsProperty.Settings.PMCFre = _bPMCFre;
		MySettingsProperty.Settings.PMCOth = _bPMCOth;
		MySettingsProperty.Settings.PMCTur = _bPMCTur;
		MySettingsProperty.Settings.PMCBul = _bPMCBul;
		MySettingsProperty.Settings.Seq_CatYes = _bSeq_CatYes;
		MySettingsProperty.Settings.Seq_CatNo = _bSeq_CatNo;
		MySettingsProperty.Settings.EXT_SYNCYes = _bEXT_SYNCYes;
		MySettingsProperty.Settings.EXT_SYNCNo = _bEXT_SYNCNo;
		MySettingsProperty.Settings.CrossRefYes = _bCrossRefYes;
		MySettingsProperty.Settings.CrossRefNo = _bCrossRefNo;
		MySettingsProperty.Settings.TextlistYes = _bTextlistYes;
		MySettingsProperty.Settings.TextlistNo = _bTextlistNo;
		MySettingsProperty.Settings.Save();
	}

	public void SetStatusStrip(string Status, bool bPerformStep = false)
	{
		if (StatusStripMain.InvokeRequired)
		{
			StatusStripMain.Invoke(new Action<string, bool>(SetStatusStrip), Status, bPerformStep);
			return;
		}
		if (bPerformStep)
		{
			ToolStripProgressBarMain.PerformStep();
		}
		ToolStripStatusLabel.Text = Status;
		StatusStripMain.Refresh();
	}

	public void SetProgressBarMax(int n)
	{
		if (StatusStripMain.InvokeRequired)
		{
			StatusStripMain.Invoke(new Action<int>(SetProgressBarMax), n);
			return;
		}
		ToolStripStatusLabel.Text = "";
		ToolStripProgressBarMain.Value = 0;
		ToolStripProgressBarMain.Maximum = n;
		ToolStripProgressBarMain.Step = 1;
		StatusStripMain.Refresh();
	}

	public void AddListboxDetail(string Text, bool Clear)
	{
		if (ListBoxDetail.InvokeRequired)
		{
			ListBoxDetail.Invoke(new Action<string, bool>(AddListboxDetail), Text, Clear);
			return;
		}
		if (Clear)
		{
			ListBoxDetail.Items.Clear();
		}
		int count = ListBoxDetail.Items.Count;
		string text = Conversions.ToString(DateAndTime.Now);
		ListBoxDetail.Items.Add(text + " - " + Conversions.ToString(count) + ": " + Text);
		Refresh();
	}

	public void AddListBoxStatus(string Text, bool Clear)
	{
		if (ListBoxStatus.InvokeRequired)
		{
			ListBoxStatus.Invoke(new Action<string, bool>(AddListBoxStatus), Text, Clear);
			return;
		}
		if (Clear)
		{
			ListBoxStatus.Items.Clear();
		}
		ListBoxStatus.Items.Add("x");
		int count = ListBoxStatus.Items.Count;
		checked
		{
			if (count > 1)
			{
				for (int i = count - 1; i >= 1; i += -1)
				{
					ListBoxStatus.Items[i] = RuntimeHelpers.GetObjectValue(ListBoxStatus.Items[i - 1]);
				}
			}
			string text = Conversions.ToString(DateAndTime.Now);
			ListBoxStatus.Items[0] = text + " - " + Conversions.ToString(count) + ": " + Text;
			Refresh();
		}
	}

	private void BackgroundWorkerExportTIA_DoWork(object sender, DoWorkEventArgs e)
	{
		string text = ((object[])e.Argument)[0].ToString();
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = Path.GetExtension(text).Substring(3).Replace('_', '.') + ".0";
			if (Resolver.Version != null && !text2.Contains(Resolver.Version))
			{
				MessageBox.Show("Fehler: Projekt benötigt eine andere TIA Version. Bitte Applikation neustarten.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			Resolver.GetAssemblyPath(text2);
			AppDomain.CurrentDomain.AssemblyResolve += Resolver.OnResolve;
			MyExportTIA.InitializeTreeView(text);
		}
	}

	private void BackgroundWorkerExportTIA_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		MessageBox.Show("Project information extracted", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		SetProgressBarMax(1);
		SetStatusStrip("Information Extracted");
		buttonExportTIAXML.Visible = true;
	}

	private void buttonExportPath_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Path for temp TIA Informations";
		folderBrowserDialog.SelectedPath = tbExportPath.Text;
		folderBrowserDialog.ShowNewFolderButton = true;
		if (DialogResult.OK == folderBrowserDialog.ShowDialog())
		{
			tbExportPath.Text = folderBrowserDialog.SelectedPath;
		}
		string text = tbExportPath.Text;
		string text2 = "";
		checked
		{
			int num = Strings.Len(text) - 1;
			for (int i = 0; i <= num; i++)
			{
				string text3 = Strings.Mid(text, Strings.Len(text) - i, 1);
				if (Operators.CompareString(text3, "\\", TextCompare: false) == 0)
				{
					break;
				}
				text2 = text3 + text2;
			}
			lblXMLFolder.Text = "...\\" + text2;
			MySettingsProperty.Settings.ExportPath = tbExportPath.Text;
		}
	}

	private void buttonOpenProject_Click(object sender, EventArgs e)
	{
		OpenFile(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void ProjektÖffnenToolStripMenuItem_Click(object sender, EventArgs e)
	{
		OpenFile(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void OpenFile(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.InitialDirectory = MySettingsProperty.Settings.ImportPath;
		openFileDialog.ValidateNames = false;
		buttonExportTIAXML.Visible = false;
		btnOpenExportFolder.Visible = false;
		try
		{
			if (DialogResult.OK == openFileDialog.ShowDialog())
			{
				buttonExportTIAXML.Visible = false;
				object[] array = new object[1] { openFileDialog.FileName };
				MySettingsProperty.Settings.ImportPath = Conversions.ToString(array[0]);
				BackgroundWorkerExportTIA.RunWorkerAsync(array);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Fehler: " + ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void treeViewTIA_AfterCheck(object sender, TreeViewEventArgs e)
	{
		CheckNodesRecursive(e.Node);
	}

	private void CheckNodesRecursive(TreeNode parentNode)
	{
		foreach (TreeNode node in parentNode.Nodes)
		{
			node.Checked = parentNode.Checked;
			CheckNodesRecursive(node);
		}
	}

	private void BackgroundWorkerExportXML_DoWork(object sender, DoWorkEventArgs e)
	{
		MyExportTIA.ExportTreeView();
	}

	private void BackgroundWorkerExportXML_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (_bConversionAuto)
		{
			btnStartTIAtoClassic_Click(RuntimeHelpers.GetObjectValue(sender), e);
		}
		else
		{
			MessageBox.Show("Export nach " + tbExportPath.Text + " abgeschlossen", "Fertig", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			SetProgressBarMax(1);
			_bExportDone = true;
		}
		ChangeUI_ManAuto();
	}

	private void buttonExportTIAXML_Click(object sender, EventArgs e)
	{
		try
		{
			btnOpenExportFolder.Visible = false;
			buttonExportTIAXML.Visible = false;
			foreach (string directory in MyProject.Computer.FileSystem.GetDirectories(tbExportPath.Text, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, new string[0]))
			{
				if (Operators.CompareString(directory, ExportPath, TextCompare: false) == 0)
				{
					MyProject.Computer.FileSystem.DeleteDirectory(directory, UIOption.OnlyErrorDialogs, RecycleOption.DeletePermanently);
					break;
				}
			}
			MyProject.Computer.FileSystem.CreateDirectory(ExportPath);
			if (treeViewTIA.Nodes.Count > 0)
			{
				BackgroundWorkerExportXML.RunWorkerAsync();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Fehler: " + ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public int GetSelectedExportOption()
	{
		if (_bExpWRO)
		{
			return 2;
		}
		if (_bExpWD)
		{
			return 1;
		}
		return 0;
	}

	private void BackgroundWorkerConvert_DoWork(object sender, DoWorkEventArgs e)
	{
		string text = NewLateBinding.LateIndexGet(e.Argument, new object[1] { 0 }, null) as string;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		_ = new string[51];
		string strType = null;
		string strNr = null;
		long num = 0L;
		string strName = null;
		string[,,] array = new string[256, 513, 513];
		long[] array2 = new long[256];
		string[,] array3 = new string[256, 513];
		_ = new long[256];
		long[] array4 = new long[256];
		_ = new bool[131];
		_ = new string[131];
		_ = new string[131];
		string[] array5 = new string[256];
		string[] array6 = new string[256];
		string[] array7 = new string[65537];
		string[,] arrstrSKVerweigung = new string[256, 256];
		_ = new string[21];
		checked
		{
			long num2 = default;
			try
			{
				num2 = 0L;
				string text2 = Conversions.ToString(DateAndTime.Now);
				bool flag = cbExtOutput.Checked;
				_ = cbExtOutput.Checked;
				string strPMCLanguage;
				if (MySettingsProperty.Settings.PMCEng)
				{
					strPMCLanguage = "english";
				}
				else if (MySettingsProperty.Settings.PMCGer)
				{
					strPMCLanguage = "deutsch";
				}
				else if (MySettingsProperty.Settings.PMCSpa)
				{
					strPMCLanguage = "espanol";
				}
				else if (MySettingsProperty.Settings.PMCFre)
				{
					strPMCLanguage = "francais";
				}
				else if (MySettingsProperty.Settings.PMCFle)
				{
					strPMCLanguage = "flaemisch";
				}
				else if (MySettingsProperty.Settings.PMCIta)
				{
					strPMCLanguage = "italiano";
				}
				else if (MySettingsProperty.Settings.PMCPor)
				{
					strPMCLanguage = "portugues";
				}
				else if (MySettingsProperty.Settings.PMCOth)
				{
					strPMCLanguage = "polski";
				}
				else if (MySettingsProperty.Settings.PMCBul)
				{
					strPMCLanguage = "bulgarski";
				}
				else
				{
					strPMCLanguage = ((!MySettingsProperty.Settings.PMCTur) ? "other" : "tuerk");
				}
				bool flag2;
				bool flag3;
				if (bPMCYes)
				{
					flag2 = true;
					flag3 = true;
				}
				else
				{
					flag2 = false;
					flag3 = false;
				}
				bool flag4 = (bSeq_CatYes ? true : false);
				bool flag5 = (bEXT_SYNCYes ? true : false);
				string text3 = "Start conversion XML to SDF,AWL";
				AddListBoxStatus(text3, Clear: true);
				num2 = 10L;
				string text4 = text;
				string text5 = "";
				bool flag6 = false;
				long num3 = Strings.Len(text4) - 1;
				long num4;
				for (num4 = 0L; num4 <= num3; num4++)
				{
					string text6 = Strings.Mid(text4, (int)(Strings.Len(text4) - num4), 1);
					if (Operators.CompareString(text6, "\\", TextCompare: false) == 0)
					{
						if (flag6)
						{
							break;
						}
						flag6 = true;
					}
					if (flag6 & (Operators.CompareString(text6, "\\", TextCompare: false) != 0))
					{
						text5 = text6 + text5;
					}
				}
				num2 = 20L;
				string text7 = text + "\\S7L";
				if (MyProject.Computer.FileSystem.DirectoryExists(text7))
				{
					try
					{
						MyProject.Computer.FileSystem.DeleteDirectory(text7, DeleteDirectoryOption.DeleteAllContents);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Interaction.MsgBox("Bitte schliessen Sie   " + ex2.Message);
						ProjectData.ClearProjectError();
					}
				}
				MyProject.Computer.FileSystem.CreateDirectory(text7);
				string text8 = text + "\\Info";
				if (MyProject.Computer.FileSystem.DirectoryExists(text8))
				{
					try
					{
						MyProject.Computer.FileSystem.DeleteDirectory(text8, DeleteDirectoryOption.DeleteAllContents);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						Interaction.MsgBox("Bitte schliessen Sie   " + ex4.Message);
						ProjectData.ClearProjectError();
					}
				}
				MyProject.Computer.FileSystem.CreateDirectory(text8);
				string text9 = text + "\\DB";
				if (MyProject.Computer.FileSystem.DirectoryExists(text9))
				{
					try
					{
						MyProject.Computer.FileSystem.DeleteDirectory(text9, DeleteDirectoryOption.DeleteAllContents);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						Interaction.MsgBox("Bitte schliessen Sie   " + ex6.Message);
						ProjectData.ClearProjectError();
					}
				}
				MyProject.Computer.FileSystem.CreateDirectory(text9);
				string text10 = text + "\\CSV";
				if (MyProject.Computer.FileSystem.DirectoryExists(text10))
				{
					try
					{
						MyProject.Computer.FileSystem.DeleteDirectory(text10, DeleteDirectoryOption.DeleteAllContents);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						Interaction.MsgBox("Bitte schliessen Sie   " + ex8.Message);
						ProjectData.ClearProjectError();
					}
				}
				MyProject.Computer.FileSystem.CreateDirectory(text10);
				num2 = 30L;
				string path = text7 + "\\" + text5 + ".S7L";
				_ = text7 + "\\" + text5 + "_seq.S7L";
				string path2 = text7 + "\\" + text5 + ".SDF";
				string path3 = text8 + "\\" + text5 + "_Info.txt";
				string text11 = text7 + "\\" + text5 + "_Message_LogFile.txt";
				string path4 = text7 + "\\" + text5 + "_OptimizedDataAccess_LogFile.txt";
				string text12 = text7 + "\\" + text5 + "_Warnings_LogFile.txt";
				AddListBoxStatus("Storagefolder: " + text4, Clear: false);
				AddListBoxStatus("File AWL: " + text5 + ".S7L", Clear: false);
				AddListBoxStatus("File SDF: " + text5 + ".SDF", Clear: false);
				AddListBoxStatus("File Info: " + text5 + "_Info.txt", Clear: false);
				num2 = 31L;
				StreamWriter AwlZielDatei = new StreamWriter(path, append: false, Encoding.Default);
				string value = "Text.Encoding.Default";
				AwlZielDatei.WriteLine(value);
				num2 = 32L;
				StreamWriter SDFZielDatei = new StreamWriter(path2, append: false, Encoding.Default);
				value = "Text.Encoding.Default";
				SDFZielDatei.WriteLine(value);
				num2 = 33L;
				StreamWriter InfoZielDatei = new StreamWriter(path3, append: false, Encoding.Default);
				num2 = 34L;
				StreamWriter LogZielDatei = new StreamWriter(text11, append: false, Encoding.Default);
				num2 = 35L;
				StreamWriter ErrorZielDatei = new StreamWriter(text12, append: false, Encoding.Default);
				num2 = 36L;
				num2 = 37L;
				ReadOnlyCollection<string> files = MyProject.Computer.FileSystem.GetFiles(text4, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, new string[0]);
				Array array8 = files.ToArray();
				Array.Sort(array8);
				files = new ReadOnlyCollection<string>((IList<string>)array8);
				value = Conversions.ToString(DateTime.Now) + " " + strApplicationProductNameVersion;
				AwlZielDatei.WriteLine(value);
				value = "TIA-Project: " + MySettingsProperty.Settings.ImportPath;
				AwlZielDatei.WriteLine(value);
				value = " ";
				AwlZielDatei.WriteLine(value);
				string[] array9 = new string[files.Count + 1];
				string[] array10 = new string[files.Count + 1];
				_ = new int[files.Count + 1];
				string[] arg_arrstrFileList_UDT = new string[files.Count + 1];
				string[] arg_arrstrFileList_UDTName = new string[files.Count + 1];
				string[] array11 = new string[files.Count + 1];
				string[] array12 = new string[files.Count + 1];
				string[] array13 = new string[files.Count + 1];
				int num5 = 255;
				int num6 = 400;
				int num7 = 255;
				int num8 = 144;
				string[,] arrstrFB = new string[num6 + 1, 50001];
				string[,] arrstrFBInfo = new string[num5 + 1, 50001];
				string[,] arrstrFBInfoZ = new string[num8 + 1, 50001];
				long[,] arrlngFBInfo = new long[num5 + 1, 50001];
				long[,] arrlngFBInfoZ = new long[num8 + 1, 50001];
				long num9 = Information.UBound(arrstrFB, 2);
				num9 = Information.UBound(arrstrFBInfo, 2);
				arrstrFB[0, 0] = Conversions.ToString(num6);
				arrlngFBInfo[0, 0] = num8;
				arrlngFBInfo[0, 1] = num7;
				arrlngFBInfo[0, 2] = num5;
				arrlngFBInfo[0, 3] = num6;
				arrlngFBInfoZ[0, 0] = num8;
				string[,] arrstrSKInfo = new string[num5 + 1, 10001];
				string[,] arrstrSKInfoZ = new string[num8 + 1, 10001];
				long[,] arrlngSKInfo = new long[num5 + 400 + 1, 10001];
				long[,] arrlngSKInfoZ = new long[num8 + 400 + 1, 10001];
				int num10 = 2000;
				int num11 = 800;
				string[] arrstrOperand = new string[50001];
				arrstrOperand[0] = "0";
				long[,] arrlngOperandInfo = new long[num11 + 1, num10 + 1];
				arrlngOperandInfo[0, 0] = num11;
				arrlngOperandInfo[0, 1] = num5;
				arrlngOperandInfo[0, 2] = lngNoOfMaxPartsPerLADNetwork;
				arrlngOperandInfo[0, 3] = lngNoOfMaxWiresPerLADNetwork;
				string[] arg_arrstrOperandSK = new string[50001];
				arg_arrstrOperandSK[0] = "0";
				long[,] arg_arrlngOperandInfoSK = new long[num11 + 1, num10 + 1];
				arg_arrlngOperandInfoSK[0, 0] = 802L;
				arg_arrlngOperandInfoSK[0, 802] = num6;
				long num12 = num6;
				for (num4 = 1L; num4 <= num12; num4++)
				{
					arg_arrlngOperandInfoSK[0, (int)num4] = -1L;
				}
				int num13 = 1257;
				long num14 = 50L;
				long num15 = 50L;
				string[] array14 = new string[2001];
				string[] arrstr_SymbolGesamtAbsolut = new string[10001];
				string[] arrstr_SymbolGesamtSymb = new string[10001];
				string[] arrstr_SymbolGesamtSymbKommentar = new string[10001];
				int num16 = 19;
				string[,] arrstr_SymbolE = new string[num16 + 1, 1001];
				string[,] arrstr_SymbolA = new string[num16 + 1, 1001];
				string[,] arrstr_SymbolM = new string[num16 + 1, 1001];
				string[,] arrstr_SymbolT = new string[num16 + 1, 1001];
				string[,] arrstr_SymbolZ = new string[num16 + 1, 1001];
				string[,] arrstr_SymbolDB = new string[num16 + 1, 1001];
				string[,] arrstr_SymbolBlock = new string[num16 + 1, 1001];
				arrstr_SymbolE[0, 1] = Conversions.ToString(num16);
				arrstr_SymbolA[0, 1] = Conversions.ToString(num16);
				arrstr_SymbolM[0, 1] = Conversions.ToString(num16);
				arrstr_SymbolT[0, 1] = Conversions.ToString(num16);
				arrstr_SymbolZ[0, 1] = Conversions.ToString(num16);
				arrstr_SymbolDB[0, 1] = Conversions.ToString(num16);
				arrstr_SymbolBlock[0, 1] = Conversions.ToString(num16);
				int num17 = 805;
				int num18 = 0;
				string[] array15 = new string[11];
				string[] array16 = new string[11];
				string[] array17 = new string[11];
				long[,] array18 = new long[num17 + 1, 2001];
				array18[0, 802] = 800L;
				long[,] argarrlngSKAnalyseE = new long[num5 + 1, 5001];
				long[,] argarrlngSKAnalyseA = new long[num5 + 1, 5001];
				long[,] argarrlngSKAnalyseM = new long[num5 + 1, 5001];
				long[,] argarrlngSKAnalyseT = new long[num5 + 1, 5001];
				long[,] argarrlngSKAnalyseZ = new long[num5 + 1, 5001];
				long[,] argarrlngSKAnalyseDBNr = new long[num5 + 1, 5001];
				long[,] argarrlngSKAnalyseDBByte = new long[num5 + 1, 5001];
				long[] array19 = new long[65536];
				long[] array20 = new long[65536];
				string[] arg_arrstrUDT998Name = new string[101];
				string[] arg_arrstrUDT998DataTyp = new string[101];
				long[] arg_arrlngUDT998Byte = new long[101];
				string[] arg_arrstrUDT999Name = new string[101];
				string[] arg_arrstrUDT999DataTyp = new string[101];
				long[] arg_arrlngUDT999Byte = new long[101];
				string strFkt = "New";
				string text13 = strXMLNameUDT998alt;
				string text14 = strXMLNameUDT999alt;
				int num19 = 40;
				string[] arg_arrstr_KeyWords = new string[num19 + 1];
				arg_arrstr_KeyWords[0] = "2022-02-24 Number_of_keywords: " + Conversions.ToString(num19);
				arg_arrstr_KeyWords[1] = text13;
				arg_arrstr_KeyWords[2] = text14;
				arg_arrstr_KeyWords[3] = "KEYWORD_3";
				arg_arrstr_KeyWords[4] = "KEYWORD_4";
				arg_arrstr_KeyWords[5] = "KEYWORD_5";
				arg_arrstr_KeyWords[6] = "KEYWORD_6";
				arg_arrstr_KeyWords[7] = "KEYWORD_7";
				arg_arrstr_KeyWords[8] = "Sequence";
				arg_arrstr_KeyWords[9] = "message";
				if (_bCrossRefNo)
				{
					arg_arrstr_KeyWords[10] = "CrossRefNo";
				}
				else
				{
					arg_arrstr_KeyWords[10] = "CrossRefYes";
				}
				arg_arrstr_KeyWords[11] = "KEYWORD_11";
				arg_arrstr_KeyWords[12] = "KEYWORD_12";
				arg_arrstr_KeyWords[13] = "KEYWORD_13";
				arg_arrstr_KeyWords[14] = "KEYWORD_14";
				arg_arrstr_KeyWords[15] = "KEYWORD_15";
				arg_arrstr_KeyWords[16] = "KEYWORD_16";
				arg_arrstr_KeyWords[17] = "KEYWORD_17";
				arg_arrstr_KeyWords[18] = "KEYWORD_18";
				arg_arrstr_KeyWords[19] = "KEYWORD_19";
				arg_arrstr_KeyWords[20] = "KEYWORD_20";
				arg_arrstr_KeyWords[21] = "KEYWORD_21";
				arg_arrstr_KeyWords[22] = "KEYWORD_22";
				arg_arrstr_KeyWords[23] = "KEYWORD_23";
				arg_arrstr_KeyWords[24] = "KEYWORD_24";
				arg_arrstr_KeyWords[25] = "KEYWORD_25";
				arg_arrstr_KeyWords[26] = "KEYWORD_26";
				arg_arrstr_KeyWords[27] = "KEYWORD_27";
				arg_arrstr_KeyWords[28] = "KEYWORD_28";
				arg_arrstr_KeyWords[29] = "KEYWORD_29";
				arg_arrstr_KeyWords[30] = "KEYWORD_30";
				arg_arrstr_KeyWords[31] = "KEYWORD_31";
				arg_arrstr_KeyWords[32] = "KEYWORD_32";
				arg_arrstr_KeyWords[33] = "KEYWORD_33";
				arg_arrstr_KeyWords[34] = "KEYWORD_34";
				arg_arrstr_KeyWords[35] = "KEYWORD_35";
				arg_arrstr_KeyWords[36] = "KEYWORD_36";
				arg_arrstr_KeyWords[37] = "KEYWORD_37";
				arg_arrstr_KeyWords[38] = "KEYWORD_38";
				arg_arrstr_KeyWords[39] = "KEYWORD_39";
				arg_arrstr_KeyWords[40] = "KEYWORD_40";
				string strUDT99xName = "";
				string strUDT99xDatatype = "";
				num2 = 40L;
				bool flag7 = false;
				bool flag8 = false;
				bool flag9 = false;
				bool flag10 = false;
				bool flag11 = false;
				strMessagebox4 = "";
				arg_arrstr_KeyWords[24] = "DB979 missing";
				arg_arrstr_KeyWords[25] = "";
				arg_arrstr_KeyWords[27] = "DB992.DBX6.7";
				arg_arrstr_KeyWords[28] = "";
				arg_arrstr_KeyWords[29] = "DB996 missing";
				string[] arrstr_Sprachkennungen = new string[11]
				{
					null, "en-US", "de-DE", "pt-PT", "es-ES", "it-IT", "nl-BE", "fr-FR", "bg-BG", "tr-TR",
					"pl-PL"
				};
				SetProgressBarMax(files.Count);
				long num20 = files.Count - 1;
				long lngAnzahlSymbolGesamt = default;
				for (num4 = 0L; num4 <= num20; num4++)
				{
					SetStatusStrip("Analyse File \"" + files[(int)num4] + "\"", bPerformStep: true);
					if (num4 == 86)
					{
						num4 = num4;
					}
					if (Operators.CompareString(Strings.Right(files[(int)num4], 4).ToUpper(), ".XML", TextCompare: false) != 0)
					{
						continue;
					}
					MyProject.Computer.FileSystem.ReadAllText(files[(int)num4], Encoding.UTF8);
					string text6 = MyConvertClassic.GetBausteinTypNr(ref SDFZielDatei, ref InfoZielDatei, files[(int)num4], ref strType, ref strNr, ref strName, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt, ref arrstr_SymbolBlock, ref arrstr_Sprachkennungen);
					array11[(int)num4] = strType;
					array12[(int)num4] = strNr;
					array13[(int)num4] = strName;
					if (Operators.CompareString(strType, "DB", TextCompare: false) == 0)
					{
						num9 = (long)Math.Round(Conversion.Val(strNr));
						if ((num9 >= 0) & (num9 <= 65535))
						{
							array7[(int)num9] = files[(int)num4];
						}
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & (Conversion.Val(strNr) >= 1001.0) & (Conversion.Val(strNr) <= 1255.0))
					{
						array14[(int)Math.Round(Conversion.Val(strNr))] = strName;
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB956alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB956neu, TextCompare: false) == 0)))
					{
						flag8 = true;
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB957alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB957neu, TextCompare: false) == 0)))
					{
						flag9 = true;
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB958alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB958neu, TextCompare: false) == 0)))
					{
						flag10 = true;
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB979alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB979neu, TextCompare: false) == 0)))
					{
						text6 = strNr;
						text6 = strName;
						flag11 = true;
						string text15 = files[(int)num4];
						arg_arrstr_KeyWords[24] = "DB979 " + text15;
						MyConvertClassic.DB979XML2AWL(AwlZielDatei, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords);
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB992alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB992neu, TextCompare: false) == 0)))
					{
						text6 = strNr;
						text6 = strName;
						_ = files[(int)num4];
						MyConvertClassic.DB992XML2AWL(AwlZielDatei, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords);
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB995alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB995neu, TextCompare: false) == 0)))
					{
						text6 = strNr;
						text6 = strName;
						_ = files[(int)num4];
						MyConvertClassic.DB995XML2AWL(AwlZielDatei, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords);
					}
					if ((Operators.CompareString(strType, "DB", TextCompare: false) == 0) & ((Operators.CompareString(strName, strNameDB996alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strNameDB996neu, TextCompare: false) == 0)))
					{
						text6 = strNr;
						text6 = strName;
						_ = files[(int)num4];
						MyConvertClassic.DB996XML2AWL(AwlZielDatei, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords);
					}
					array10[(int)num4] = files[(int)num4];
					string tagsCount = MyConvertClassic.GetTagsCount(files[(int)num4]);
					if ((Operators.CompareString(tagsCount, "False", TextCompare: false) != 0) & (Operators.CompareString(tagsCount, "0", TextCompare: false) != 0))
					{
						array10[(int)num4] = "Tags " + tagsCount;
						long num21 = Strings.Len(files[(int)num4]) - 1;
						for (long num22 = 0L; num22 <= num21; num22++)
						{
							text6 = Strings.Mid(files[(int)num4], (int)(Strings.Len(files[(int)num4]) - num22), 1);
							if (Operators.CompareString(text6, "\\", TextCompare: false) == 0)
							{
								break;
							}
							array9[(int)num4] = text6 + array9[(int)num4];
						}
					}
					if ((Operators.CompareString(tagsCount, "False", TextCompare: false) == 0) | (Operators.CompareString(tagsCount, "0", TextCompare: false) == 0))
					{
						string fBnr = MyConvertClassic.GetFBnr(ref ErrorZielDatei, files[(int)num4], ref strUDT99xName, ref strUDT99xDatatype, strXMLNameUDT998alt, strXMLNameUDT998neu, strXMLNameUDT999alt, strXMLNameUDT999neu);
						if (Operators.CompareString(fBnr, "", TextCompare: false) != 0)
						{
							array10[(int)num4] = "FB " + fBnr;
							long num23 = Strings.Len(files[(int)num4]) - 1;
							for (long num22 = 0L; num22 <= num23; num22++)
							{
								text6 = Strings.Mid(files[(int)num4], (int)(Strings.Len(files[(int)num4]) - num22), 1);
								if (Operators.CompareString(text6, "\\", TextCompare: false) == 0)
								{
									break;
								}
								array9[(int)num4] = text6 + array9[(int)num4];
							}
							bool flag12 = true;
							int num24 = 0;
							if (Strings.Len(fBnr) == 4)
							{
								long num22 = 1L;
								do
								{
									string left = Strings.Mid(fBnr, (int)num22, 1);
									if (Operators.CompareString(left, Conversions.ToString(0), TextCompare: false) < 0 || Operators.CompareString(left, Conversions.ToString(9), TextCompare: false) > 0)
									{
										flag12 = false;
									}
									num22++;
								}
								while (num22 <= 4);
								if (flag12)
								{
									num24 = Conversions.ToInteger(fBnr);
									if ((num24 < 1001) | (num24 > 1255))
									{
										flag12 = false;
									}
								}
							}
							else
							{
								flag12 = false;
							}
							if ((flag12 & ((Operators.CompareString(strUDT99xDatatype, "\"" + strXMLNameUDT999alt + "\"", TextCompare: false) == 0) | (Operators.CompareString(strUDT99xDatatype, "\"" + strXMLNameUDT999neu + "\"", TextCompare: false) == 0))) && ((Operators.CompareString(strUDT99xName, "", TextCompare: false) != 0) & (Operators.CompareString(strUDT99xName, "Sequence", TextCompare: false) != 0)))
							{
								arg_arrstr_KeyWords[8] = strUDT99xName;
							}
							if ((flag12 & ((Operators.CompareString(strUDT99xDatatype, "\"" + strXMLNameUDT998alt + "\"", TextCompare: false) == 0) | (Operators.CompareString(strUDT99xDatatype, "\"" + strXMLNameUDT998neu + "\"", TextCompare: false) == 0))) && ((Operators.CompareString(strUDT99xName, "", TextCompare: false) != 0) & (Operators.CompareString(strUDT99xName, "message", TextCompare: false) != 0)))
							{
								arg_arrstr_KeyWords[9] = strUDT99xName;
							}
						}
						num = ((!((Operators.CompareString(strType, "FC", TextCompare: false) == 0) & (Operators.CompareString(strNr, "", TextCompare: false) != 0))) ? 0 : Conversions.ToLong(strNr));
						if ((Operators.CompareString(strType, "FC", TextCompare: false) == 0) & (num >= 1001) & (num <= 1255))
						{
							array10[(int)num4] = "FC " + strNr;
							long num25 = Strings.Len(files[(int)num4]) - 1;
							for (long num22 = 0L; num22 <= num25; num22++)
							{
								text6 = Strings.Mid(files[(int)num4], (int)(Strings.Len(files[(int)num4]) - num22), 1);
								if (Operators.CompareString(text6, "\\", TextCompare: false) == 0)
								{
									break;
								}
								array9[(int)num4] = text6 + array9[(int)num4];
							}
						}
					}
					if (Operators.CompareString(strType, "UDT", TextCompare: false) == 0)
					{
						if ((Operators.CompareString(strName, strXMLNameUDT998neu, TextCompare: false) == 0) | (Operators.CompareString(strName, strXMLNameUDT999neu, TextCompare: false) == 0))
						{
							strFkt = "New1";
							text13 = strXMLNameUDT998neu;
							text14 = strXMLNameUDT999neu;
							arg_arrstr_KeyWords[1] = text13;
							arg_arrstr_KeyWords[2] = text14;
							flag7 = true;
						}
						if ((Operators.CompareString(strName, strXMLNameUDT998alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strXMLNameUDT998neu, TextCompare: false) == 0) | (Operators.CompareString(strName, strXMLNameUDT999alt, TextCompare: false) == 0) | (Operators.CompareString(strName, strXMLNameUDT999neu, TextCompare: false) == 0))
						{
							MyConvertClassic.UDTKeywords(ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords);
						}
						object left2 = ((Operators.CompareString(arg_arrstrFileList_UDT[0], "", TextCompare: false) != 0) ? ((object)Conversions.ToInteger(arg_arrstrFileList_UDT[0])) : ((object)0));
						left2 = Operators.AddObject(left2, 1);
						arg_arrstrFileList_UDT[0] = Conversions.ToString(left2);
						arg_arrstrFileList_UDTName[0] = Conversions.ToString(left2);
						arg_arrstrFileList_UDT[Conversions.ToInteger(left2)] = files[(int)num4];
						arg_arrstrFileList_UDTName[Conversions.ToInteger(left2)] = strName;
					}
				}
				value = "KEYWORDs_for_DiagAddOn";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				long num26 = num19;
				for (num4 = 0L; num4 <= num26; num4++)
				{
					value = arg_arrstr_KeyWords[(int)num4];
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
				}
				value = " ";
				AwlZielDatei.WriteLine(value);
				bool flag13 = false;
				num2 = 50L;
				SetProgressBarMax(files.Count);
				long num27 = files.Count - 1;
				for (num4 = 0L; num4 <= num27; num4++)
				{
					string text16 = "   " + array10[(int)num4];
					SetStatusStrip("Convert PLC-Tags: \"" + array9[(int)num4] + text16 + "\"", bPerformStep: true);
					if (Operators.CompareString(Strings.Left(array10[(int)num4], 4), "Tags", TextCompare: false) == 0)
					{
						if (!flag13)
						{
							flag13 = true;
							MyConvertClassic.Tags_XML2SDF(ref SDFZielDatei, ref InfoZielDatei, ref files, ref arg_arrstrFileList_UDTName, ref arg_arrstrFileList_UDT, files[(int)num4], strFkt, ref arg_arrstr_KeyWords, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt, ref arrstr_SymbolE, ref arrstr_SymbolA, ref arrstr_SymbolM, ref arrstr_SymbolT, ref arrstr_SymbolZ, ref arrstr_SymbolDB, ref arrstr_SymbolBlock, ref arrstr_Sprachkennungen);
						}
						else
						{
							MyConvertClassic.Tags_XML2SDF(ref SDFZielDatei, ref InfoZielDatei, ref files, ref arg_arrstrFileList_UDTName, ref arg_arrstrFileList_UDT, files[(int)num4], "Add", ref arg_arrstr_KeyWords, ref arrstr_SymbolGesamtAbsolut, ref arrstr_SymbolGesamtSymb, ref arrstr_SymbolGesamtSymbKommentar, ref lngAnzahlSymbolGesamt, ref arrstr_SymbolE, ref arrstr_SymbolA, ref arrstr_SymbolM, ref arrstr_SymbolT, ref arrstr_SymbolZ, ref arrstr_SymbolDB, ref arrstr_SymbolBlock, ref arrstr_Sprachkennungen);
						}
					}
				}
				num2 = 60L;
				SetProgressBarMax(files.Count);
				long num28 = files.Count - 1;
				for (num4 = 0L; num4 <= num28; num4++)
				{
					SetStatusStrip("Convert UDTs: \"" + files[(int)num4] + "\"", bPerformStep: true);
					if (Operators.CompareString(Strings.Right(files[(int)num4], 4).ToUpper(), ".XML", TextCompare: false) != 0)
					{
						continue;
					}
					string text17 = files[(int)num4];
					string text18 = "";
					long num29 = Strings.Len(text17) - 1;
					for (long num22 = 0L; num22 <= num29; num22++)
					{
						string text6 = Strings.Mid(text17, (int)(Strings.Len(text17) - num22), 1);
						if (Operators.CompareString(text6, "\\", TextCompare: false) == 0)
						{
							break;
						}
						text18 = text6 + text18;
					}
					if (Operators.CompareString(text18, strXMLNameUDT998alt + ".xml", TextCompare: false) == 0)
					{
						XML2AWLSDF myConvertClassic = MyConvertClassic;
						StreamWriter streamWriter = AwlZielDatei;
						myConvertClassic.UDTXML2AWL(streamWriter, streamWriter, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords, ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte, ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
					}
					if (Operators.CompareString(text18, strXMLNameUDT998neu + ".xml", TextCompare: false) == 0)
					{
						XML2AWLSDF myConvertClassic2 = MyConvertClassic;
						StreamWriter streamWriter2 = AwlZielDatei;
						myConvertClassic2.UDTXML2AWL(streamWriter2, streamWriter2, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords, ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte, ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
					}
					if (Operators.CompareString(text18, strXMLNameUDT999alt + ".xml", TextCompare: false) == 0)
					{
						XML2AWLSDF myConvertClassic3 = MyConvertClassic;
						StreamWriter streamWriter3 = AwlZielDatei;
						myConvertClassic3.UDTXML2AWL(streamWriter3, streamWriter3, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords, ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte, ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
					}
					if (Operators.CompareString(text18, strXMLNameUDT999neu + ".xml", TextCompare: false) == 0)
					{
						XML2AWLSDF myConvertClassic4 = MyConvertClassic;
						StreamWriter streamWriter4 = AwlZielDatei;
						myConvertClassic4.UDTXML2AWL(streamWriter4, streamWriter4, ref InfoZielDatei, files[(int)num4], ref arg_arrstr_KeyWords, ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte, ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
					}
				}
				value = "UDT998";
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				string[] array21 = new string[Information.UBound(arg_arrstrUDT998Name) + 1];
				num9 = Information.UBound(arg_arrstrUDT998Name);
				long num30 = Information.UBound(arg_arrstrUDT998Name);
				for (num4 = 0L; num4 <= num30; num4++)
				{
					array21[(int)num4] = Conversions.ToString(arg_arrlngUDT998Byte[(int)num4]) + ": " + arg_arrstrUDT998Name[(int)num4] + " ; " + arg_arrstrUDT998DataTyp[(int)num4];
					if (flag)
					{
						AddListboxDetail(array21[(int)num4], Clear: false);
					}
					InfoZielDatei.WriteLine(array21[(int)num4]);
				}
				value = "UDT999";
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				string[] array22 = new string[Information.UBound(arg_arrstrUDT999Name) + 1];
				long num31 = Information.UBound(arg_arrstrUDT999Name);
				for (num4 = 0L; num4 <= num31; num4++)
				{
					array22[(int)num4] = Conversions.ToString(arg_arrlngUDT999Byte[(int)num4]) + ": " + arg_arrstrUDT999Name[(int)num4] + " ; " + arg_arrstrUDT999DataTyp[(int)num4];
					if (flag)
					{
						AddListboxDetail(array21[(int)num4], Clear: false);
					}
					InfoZielDatei.WriteLine(array22[(int)num4]);
				}
				num2 = 61L;
				num2 = 62L;
				int num32 = 0;
				string[] array23 = new string[10001];
				string[] array24 = new string[10001];
				string[] array25 = new string[10001];
				string[] array26 = new string[10001];
				string[,] array27 = new string[11, 10001];
				int[] array28 = new int[10001];
				string[] array29 = new string[Information.UBound(array27) + 1];
				string[] arrstr_QV = new string[10001];
				arrstr_QV[0] = "0";
				array = new string[256, 513, 513];
				array3 = new string[256, 513];
				array5 = new string[256];
				array6 = new string[256];
				string[] array30 = new string[132001];
				string[] array31 = new string[132001];
				string[] array32 = new string[132001];
				string[] array33 = new string[132001];
				string[] array34 = new string[132001];
				string[] array35 = new string[132001];
				string[] array36 = new string[132001];
				string[] array37 = new string[132001];
				string[] array38 = new string[132001];
				string[] array39 = new string[132001];
				string[] array40 = new string[132001];
				string[] array41 = new string[132001];
				string[,] array42 = new string[132001, 21];
				long num33 = 0L;
				int num34 = 0;
				SetProgressBarMax(files.Count);
				long num35 = files.Count - 1;
				int num37 = default;
				long num42 = default;
				string arg_strPfadNameCSV;
				string[] arg_arrText;
				long num49;
				DateTime now;
				for (num4 = 0L; num4 <= num35; num4++)
				{
					string[] arrstr_DBZugriffeFBSymb = new string[10001];
					string[] arrstr_DBZugriffeFBSymbDBName = new string[10001];
					string[] arrstr_DBZugriffeFBSymbVariableName = new string[10001];
					string[] arrstr_DBZugriffeFBAbsolut = new string[10001];
					string[,] arrstr_CSVInfo = new string[514, 21];
					string[,] arrstr_CSVInfoNW = new string[2001, 21];
					num2 = 62000 + num4;
					if (num4 == 373)
					{
						num2 = 62000 + num4;
					}
					SetStatusStrip("Convert FB: \"" + array9[(int)num4] + "\"", bPerformStep: true);
					if (Operators.CompareString(Strings.Left(array10[(int)num4], 2), "FB", TextCompare: false) == 0)
					{
						int num36 = 0;
						if (Strings.Len(array10[(int)num4]) == 7)
						{
							string text6 = Strings.Right(array10[(int)num4], Strings.Len(array10[(int)num4]) - 2);
							num36 = Conversions.ToInteger(text6);
						}
						if ((num36 >= 1001) & (num36 <= 1255))
						{
							MyConvertClassic.FBXML2AWL(ref AwlZielDatei, ref InfoZielDatei, ref LogZielDatei, ref ErrorZielDatei, files[(int)num4], ref arrstr_DBZugriffeFBAbsolut, ref arrstr_DBZugriffeFBSymb, ref arrstr_DBZugriffeFBSymbDBName, ref arrstr_DBZugriffeFBSymbVariableName, ref arrstr_QV, ref array, ref array3, strPMCLanguage, ref arrstr_CSVInfo, ref arrstr_CSVInfoNW, ref arg_arrstr_KeyWords, ref arrstrFB, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrSKInfo, ref arrstrSKInfoZ, ref arrlngSKInfo, ref arrlngSKInfoZ, ref arrstrOperand, ref arrlngOperandInfo, ref arrstrSKVerweigung);
							num37 = num36 - 1000;
							if (Operators.CompareString(arrstr_CSVInfo[0, 3], "MK", TextCompare: false) == 0)
							{
								array5[num37] = "Message";
							}
							else
							{
								array5[num37] = "Sequence";
							}
							array6[num37] = arrstr_CSVInfo[0, 2];
							num2 = 63000 + num37;
							long num38 = num37 * 512;
							string text19 = "FB" + Conversions.ToString(num36);
							string text20 = arrstr_CSVInfo[0, 2];
							int num39 = Conversions.ToInteger(arrstr_CSVInfo[0, 4]);
							if (Conversions.ToInteger(arrstr_CSVInfo[0, 10]) > 0)
							{
								long num40 = Conversions.ToInteger(arrstr_CSVInfo[0, 10]);
								for (long num41 = 1L; num41 <= num40; num41++)
								{
									if (Operators.CompareString(array42[0, 10], null, TextCompare: false) == 0)
									{
										array42[0, 11] = arrstr_CSVInfo[0, 11];
										array42[0, 10] = "1";
										continue;
									}
									bool flag14 = false;
									num42 = 11L;
									do
									{
										if (Operators.CompareString(array42[0, (int)num42], arrstr_CSVInfo[0, (int)(num41 + 10)], TextCompare: false) == 0)
										{
											flag14 = true;
											break;
										}
										num42++;
									}
									while (num42 <= 19);
									if (!flag14)
									{
										if (Conversions.ToDouble(array42[0, 10]) < 9.0)
										{
											array42[0, 10] = Conversions.ToString(Conversions.ToDouble(array42[0, 10]) + 1.0);
											array42[0, Conversions.ToInteger(array42[0, 10]) + 10] = arrstr_CSVInfo[0, (int)(num41 + 10)];
										}
										else
										{
											array42[0, Conversions.ToInteger(array42[0, 10]) + 10] = arrstr_CSVInfo[0, (int)(num41 + 10)];
										}
									}
								}
							}
							num2 = 64000 + num37;
							if (num37 == 250)
							{
								num2 = 64000 + num37;
							}
							long num43 = num39;
							for (long num44 = 1L; num44 <= num43; num44++)
							{
								if ((Operators.CompareString(arrstr_CSVInfo[(int)num44, 3], null, TextCompare: false) != 0) & (Operators.CompareString(arrstr_CSVInfo[(int)num44, 3], "", TextCompare: false) != 0))
								{
									int num45 = Conversions.ToInteger(arrstr_CSVInfo[(int)num44, 3]);
									num38 = num37 * 512 + num45;
									array30[(int)num38] = Conversions.ToString(num38);
									array31[(int)num38] = text19;
									array32[(int)num38] = text20;
									array34[(int)num38] = arrstr_CSVInfo[(int)num44, 4];
									if (Operators.CompareString(arrstr_CSVInfo[0, 3], "MK", TextCompare: false) == 0)
									{
										array33[(int)num38] = "";
										array35[(int)num38] = arrstr_CSVInfo[(int)num44, 3];
									}
									else
									{
										array33[(int)num38] = arrstr_CSVInfo[(int)num44, 3];
										array35[(int)num38] = "";
									}
									array36[(int)num38] = arrstr_CSVInfo[(int)num44, 2];
									array37[(int)num38] = arrstr_CSVInfo[(int)num44, 6];
									array38[(int)num38] = arrstr_CSVInfo[(int)num44, 8];
									array39[(int)num38] = arrstr_CSVInfo[(int)num44, 9];
									array40[(int)num38] = arrstr_CSVInfo[(int)num44, 5];
									array41[(int)num38] = arrstr_CSVInfo[(int)num44, 7];
									if (Conversions.ToInteger(array42[0, 10]) > 0)
									{
										long num46 = Conversions.ToInteger(array42[0, 10]);
										for (long num41 = 1L; num41 <= num46; num41++)
										{
											bool flag14 = false;
											num42 = 1L;
											do
											{
												if (Operators.CompareString(array42[0, (int)(10 + num41)], arrstr_CSVInfo[0, (int)(10 + num42)], TextCompare: false) == 0)
												{
													flag14 = true;
													break;
												}
												num42++;
											}
											while (num42 <= 9);
											if (flag14)
											{
												array42[(int)num38, (int)(10 + num41)] = arrstr_CSVInfo[(int)num44, (int)(10 + num42)];
											}
										}
									}
								}
								if (num38 > num33)
								{
									num33 = num38;
								}
							}
							arg_strPfadNameCSV = text10 + "\\" + text5 + "_FB" + arrstr_CSVInfoNW[0, 1] + "_Overview_Networks.csv";
							arg_arrText = new string[10001];
							int num47 = Conversions.ToInteger(arrstr_CSVInfoNW[0, 10]);
							string text21 = "";
							long num48 = num47;
							for (num42 = 1L; num42 <= num48; num42++)
							{
								text21 = text21 + ";Title_" + arrstr_CSVInfoNW[0, (int)(10 + num42)];
							}
							num49 = 1L;
							if (Operators.CompareString(arrstr_CSVInfoNW[0, 3], "MK", TextCompare: false) == 0)
							{
								arg_arrText[0] = "FB-No;FB-Name;Network-No;Network Title;Dynamic PMC Title;ID;Message-No;Category;Alarm Class;" + text21 + ";;Network comment complete;";
							}
							else
							{
								arg_arrText[0] = "FB-No;FB-Name;Network-No;Network Title;Dynamic PMC Title;ID;Step-No;Category;Alarm Class;" + text21 + ";;Network comment complete;";
							}
							long num50 = Conversions.ToInteger(arrstr_CSVInfoNW[0, 5]);
							for (long num44 = 1L; num44 <= num50; num44++)
							{
								text21 = "";
								long num51 = num47;
								for (num42 = 1L; num42 <= num51; num42++)
								{
									text21 = text21 + ";" + arrstr_CSVInfoNW[(int)num44, (int)(10 + num42)];
								}
								string text23;
								if ((Operators.CompareString(arrstr_CSVInfoNW[(int)num44, 3], null, TextCompare: false) != 0) & (Operators.CompareString(arrstr_CSVInfoNW[(int)num44, 3], "", TextCompare: false) != 0))
								{
									string text6 = arrstr_CSVInfoNW[(int)num44, 3];
									string text22 = "";
									long num52 = Strings.Len(text6);
									for (long num22 = 1L; num22 <= num52; num22++)
									{
										string left3 = Strings.Mid(text6, (int)num22, 1);
										if (Operators.CompareString(left3, "0", TextCompare: false) < 0 || Operators.CompareString(left3, "9", TextCompare: false) > 0)
										{
											break;
										}
										text22 += Strings.Mid(text6, (int)num22, 1);
									}
									text23 = ((Operators.CompareString(text22, "", TextCompare: false) == 0) ? "" : Conversions.ToString(Conversions.ToDouble(Conversions.ToString((Conversions.ToInteger(arrstr_CSVInfoNW[0, 1]) - 1000) * 512)) + (double)Conversions.ToInteger(text22)));
								}
								else
								{
									text23 = "";
								}
								arg_arrText[(int)num49] = "FB" + arrstr_CSVInfoNW[0, 1] + ";" + arrstr_CSVInfoNW[0, 2] + ";" + arrstr_CSVInfoNW[(int)num44, 2] + ";" + arrstr_CSVInfoNW[(int)num44, 5] + ";" + arrstr_CSVInfoNW[(int)num44, 6] + ";" + text23 + ";" + arrstr_CSVInfoNW[(int)num44, 3] + ";" + arrstr_CSVInfoNW[(int)num44, 8] + ";" + arrstr_CSVInfoNW[(int)num44, 9] + ";" + text21 + ";;" + Strings.Replace(arrstr_CSVInfoNW[(int)num44, 7], "\r\n", "");
								num49++;
							}
							now = DateTime.Now;
							arg_arrText[(int)num49] = ";" + Conversions.ToString(now);
							num49++;
							arg_arrText[(int)num49] = ";" + strApplicationProductNameVersion;
							num49++;
							WriteCSV(arg_strPfadNameCSV, ref arg_arrText, num49);
						}
					}
					num2 = 65000 + num37;
					if (num37 == 250)
					{
						num2 = 65000 + num37;
					}
					int num53 = 0;
					while (true)
					{
						if (Operators.CompareString(arrstr_DBZugriffeFBSymb[num53], "", TextCompare: false) != 0)
						{
							bool flag14 = false;
							long num54 = array24.Length;
							for (long num22 = 0L; num22 <= num54; num22++)
							{
								if (Operators.CompareString(array24[(int)num22], arrstr_DBZugriffeFBSymb[num53], TextCompare: false) == 0)
								{
									flag14 = true;
									break;
								}
								if (Operators.CompareString(array24[(int)num22], "", TextCompare: false) == 0)
								{
									break;
								}
							}
							if (!flag14)
							{
								array23[num32] = arrstr_DBZugriffeFBAbsolut[num53];
								array24[num32] = arrstr_DBZugriffeFBSymb[num53];
								array25[num32] = arrstr_DBZugriffeFBSymbDBName[num53];
								array26[num32] = arrstr_DBZugriffeFBSymbVariableName[num53];
								num32++;
								if (num32 >= array24.Length)
								{
									array23 = (string[])Utils.CopyArray(array23, new string[num32 + 1000 + 1]);
									array24 = (string[])Utils.CopyArray(array24, new string[num32 + 1000 + 1]);
									array25 = (string[])Utils.CopyArray(array25, new string[num32 + 1000 + 1]);
									array26 = (string[])Utils.CopyArray(array26, new string[num32 + 1000 + 1]);
									array27 = (string[,])Utils.CopyArray(array27, new string[Information.UBound(array27) + 1, num32 + 1000 + 1]);
									array28 = (int[])Utils.CopyArray(array28, new int[num32 + 1000 + 1]);
								}
							}
						}
						if (Operators.CompareString(arrstr_DBZugriffeFBSymb[num53], "", TextCompare: false) == 0)
						{
							break;
						}
						num53++;
					}
				}
				num2 = 66000 + num37;
				if (flag5)
				{
					num2 = 80L;
					SetProgressBarMax(files.Count);
					long num55 = files.Count - 1;
					for (num4 = 0L; num4 <= num55; num4++)
					{
						SetStatusStrip("Convert FC: \"" + array9[(int)num4] + "\"", bPerformStep: true);
						if (Operators.CompareString(Strings.Left(array10[(int)num4], 2), "FC", TextCompare: false) == 0)
						{
							MyConvertClassic.FCXML2AWL(ref InfoZielDatei, ref LogZielDatei, ref ErrorZielDatei, files[(int)num4], ref arrstr_QV, ref arrstrFBInfo, ref arrstrFBInfoZ, ref arrlngFBInfo, ref arrlngFBInfoZ, ref arrstrOperand, ref arrlngOperandInfo);
						}
					}
				}
				SetProgressBarMax(num32);
				SetStatusStrip("Read Comment DBs...");
				num2 = 90L;
				value = " ";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_12";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				value = "TITLE = Datablock symbolic name with comments multilingual";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				value = "Number of Data: " + Conversions.ToString(num32);
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				if (Information.UBound(array27) < Information.UBound(array26))
				{
					array27 = (string[,])Utils.CopyArray(array27, new string[Information.UBound(array27) + 1, Information.UBound(array26) + 1 + 1]);
					array28 = (int[])Utils.CopyArray(array28, new int[Information.UBound(array26) + 1 + 1]);
				}
				num2 = 100L;
				long num56 = num32 - 1;
				for (long num22 = 0L; num22 <= num56; num22++)
				{
					num2 = 101L;
					value = array23[(int)num22];
					if (Operators.CompareString(value, "DB9900.DBX  704.1", TextCompare: false) == 0)
					{
						value = value;
					}
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					num2 = 102L;
					value = array24[(int)num22];
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					num2 = 102L;
					value = "placeholder datatype";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					num2 = 103L;
					value = array25[(int)num22];
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					num2 = 104L;
					value = array26[(int)num22];
					num2 = 105L;
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					num2 = 106L;
					value = "";
					long num57 = -1L;
					string text24 = "";
					num2 = 1106L;
					num9 = Strings.InStr(array23[(int)num22], ".");
					num2 = 2106L;
					if (num9 > 4)
					{
						string text6 = Strings.Mid(array23[(int)num22], 3, (int)(num9 - 3));
						num2 = 3106L;
						num57 = (long)Math.Round(Conversion.Val(text6));
						num2 = 4106L;
						if ((num57 > 0) & (num57 <= 65535))
						{
							text24 = array7[(int)num57];
						}
						else
						{
							num2 = 9106L;
						}
					}
					else
					{
						num2 = 5106L;
					}
					if (Operators.CompareString(text24, "", TextCompare: false) != 0)
					{
						string[] arrstrComment = new string[Information.UBound(arrstr_Sprachkennungen) + 1];
						value = MyConvertClassic.GetDBVariableNameComment(ref InfoZielDatei, ref files, text24, array26[(int)num22], ref arrstr_Sprachkennungen, ref arrstrComment);
						array27[0, (int)num22] = array23[(int)num22];
						long num58 = Information.UBound(arrstrComment);
						for (long num59 = 1L; num59 <= num58; num59++)
						{
							if (Operators.CompareString(arrstrComment[(int)num59], null, TextCompare: false) != 0)
							{
								array28[(int)num22] = array28[(int)num22] + 1;
								array27[array28[(int)num22], (int)num22] = arrstrComment[(int)num59];
							}
						}
					}
					else
					{
						num2 = 6106L;
						string right = array25[(int)num22] + ".xml";
						long num60 = files.Count - 1;
						for (num4 = 0L; num4 <= num60; num4++)
						{
							if (Operators.CompareString(Strings.Right(files[(int)num4], 4).ToUpper(), ".XML", TextCompare: false) != 0)
							{
								continue;
							}
							string text17 = files[(int)num4];
							string text18 = "";
							long num61 = Strings.Len(text17) - 1;
							for (long num44 = 0L; num44 <= num61; num44++)
							{
								string text6 = Strings.Mid(text17, (int)(Strings.Len(text17) - num44), 1);
								if (Operators.CompareString(text6, "\\", TextCompare: false) == 0)
								{
									break;
								}
								text18 = text6 + text18;
							}
							if (Strings.Len(text18) > 7)
							{
								string text6 = Strings.Right(text18, Strings.Len(text18) - 7);
								if (Operators.CompareString(Strings.Right(text18, Strings.Len(text18) - 7), right, TextCompare: false) != 0)
								{
									continue;
								}
								AddListBoxStatus("Read Comments: " + text18, Clear: false);
								string[] arrstrComment = new string[Information.UBound(arrstr_Sprachkennungen) + 1];
								value = MyConvertClassic.GetDBVariableNameComment(ref InfoZielDatei, ref files, files[(int)num4], array26[(int)num22], ref arrstr_Sprachkennungen, ref arrstrComment);
								array27[0, (int)num22] = array23[(int)num22];
								long num62 = array28[(int)num22];
								for (long num59 = 1L; num59 <= num62; num59++)
								{
									if (Operators.CompareString(arrstrComment[(int)num59], null, TextCompare: false) != 0)
									{
										array27[(int)num59, (int)num22] = arrstrComment[(int)num59];
										array28[(int)num22] = array28[(int)num22] + 1;
									}
								}
							}
							else
							{
								text18 = text18;
							}
						}
					}
					value = "Number of comments: " + Conversions.ToString(array28[(int)num22]);
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					long num63 = array28[(int)num22];
					for (long num59 = 1L; num59 <= num63; num59++)
					{
						value = array27[(int)num59, (int)num22];
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
					}
					SetStatusStrip("Read Comment DBs Count \"" + Conversions.ToString(num22) + "\"", bPerformStep: true);
				}
				num2 = 107L;
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				SetProgressBarMax((int)Math.Round(Conversion.Val(arrstr_QV[0])));
				SetStatusStrip("Generate cross-reference");
				num2 = 120L;
				value = " ";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_2";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				value = "TITLE = Datablock Reference Data";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				value = "Number of Data: " + Conversions.ToString(Conversion.Val(arrstr_QV[0]));
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				long num64 = (long)Math.Round(Conversion.Val(arrstr_QV[0]));
				for (long num22 = 1L; num22 <= num64; num22++)
				{
					value = arrstr_QV[(int)num22];
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					SetStatusStrip("Generate cross-reference Count \"" + Conversions.ToString(num22) + "\"", bPerformStep: true);
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				InfoZielDatei.WriteLine(value);
				num2 = 33121L;
				SetProgressBarMax((int)Conversions.ToLong(arrstrFBInfoZ[129, 0]));
				long num65 = 0L;
				long[] array43 = default;
				int num97 = default;
				int num103;
				int i = default;
				long num90;
				if (Conversions.ToLong(arrstrFBInfoZ[129, 0]) > 0)
				{
					long num66 = Conversions.ToLong(arrstrFBInfoZ[129, 0]);
					for (num4 = 1L; num4 <= num66; num4++)
					{
						SetStatusStrip("Write Cross reference for PopUp count \"" + Conversions.ToString(num4) + "\"", bPerformStep: true);
						num2 = 33121222L;
						flag6 = false;
						string text6 = arrstrFBInfoZ[129, (int)num4];
						long num67 = num65;
						for (long num22 = 1L; num22 <= num67; num22++)
						{
							if (Operators.CompareString(arrstrFBInfoZ[129, (int)num4], arrstrFBInfoZ[131, (int)num22], TextCompare: false) == 0)
							{
								flag6 = true;
								break;
							}
						}
						if (!flag6)
						{
							num65++;
							num9 = Information.UBound(arrstrFBInfo, 2);
							if (Information.UBound(arrstrFBInfo, 2) <= num65)
							{
								arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
								arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
								arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
								arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
								arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
							}
							arrstrFBInfoZ[131, (int)num65] = arrstrFBInfoZ[129, (int)num4];
							arrstrFBInfoZ[138, (int)num65] = arrstrFBInfoZ[135, (int)num4];
							arrstrFBInfoZ[139, (int)num65] = arrstrFBInfoZ[136, (int)num4];
						}
					}
					long num68 = num65;
					arrstrFBInfoZ[131, 0] = Conversions.ToString(num65);
					num2 = 33122L;
					long num69 = 1L;
					SetStatusStrip("Build cross reference STL-Code ...");
					long num70 = num68;
					for (num4 = 1L; num4 <= num70; num4++)
					{
						num2 = 1000000 + num4;
						long num71 = num69;
						num69++;
						num9 = Information.UBound(arrstrFBInfo, 2);
						num2 = 1100000 + num4;
						if ((Information.UBound(arrstrFBInfo, 2) <= num69 + 20) | (Information.UBound(arrlngFBInfo, 2) <= num69 + 20))
						{
							arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
						}
						num2 = 1200000 + num4;
						long num72 = Conversions.ToLong(arrstrFBInfoZ[129, 0]);
						for (long num22 = 1L; num22 <= num72; num22++)
						{
							num2 = 1300000 + num4;
							if (Operators.CompareString(arrstrFBInfoZ[129, (int)num22], arrstrFBInfoZ[131, (int)num4], TextCompare: false) != 0)
							{
								continue;
							}
							num2 = 1400000 + num4;
							long num73 = arrlngFBInfoZ[129, (int)num22] + 1;
							long num74 = Conversions.ToLong(arrstrFBInfoZ[130, (int)arrlngFBInfoZ[129, (int)num22]]);
							for (long num44 = num73; num44 <= num74; num44++)
							{
								num2 = 1500000 + num4;
								num9 = Information.UBound(arrstrFBInfo, 2);
								num2 = 1510000 + num4;
								if ((Information.UBound(arrstrFBInfo, 2) <= num44 + 20) | (Information.UBound(arrlngFBInfo, 2) <= num44 + 20))
								{
									arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
								}
								num2 = 1600000 + num4;
								arrstrFBInfoZ[132, (int)num69] = arrstrFBInfoZ[130, (int)num44];
								num69++;
								num9 = Information.UBound(arrstrFBInfo, 2);
								num2 = 1700000 + num4;
								if ((Information.UBound(arrstrFBInfo, 2) <= num69 + 20) | (Information.UBound(arrlngFBInfo, 2) <= num69 + 20))
								{
									arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
								}
							}
						}
						num2 = 1800000 + num4;
						arrstrFBInfoZ[132, (int)num71] = Conversions.ToString(Conversions.ToDouble(Conversions.ToString(num69)) - 1.0);
						arrstrFBInfoZ[132, 0] = Conversions.ToString(num69);
						arrlngFBInfoZ[131, (int)num4] = num71;
					}
					num2 = 33123L;
					long num75 = 1L;
					SetProgressBarMax((int)num68);
					long num76 = num68;
					long num84 = default;
					for (num4 = 1L; num4 <= num76; num4++)
					{
						string text25 = arrstrFBInfoZ[131, (int)num4];
						SetStatusStrip("Build cross reference in cross reference count \"" + Conversions.ToString(num4) + "\" " + text25, bPerformStep: true);
						array43 = new long[10001];
						long num77 = 0L;
						long num78 = 0L;
						long num79 = 0L;
						if (((((num78 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)num4]]) - arrlngFBInfoZ[131, (int)num4]) < lngNoOfMaxSTLLinesPerCrossReference) ? 1u : 0u) | 1u) != 0)
						{
							long num80 = arrlngFBInfoZ[131, (int)num4] + 1;
							long num81 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)num4]]);
							for (long num22 = num80; num22 <= num81; num22++)
							{
								value = arrstrFBInfoZ[132, (int)num22];
								if (Strings.Len(value) <= 20)
								{
									continue;
								}
								long num82 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
								for (long num44 = 1L; num44 <= num82; num44++)
								{
									string text6 = arrstrFBInfoZ[131, (int)num44];
									if (!((Strings.InStr(value, arrstrFBInfoZ[131, (int)num44]) > 0) & (Strings.InStr(value, text25) == 0)) || !((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
									{
										continue;
									}
									flag6 = false;
									long num83 = num77;
									for (long num41 = 1L; num41 <= num83; num41++)
									{
										if (array43[(int)num41] == num44)
										{
											flag6 = true;
											break;
										}
									}
									if (!flag6)
									{
										num77++;
										num9 = Information.UBound(array43);
										if (Information.UBound(array43) <= num77)
										{
											array43 = (long[])Utils.CopyArray(array43, new long[(int)(num9 + 10000) + 1]);
										}
										array43[(int)num77] = num44;
										num78 += num84;
										if ((((num78 > lngNoOfMaxSTLLinesPerCrossReference) ? 1u : 0u) | 1u) != 0)
										{
											num79 = num77;
										}
									}
								}
							}
							num78 = num78;
							bool flag15;
							do
							{
								flag15 = false;
								long num85 = num77;
								for (num42 = 1L; num42 <= num85; num42++)
								{
									num2 = 31210000 + num42;
									long num86 = arrlngFBInfoZ[131, (int)array43[(int)num42]] + 1;
									long num87 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array43[(int)num42]]]);
									for (long num22 = num86; num22 <= num87; num22++)
									{
										num84 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array43[(int)num42]]]) - arrlngFBInfoZ[131, (int)array43[(int)num42]] + 1;
										value = arrstrFBInfoZ[132, (int)num22];
										if (Strings.Len(value) <= 20)
										{
											continue;
										}
										long num88 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
										for (long num44 = 1L; num44 <= num88; num44++)
										{
											if (!((Strings.InStr(value, arrstrFBInfoZ[131, (int)num44]) > 0) & (Strings.InStr(value, text25) == 0)) || !((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
											{
												continue;
											}
											flag6 = false;
											long num89 = num77;
											for (long num41 = 1L; num41 <= num89; num41++)
											{
												if (array43[(int)num41] == num44)
												{
													flag6 = true;
													break;
												}
											}
											if (!flag6)
											{
												num77++;
												num90 = Information.UBound(array43);
												if (Information.UBound(array43) < num77)
												{
													array43 = (long[])Utils.CopyArray(array43, new long[(int)(num90 + 10000) + 1]);
												}
												array43[(int)num77] = num44;
												flag15 = true;
												num78 += num84;
												if ((((num78 > lngNoOfMaxSTLLinesPerCrossReference) ? 1u : 0u) | 1u) != 0)
												{
													num79 = num77;
												}
											}
										}
									}
								}
							}
							while (flag15);
						}
						long num91 = num75;
						arrlngFBInfoZ[134, (int)num4] = num75;
						num75++;
						num78 = num78;
						num9 = Information.UBound(arrstrFBInfo, 2);
						if (Information.UBound(arrstrFBInfo, 2) <= num75)
						{
							arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
							arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
							arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
							arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
							arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
						}
						long num92 = ((num79 <= 0) ? num77 : num77);
						for (long num22 = num92; num22 >= 1; num22 += -1)
						{
							num2 = 41210000 + num22;
							num90 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array43[(int)num22]]]) - arrlngFBInfoZ[131, (int)array43[(int)num22]];
							long num93 = arrlngFBInfoZ[131, (int)array43[(int)num22]] + 1;
							long num94 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array43[(int)num22]]]);
							for (long num44 = num93; num44 <= num94; num44++)
							{
								num9 = Information.UBound(arrstrFBInfo, 2);
								if (Information.UBound(arrstrFBInfo, 2) <= num75)
								{
									arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
								}
								arrstrFBInfoZ[134, (int)num75] = arrstrFBInfoZ[132, (int)num44];
								num75++;
								num78++;
								num9 = Information.UBound(arrstrFBInfo, 2);
								if (Information.UBound(arrstrFBInfo, 2) <= num75)
								{
									arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
									arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
									arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
								}
							}
							num2 = 41220000 + num22;
							arrstrFBInfoZ[134, (int)num75] = "      NOP   0; ";
							num75++;
							num9 = Information.UBound(arrstrFBInfo, 2);
							if (Information.UBound(arrstrFBInfo, 2) <= num75)
							{
								arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
								arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
								arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
								arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
								arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
							}
						}
						long num95 = arrlngFBInfoZ[131, (int)num4] + 1;
						long num96 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)num4]]);
						for (long num44 = num95; num44 <= num96; num44++)
						{
							arrstrFBInfoZ[134, (int)num75] = arrstrFBInfoZ[132, (int)num44];
							num75++;
							num9 = Information.UBound(arrstrFBInfo, 2);
							if (Information.UBound(arrstrFBInfo, 2) <= num75)
							{
								arrstrFB = (string[,])Utils.CopyArray(arrstrFB, new string[num6 + 1, (int)(num9 + 20000) + 1]);
								arrstrFBInfo = (string[,])Utils.CopyArray(arrstrFBInfo, new string[num5 + 1, (int)(num9 + 20000) + 1]);
								arrstrFBInfoZ = (string[,])Utils.CopyArray(arrstrFBInfoZ, new string[num8 + 1, (int)(num9 + 20000) + 1]);
								arrlngFBInfo = (long[,])Utils.CopyArray(arrlngFBInfo, new long[num5 + 1, (int)(num9 + 20000) + 1]);
								arrlngFBInfoZ = (long[,])Utils.CopyArray(arrlngFBInfoZ, new long[num8 + 1, (int)(num9 + 20000) + 1]);
							}
						}
						arrstrFBInfoZ[134, (int)num91] = Conversions.ToString(num75 - 1);
					}
					arrstrFBInfoZ[134, 0] = Conversions.ToString(num75);
					num97 = 0;
					long num98 = Conversions.ToInteger(arrstr_QV[0]);
					for (num4 = 1L; num4 <= num98; num4++)
					{
						num2 = 33121888L;
						if (Strings.InStr(arrstr_QV[(int)num4], ";SK;") <= 0)
						{
							continue;
						}
						num2 = 33121881L;
						num97++;
						num90 = Information.UBound(arrstrSKInfo, 2);
						if ((Information.UBound(arrstrSKInfo, 2) <= num97) | (Information.UBound(arrstrSKInfoZ, 2) <= num97) | (Information.UBound(arrlngSKInfo, 2) <= num97) | (Information.UBound(arrlngSKInfoZ, 2) <= num97))
						{
							arrstrSKInfo = (string[,])Utils.CopyArray(arrstrSKInfo, new string[num5 + 1, (int)(num90 + 1000) + 1]);
							arrstrSKInfoZ = (string[,])Utils.CopyArray(arrstrSKInfoZ, new string[num8 + 1, (int)(num90 + 1000) + 1]);
							arrlngSKInfo = (long[,])Utils.CopyArray(arrlngSKInfo, new long[num5 + 400 + 1, (int)(num90 + 1000) + 1]);
							arrlngSKInfoZ = (long[,])Utils.CopyArray(arrlngSKInfoZ, new long[num8 + 400 + 1, (int)(num90 + 1000) + 1]);
						}
						string text6 = "";
						num9 = 0L;
						string text26 = "";
						string text27 = "";
						string text28 = "";
						string text29 = "";
						string text30 = "";
						bool flag16 = false;
						long num99 = Strings.Len(arrstr_QV[(int)num4]);
						for (long num22 = 1L; num22 <= num99; num22++)
						{
							text6 = Strings.Mid(arrstr_QV[(int)num4], (int)num22, 1);
							long num100 = num9;
							if (unchecked((ulong)num100) > 4uL)
							{
								continue;
							}
							switch (unchecked((int)num100))
							{
							case 0:
								if (Operators.CompareString(text6, ";", TextCompare: false) != 0)
								{
									text26 += text6;
								}
								else
								{
									num9++;
								}
								break;
							case 1:
								if (Operators.CompareString(text6, ";", TextCompare: false) != 0)
								{
									string left5 = text6;
									if (Operators.CompareString(left5, "0", TextCompare: false) < 0 || Operators.CompareString(left5, "9", TextCompare: false) > 0)
									{
										flag16 = true;
									}
									text27 += text6;
								}
								else
								{
									num9++;
								}
								break;
							case 2:
								if (Operators.CompareString(text6, ";", TextCompare: false) != 0)
								{
									text28 += text6;
								}
								else
								{
									num9++;
								}
								break;
							case 3:
								if (Operators.CompareString(text6, ";", TextCompare: false) != 0)
								{
									text29 += text6;
								}
								else
								{
									num9++;
								}
								break;
							case 4:
								if (Operators.CompareString(text6, ";", TextCompare: false) != 0)
								{
									string left4 = text6;
									if (Operators.CompareString(left4, "0", TextCompare: false) < 0 || Operators.CompareString(left4, "9", TextCompare: false) > 0)
									{
										flag16 = true;
									}
									text30 += text6;
								}
								else
								{
									num9++;
								}
								break;
							}
						}
						arrlngSKInfoZ[129, 0] = num97;
						arrstrSKInfoZ[129, 0] = Conversions.ToString(num97);
						arrstrSKInfoZ[129, num97] = text26;
						arrstrSKInfoZ[137, num97] = text27;
						if (!flag16)
						{
							arrlngSKInfoZ[137, num97] = Conversions.ToLong(text27);
						}
						arrstrSKInfoZ[138, num97] = text29;
						arrstrSKInfoZ[139, num97] = text30;
						if (!flag16)
						{
							arrlngSKInfoZ[139, num97] = Conversions.ToLong(text30);
						}
					}
					long num101 = num68 + num97 + 10;
					long num102 = num14 * num15;
					if (num101 >= num102)
					{
						num14 = (long)Math.Round((double)num101 / (double)num15 + 1.0);
					}
					num103 = ((unchecked(num68 % num14) != 0L) ? ((int)(unchecked(num68 / num14) + 1)) : ((int)Math.Round((double)num68 / (double)num14)));
					num65 = 1L;
					string text31 = default;
					if (Operators.CompareString(text31, "1130", TextCompare: false) == 0)
					{
						text31 = text31;
					}
					int num104 = num103;
					for (i = 1; i <= num104; i++)
					{
						text31 = Conversions.ToString(num13 + i - 1);
						if ((double)array18[0, 801] < Conversions.ToDouble(text31) - 1000.0)
						{
							array18[0, 801] = (long)Math.Round(Conversions.ToDouble(text31) - 1000.0);
						}
						long num105 = 0L;
						value = "FUNCTION_BLOCK FB " + text31;
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "TITLE = Cross reference " + Conversions.ToString(i);
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "//Title_english Cross reference " + Conversions.ToString(i);
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "//Mapping_OP-Mode 0";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						text2 = Conversions.ToString(DateAndTime.Now);
						InfoZielDatei.WriteLine(value);
						value = "{ S7_language := '9(1) Englisch (USA)  " + text2 + "' }";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "VAR";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "  message : UDT 998; ";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "END_VAR";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "BEGIN";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						int num106 = 0;
						long num107 = num65;
						long num108 = num65 + num14 - 1;
						for (num4 = num107; num4 <= num108; num4++)
						{
							num105++;
							num106++;
							if (array18[0, 803] < num106)
							{
								array18[0, 803] = num106;
							}
							num9 = (long)Math.Round(Conversion.Val(text31) - 1000.0);
							if ((num9 >= 1) & (num9 <= 400))
							{
								array18[0, (int)num9] = num106;
							}
							bool flag17 = false;
							int num109 = 0;
							arrlngFBInfoZ[133, 0]++;
							arrstrFBInfoZ[133, (int)arrlngFBInfoZ[133, 0]] = arrstrFBInfoZ[131, (int)num65] + ";" + text31 + ";MK;" + Conversions.ToString(num105) + ";0";
							value = "NETWORK";
							AwlZielDatei.WriteLine(value);
							if (flag)
							{
								AddListboxDetail(value, Clear: false);
							}
							InfoZielDatei.WriteLine(value);
							value = "TITLE =" + arrstrFBInfoZ[138, (int)num4];
							AwlZielDatei.WriteLine(value);
							if ((Strings.Len(arrstrFBInfoZ[139, (int)num4]) > 2) & (Operators.CompareString(arrstrFBInfoZ[139, (int)num4], "", TextCompare: false) != 0))
							{
								value = arrstrFBInfoZ[139, (int)num4];
								AwlZielDatei.WriteLine(value);
							}
							if (flag)
							{
								AddListboxDetail(value, Clear: false);
							}
							InfoZielDatei.WriteLine(value);
							long num110 = arrlngFBInfoZ[134, (int)num4] + 1;
							long num111 = Conversions.ToLong(arrstrFBInfoZ[134, (int)arrlngFBInfoZ[134, (int)num4]]);
							for (long num44 = num110; num44 <= num111; num44++)
							{
								if ((Strings.Len(arrstrFBInfoZ[134, (int)num44]) < 2) & (Operators.CompareString(arrstrFBInfoZ[134, (int)num44], "", TextCompare: false) == 0))
								{
									value = value;
								}
								if (Operators.CompareString(arrstrFBInfoZ[134, (int)num44], "            ", TextCompare: false) == 0)
								{
									value = value;
								}
								string text6 = Strings.Replace(arrstrFBInfoZ[134, (int)num44], " ", "");
								if (!((Strings.Len(arrstrFBInfoZ[134, (int)num44]) > 2) & (Operators.CompareString(arrstrFBInfoZ[134, (int)num44], "", TextCompare: false) != 0) & (Operators.CompareString(text6, "", TextCompare: false) != 0)))
								{
									continue;
								}
								value = value;
								num109++;
								value = arrstrFBInfoZ[134, (int)num44];
								AwlZielDatei.WriteLine(value);
								if (flag)
								{
									AddListboxDetail(value, Clear: false);
								}
								InfoZielDatei.WriteLine(value);
								if (Strings.Len(value) <= 17)
								{
									continue;
								}
								if (Operators.CompareString(Strings.Left(value, 12), "      =     ", TextCompare: false) == 0)
								{
									string text32 = "";
									long num112 = Strings.Len(value);
									for (num42 = 13L; num42 <= num112 && Operators.CompareString(Strings.Mid(value, (int)num42, 1), ";", TextCompare: false) != 0; num42++)
									{
										text32 += Strings.Mid(value, (int)num42, 1);
									}
									text32 = Strings.Replace(text32, " ", "");
									num18++;
									if (Information.UBound(array15) < num18)
									{
										array15 = (string[])Utils.CopyArray(array15, new string[Information.UBound(array15) + 1000 + 1]);
										array16 = (string[])Utils.CopyArray(array16, new string[Information.UBound(array15) + 1000 + 1]);
										array17 = (string[])Utils.CopyArray(array17, new string[Information.UBound(array15) + 1000 + 1]);
									}
									array15[0] = Conversions.ToString(num18);
									int num113 = (int)Math.Round(Conversion.Val(text31) - 1000.0);
									if (Information.UBound(array18, 2) < num106)
									{
										array18 = (long[,])Utils.CopyArray(array18, new long[num17 + 1, Information.UBound(array18, 2) + 500 + 1]);
									}
									if (!flag17)
									{
										flag17 = true;
										array18[num113, num106] = num18;
									}
									array18[num113 + 400, num106] = num18;
									array15[num18] = text32;
									array16[num18] = Conversions.ToString(num109);
									array17[num18] = "=";
								}
								if (Operators.CompareString(Strings.Left(value, 12), "      S     ", TextCompare: false) == 0)
								{
									string text32 = "";
									long num114 = Strings.Len(value);
									for (num42 = 13L; num42 <= num114 && Operators.CompareString(Strings.Mid(value, (int)num42, 1), ";", TextCompare: false) != 0; num42++)
									{
										text32 += Strings.Mid(value, (int)num42, 1);
									}
									text32 = Strings.Replace(text32, " ", "");
									num18++;
									if (Information.UBound(array15) < num18)
									{
										array15 = (string[])Utils.CopyArray(array15, new string[Information.UBound(array15) + 1000 + 1]);
										array16 = (string[])Utils.CopyArray(array16, new string[Information.UBound(array15) + 1000 + 1]);
										array17 = (string[])Utils.CopyArray(array17, new string[Information.UBound(array15) + 1000 + 1]);
									}
									array15[0] = Conversions.ToString(num18);
									int num113 = (int)Math.Round(Conversion.Val(text31) - 1000.0);
									if (Information.UBound(array18, 2) < num106)
									{
										array18 = (long[,])Utils.CopyArray(array18, new long[num17 + 1, Information.UBound(array18, 2) + 500 + 1]);
									}
									if (!flag17)
									{
										flag17 = true;
										array18[num113, num106] = num18;
									}
									array18[num113 + 400, num106] = num18;
									array15[num18] = text32;
									array16[num18] = Conversions.ToString(num109);
									array17[num18] = "S";
								}
								if (Operators.CompareString(Strings.Left(value, 12), "      R     ", TextCompare: false) == 0)
								{
									string text32 = "";
									long num115 = Strings.Len(value);
									for (num42 = 13L; num42 <= num115 && Operators.CompareString(Strings.Mid(value, (int)num42, 1), ";", TextCompare: false) != 0; num42++)
									{
										text32 += Strings.Mid(value, (int)num42, 1);
									}
									text32 = Strings.Replace(text32, " ", "");
									num18++;
									if (Information.UBound(array15) < num18)
									{
										array15 = (string[])Utils.CopyArray(array15, new string[Information.UBound(array15) + 1000 + 1]);
										array16 = (string[])Utils.CopyArray(array16, new string[Information.UBound(array15) + 1000 + 1]);
										array17 = (string[])Utils.CopyArray(array17, new string[Information.UBound(array15) + 1000 + 1]);
									}
									array15[0] = Conversions.ToString(num18);
									int num113 = (int)Math.Round(Conversion.Val(text31) - 1000.0);
									if (Information.UBound(array18, 2) < num106)
									{
										array18 = (long[,])Utils.CopyArray(array18, new long[num17 + 1, Information.UBound(array18, 2) + 500 + 1]);
									}
									if (!flag17)
									{
										flag17 = true;
										array18[num113, num106] = num18;
									}
									array18[num113 + 400, num106] = num18;
									array15[num18] = text32;
									array16[num18] = Conversions.ToString(num109);
									array17[num18] = "R";
								}
							}
							num65++;
							if (num65 > num68)
							{
								break;
							}
						}
						value = "END_FUNCTION_BLOCK";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
					}
				}
				num2 = 33121777L;
				num2 = 33121999L;
				int num116 = num13 + i - 1;
				num103 = ((unchecked(num97 % num14) != 0L) ? ((int)(unchecked(num97 / num14) + 1)) : ((int)Math.Round((double)num97 / (double)num14)));
				num65 = 1L;
				int num117 = num103;
				for (i = 1; i <= num117; i++)
				{
					string text31 = Conversions.ToString(num116 + i);
					long num105 = 0L;
					value = "FUNCTION_BLOCK FB " + text31;
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "TITLE = Cross reference " + Conversions.ToString(i);
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "//Title_english Cross reference " + Conversions.ToString(i);
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "//Mapping_OP-Mode 0";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					text2 = Conversions.ToString(DateAndTime.Now);
					InfoZielDatei.WriteLine(value);
					value = "{ S7_language := '9(1) Englisch (USA)  " + text2 + "' }";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "VAR";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "  message : UDT 998; ";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "END_VAR";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					value = "BEGIN";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
					long num118 = num65;
					long num119 = num65 + num14 - 1;
					for (num4 = num118; num4 <= num119; num4++)
					{
						num105++;
						arrlngFBInfoZ[133, 0]++;
						arrstrFBInfoZ[133, (int)arrlngFBInfoZ[133, 0]] = arrstrSKInfoZ[129, (int)num65] + ";" + text31 + ";MK;" + Conversions.ToString(num105) + ";0";
						int num120 = (int)(arrlngSKInfoZ[137, (int)num65] - 1000);
						int num121 = (int)(arrlngSKInfoZ[137, (int)num65] - 600);
						int num122 = (int)arrlngSKInfoZ[139, (int)num65];
						value = "NETWORK";
						AwlZielDatei.WriteLine(value);
						if (flag)
						{
							AddListboxDetail(value, Clear: false);
						}
						InfoZielDatei.WriteLine(value);
						value = "TITLE =" + arrstrFBInfo[num120, (int)(arrlngSKInfo[num121, num122] + 1)];
						AwlZielDatei.WriteLine(value);
						value = arrstrFBInfo[num120, (int)(arrlngSKInfo[num121, num122] + 2)];
						AwlZielDatei.WriteLine(value);
						if (arrlngSKInfo[num121, 0] > 0)
						{
							long num123 = arrlngSKInfo[num121, 0] + 3;
							long num124 = Conversions.ToLong(arrstrFBInfo[num120, (int)arrlngSKInfo[num121, 0]]);
							for (long num44 = num123; num44 <= num124; num44++)
							{
								value = arrstrFBInfo[num120, (int)num44];
								AwlZielDatei.WriteLine(value);
								if (flag)
								{
									AddListboxDetail(value, Clear: false);
								}
								InfoZielDatei.WriteLine(value);
							}
						}
						long num125 = arrlngSKInfo[num121, num122] + 3;
						long num126 = Conversions.ToLong(arrstrFBInfo[num120, (int)arrlngSKInfo[num121, num122]]);
						for (long num44 = num125; num44 <= num126; num44++)
						{
							value = arrstrFBInfo[num120, (int)num44];
							AwlZielDatei.WriteLine(value);
							if (flag)
							{
								AddListboxDetail(value, Clear: false);
							}
							InfoZielDatei.WriteLine(value);
						}
						num65++;
						if (num65 > num97)
						{
							break;
						}
					}
					value = "END_FUNCTION_BLOCK";
					AwlZielDatei.WriteLine(value);
					if (flag)
					{
						AddListboxDetail(value, Clear: false);
					}
					InfoZielDatei.WriteLine(value);
				}
				num2 = 122L;
				SetProgressBarMax(255);
				num4 = 1L;
				long num150 = default;
				string text35 = default;
				bool flag25 = default;
				do
				{
					num2 = 122000 + num4;
					SetStatusStrip("Generate s7l-file with Cross reference FB" + Conversions.ToString(1000 + num4), bPerformStep: true);
					bool flag18 = false;
					bool flag19 = false;
					string left6 = "";
					bool flag20 = false;
					long[,] array44 = new long[5, 1001];
					long[] array45 = new long[1001];
					string[] array46 = new string[1001];
					string[,] array47 = new string[1001, 1001];
					int num127 = 0;
					_ = new long[1001];
					string[] array48 = new string[257];
					string[] array49 = new string[101];
					string[] array50 = new string[10001];
					array44 = new long[5, 2001];
					array45 = new long[201];
					array46 = new string[201];
					_ = new long[201];
					array48 = new string[257];
					int num128 = 0;
					int num129 = -1;
					int num130 = 0;
					int num131 = 0;
					int num132 = 0;
					int num133 = -1;
					bool flag21 = false;
					bool flag22 = false;
					bool flag23 = false;
					int num134 = -1;
					int num135 = -2;
					long num136 = 0L;
					string text33 = arg_arrstr_KeyWords[11];
					flag20 = false;
					if (num4 == 5)
					{
						num4 = num4;
					}
					long num137 = arrlngFBInfo[(int)num4, 0];
					for (long num22 = 1L; num22 <= num137; num22++)
					{
						num2 = 501230000 + num22;
						Information.UBound(arrstrFB);
						Information.UBound(arrstrFB, 2);
						num2 = 511230000 + num22;
						value = arrstrFB[(int)num4, (int)num22];
						num2 = 521230000 + num22;
						if (Operators.CompareString(Strings.Left(value, 2), "//", TextCompare: false) == 0)
						{
							continue;
						}
						if (Operators.CompareString(value, "VAR", TextCompare: false) == 0)
						{
							flag19 = true;
						}
						if (Operators.CompareString(value, "END_VAR", TextCompare: false) == 0)
						{
							flag19 = false;
						}
						num2 = 523230000 + num22;
						if (flag19)
						{
							if (Strings.InStr(value, " : UDT 998; ") > 0)
							{
								left6 = "MK";
							}
							if (Strings.InStr(value, " : UDT 999; ") > 0)
							{
								left6 = "SK";
								text33 = arg_arrstr_KeyWords[11];
								text33 = "";
								string value2 = Conversions.ToString(Value: false);
								Conversions.ToString(Value: false);
								long num138 = Strings.Len(value);
								for (long num44 = 1L; num44 <= num138; num44++)
								{
									if (Operators.CompareString(Strings.Mid(value, (int)num44, 1), " ", TextCompare: false) != 0)
									{
										value2 = Conversions.ToString(Value: true);
									}
									if (num44 >= Strings.Len(value) - 1 || ((Operators.CompareString(Strings.Mid(value, (int)num44, 1), " ", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(value, (int)(num44 + 1), 1), ":", TextCompare: false) == 0)))
									{
										break;
									}
									if (Conversions.ToBoolean(value2))
									{
										text33 += Strings.Mid(value, (int)num44, 1);
									}
								}
							}
						}
						num2 = 41230000 + num22;
						if (Operators.CompareString(left6, "SK", TextCompare: false) == 0)
						{
							string text34 = "";
							if (Strings.Len(value) > 16)
							{
								text34 = Strings.Mid(value, 13, Strings.Len(value) - 14);
							}
							if (Operators.CompareString(text34, "", TextCompare: false) != 0)
							{
								long num139 = arrlngSKInfoZ[129, 0];
								for (num42 = 1L; num42 <= num139; num42++)
								{
									string left7 = Strings.Replace(text34, " ", "");
									string right2 = Strings.Replace(arrstrSKInfoZ[129, (int)num42], " ", "");
									if (Operators.CompareString(left7, right2, TextCompare: false) != 0)
									{
										continue;
									}
									bool flag24 = false;
									long num140 = num131;
									for (long num59 = 1L; num59 <= num140; num59++)
									{
										left7 = Strings.Replace(text34, " ", "");
										right2 = Strings.Replace(array49[(int)num59], " ", "");
										if (Operators.CompareString(left7, right2, TextCompare: false) == 0)
										{
											flag24 = true;
											break;
										}
									}
									if (!flag24)
									{
										num131++;
										if (Information.UBound(array49) <= num131)
										{
											array49 = (string[])Utils.CopyArray(array49, new string[num131 + 100 + 1]);
										}
										array49[num131] = text34;
									}
								}
							}
						}
						if (Operators.CompareString(left6, "MK", TextCompare: false) == 0)
						{
							num2 = 11230000 + num22;
							if (Operators.CompareString(value, "NETWORK", TextCompare: false) == 0)
							{
								flag18 = true;
								num90 = Information.UBound(array44, 2);
								if (Information.UBound(array44, 2) <= num130)
								{
									array44 = (long[,])Utils.CopyArray(array44, new long[5, (int)(num90 + 1000) + 1]);
								}
								array44[2, num128] = num130;
								num129 = num128;
								num128++;
								num127 = 0;
								num90 = Information.UBound(array44, 2);
								if (Information.UBound(array44, 2) <= num128)
								{
									array44 = (long[,])Utils.CopyArray(array44, new long[5, (int)(num90 + 1000) + 1]);
								}
							}
							else if ((flag18 & (num129 != num128)) && Operators.CompareString(Strings.Left(value, 5), "TITLE", TextCompare: false) != 0)
							{
								num129 = num128;
								array44[0, num128] = num22;
							}
							if (Operators.CompareString(value, "END_FUNCTION_BLOCK", TextCompare: false) == 0)
							{
								array44[2, num128] = num130;
								array44[0, 0] = num128;
								array43 = new long[10001];
								long num77 = 0L;
								long num141 = num128;
								for (long num44 = 1L; num44 <= num141; num44++)
								{
									long[] array51 = new long[10001];
									long num142 = 0L;
									if (array44[1, (int)num44] > 0)
									{
										long num143 = array44[1, (int)num44];
										long num144 = array44[2, (int)num44];
										for (long num41 = num143; num41 <= num144; num41++)
										{
											int num145 = (int)array45[(int)num41];
											string text6 = array46[(int)num41];
											long num146 = arrlngFBInfoZ[131, num145] + 1;
											long num147 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, num145]]);
											for (num42 = num146; num42 <= num147; num42++)
											{
												value = arrstrFBInfoZ[132, (int)num42];
												if (Strings.Len(value) <= 20)
												{
													continue;
												}
												long num148 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
												for (long num59 = 1L; num59 <= num148; num59++)
												{
													if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num59]) <= 0)
													{
														continue;
													}
													flag6 = false;
													long num149 = (long)Math.Round(Conversion.Val(array47[(int)num44, 0]));
													for (num150 = 1L; num150 <= num149; num150++)
													{
														if (Operators.CompareString(arrstrFBInfoZ[131, (int)num59], array47[(int)num44, (int)num150], TextCompare: false) == 0)
														{
															flag6 = true;
															break;
														}
													}
													if (!((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
													{
														continue;
													}
													long num151 = array44[1, (int)num44];
													long num152 = array44[2, (int)num44];
													for (long num153 = num151; num153 <= num152; num153++)
													{
														text6 = "";
														num9 = Strings.InStr(value, ";");
														if (num9 > 13)
														{
															text6 = Strings.Mid(value, 13, (int)(num9 - 13));
														}
														if (Operators.CompareString(array46[(int)num153], text6, TextCompare: false) == 0)
														{
															flag6 = true;
															break;
														}
													}
													if (!flag6)
													{
														long num154 = num142;
														for (long num153 = 1L; num153 <= num154; num153++)
														{
															if (array51[(int)num153] == num59)
															{
																flag6 = true;
																break;
															}
														}
													}
													if (!flag6)
													{
														long num155 = num142;
														for (long num153 = 1L; num153 <= num155; num153++)
														{
															num9 = Information.UBound(array51);
															if (Information.UBound(array51) <= num153)
															{
																array51 = (long[])Utils.CopyArray(array51, new long[(int)(num9 + 1000) + 1]);
															}
															if (array51[(int)num153] == num59)
															{
																flag6 = true;
																break;
															}
														}
													}
													if (!flag6)
													{
														num142++;
														num9 = Information.UBound(array51);
														if (Information.UBound(array51) <= num142)
														{
															array51 = (long[])Utils.CopyArray(array51, new long[(int)(num9 + 1000) + 1]);
														}
														array51[(int)num142] = num59;
													}
												}
											}
											bool flag15;
											do
											{
												flag15 = false;
												long num156 = num142;
												for (num42 = 1L; num42 <= num156; num42++)
												{
													long num157 = arrlngFBInfoZ[131, (int)array51[(int)num42]] + 1;
													long num158 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array51[(int)num42]]]);
													for (long num59 = num157; num59 <= num158; num59++)
													{
														value = arrstrFBInfoZ[132, (int)num59];
														if (Strings.Len(value) <= 20)
														{
															continue;
														}
														long num159 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
														for (long num153 = 1L; num153 <= num159; num153++)
														{
															if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num153]) <= 0)
															{
																continue;
															}
															flag6 = false;
															long num160 = (long)Math.Round(Conversion.Val(array47[(int)num44, 0]));
															for (num150 = 1L; num150 <= num160; num150++)
															{
																if (Operators.CompareString(arrstrFBInfoZ[131, (int)num59], array47[(int)num44, (int)num150], TextCompare: false) == 0)
																{
																	flag6 = true;
																	break;
																}
															}
															if (!((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
															{
																continue;
															}
															long num161 = array44[1, (int)num44];
															long num162 = array44[2, (int)num44];
															for (long num163 = num161; num163 <= num162; num163++)
															{
																text6 = "";
																num9 = Strings.InStr(value, ";");
																if (num9 > 13)
																{
																	text6 = Strings.Mid(value, 13, (int)(num9 - 13));
																}
																if (Operators.CompareString(array46[(int)num163], text6, TextCompare: false) == 0)
																{
																	flag6 = true;
																	break;
																}
															}
															if (!flag6)
															{
																long num164 = num142;
																for (long num163 = 1L; num163 <= num164; num163++)
																{
																	num9 = Information.UBound(array51);
																	if (Information.UBound(array51) <= num163)
																	{
																		array51 = (long[])Utils.CopyArray(array51, new long[(int)(num9 + 1000) + 1]);
																	}
																	if (array51[(int)num163] == num153)
																	{
																		flag6 = true;
																		break;
																	}
																}
															}
															if (!flag6)
															{
																num142++;
																num9 = Information.UBound(array51);
																if (Information.UBound(array51) <= num142)
																{
																	array51 = (long[])Utils.CopyArray(array51, new long[(int)(num9 + 1000) + 1]);
																}
																array51[(int)num142] = num153;
																flag15 = true;
															}
														}
													}
												}
											}
											while (flag15);
										}
									}
									if (array44[1, (int)num44] <= 0)
									{
										continue;
									}
									array44[3, (int)num44] = num77 + 1;
									for (long num153 = num142; num153 >= 1; num153 += -1)
									{
										num77++;
										num9 = Information.UBound(array43);
										if (Information.UBound(array43) <= num77)
										{
											array43 = (long[])Utils.CopyArray(array43, new long[(int)(num9 + 10000) + 1]);
										}
										array43[(int)num77] = array51[(int)num153];
									}
									long num165 = array44[1, (int)num44];
									long num166 = array44[2, (int)num44];
									for (long num163 = num165; num163 <= num166; num163++)
									{
										num77++;
										num9 = Information.UBound(array43);
										if (Information.UBound(array43) <= num77)
										{
											array43 = (long[])Utils.CopyArray(array43, new long[(int)(num9 + 10000) + 1]);
										}
										array43[(int)num77] = array45[(int)num163];
									}
									array44[4, (int)num44] = num77;
								}
							}
							if (num129 == num128 && Strings.Len(value) > 22)
							{
								long num167 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
								for (long num44 = 1L; num44 <= num167; num44++)
								{
									if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num44]) > 0 && ((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
									{
										flag6 = false;
										string text6 = "";
										num9 = Strings.InStr(value, ";");
										if (num9 > 13)
										{
											text6 = Strings.Mid(value, 13, (int)(num9 - 13));
										}
										if (array44[1, num128] > 0)
										{
											long num168 = array44[1, num128];
											long num169 = num130;
											for (num42 = num168; num42 <= num169; num42++)
											{
												if (Operators.CompareString(array46[(int)num42], text6, TextCompare: false) == 0)
												{
													flag6 = true;
													break;
												}
											}
										}
										if (!flag6)
										{
											num130++;
											num90 = Information.UBound(array44, 2);
											if (Information.UBound(array44, 2) <= num130)
											{
												array44 = (long[,])Utils.CopyArray(array44, new long[5, (int)(num90 + 1000) + 1]);
											}
											if (array44[1, num128] == 0L)
											{
												array44[1, num128] = num130;
											}
											num9 = Information.UBound(array45);
											if (Information.UBound(array45) <= num130)
											{
												array45 = (long[])Utils.CopyArray(array45, new long[(int)(num9 + 1000) + 1]);
												array46 = (string[])Utils.CopyArray(array46, new string[(int)(num9 + 1000) + 1]);
											}
											array45[num130] = num44;
											num9 = Strings.InStr(value, ";");
											if (num9 > 13)
											{
												array46[num130] = Strings.Mid(value, 13, (int)(num9 - 13));
											}
										}
									}
									if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num44]) > 0 && ((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) == 0)))
									{
										num127++;
										num90 = Information.UBound(array47, 2);
										if (Information.UBound(array47, 2) <= num127)
										{
											array47 = (string[,])Utils.CopyArray(array47, new string[(int)arg_arrlngOperandInfoSK[0, (int)num4] + 1, (int)(num90 + 1000) + 1]);
										}
										array47[num128, num127] = arrstrFBInfoZ[131, (int)num44];
										array47[num128, 0] = Conversions.ToString(num127);
									}
								}
							}
						}
						if (!((Operators.CompareString(left6, "SK", TextCompare: false) == 0) & (Operators.CompareString(left6, "MK", TextCompare: false) != 0)))
						{
							continue;
						}
						num2 = 21230000 + num22;
						if (num22 == 152)
						{
							num22 = num22;
						}
						if (Operators.CompareString(value, "      L     #" + text33 + "." + arg_arrstr_KeyWords[3] + "; ", TextCompare: false) == 0)
						{
							flag21 = true;
							num133 = -1;
						}
						if (flag21 && (Strings.InStr(value, "      JU    ") | Strings.InStr(value, "      SPA   ")) != 0)
						{
							num133++;
							long num170 = Strings.Len(value);
							for (long num59 = 13L; num59 <= num170 && Operators.CompareString(Strings.Mid(value, (int)num59, 1), ";", TextCompare: false) != 0; num59++)
							{
								array48[num133] += Strings.Mid(value, (int)num59, 1);
							}
						}
						if ((Operators.CompareString(value, "NETWORK", TextCompare: false) == 0) & flag21)
						{
							flag22 = true;
							flag21 = false;
						}
						if (flag22 && ((Operators.CompareString(value, null, TextCompare: false) != 0) & (Operators.CompareString(value, "", TextCompare: false) != 0) & (Operators.CompareString(value, "NETWORK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(value, 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(value, 4), "    ", TextCompare: false) != 0)))
						{
							long num171 = num133;
							for (long num59 = 0L; num59 <= num171; num59++)
							{
								if (Strings.Len(value) > Strings.Len(array48[(int)num59]) && Operators.CompareString(Strings.Left(value, Strings.Len(array48[(int)num59])), array48[(int)num59], TextCompare: false) == 0)
								{
									flag23 = true;
									num134++;
									num90 = Information.UBound(array44, 2);
									if (Information.UBound(array44, 2) <= num134)
									{
										array44 = (long[,])Utils.CopyArray(array44, new long[5, (int)(num90 + 1000) + 1]);
									}
									if (num134 > 0)
									{
										array44[2, num134 - 1] = num130;
									}
									num135 = num134;
									array44[0, num134] = num22;
									break;
								}
							}
						}
						num42 = 1L;
						do
						{
							num42++;
						}
						while (num42 <= 10);
						if (Operators.CompareString(value, "END_FUNCTION_BLOCK", TextCompare: false) == 0)
						{
							num2 = 31230000 + num22;
							if (num134 >= 0)
							{
								array44[2, num134] = num130;
							}
							array43 = new long[10001];
							long num77 = 0L;
							long num172 = num134;
							for (long num44 = 0L; num44 <= num172; num44++)
							{
								long[] array51 = new long[1001];
								long num142 = 0L;
								if (array44[1, (int)num44] > 0)
								{
									long num173 = array44[1, (int)num44];
									long num174 = array44[2, (int)num44];
									for (long num41 = num173; num41 <= num174; num41++)
									{
										int num145 = (int)array45[(int)num41];
										long num175 = arrlngFBInfoZ[131, num145] + 1;
										long num176 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, num145]]);
										for (num42 = num175; num42 <= num176; num42++)
										{
											value = arrstrFBInfoZ[132, (int)num42];
											if (Strings.Len(value) <= 20)
											{
												continue;
											}
											long num177 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
											for (long num59 = 1L; num59 <= num177; num59++)
											{
												if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num59]) <= 0 || !((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
												{
													continue;
												}
												flag6 = false;
												long num178 = array44[1, (int)num44];
												long num179 = array44[2, (int)num44];
												for (long num153 = num178; num153 <= num179; num153++)
												{
													string text6 = "";
													num9 = Strings.InStr(value, ";");
													if (num9 > 13)
													{
														text6 = Strings.Mid(value, 13, (int)(num9 - 13));
													}
													if (Operators.CompareString(array46[(int)num153], text6, TextCompare: false) == 0)
													{
														flag6 = true;
														break;
													}
												}
												if (!flag6)
												{
													long num180 = num142;
													for (long num153 = 1L; num153 <= num180; num153++)
													{
														if (array51[(int)num153] == num59)
														{
															flag6 = true;
															break;
														}
													}
												}
												if (!flag6)
												{
													num142++;
													num9 = Information.UBound(array51);
													if (Information.UBound(array51) <= num142)
													{
														array51 = (long[])Utils.CopyArray(array51, new long[(int)(num9 + 1000) + 1]);
													}
													array51[(int)num142] = num59;
												}
											}
										}
										bool flag15;
										do
										{
											flag15 = false;
											long num181 = num142;
											for (num42 = 1L; num42 <= num181; num42++)
											{
												long num182 = arrlngFBInfoZ[131, (int)array51[(int)num42]] + 1;
												long num183 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array51[(int)num42]]]);
												for (long num59 = num182; num59 <= num183; num59++)
												{
													value = arrstrFBInfoZ[132, (int)num59];
													if (Strings.Len(value) <= 20)
													{
														continue;
													}
													long num184 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
													for (long num153 = 1L; num153 <= num184; num153++)
													{
														if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num153]) <= 0 || !((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
														{
															continue;
														}
														flag6 = false;
														long num185 = array44[1, (int)num44];
														long num186 = array44[2, (int)num44];
														for (long num163 = num185; num163 <= num186; num163++)
														{
															string text6 = "";
															num9 = Strings.InStr(value, ";");
															if (num9 > 13)
															{
																text6 = Strings.Mid(value, 13, (int)(num9 - 13));
															}
															if (Operators.CompareString(array46[(int)num163], text6, TextCompare: false) == 0)
															{
																flag6 = true;
																break;
															}
														}
														if (!flag6)
														{
															long num187 = num142;
															for (long num163 = 1L; num163 <= num187; num163++)
															{
																if (array51[(int)num163] == num153)
																{
																	flag6 = true;
																	break;
																}
															}
														}
														if (!flag6)
														{
															num142++;
															num9 = Information.UBound(array51);
															if (Information.UBound(array51) <= num142)
															{
																array51 = (long[])Utils.CopyArray(array51, new long[(int)(num9 + 1000) + 1]);
															}
															array51[(int)num142] = num153;
															flag15 = true;
														}
													}
												}
											}
										}
										while (flag15);
									}
								}
								if (array44[1, (int)num44] <= 0)
								{
									continue;
								}
								array44[3, (int)num44] = num77 + 1;
								for (long num153 = num142; num153 >= 1; num153 += -1)
								{
									num77++;
									num9 = Information.UBound(array43);
									if (Information.UBound(array43) <= num77)
									{
										array43 = (long[])Utils.CopyArray(array43, new long[(int)(num9 + 10000) + 1]);
									}
									array43[(int)num77] = array51[(int)num153];
								}
								long num188 = array44[1, (int)num44];
								long num189 = array44[2, (int)num44];
								for (long num163 = num188; num163 <= num189; num163++)
								{
									num77++;
									num9 = Information.UBound(array43);
									if (Information.UBound(array43) <= num77)
									{
										array43 = (long[])Utils.CopyArray(array43, new long[(int)(num9 + 10000) + 1]);
									}
									array43[(int)num77] = array45[(int)num163];
								}
								array44[4, (int)num44] = num77;
							}
							num42 = num42;
						}
						if (num135 != num134 || Strings.Len(value) <= 22)
						{
							continue;
						}
						long num190 = Conversions.ToLong(arrstrFBInfoZ[131, 0]);
						for (long num44 = 1L; num44 <= num190; num44++)
						{
							if (Strings.InStr(value, arrstrFBInfoZ[131, (int)num44]) > 0 && ((Operators.CompareString(Strings.Mid(value, 7, 6), "=     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "S     ", TextCompare: false) != 0) & (Operators.CompareString(Strings.Mid(value, 7, 6), "R     ", TextCompare: false) != 0)))
							{
								num130++;
								num9 = Information.UBound(array45);
								if (Information.UBound(array45) <= num130)
								{
									array45 = (long[])Utils.CopyArray(array45, new long[(int)(num9 + 1000) + 1]);
									array46 = (string[])Utils.CopyArray(array46, new string[(int)(num9 + 1000) + 1]);
								}
								if (array44[1, num134] == 0L)
								{
									array44[1, num134] = num130;
								}
								array45[num130] = num44;
								num9 = Strings.InStr(value, ";");
								if (num9 > 13)
								{
									array46[num130] = Strings.Mid(value, 13, (int)(num9 - 13));
								}
							}
						}
					}
					num2 = 124000 + num4;
					if (Operators.CompareString(left6, "MK", TextCompare: false) == 0)
					{
						num128 = 0;
						long num191 = arrlngFBInfo[(int)num4, 0];
						for (long num41 = 1L; num41 <= num191; num41++)
						{
							value = arrstrFB[(int)num4, (int)num41];
							if (Operators.CompareString(value, "NETWORK", TextCompare: false) == 0)
							{
								flag20 = true;
							}
							if (Operators.CompareString(value, "NETWORK", TextCompare: false) == 0)
							{
								num128++;
							}
							if ((array44[0, num128] == num41) & (array44[3, num128] > 0))
							{
								long num192 = array44[3, num128];
								long num193 = array44[4, num128];
								for (num42 = num192; num42 <= num193; num42++)
								{
									long num194 = arrlngFBInfoZ[131, (int)array43[(int)num42]] + 1;
									long num195 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array43[(int)num42]]]);
									for (long num59 = num194; num59 <= num195; num59++)
									{
										string text6 = arrstrFBInfoZ[132, (int)num59];
										AwlZielDatei.WriteLine(arrstrFBInfoZ[132, (int)num59]);
										FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "MK", (int)num4, num128, text6);
										if (flag20)
										{
											SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, text6, num4, "MK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte);
										}
										if (num34 < num128)
										{
											num34 = num128;
										}
									}
									AwlZielDatei.WriteLine("      NOP   0; ");
								}
							}
							AwlZielDatei.WriteLine(value);
							FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "MK", (int)num4, num128, value);
							if (flag20)
							{
								SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, value, num4, "MK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte);
							}
							if (num34 < num128)
							{
								num34 = num128;
							}
						}
						left6 = "";
					}
					num2 = 125000 + num4;
					if (Operators.CompareString(left6, "SK", TextCompare: false) == 0)
					{
						num134 = -1;
						int num196 = -1;
						num136 = 0L;
						argarrlngSKAnalyseM[(int)num4, 1] = 2L;
						argarrlngSKAnalyseM[(int)num4, 2] = 3L;
						argarrlngSKAnalyseM[(int)num4, 0] = 2L;
						argarrlngSKAnalyseDBNr[(int)num4, 1] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 1] = 14L;
						argarrlngSKAnalyseDBNr[(int)num4, 2] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 2] = 15L;
						argarrlngSKAnalyseDBNr[(int)num4, 3] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 3] = 16L;
						argarrlngSKAnalyseDBNr[(int)num4, 4] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 4] = 17L;
						argarrlngSKAnalyseDBNr[(int)num4, 5] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 5] = 18L;
						argarrlngSKAnalyseDBNr[(int)num4, 6] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 6] = 19L;
						argarrlngSKAnalyseDBNr[(int)num4, 7] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 7] = 20L;
						argarrlngSKAnalyseDBNr[(int)num4, 8] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 8] = 21L;
						argarrlngSKAnalyseDBNr[(int)num4, 9] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 9] = 22L;
						argarrlngSKAnalyseDBNr[(int)num4, 10] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 10] = 23L;
						argarrlngSKAnalyseDBNr[(int)num4, 11] = 1000 + num4;
						argarrlngSKAnalyseDBByte[(int)num4, 11] = 26L;
						argarrlngSKAnalyseDBNr[(int)num4, 0] = 11L;
						argarrlngSKAnalyseDBByte[(int)num4, 0] = 11L;
						long num197 = arrlngFBInfo[(int)num4, 0];
						for (long num41 = 1L; num41 <= num197; num41++)
						{
							value = arrstrFB[(int)num4, (int)num41];
							if (Operators.CompareString(value, "NETWORK", TextCompare: false) == 0)
							{
								flag20 = true;
							}
							if (Operators.CompareString(value, "NETWORK", TextCompare: false) == 0)
							{
								string text6 = "//Number of STL lines with cross reference: " + Conversions.ToString(num136);
								AwlZielDatei.WriteLine(text6);
								num136 = 0L;
							}
							flag23 = false;
							if ((Operators.CompareString(value, "NETWORK", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(value, 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(value, 2), "//", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(value, 4), "    ", TextCompare: false) != 0))
							{
								long num198 = num133;
								for (long num59 = 0L; num59 <= num198; num59++)
								{
									if (Strings.Len(value) > Strings.Len(array48[(int)num59]) && Operators.CompareString(Strings.Left(value, Strings.Len(array48[(int)num59])), array48[(int)num59], TextCompare: false) == 0)
									{
										num196++;
										num134 = (int)num59;
										text35 = array48[(int)num59];
										flag23 = true;
										flag25 = true;
										break;
									}
								}
							}
							if (num134 >= 0 && ((array44[0, num196] == num41) & (array44[1, num196] > 0)))
							{
								long num199 = array44[3, num196];
								long num200 = array44[4, num196];
								for (num42 = num199; num42 <= num200; num42++)
								{
									long num201 = arrlngFBInfoZ[131, (int)array43[(int)num42]] + 1;
									long num202 = Conversions.ToLong(arrstrFBInfoZ[132, (int)arrlngFBInfoZ[131, (int)array43[(int)num42]]]);
									for (long num59 = num201; num59 <= num202; num59++)
									{
										string text6;
										if (flag25)
										{
											flag25 = false;
											if (Operators.CompareString(Strings.Mid(arrstrFBInfoZ[132, (int)num59], 13, 2), "DB", TextCompare: false) != 0)
											{
												text6 = ((Strings.Len(arrstrFBInfoZ[132, (int)num59]) <= 6) ? (text35 + ": A     M      3.1; ") : (text35 + ": " + Strings.Right(arrstrFBInfoZ[132, (int)num59], Strings.Len(arrstrFBInfoZ[132, (int)num59]) - 6)));
											}
											else
											{
												text6 = text35 + ": A     M      3.1; ";
												AwlZielDatei.WriteLine(text6);
												FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "SK", (int)num4, num134, text6);
												if (flag20)
												{
													SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, text6, num4, "SK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
												}
												num136++;
												text6 = arrstrFBInfoZ[132, (int)num59];
												if (num34 < num196)
												{
													num34 = num196;
												}
											}
										}
										else
										{
											text6 = arrstrFBInfoZ[132, (int)num59];
										}
										AwlZielDatei.WriteLine(text6);
										FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "SK", (int)num4, num134, text6);
										if (flag20)
										{
											SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, text6, num4, "SK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
										}
										num136++;
										if (num34 < num196)
										{
											num34 = num196;
										}
									}
									AwlZielDatei.WriteLine("      NOP   0; ");
									num136++;
								}
							}
							if (Operators.CompareString(value, "END_FUNCTION_BLOCK", TextCompare: false) == 0)
							{
								string text6 = "Network";
								AwlZielDatei.WriteLine(text6);
								text6 = "Title =Cross reference Operands";
								AwlZielDatei.WriteLine(text6);
								long num203 = num131;
								for (num42 = 1L; num42 <= num203; num42++)
								{
									string text34 = array49[(int)num42];
									string left7 = Strings.Replace(text34, " ", "");
									bool flag24 = false;
									long num204 = arrlngSKInfoZ[129, 0];
									long num59;
									for (num59 = 1L; num59 <= num204; num59++)
									{
										string right2 = Strings.Replace(arrstrSKInfoZ[129, (int)num59], " ", "");
										if (Operators.CompareString(left7, right2, TextCompare: false) == 0)
										{
											flag24 = true;
											break;
										}
									}
									if (flag24)
									{
										int num205 = Conversions.ToInteger(arrstrSKInfoZ[137, (int)num59]) - 1000;
										int num206 = Conversions.ToInteger(arrstrSKInfoZ[139, (int)num59]);
										int num207 = (int)(arrlngSKInfo[num205 + 400, num206] + 3);
										Conversions.ToInteger(arrstrFBInfo[num205, num207 - 3]);
										long num208 = arrlngSKInfo[num205 + 400, num206] + 3;
										long num209 = Conversions.ToInteger(arrstrFBInfo[num205, num207 - 3]);
										for (num150 = num208; num150 <= num209; num150++)
										{
											string text36 = arrstrFBInfo[num205, (int)num150];
											if (Strings.Len(text36) > 14 && Operators.CompareString(Strings.Left(text36, 6), "      ", TextCompare: false) != 0)
											{
												text36 = "      " + Strings.Right(text36, Strings.Len(text36) - 6);
											}
											if (Strings.Len(text36) <= 16)
											{
												continue;
											}
											bool flag26 = false;
											long num210 = num132;
											for (long num153 = 1L; num153 <= num210; num153++)
											{
												if (Operators.CompareString(array50[(int)num153], text36, TextCompare: false) == 0)
												{
													flag26 = true;
													break;
												}
											}
											if (!flag26)
											{
												num132++;
												if (Information.UBound(array50) <= num132)
												{
													array50 = (string[])Utils.CopyArray(array50, new string[num132 + 1000 + 1]);
												}
												array50[num132] = text36;
											}
										}
										int num211 = (int)arrlngSKInfo[num205 + 400, 0];
										if (num211 > 0)
										{
											long num212 = num211 + 3;
											long num213 = Conversions.ToInteger(arrstrFBInfo[num205, num211]);
											for (num150 = num212; num150 <= num213; num150++)
											{
												string text36 = arrstrFBInfo[num205, (int)num150];
												if (Strings.Len(text36) > 14 && Operators.CompareString(Strings.Left(text36, 6), "      ", TextCompare: false) != 0)
												{
													text36 = "      " + Strings.Right(text36, Strings.Len(text36) - 6);
												}
												bool flag26 = false;
												long num214 = num132;
												for (long num153 = 1L; num153 <= num214; num153++)
												{
													if (Operators.CompareString(array50[(int)num153], text36, TextCompare: false) == 0)
													{
														flag26 = true;
														break;
													}
												}
												if (!flag26)
												{
													num132++;
													if (Information.UBound(array50) <= num132)
													{
														array50 = (string[])Utils.CopyArray(array50, new string[num132 + 1000 + 1]);
													}
													array50[num132] = text36;
												}
											}
										}
									}
									num150 = num150;
								}
								text6 = "//Cross reference Operands FC975/FC976 n=" + Conversions.ToString(num131);
								AwlZielDatei.WriteLine(text6);
								long num215 = num131;
								for (long num153 = 1L; num153 <= num215; num153++)
								{
									text6 = "// " + array49[(int)num153];
									AwlZielDatei.WriteLine(text6);
								}
								text6 = " ";
								AwlZielDatei.WriteLine(text6);
								text6 = "//Cross reference Operands for status n=" + Conversions.ToString(num132);
								AwlZielDatei.WriteLine(text6);
								long num216 = num132;
								for (long num59 = 1L; num59 <= num216; num59++)
								{
									text6 = array50[(int)num59];
									AwlZielDatei.WriteLine(text6);
									FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "SK", (int)num4, num134, text6);
									if (flag20)
									{
										SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, text6, num4, "SK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
									}
									if (num34 < num196)
									{
										num34 = num196;
									}
								}
							}
							if (flag23)
							{
								if (!flag25)
								{
									string text6 = "      " + Strings.Right(value, Strings.Len(value) - Strings.Len(text35) - 2);
									AwlZielDatei.WriteLine(text6);
									FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "SK", (int)num4, num134, text6);
									if (flag20)
									{
										SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, text6, num4, "SK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
									}
									if (num34 < num196)
									{
										num34 = num196;
									}
								}
								else
								{
									AwlZielDatei.WriteLine(value);
									FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "SK", (int)num4, num134, value);
									if (flag20)
									{
										SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, value, num4, "SK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
									}
									if (num34 < num196)
									{
										num34 = num196;
									}
								}
							}
							else
							{
								AwlZielDatei.WriteLine(value);
								FillOperandPerNW(ref arg_arrstrOperandSK, ref arg_arrlngOperandInfoSK, "SK", (int)num4, num134, value);
								if (flag20)
								{
									SKAnalyse(ref argarrlngSKAnalyseE, ref argarrlngSKAnalyseA, ref argarrlngSKAnalyseM, ref argarrlngSKAnalyseT, ref argarrlngSKAnalyseZ, ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, value, num4, "SK", arrstrSKInfo[(int)num4, 280], ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
								}
								if (num34 < num196)
								{
									num34 = num196;
								}
							}
						}
						left6 = "";
					}
					num42 = num42;
					num4++;
				}
				while (num4 <= 255);
				if (bCrossRefYes)
				{
					SetProgressBarMax((int)Math.Round(Conversion.Val(arrstr_QV[0])));
					SetStatusStrip("Write cross-reference data PopUp");
					num2 = 120L;
					value = " ";
					AwlZielDatei.WriteLine(value);
					value = "DATA_BLOCK IF_3";
					AwlZielDatei.WriteLine(value);
					value = "TITLE = Datablock Reference Data PopUp";
					AwlZielDatei.WriteLine(value);
					value = "Number of Data: " + Conversions.ToString(arrlngFBInfoZ[133, 0]);
					AwlZielDatei.WriteLine(value);
					value = "Cross reference FC975 from seq: " + Conversions.ToString(num116 - 999);
					AwlZielDatei.WriteLine(value);
					SetProgressBarMax((int)arrlngFBInfoZ[133, 0]);
					long num217 = arrlngFBInfoZ[133, 0];
					for (long num22 = 1L; num22 <= num217; num22++)
					{
						value = arrstrFBInfoZ[133, (int)num22];
						AwlZielDatei.WriteLine(value);
						SetStatusStrip("Generate cross-reference data PopUp Count \"" + Conversions.ToString(num22) + "\"", bPerformStep: true);
					}
					value = "END_DATA_BLOCK";
					AwlZielDatei.WriteLine(value);
				}
				SetProgressBarMax((int)arg_arrlngOperandInfoSK[0, 801]);
				num2 = 120L;
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_11";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Datablock symbolic per network with comments multilingual";
				AwlZielDatei.WriteLine(value);
				value = "NETWORK max: " + Conversions.ToString(num34);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data: " + arg_arrstrOperandSK[0];
				AwlZielDatei.WriteLine(value);
				long num218 = arg_arrlngOperandInfoSK[0, 801];
				for (long num22 = 1L; num22 <= num218; num22++)
				{
					SetStatusStrip("Generate symbolic per netwerk FB " + Conversions.ToString(1000 + num22), bPerformStep: true);
					if (arg_arrlngOperandInfoSK[0, (int)num22] <= 0)
					{
						continue;
					}
					long num219 = arg_arrlngOperandInfoSK[0, (int)num22];
					for (long num44 = 0L; num44 <= num219; num44++)
					{
						if (arg_arrlngOperandInfoSK[(int)num22, (int)num44] <= 0)
						{
							continue;
						}
						value = ((arg_arrlngOperandInfoSK[0, (int)(num22 + 400)] != 1) ? ("FB" + Conversions.ToString(1000 + num22) + ";MK;" + Conversions.ToString(num44) + ";" + Conversions.ToString(arg_arrlngOperandInfoSK[(int)(num22 + 400), (int)num44] - arg_arrlngOperandInfoSK[(int)num22, (int)num44] + 1)) : ("FB" + Conversions.ToString(1000 + num22) + ";SK;" + Conversions.ToString(num44) + ";" + Conversions.ToString(arg_arrlngOperandInfoSK[(int)(num22 + 400), (int)num44] - arg_arrlngOperandInfoSK[(int)num22, (int)num44] + 1)));
						AwlZielDatei.WriteLine(value);
						long num220 = arg_arrlngOperandInfoSK[(int)num22, (int)num44];
						long num221 = arg_arrlngOperandInfoSK[(int)(num22 + 400), (int)num44];
						for (long num41 = num220; num41 <= num221; num41++)
						{
							string text37 = Strings.Replace(arg_arrstrOperandSK[(int)num41], " ", "");
							value = text37;
							AwlZielDatei.WriteLine(value);
							string text38 = "";
							string text39 = "";
							string text40 = "";
							array29 = new string[Information.UBound(array27) + 1];
							int num222 = 0;
							array29[0] = "Number of comments: 0";
							if (Strings.InStr(arg_arrstrOperandSK[(int)num41], ".D") > 0)
							{
								long num223 = num32;
								for (num42 = 0L; num42 <= num223; num42++)
								{
									string left7 = Strings.Replace(array23[(int)num42], " ", "");
									string right2 = Strings.Replace(arg_arrstrOperandSK[(int)num41], " ", "");
									if (Operators.CompareString(left7, right2, TextCompare: false) != 0)
									{
										continue;
									}
									text38 = array24[(int)num42];
									text39 = array25[(int)num42];
									text40 = array26[(int)num42];
									if (array28[(int)num42] > 0)
									{
										num222 = 0;
										long num224 = array28[(int)num42];
										for (long num59 = 1L; num59 <= num224; num59++)
										{
											if (Operators.CompareString(array27[(int)num59, (int)num42], null, TextCompare: false) != 0)
											{
												array29[(int)num59] = array27[(int)num59, (int)num42];
												num222++;
											}
										}
										array29[0] = "Number of comments: " + Conversions.ToString(num222);
									}
									else
									{
										num222 = 0;
										array29[0] = "Number of comments: 0";
									}
									break;
								}
							}
							else
							{
								switch (Strings.Left(text37, 1))
								{
								case "I":
								case "E":
								{
									long num228 = (long)Math.Round(Conversion.Val(arrstr_SymbolE[0, 0]));
									for (num42 = 1L; num42 <= num228; num42++)
									{
										if (Operators.CompareString(arrstr_SymbolE[6, (int)num42], text37, TextCompare: false) != 0)
										{
											continue;
										}
										text38 = arrstr_SymbolE[2, (int)num42];
										text39 = "";
										text40 = "";
										num222 = 0;
										long num59 = 10L;
										do
										{
											if (Operators.CompareString(arrstr_SymbolE[(int)num59, (int)num42], null, TextCompare: false) != 0)
											{
												num222++;
												array29[num222] = arrstr_SymbolE[(int)num59, (int)num42];
											}
											num59++;
										}
										while (num59 <= 19);
										if (num222 > 0)
										{
											array29[0] = "Number of comments: " + Conversions.ToString(num222);
										}
										else
										{
											array29[0] = "Number of comments: 0";
										}
										break;
									}
									break;
								}
								case "Q":
								case "A":
								{
									long num230 = (long)Math.Round(Conversion.Val(arrstr_SymbolA[0, 0]));
									for (num42 = 1L; num42 <= num230; num42++)
									{
										if (Operators.CompareString(arrstr_SymbolA[6, (int)num42], text37, TextCompare: false) != 0)
										{
											continue;
										}
										text38 = arrstr_SymbolA[2, (int)num42];
										text39 = "";
										text40 = "";
										num222 = 0;
										long num59 = 10L;
										do
										{
											if (Operators.CompareString(arrstr_SymbolA[(int)num59, (int)num42], null, TextCompare: false) != 0)
											{
												num222++;
												array29[num222] = arrstr_SymbolA[(int)num59, (int)num42];
											}
											num59++;
										}
										while (num59 <= 19);
										if (num222 > 0)
										{
											array29[0] = "Number of comments: " + Conversions.ToString(num222);
										}
										else
										{
											array29[0] = "Number of comments: 0";
										}
										break;
									}
									break;
								}
								case "M":
								{
									long num226 = (long)Math.Round(Conversion.Val(arrstr_SymbolM[0, 0]));
									for (num42 = 1L; num42 <= num226; num42++)
									{
										if (Operators.CompareString(arrstr_SymbolM[6, (int)num42], text37, TextCompare: false) != 0)
										{
											continue;
										}
										text38 = arrstr_SymbolM[2, (int)num42];
										text39 = "";
										text40 = "";
										num222 = 0;
										long num59 = 10L;
										do
										{
											if (Operators.CompareString(arrstr_SymbolM[(int)num59, (int)num42], null, TextCompare: false) != 0)
											{
												num222++;
												array29[num222] = arrstr_SymbolM[(int)num59, (int)num42];
											}
											num59++;
										}
										while (num59 <= 19);
										if (num222 > 0)
										{
											array29[0] = "Number of comments: " + Conversions.ToString(num222);
										}
										else
										{
											array29[0] = "Number of comments: 0";
										}
										break;
									}
									break;
								}
								case "T":
								{
									long num229 = (long)Math.Round(Conversion.Val(arrstr_SymbolT[0, 0]));
									for (num42 = 1L; num42 <= num229; num42++)
									{
										if (Operators.CompareString(arrstr_SymbolT[6, (int)num42], text37, TextCompare: false) != 0)
										{
											continue;
										}
										text38 = arrstr_SymbolT[2, (int)num42];
										text39 = "";
										text40 = "";
										num222 = 0;
										long num59 = 10L;
										do
										{
											if (Operators.CompareString(arrstr_SymbolT[(int)num59, (int)num42], null, TextCompare: false) != 0)
											{
												num222++;
												array29[num222] = arrstr_SymbolT[(int)num59, (int)num42];
											}
											num59++;
										}
										while (num59 <= 19);
										if (num222 > 0)
										{
											array29[0] = "Number of comments: " + Conversions.ToString(num222);
										}
										else
										{
											array29[0] = "Number of comments: 0";
										}
										break;
									}
									break;
								}
								case "C":
								case "Z":
								{
									long num227 = (long)Math.Round(Conversion.Val(arrstr_SymbolZ[0, 0]));
									for (num42 = 1L; num42 <= num227; num42++)
									{
										if (Operators.CompareString(arrstr_SymbolZ[6, (int)num42], text37, TextCompare: false) != 0)
										{
											continue;
										}
										text38 = arrstr_SymbolZ[2, (int)num42];
										text39 = "";
										text40 = "";
										num222 = 0;
										long num59 = 10L;
										do
										{
											if (Operators.CompareString(arrstr_SymbolZ[(int)num59, (int)num42], null, TextCompare: false) != 0)
											{
												num222++;
												array29[num222] = arrstr_SymbolZ[(int)num59, (int)num42];
											}
											num59++;
										}
										while (num59 <= 19);
										if (num222 > 0)
										{
											array29[0] = "Number of comments: " + Conversions.ToString(num222);
										}
										else
										{
											array29[0] = "Number of comments: 0";
										}
										break;
									}
									break;
								}
								default:
								{
									long num225 = lngAnzahlSymbolGesamt;
									for (num42 = 0L; num42 <= num225; num42++)
									{
										if (Operators.CompareString(arrstr_SymbolGesamtAbsolut[(int)num42], text37, TextCompare: false) == 0)
										{
											text38 = arrstr_SymbolGesamtSymb[(int)num42];
											text39 = "";
											text40 = "";
											num222 = 0;
											if (Operators.CompareString(arrstr_SymbolGesamtSymbKommentar[(int)num42], null, TextCompare: false) != 0)
											{
												array29[1] = arrstr_SymbolGesamtSymbKommentar[(int)num42];
												num222++;
												array29[0] = "Number of comments: " + Conversions.ToString(num222);
											}
											else
											{
												array29[0] = "Number of comments: 0";
											}
											break;
										}
									}
									break;
								}
								}
							}
							value = text38;
							AwlZielDatei.WriteLine(value);
							value = text39;
							AwlZielDatei.WriteLine(value);
							value = text40;
							AwlZielDatei.WriteLine(value);
							if (num222 == 0)
							{
								num222 = num222;
							}
							long num231 = num222;
							for (long num59 = 0L; num59 <= num231; num59++)
							{
								value = array29[(int)num59];
								AwlZielDatei.WriteLine(value);
							}
						}
					}
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				SetProgressBarMax((int)Math.Round(Conversion.Val(arrlngOperandInfo[0, 0])));
				SetStatusStrip("Write cross reference in cross reference");
				num2 = 120L;
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_5";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Datablock cross reference in cross reference";
				AwlZielDatei.WriteLine(value);
				value = "NETWORK max: " + Conversions.ToString(array18[0, 803]);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data: " + Conversions.ToString(num18);
				AwlZielDatei.WriteLine(value);
				long num232 = array18[0, 801];
				for (long num22 = 129L; num22 <= num232; num22++)
				{
					long num233 = array18[0, (int)num22];
					for (long num44 = 1L; num44 <= num233; num44++)
					{
						if (array18[(int)(num22 + 400), (int)num44] <= array18[(int)num22, (int)num44])
						{
							continue;
						}
						value = "FB" + Conversions.ToString(num22 + 1000) + ";MK;" + Conversions.ToString(num44) + ";" + Conversions.ToString(array18[(int)(num22 + 400), (int)num44] - array18[(int)num22, (int)num44] + 1);
						AwlZielDatei.WriteLine(value);
						long num234 = array18[(int)num22, (int)num44];
						long num235 = array18[(int)(num22 + 400), (int)num44];
						for (num42 = num234; num42 <= num235; num42++)
						{
							value = array15[(int)num42];
							AwlZielDatei.WriteLine(value);
							switch (array17[(int)num42])
							{
							case "=":
								value = array16[(int)num42] + ";;;";
								AwlZielDatei.WriteLine(value);
								break;
							case "S":
								value = ";" + array16[(int)num42] + ";;";
								AwlZielDatei.WriteLine(value);
								break;
							case "R":
								value = ";;" + array16[(int)num42] + ";";
								AwlZielDatei.WriteLine(value);
								break;
							}
						}
					}
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				SetProgressBarMax((int)Math.Round(Conversion.Val(arrlngOperandInfo[0, 0])));
				SetStatusStrip("Write sequence cascades branches");
				num2 = 120L;
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_6";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Datablock sequence cascades branches";
				AwlZielDatei.WriteLine(value);
				value = "Number of Data: " + Conversions.ToString(0);
				AwlZielDatei.WriteLine(value);
				num4 = 1L;
				do
				{
					long num22 = 1L;
					do
					{
						if (Operators.CompareString(arrstrSKVerweigung[(int)num4, (int)num22], "", TextCompare: false) != 0)
						{
							value = "Seq" + Conversions.ToString(num4) + ";" + Conversions.ToString(num22) + ";" + arrstrSKVerweigung[(int)num4, (int)num22];
							AwlZielDatei.WriteLine(value);
						}
						num22++;
					}
					while (num22 <= 255);
					num4++;
				}
				while (num4 <= 255);
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				num2 = 220L;
				SetProgressBarMax(1);
				SetStatusStrip("Write CSV");
				arg_strPfadNameCSV = (strOverviewFbsPath = text10 + "\\" + text5 + "_Overview_FBs.csv");
				arg_arrText = new string[259];
				arg_arrText[0] = "No;FB;Name;Type;Type";
				num4 = 1L;
				do
				{
					num2 = 22000000 + num4;
					string text6 = Conversions.ToString(num4 + 1000);
					arg_arrText[(int)num4] = Conversions.ToString(num4) + ";FB" + Conversions.ToString(num4 + 1000) + ";" + array6[(int)num4];
					if ((Operators.CompareString(array6[(int)num4], null, TextCompare: false) != 0) & (Operators.CompareString(array6[(int)num4], "", TextCompare: false) != 0))
					{
						if (Operators.CompareString(array5[(int)num4], "Message", TextCompare: false) == 0)
						{
							arg_arrText[(int)num4] = arg_arrText[(int)num4] + ";message;";
						}
						else
						{
							arg_arrText[(int)num4] = arg_arrText[(int)num4] + ";;sequence";
						}
					}
					else
					{
						arg_arrText[(int)num4] = arg_arrText[(int)num4] + ";;";
					}
					num4++;
				}
				while (num4 <= 255);
				now = DateTime.Now;
				arg_arrText[257] = ";;" + Conversions.ToString(now);
				arg_arrText[258] = ";;" + strApplicationProductNameVersion;
				num49 = 258L;
				WriteCSV(arg_strPfadNameCSV, ref arg_arrText, num49);
				num2 = 221L;
				arg_strPfadNameCSV = text10 + "\\" + text5 + "_Overview_FBs_Compact.csv";
				arg_arrText = new string[259];
				num49 = 1L;
				arg_arrText[0] = "No;FB;Name;Type;Type";
				num4 = 1L;
				do
				{
					num2 = 22010000 + num4;
					if ((Operators.CompareString(array6[(int)num4], null, TextCompare: false) != 0) & (Operators.CompareString(array6[(int)num4], "", TextCompare: false) != 0))
					{
						num2 = 22020000 + num4;
						string text6 = Conversions.ToString(num4 + 1000);
						arg_arrText[(int)num49] = Conversions.ToString(num4) + ";FB" + Conversions.ToString(num4 + 1000) + ";" + array6[(int)num4];
						num2 = 22030000 + num4;
						if (Operators.CompareString(array5[(int)num4], "Message", TextCompare: false) == 0)
						{
							num2 = 22040000 + num4;
							arg_arrText[(int)num49] = arg_arrText[(int)num49] + ";message;";
						}
						else
						{
							num2 = 22050000 + num4;
							arg_arrText[(int)num49] = arg_arrText[(int)num49] + ";;sequence";
						}
						num49++;
					}
					num4++;
				}
				while (num4 <= 255);
				num2 = 222L;
				now = DateTime.Now;
				arg_arrText[(int)num49] = ";;" + Conversions.ToString(now);
				num49++;
				arg_arrText[(int)num49] = ";;" + strApplicationProductNameVersion;
				num49++;
				WriteCSV(arg_strPfadNameCSV, ref arg_arrText, num49);
				arg_strPfadNameCSV = text10 + "\\" + text5 + "_Overview_PMC.csv";
				arg_arrText = new string[67001];
				num49 = 1L;
				arg_arrText[0] = "ID;FB-No;FB-Name;Step;Message-No;Title;Category;AlarmClass;";
				long num236 = Conversions.ToInteger(array42[0, 10]);
				for (long num41 = 1L; num41 <= num236; num41++)
				{
					arg_arrText[0] = arg_arrText[0] + ";Title_" + array42[0, (int)(10 + num41)];
				}
				arg_arrText[0] = arg_arrText[0] + ";Network Title;Network comment complete";
				string left8 = "FB1001";
				long num237 = num33;
				for (num4 = 1L; num4 <= num237; num4++)
				{
					if ((Operators.CompareString(array30[(int)num4], null, TextCompare: false) != 0) & (Operators.CompareString(array30[(int)num4], "", TextCompare: false) != 0) & ((Operators.CompareString(array36[(int)num4], "0", TextCompare: false) != 0) | (Operators.CompareString(array33[(int)num4], "", TextCompare: false) != 0)) & ((Operators.CompareString(array34[(int)num4], "S999", TextCompare: false) != 0) | (Operators.CompareString(array35[(int)num4], "", TextCompare: false) != 0)) & (Operators.CompareString(Strings.Mid(array40[(int)num4], 1, 4), "S999", TextCompare: false) != 0))
					{
						if (Operators.CompareString(left8, array31[(int)num4], TextCompare: false) != 0)
						{
							arg_arrText[(int)num49] = "";
							num49++;
						}
						left8 = array31[(int)num4];
						string text41 = ";";
						long num238 = Conversions.ToInteger(array42[0, 10]);
						for (long num41 = 1L; num41 <= num238; num41++)
						{
							text41 = text41 + ";" + array42[(int)num4, (int)(10 + num41)];
						}
						arg_arrText[(int)num49] = array30[(int)num4] + ";" + array31[(int)num4] + ";" + array32[(int)num4] + ";" + array33[(int)num4] + ";" + array35[(int)num4] + ";" + array37[(int)num4] + ";" + array38[(int)num4] + ";" + array39[(int)num4] + text41 + ";" + array40[(int)num4] + ";" + Strings.Replace(array41[(int)num4], "\r\n", "");
						num49++;
					}
				}
				now = DateTime.Now;
				arg_arrText[(int)num49] = ";;" + Conversions.ToString(now);
				num49++;
				arg_arrText[(int)num49] = ";;" + strApplicationProductNameVersion;
				num49++;
				WriteCSV(arg_strPfadNameCSV, ref arg_arrText, num49);
				if (!flag8 | !flag9 | !flag10)
				{
					flag2 = false;
					flag3 = false;
				}
				if (flag4 | flag2 | flag3)
				{
					string text42;
					string text43;
					string text44;
					string text45;
					string text46;
					if (!flag7)
					{
						text42 = strNameDB955alt;
						text43 = strNameDB956alt;
						text44 = strNameDB957alt;
						text45 = strNameDB958alt;
						text46 = strNameUDTStepCommentAlt;
					}
					else
					{
						text42 = strNameDB955neu;
						text43 = strNameDB956neu;
						text44 = strNameDB957neu;
						text45 = strNameDB958neu;
						text46 = strNameUDTStepCommentNeu;
					}
					SetProgressBarMax(1);
					SetStatusStrip("Generate DB's");
					string path5 = text9 + "\\" + text42 + ".db";
					string text47 = text9 + "\\" + text43 + ".db";
					string text48 = text9 + "\\" + text45 + ".db";
					string text49 = text9 + "\\" + text44 + ".db";
					StreamWriter streamWriter5 = new StreamWriter(path5, append: false, Encoding.Default);
					num2 = 9121L;
					StreamWriter streamWriter6 = new StreamWriter(text47, append: false, Encoding.Default);
					num2 = 122L;
					long num239 = 1L;
					long num22 = 1L;
					do
					{
						if (Operators.CompareString(array[(int)num22, 0, 0], null, TextCompare: false) != 0)
						{
							num239 = num239 + 1 + Conversions.ToInteger(array[(int)num22, 0, 0]);
						}
						num22++;
					}
					while (num22 <= 255);
					streamWriter5.WriteLine("DATA_BLOCK \"" + text42 + "\"");
					streamWriter5.WriteLine("{S7_Optimized_Access := 'FALSE' }");
					streamWriter5.WriteLine("VERSION : 1.0");
					streamWriter5.WriteLine("NON_RETAIN");
					streamWriter5.WriteLine("   STRUCT");
					streamWriter5.WriteLine("      Seq { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Array[1..255] of Struct   // Sequence Offset, length");
					streamWriter5.WriteLine("         Offset { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Int;   // Offset");
					streamWriter5.WriteLine("         len { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Int;   // length");
					streamWriter5.WriteLine("      END_STRUCT;");
					streamWriter5.WriteLine("      Category { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Array[1.." + Conversions.ToString(num239) + "] of Byte;   // Category");
					streamWriter5.WriteLine("   END_STRUCT;");
					streamWriter5.WriteLine(" ");
					streamWriter5.WriteLine(" ");
					streamWriter5.WriteLine("BEGIN");
					if (flag2)
					{
						streamWriter6.WriteLine("DATA_BLOCK \"" + text43 + "\"");
						streamWriter6.WriteLine("{ S7_Optimized_Access := 'FALSE' }");
						streamWriter6.WriteLine("VERSION : 1.0");
						streamWriter6.WriteLine("NON_RETAIN");
						streamWriter6.WriteLine("   STRUCT");
						streamWriter6.WriteLine("      Seq { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Array[1..255] of Struct   // Sequence Offset, length");
						streamWriter6.WriteLine("         Offset { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Int;   // Offset");
						streamWriter6.WriteLine("         len { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Int;   // length");
						streamWriter6.WriteLine("      END_STRUCT;");
						streamWriter6.WriteLine("      AlarmClass { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Array[1.." + Conversions.ToString(num239) + "] of Struct   // Alarm class");
						streamWriter6.WriteLine("         Char1 { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Char;");
						streamWriter6.WriteLine("         Char2 { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Char;");
						streamWriter6.WriteLine("      END_STRUCT;");
						streamWriter6.WriteLine("   END_STRUCT;");
						streamWriter6.WriteLine(" ");
						streamWriter6.WriteLine(" ");
						streamWriter6.WriteLine("BEGIN");
					}
					array2 = new long[256];
					long num240 = 1L;
					num22 = 1L;
					do
					{
						if (Operators.CompareString(array[(int)num22, 0, 0], null, TextCompare: false) != 0)
						{
							array2[(int)num22] = num240;
							streamWriter5.WriteLine("   Seq[" + Conversions.ToString(num22) + "].Offset := " + Conversions.ToString(num240) + ";");
							streamWriter5.WriteLine("   Seq[" + Conversions.ToString(num22) + "].len := " + array[(int)num22, 0, 0] + ";");
							if (flag2)
							{
								streamWriter6.WriteLine("   Seq[" + Conversions.ToString(num22) + "].Offset := " + Conversions.ToString(num240) + ";");
								streamWriter6.WriteLine("   Seq[" + Conversions.ToString(num22) + "].len := " + array[(int)num22, 0, 0] + ";");
							}
							num240 = (long)Math.Round((double)num240 + Conversions.ToDouble(array[(int)num22, 0, 0]) + 1.0);
						}
						num22++;
					}
					while (num22 <= 255);
					long num241 = 1L;
					num22 = 1L;
					int num243 = default;
					do
					{
						if (Operators.CompareString(array[(int)num22, 0, 0], null, TextCompare: false) != 0)
						{
							num241 = array2[(int)num22];
							long num242 = Conversions.ToLong(array[(int)num22, 0, 0]);
							for (long num44 = 1L; num44 <= num242; num44++)
							{
								num241++;
								if (Operators.CompareString(array[(int)num22, (int)num44, 0], null, TextCompare: false) != 0)
								{
									num243 = Conversions.ToInteger(array[(int)num22, (int)num44, 0]);
									string text6 = Conversion.Hex(Conversions.ToInteger(array[(int)num22, (int)num44, 0]));
									streamWriter5.WriteLine("   Category[" + Conversions.ToString(num241) + "] := 16#" + text6 + ";");
								}
								if (!flag2)
								{
									continue;
								}
								if ((Operators.CompareString(array[(int)num22, 0, (int)num44], null, TextCompare: false) != 0) & (Operators.CompareString(array[(int)num22, 0, (int)num44], "  ", TextCompare: false) != 0))
								{
									string text6 = array[(int)num22, 0, (int)num44];
									if (Strings.Len(text6) == 2)
									{
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char1  := '" + Strings.Mid(text6, 1, 1) + "';");
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char2  := '" + Strings.Mid(text6, 2, 1) + "';");
									}
									else
									{
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char1  := ' ';");
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char2  := ' ';");
									}
								}
								else
								{
									switch (num243)
									{
									case 1:
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char1  := 'M';");
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char2  := 'F';");
										break;
									case 7:
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char1  := 'M';");
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char2  := 'W';");
										break;
									case 8:
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char1  := 'M';");
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char2  := 'S';");
										break;
									default:
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char1  := 'M';");
										streamWriter6.WriteLine("   AlarmClass[" + Conversions.ToString(num241) + "].Char2  := 'F';");
										break;
									}
								}
							}
						}
						num22++;
					}
					while (num22 <= 255);
					streamWriter5.WriteLine(" ");
					streamWriter5.WriteLine("END_DATA_BLOCK");
					if (flag2)
					{
						streamWriter6.WriteLine(" ");
						streamWriter6.WriteLine("END_DATA_BLOCK");
					}
					num2 = 130L;
					StreamWriter streamWriter7 = new StreamWriter(text48, append: false, Encoding.Default);
					num2 = 131L;
					StreamWriter streamWriter8 = new StreamWriter(text49, append: false, Encoding.Default);
					num2 = 132L;
					if (flag3)
					{
						array4 = new long[256];
						_ = new long[256];
						long num244 = 1L;
						num22 = 1L;
						do
						{
							if (Operators.CompareString(array3[(int)num22, 0], null, TextCompare: false) != 0)
							{
								long num44 = 0L;
								do
								{
									if (Operators.CompareString(array3[(int)num22, (int)num44], null, TextCompare: false) != 0)
									{
										num244++;
										array4[(int)num22] = num44;
									}
									num44++;
								}
								while (num44 <= 512);
								if (array4[(int)num22] == 0L)
								{
									array4[(int)num22] = 1L;
								}
							}
							num22++;
						}
						while (num22 <= 255);
						num239 = 1L;
						num22 = 1L;
						do
						{
							if (array4[(int)num22] != 0L)
							{
								num239 = num239 + 1 + array4[(int)num22];
							}
							num22++;
						}
						while (num22 <= 255);
						streamWriter7.WriteLine("DATA_BLOCK \"" + text45 + "\"");
						streamWriter7.WriteLine("{ S7_Optimized_Access := 'TRUE' }");
						streamWriter7.WriteLine("VERSION : 1.0");
						streamWriter7.WriteLine("NON_RETAIN");
						streamWriter7.WriteLine("   STRUCT");
						streamWriter7.WriteLine("      Seq { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Array[1..255] of Struct   // Sequence Offset, length");
						streamWriter7.WriteLine("         Offset { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : UInt;   // Offset");
						streamWriter7.WriteLine("         len { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : UInt;   // length");
						streamWriter7.WriteLine("      END_STRUCT;");
						streamWriter7.WriteLine("      \"Pointer\" { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : Array[1.." + Conversions.ToString(num239) + "] of Struct   // Pointer");
						streamWriter7.WriteLine("         comment { ExternalAccessible := 'False'; ExternalVisible := 'False'; ExternalWritable := 'False'} : DInt;");
						streamWriter7.WriteLine("      END_STRUCT;");
						streamWriter7.WriteLine("   END_STRUCT;");
						streamWriter7.WriteLine(" ");
						streamWriter7.WriteLine(" ");
						streamWriter7.WriteLine("BEGIN");
						streamWriter8.WriteLine("DATA_BLOCK \"" + text44 + "\"");
						streamWriter8.WriteLine("{ S7_Optimized_Access := 'TRUE' }");
						streamWriter8.WriteLine("VERSION : 1.0");
						streamWriter8.WriteLine("UNLINKED");
						streamWriter8.WriteLine("NON_RETAIN");
						streamWriter8.WriteLine("Array[0.." + Conversions.ToString(num244) + "] of \"" + text46 + "\";");
						streamWriter8.WriteLine("BEGIN");
						num240 = 1L;
						num22 = 1L;
						do
						{
							if (Operators.CompareString(array3[(int)num22, 0], null, TextCompare: false) != 0)
							{
								array2[(int)num22] = num240;
								streamWriter7.WriteLine("Seq[" + Conversions.ToString(num22) + "].Offset := " + Conversions.ToString(num240) + ";");
								streamWriter7.WriteLine("Seq[" + Conversions.ToString(num22) + "].len := " + Conversions.ToString(array4[(int)num22]) + ";");
								num240 = num240 + array4[(int)num22] + 1;
							}
							num22++;
						}
						while (num22 <= 255);
						long num245 = 0L;
						num22 = 1L;
						do
						{
							if (Operators.CompareString(array3[(int)num22, 0], null, TextCompare: false) != 0)
							{
								long num44 = 0L;
								do
								{
									if (Operators.CompareString(array3[(int)num22, (int)num44], null, TextCompare: false) != 0)
									{
										num245++;
										streamWriter7.WriteLine("\"Pointer\"[" + Conversions.ToString(array2[(int)num22] + num44) + "].comment := " + Conversions.ToString(num245) + ";");
										num9 = Strings.InStr(array3[(int)num22, (int)num44], "\r\n");
										if (num9 > 0)
										{
											string text6 = Strings.Left(array3[(int)num22, (int)num44], (int)(num9 - 1));
											text6 = Strings.Replace(text6, "'", "");
											streamWriter8.WriteLine("THIS[" + Conversions.ToString(num245) + "].Text := '" + text6 + "';");
										}
										else
										{
											string text50 = Strings.Replace(array3[(int)num22, (int)num44], "'", "");
											streamWriter8.WriteLine("THIS[" + Conversions.ToString(num245) + "].Text := '" + text50 + "';");
										}
									}
									num44++;
								}
								while (num44 <= 512);
							}
							num22++;
						}
						while (num22 <= 255);
						streamWriter7.WriteLine(" ");
						streamWriter7.WriteLine("END_DATA_BLOCK");
						streamWriter8.WriteLine("END_DATA_BLOCK");
					}
					streamWriter5.Close();
					streamWriter6.Close();
					streamWriter7.Close();
					streamWriter8.Close();
					if (!flag2 && MyProject.Computer.FileSystem.FileExists(text47))
					{
						MyProject.Computer.FileSystem.DeleteFile(text47);
					}
					if (!flag3)
					{
						if (MyProject.Computer.FileSystem.FileExists(text48))
						{
							MyProject.Computer.FileSystem.DeleteFile(text48);
						}
						if (MyProject.Computer.FileSystem.FileExists(text49))
						{
							MyProject.Computer.FileSystem.DeleteFile(text49);
						}
					}
				}
				num2 = 140L;
				if (!flag11 | (Operators.CompareString(arg_arrstr_KeyWords[25], "", TextCompare: false) == 0))
				{
					string value3 = "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!";
					ErrorZielDatei.WriteLine(value3);
					strMessagebox4 = "Warning DB979 " + strNameDB979alt + " / " + strNameDB979neu + " missing";
					value3 = "Warning DB979 " + strNameDB979alt + " / " + strNameDB979neu + " - HMI Array[0..x] of Byte - missing";
					ErrorZielDatei.WriteLine(value3);
					value3 = "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!";
					ErrorZielDatei.WriteLine(value3);
				}
				num2 = 141L;
				value = "=================================================================";
				InfoZielDatei.WriteLine(value);
				value = "verwendete Befehle in KOP (strPart_Name) / AWL (StlToken,Text)";
				InfoZielDatei.WriteLine(value);
				value = "";
				InfoZielDatei.WriteLine(value);
				long num246 = arrlngFBInfoZ[141, 0];
				for (num4 = 1L; num4 <= num246; num4++)
				{
					value = arrstrFBInfoZ[141, (int)num4];
					InfoZielDatei.WriteLine(value);
				}
				value = "";
				InfoZielDatei.WriteLine(value);
				value = "=================================================================";
				InfoZielDatei.WriteLine(value);
				num2 = 148L;
				SetProgressBarMax(257);
				SetStatusStrip("Generate SK-Analysis ...");
				long num247 = 257L;
				long num248 = 512L;
				long num249 = 257L;
				long num250 = 512L;
				long num251 = 65400L;
				long num252 = 512L;
				int num253 = num5;
				for (int j = 1; j <= num253; j++)
				{
					long num254 = argarrlngSKAnalyseE[j, 0] + argarrlngSKAnalyseA[j, 0] + argarrlngSKAnalyseM[j, 0] + argarrlngSKAnalyseT[j, 0] + argarrlngSKAnalyseZ[j, 0] + argarrlngSKAnalyseDBNr[j, 0] * 2;
					if (num254 > 0)
					{
						num252 = num252 + num254 * 2 + 12;
					}
					if (num252 < num251)
					{
						if ((argarrlngSKAnalyseE[j, 0] == 0) & (argarrlngSKAnalyseA[j, 0] == 0) & (argarrlngSKAnalyseM[j, 0] == 0) & (argarrlngSKAnalyseT[j, 0] == 0) & (argarrlngSKAnalyseZ[j, 0] == 0) & (argarrlngSKAnalyseDBNr[j, 0] == 0))
						{
							array19[j] = 0L;
							continue;
						}
						array19[j] = num248;
						array19[256] = j;
						array19[(int)num247] = argarrlngSKAnalyseE[j, 0];
						num248 += 2;
						num247++;
						long num255 = argarrlngSKAnalyseE[j, 0];
						for (long num44 = 1L; num44 <= num255; num44++)
						{
							array19[(int)num247] = argarrlngSKAnalyseE[j, (int)num44];
							num248 += 2;
							num247++;
						}
						array19[(int)num247] = argarrlngSKAnalyseA[j, 0];
						num248 += 2;
						num247++;
						long num256 = argarrlngSKAnalyseA[j, 0];
						for (long num44 = 1L; num44 <= num256; num44++)
						{
							array19[(int)num247] = argarrlngSKAnalyseA[j, (int)num44];
							num248 += 2;
							num247++;
						}
						array19[(int)num247] = argarrlngSKAnalyseM[j, 0];
						num248 += 2;
						num247++;
						long num257 = argarrlngSKAnalyseM[j, 0];
						for (long num44 = 1L; num44 <= num257; num44++)
						{
							array19[(int)num247] = argarrlngSKAnalyseM[j, (int)num44];
							num248 += 2;
							num247++;
						}
						array19[(int)num247] = argarrlngSKAnalyseT[j, 0];
						num248 += 2;
						num247++;
						long num258 = argarrlngSKAnalyseT[j, 0];
						for (long num44 = 1L; num44 <= num258; num44++)
						{
							array19[(int)num247] = argarrlngSKAnalyseT[j, (int)num44];
							num248 += 2;
							num247++;
						}
						array19[(int)num247] = argarrlngSKAnalyseZ[j, 0];
						num248 += 2;
						num247++;
						long num259 = argarrlngSKAnalyseZ[j, 0];
						for (long num44 = 1L; num44 <= num259; num44++)
						{
							array19[(int)num247] = argarrlngSKAnalyseZ[j, (int)num44];
							num248 += 2;
							num247++;
						}
						array19[(int)num247] = argarrlngSKAnalyseDBNr[j, 0];
						num248 += 2;
						num247++;
						long num260 = argarrlngSKAnalyseDBNr[j, 0];
						for (long num44 = 1L; num44 <= num260; num44++)
						{
							array19[(int)num247] = argarrlngSKAnalyseDBByte[j, (int)num44];
							num248 += 2;
							num247++;
							array19[(int)num247] = argarrlngSKAnalyseDBNr[j, (int)num44];
							num248 += 2;
							num247++;
						}
					}
					else if ((argarrlngSKAnalyseE[j, 0] == 0) & (argarrlngSKAnalyseA[j, 0] == 0) & (argarrlngSKAnalyseM[j, 0] == 0) & (argarrlngSKAnalyseT[j, 0] == 0) & (argarrlngSKAnalyseZ[j, 0] == 0) & (argarrlngSKAnalyseDBNr[j, 0] == 0))
					{
						array20[j] = 0L;
					}
					else
					{
						array20[j] = num250;
						array20[256] = j;
						array20[(int)num249] = argarrlngSKAnalyseE[j, 0];
						num250 += 2;
						num249++;
						long num261 = argarrlngSKAnalyseE[j, 0];
						for (long num44 = 1L; num44 <= num261; num44++)
						{
							array20[(int)num249] = argarrlngSKAnalyseE[j, (int)num44];
							num250 += 2;
							num249++;
						}
						array20[(int)num249] = argarrlngSKAnalyseA[j, 0];
						num250 += 2;
						num249++;
						long num262 = argarrlngSKAnalyseA[j, 0];
						for (long num44 = 1L; num44 <= num262; num44++)
						{
							array20[(int)num249] = argarrlngSKAnalyseA[j, (int)num44];
							num250 += 2;
							num249++;
						}
						array20[(int)num249] = argarrlngSKAnalyseM[j, 0];
						num250 += 2;
						num249++;
						long num263 = argarrlngSKAnalyseM[j, 0];
						for (long num44 = 1L; num44 <= num263; num44++)
						{
							array20[(int)num249] = argarrlngSKAnalyseM[j, (int)num44];
							num250 += 2;
							num249++;
						}
						array20[(int)num249] = argarrlngSKAnalyseT[j, 0];
						num250 += 2;
						num249++;
						long num264 = argarrlngSKAnalyseT[j, 0];
						for (long num44 = 1L; num44 <= num264; num44++)
						{
							array20[(int)num249] = argarrlngSKAnalyseT[j, (int)num44];
							num250 += 2;
							num249++;
						}
						array20[(int)num249] = argarrlngSKAnalyseZ[j, 0];
						num250 += 2;
						num249++;
						long num265 = argarrlngSKAnalyseZ[j, 0];
						for (long num44 = 1L; num44 <= num265; num44++)
						{
							array20[(int)num249] = argarrlngSKAnalyseZ[j, (int)num44];
							num250 += 2;
							num249++;
						}
						array20[(int)num249] = argarrlngSKAnalyseDBNr[j, 0];
						num250 += 2;
						num249++;
						long num266 = argarrlngSKAnalyseDBNr[j, 0];
						for (long num44 = 1L; num44 <= num266; num44++)
						{
							array20[(int)num249] = argarrlngSKAnalyseDBByte[j, (int)num44];
							num250 += 2;
							num249++;
							array20[(int)num249] = argarrlngSKAnalyseDBNr[j, (int)num44];
							num250 += 2;
							num249++;
						}
					}
				}
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_7";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Datablock 995 SK-Analysis";
				AwlZielDatei.WriteLine(value);
				value = "Number of Data: " + Conversions.ToString(num247 - 2);
				AwlZielDatei.WriteLine(value);
				long num267 = num247 - 1;
				for (long num44 = 1L; num44 <= num267; num44++)
				{
					value = Conversions.ToString(array19[(int)num44]);
					AwlZielDatei.WriteLine(value);
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_8";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Datablock 996 SK-Analysis";
				AwlZielDatei.WriteLine(value);
				value = "Number of Data: " + Conversions.ToString(num249 - 2);
				AwlZielDatei.WriteLine(value);
				long num268 = num249 - 1;
				for (long num44 = 1L; num44 <= num268; num44++)
				{
					value = Conversions.ToString(array20[(int)num44]);
					AwlZielDatei.WriteLine(value);
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_10";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Symbolic multilingual";
				AwlZielDatei.WriteLine(value);
				long num269 = (long)Math.Round(Conversion.Val(arrstr_SymbolE[0, 0]));
				long num270 = (long)Math.Round(Conversion.Val(arrstr_SymbolA[0, 0]));
				long num271 = (long)Math.Round(Conversion.Val(arrstr_SymbolM[0, 0]));
				long num272 = (long)Math.Round(Conversion.Val(arrstr_SymbolT[0, 0]));
				long num273 = (long)Math.Round(Conversion.Val(arrstr_SymbolZ[0, 0]));
				long num274 = (long)Math.Round(Conversion.Val(arrstr_SymbolDB[0, 0]));
				long num275 = (long)Math.Round(Conversion.Val(arrstr_SymbolBlock[0, 0]));
				num90 = num269 + num270 + num271 + num272 + num273 + num274 + num275;
				value = "Number of Data total: " + Conversions.ToString(num90);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data input: " + Conversions.ToString(num269);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data output: " + Conversions.ToString(num270);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data memory bit: " + Conversions.ToString(num271);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data timer: " + Conversions.ToString(num272);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data counter: " + Conversions.ToString(num273);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data data: " + Conversions.ToString(num274);
				AwlZielDatei.WriteLine(value);
				value = "Number of Data block: " + Conversions.ToString(num275);
				AwlZielDatei.WriteLine(value);
				value = "";
				AwlZielDatei.WriteLine(value);
				long num276 = num269;
				for (long num44 = 1L; num44 <= num276; num44++)
				{
					value = arrstr_SymbolE[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolE[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolE[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolE[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolE[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolE[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolE[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				long num277 = num270;
				for (long num44 = 1L; num44 <= num277; num44++)
				{
					value = arrstr_SymbolA[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolA[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolA[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolA[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolA[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolA[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolA[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				long num278 = num271;
				for (long num44 = 1L; num44 <= num278; num44++)
				{
					value = arrstr_SymbolM[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolM[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolM[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolM[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolM[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolM[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolM[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				long num279 = num272;
				for (long num44 = 1L; num44 <= num279; num44++)
				{
					value = arrstr_SymbolT[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolT[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolT[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolT[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolT[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolT[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolT[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				long num280 = num273;
				for (long num44 = 1L; num44 <= num280; num44++)
				{
					value = arrstr_SymbolZ[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolZ[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolZ[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolZ[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolZ[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolZ[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolZ[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				long num281 = num274;
				for (long num44 = 1L; num44 <= num281; num44++)
				{
					value = arrstr_SymbolDB[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolDB[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolDB[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolDB[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolDB[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolDB[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolDB[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				long num282 = num275;
				for (long num44 = 1L; num44 <= num282; num44++)
				{
					value = arrstr_SymbolBlock[1, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolBlock[2, (int)num44];
					AwlZielDatei.WriteLine(value);
					value = arrstr_SymbolBlock[3, (int)num44];
					AwlZielDatei.WriteLine(value);
					num9 = 0L;
					long num41 = 10L;
					do
					{
						if (Operators.CompareString(arrstr_SymbolBlock[(int)num41, (int)num44], null, TextCompare: false) != 0)
						{
							num9++;
						}
						num41++;
					}
					while (num41 <= 19);
					value = "Number of comments: " + Conversions.ToString(num9);
					AwlZielDatei.WriteLine(value);
					if (Operators.CompareString(arrstr_SymbolBlock[10, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[10, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[11, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[11, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[12, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[12, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[13, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[13, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[14, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[14, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[15, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[15, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[16, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[16, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[17, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[17, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[18, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[18, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
					if (Operators.CompareString(arrstr_SymbolBlock[19, (int)num44], null, TextCompare: false) != 0)
					{
						value = arrstr_SymbolBlock[19, (int)num44];
						AwlZielDatei.WriteLine(value);
					}
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				value = " ";
				AwlZielDatei.WriteLine(value);
				value = "DATA_BLOCK IF_9";
				AwlZielDatei.WriteLine(value);
				value = "TITLE = Datablock options DiagGen";
				AwlZielDatei.WriteLine(value);
				value = "Number of Data: 44";
				AwlZielDatei.WriteLine(value);
				value = "Project Language = ";
				if (_bPlnGer)
				{
					value = "Project Language = German";
				}
				if (_bPlnEng)
				{
					value = "Project Language = English";
				}
				if (_bPlnSpa)
				{
					value = "Project Language = Spanish";
				}
				if (_bPlnPor)
				{
					value = "Project Language = Portuguese";
				}
				if (_bPlnIta)
				{
					value = "Project Language = Italian";
				}
				if (_bPlnFle)
				{
					value = "Project Language = Flemish";
				}
				if (_bPlnFre)
				{
					value = "Project Language = French";
				}
				if (_bPlnOth)
				{
					value = "Project Language = Polnish";
				}
				if (_bPlnTur)
				{
					value = "Project Language = Turkish";
				}
				if (_bPlnBul)
				{
					value = "Project Language = Bulgarian";
				}
				AwlZielDatei.WriteLine(value);
				value = ((!_bPMCNo) ? "Generate PMC Messages Yes" : "Generate PMC Messages No");
				AwlZielDatei.WriteLine(value);
				value = "PMC Language ";
				if (_bPMCGer)
				{
					value = "PMC Language = German";
				}
				if (_bPMCEng)
				{
					value = "PMC Language = English";
				}
				if (_bPMCSpa)
				{
					value = "PMC Language = Spanish";
				}
				if (_bPMCPor)
				{
					value = "PMC Language = Portuguese";
				}
				if (_bPMCIta)
				{
					value = "PMC Language = Italian";
				}
				if (_bPMCFle)
				{
					value = "PMC Language = Flemish";
				}
				if (_bPMCFre)
				{
					value = "PMC Language = French";
				}
				if (_bPMCOth)
				{
					value = "PMC Language = Polnish";
				}
				if (_bPMCTur)
				{
					value = "PMC Language = Turkish";
				}
				if (_bPMCBul)
				{
					value = "PMC Language = Bulgarian";
				}
				AwlZielDatei.WriteLine(value);
				value = ((!_bSeq_CatNo) ? "Generate Seq_Category Yes" : "Generate Seq_Category No");
				AwlZielDatei.WriteLine(value);
				value = ((!bEXT_SYNCNo) ? "Generate EXT_SYNC Yes" : "Generate EXT_SYNC No");
				AwlZielDatei.WriteLine(value);
				value = ((!bCrossRefNo) ? "Generate extended Cross reference Yes" : "Generate extended Cross reference No");
				AwlZielDatei.WriteLine(value);
				value = ((!_bTextlistNo) ? "Generate Textlist Yes" : "Generate Textlist No");
				AwlZielDatei.WriteLine(value);
				value = "_bMneGer = " + Conversions.ToString(MySettingsProperty.Settings.MneGer);
				AwlZielDatei.WriteLine(value);
				value = "_bMneInt = " + Conversions.ToString(MySettingsProperty.Settings.MneInt);
				AwlZielDatei.WriteLine(value);
				value = "_sTextLng = " + MySettingsProperty.Settings.language;
				AwlZielDatei.WriteLine(value);
				value = "_bPlnGer = " + Conversions.ToString(MySettingsProperty.Settings.PlnGer);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnEng = " + Conversions.ToString(MySettingsProperty.Settings.PlnEng);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnSpa = " + Conversions.ToString(MySettingsProperty.Settings.PlnSpa);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnPor = " + Conversions.ToString(MySettingsProperty.Settings.PlnPor);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnIta = " + Conversions.ToString(MySettingsProperty.Settings.PlnIta);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnFle = " + Conversions.ToString(MySettingsProperty.Settings.PlnFle);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnFre = " + Conversions.ToString(MySettingsProperty.Settings.PlnFre);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnOth = " + Conversions.ToString(MySettingsProperty.Settings.PlnOth);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnTur = " + Conversions.ToString(MySettingsProperty.Settings.PlnTur);
				AwlZielDatei.WriteLine(value);
				value = "_bPlnBul = " + Conversions.ToString(MySettingsProperty.Settings.PlnBul);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCNo = " + Conversions.ToString(MySettingsProperty.Settings.PMCNo);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCYes = " + Conversions.ToString(MySettingsProperty.Settings.PMCYes);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCGer = " + Conversions.ToString(MySettingsProperty.Settings.PMCGer);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCEng = " + Conversions.ToString(MySettingsProperty.Settings.PMCEng);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCSpa = " + Conversions.ToString(MySettingsProperty.Settings.PMCSpa);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCPor = " + Conversions.ToString(MySettingsProperty.Settings.PMCPor);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCIta = " + Conversions.ToString(MySettingsProperty.Settings.PMCIta);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCFle = " + Conversions.ToString(MySettingsProperty.Settings.PMCFle);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCFre = " + Conversions.ToString(MySettingsProperty.Settings.PMCFre);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCOth = " + Conversions.ToString(MySettingsProperty.Settings.PMCOth);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCTur = " + Conversions.ToString(MySettingsProperty.Settings.PMCTur);
				AwlZielDatei.WriteLine(value);
				value = "_bPMCBul = " + Conversions.ToString(MySettingsProperty.Settings.PMCBul);
				AwlZielDatei.WriteLine(value);
				value = "_bSeq_CatNo = " + Conversions.ToString(MySettingsProperty.Settings.Seq_CatNo);
				AwlZielDatei.WriteLine(value);
				value = "_bSeq_CatYes = " + Conversions.ToString(MySettingsProperty.Settings.Seq_CatYes);
				AwlZielDatei.WriteLine(value);
				value = "_bEXT_SYNCNo = " + Conversions.ToString(MySettingsProperty.Settings.EXT_SYNCNo);
				AwlZielDatei.WriteLine(value);
				value = "_bEXT_SYNCYes = " + Conversions.ToString(MySettingsProperty.Settings.EXT_SYNCYes);
				AwlZielDatei.WriteLine(value);
				value = "_bCrossRefNo = " + Conversions.ToString(MySettingsProperty.Settings.CrossRefNo);
				AwlZielDatei.WriteLine(value);
				value = "_bCrossRefYes = " + Conversions.ToString(MySettingsProperty.Settings.CrossRefYes);
				AwlZielDatei.WriteLine(value);
				value = "_bTextlistNo = " + Conversions.ToString(MySettingsProperty.Settings.TextlistNo);
				AwlZielDatei.WriteLine(value);
				value = "_bTextlistYes = " + Conversions.ToString(MySettingsProperty.Settings.TextlistYes);
				AwlZielDatei.WriteLine(value);
				value = "NoOfMaxPartsPerLADNetwork = " + Conversions.ToString(MySettingsProperty.Settings.NoOfMaxPartsPerLADNetwork);
				AwlZielDatei.WriteLine(value);
				value = "NoOfMaxWiresPerLADNetwork = " + Conversions.ToString(MySettingsProperty.Settings.NoOfMaxWiresPerLADNetwork);
				AwlZielDatei.WriteLine(value);
				value = "NoOfMaxSTLLinesPerCrossReference = " + Conversions.ToString(MySettingsProperty.Settings.NoOfMaxSTLLinesPerCrossReference);
				AwlZielDatei.WriteLine(value);
				value = "NoOfMaxSTLLinesPerNetwork = " + Conversions.ToString(MySettingsProperty.Settings.NoOfMaxSTLLinesPerNetwork);
				AwlZielDatei.WriteLine(value);
				value = "KEYWORDs";
				AwlZielDatei.WriteLine(value);
				long num283 = num19;
				for (num4 = 0L; num4 <= num283; num4++)
				{
					value = arg_arrstr_KeyWords[(int)num4];
					AwlZielDatei.WriteLine(value);
				}
				value = "END_DATA_BLOCK";
				AwlZielDatei.WriteLine(value);
				value = " ";
				AwlZielDatei.WriteLine(value);
				strInfoUBound = "UBound arrstrFB(" + Conversions.ToString(Information.UBound(arrstrFB)) + "," + Conversions.ToString(Information.UBound(arrstrFB, 2)) + ")\r\nUBound arrstrFBInfo(" + Conversions.ToString(Information.UBound(arrstrFBInfo)) + "," + Conversions.ToString(Information.UBound(arrstrFBInfo, 2)) + ")\r\nUBound arrstrFBInfoZ(" + Conversions.ToString(Information.UBound(arrstrFBInfoZ)) + "," + Conversions.ToString(Information.UBound(arrstrFBInfoZ, 2)) + ")\r\nUBound ReDim arrlngFBInfo(" + Conversions.ToString(Information.UBound(arrlngFBInfo)) + "," + Conversions.ToString(Information.UBound(arrlngFBInfo, 2)) + ")\r\nUBound arrlngFBInfoZ(" + Conversions.ToString(Information.UBound(arrlngFBInfoZ)) + "," + Conversions.ToString(Information.UBound(arrlngFBInfoZ, 2)) + ")\r\nUBound arrstrSKInfo(" + Conversions.ToString(Information.UBound(arrstrSKInfo)) + "," + Conversions.ToString(Information.UBound(arrstrSKInfo, 2)) + ")\r\nUBound arrstrSKInfoZ(" + Conversions.ToString(Information.UBound(arrstrSKInfoZ)) + "," + Conversions.ToString(Information.UBound(arrstrSKInfoZ, 2)) + ")\r\nUBound arrlngSKInfo(" + Conversions.ToString(Information.UBound(arrlngSKInfo)) + "," + Conversions.ToString(Information.UBound(arrlngSKInfo, 2)) + ")\r\nUBound arrlngSKInfoZ(" + Conversions.ToString(Information.UBound(arrlngSKInfoZ)) + "," + Conversions.ToString(Information.UBound(arrlngSKInfoZ, 2)) + ")";
				InfoZielDatei.WriteLine(strInfoUBound);
				now = DateTime.Now;
				value = "Number of max parts per LAD network=" + Conversions.ToString(lngNoOfMaxPartsPerLADNetwork) + "; number of max wires per LAD network=" + Conversions.ToString(lngNoOfMaxWiresPerLADNetwork);
				AwlZielDatei.WriteLine(value);
				value = " ";
				AwlZielDatei.WriteLine(value);
				SDFZielDatei.WriteLine(value);
				InfoZielDatei.WriteLine(value);
				LogZielDatei.WriteLine(value);
				ErrorZielDatei.WriteLine(value);
				value = Conversions.ToString(now) + "  Generate with " + strApplicationProductNameVersion;
				AwlZielDatei.WriteLine(value);
				SDFZielDatei.WriteLine(value);
				InfoZielDatei.WriteLine(value);
				LogZielDatei.WriteLine(value);
				ErrorZielDatei.WriteLine(value);
				if (flag)
				{
					AddListboxDetail(value, Clear: false);
				}
				AwlZielDatei.Close();
				SDFZielDatei.Close();
				InfoZielDatei.Close();
				LogZielDatei.Close();
				ErrorZielDatei.Close();
				num2 = 150L;
				num9 = 0L;
				long num284 = arrlngFBInfoZ[137, 0];
				for (num4 = 1L; num4 <= num284; num4 += 2)
				{
					if (Operators.CompareString(arrstrFBInfoZ[137, (int)num4], "x", TextCompare: false) != 0)
					{
						num9++;
					}
				}
				strMessagebox1 = "";
				if (num9 > 0)
				{
					StreamWriter streamWriter9 = new StreamWriter(path4, append: false, Encoding.Default);
					num2 = 151L;
					long num285 = arrlngFBInfoZ[137, 0];
					for (num4 = 1L; num4 <= num285; num4 += 2)
					{
						if (Operators.CompareString(arrstrFBInfoZ[137, (int)num4], "x", TextCompare: false) != 0)
						{
							if (Strings.Len(arrstrFBInfoZ[137, (int)num4]) >= 9)
							{
								string text22 = Strings.Mid(arrstrFBInfoZ[137, (int)num4], 9, Strings.Len(arrstrFBInfoZ[137, (int)num4]) - 8);
								value = "FB" + Strings.Left(arrstrFBInfoZ[137, (int)num4], 4) + " network" + text22 + ": " + arrstrFBInfoZ[137, (int)(num4 + 1)];
							}
							else
							{
								value = "FB" + Strings.Left(arrstrFBInfoZ[137, (int)num4], 4) + ": " + arrstrFBInfoZ[137, (int)(num4 + 1)];
							}
							streamWriter9.WriteLine(value);
						}
					}
					value = " ";
					streamWriter9.WriteLine(value);
					value = Conversions.ToString(now) + "  Generate with " + strApplicationProductNameVersion;
					streamWriter9.WriteLine(value);
					streamWriter9.Close();
					strMessagebox1 = "Warning optimized data access in sequence- and messageblocks: \r\nCheck OptimizedDataAccess_LogFile.txt and change PLC Programming";
				}
				StreamReader streamReader = new StreamReader(text11);
				long num286 = 0L;
				while (streamReader.Peek() >= 0)
				{
					string text36 = streamReader.ReadLine();
					num286++;
				}
				streamReader.Close();
				strMessagebox2 = "";
				if (num286 < 3)
				{
					if (MyProject.Computer.FileSystem.FileExists(text11))
					{
						MyProject.Computer.FileSystem.DeleteFile(text11);
					}
				}
				else
				{
					strMessagebox2 = "Warning Messageblock: \r\nMultiple programmed message_no.x\r\nCheck Message_LogFile.txt and change PLC Programming";
				}
				StreamReader streamReader2 = new StreamReader(text12);
				num286 = 0L;
				while (streamReader2.Peek() >= 0)
				{
					string text36 = streamReader2.ReadLine();
					num286++;
				}
				streamReader2.Close();
				strMessagebox3 = "";
				if (num286 < 3)
				{
					if (MyProject.Computer.FileSystem.FileExists(text12))
					{
						MyProject.Computer.FileSystem.DeleteFile(text12);
					}
				}
				else
				{
					strMessagebox3 = "Generating with warnings: \r\nCheck Warning_LogFile.txt ";
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				string text51 = default;
				string text52 = default;
				string text3 = "Error: 301," + Conversions.ToString(num2) + text51 + text52 + ": " + ex10.Message;
				AddListboxDetail(text3, Clear: false);
				AddListBoxStatus(text3, Clear: false);
				MessageBox.Show(text3);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void FillOperandPerNW(ref string[] arg_arrstrOperandSK, ref long[,] arg_arrlngOperandInfoSK, string arg_Typ, int arg_intFBNr, int arg_intNWNr, string arg_strAWLZeile)
	{
		checked
		{
			try
			{
				if (arg_intNWNr < 0 || Strings.Len(arg_strAWLZeile) < 22 || Operators.CompareString(arg_strAWLZeile, "NETWORK", TextCompare: false) == 0 || Operators.CompareString(Strings.Left(arg_strAWLZeile, 2), "//", TextCompare: false) == 0)
				{
					return;
				}
				int num;
				bool flag;
				if (Operators.CompareString(Strings.Left(arg_strAWLZeile, 6), "      ", TextCompare: false) == 0)
				{
					num = 13;
				}
				else
				{
					flag = false;
					int num2 = Strings.Len(arg_strAWLZeile);
					int i;
					for (i = 1; i <= num2; i++)
					{
						if (Operators.CompareString(Strings.Mid(arg_strAWLZeile, i, 1), ":", TextCompare: false) == 0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						num = ((i <= 5) ? 13 : (i + 8));
					}
					else
					{
						num = 13;
					}
				}
				int num3 = Strings.InStr(arg_strAWLZeile, ";") - 1 - num + 1;
				if (num3 <= 0)
				{
					return;
				}
				string text = Strings.Mid(arg_strAWLZeile, num, num3);
				switch (Strings.Left(text, 1))
				{
				case "E":
					text = "I" + Strings.Right(text, Strings.Len(text) - 1);
					break;
				case "A":
					text = "Q" + Strings.Right(text, Strings.Len(text) - 1);
					break;
				case "Z":
					text = "C" + Strings.Right(text, Strings.Len(text) - 1);
					break;
				}
				if (Operators.CompareString(arg_Typ, "SK", TextCompare: false) == 0)
				{
					arg_arrlngOperandInfoSK[0, arg_intFBNr + 400] = 1L;
				}
				else
				{
					arg_arrlngOperandInfoSK[0, arg_intFBNr + 400] = 2L;
				}
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					return;
				}
				flag = false;
				int num4 = (int)arg_arrlngOperandInfoSK[arg_intFBNr, arg_intNWNr];
				int num5 = (int)arg_arrlngOperandInfoSK[arg_intFBNr + 400, arg_intNWNr];
				for (int i = num4; i <= num5; i++)
				{
					if (Operators.CompareString(arg_arrstrOperandSK[i], text, TextCompare: false) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					long num6 = Conversions.ToLong(arg_arrstrOperandSK[0]) + 1;
					arg_arrstrOperandSK[0] = Conversions.ToString(num6);
					long num7 = Information.UBound(arg_arrstrOperandSK);
					if (num7 - 10 < num6)
					{
						arg_arrstrOperandSK = (string[])Utils.CopyArray(arg_arrstrOperandSK, new string[(int)(num7 + 5000) + 1]);
					}
					num7 = Information.UBound(arg_arrlngOperandInfoSK, 2);
					if (num7 - 10 < arg_intNWNr)
					{
						arg_arrlngOperandInfoSK = (long[,])Utils.CopyArray(arg_arrlngOperandInfoSK, new long[(int)arg_arrlngOperandInfoSK[0, 0] + 1, (int)(num7 + 1000) + 1]);
					}
					if (arg_arrlngOperandInfoSK[0, arg_intFBNr] != arg_intNWNr)
					{
						arg_arrlngOperandInfoSK[arg_intFBNr, arg_intNWNr] = num6;
					}
					arg_arrlngOperandInfoSK[0, arg_intFBNr] = arg_intNWNr;
					arg_arrlngOperandInfoSK[arg_intFBNr + 400, arg_intNWNr] = num6;
					arg_arrstrOperandSK[(int)num6] = text;
					if (arg_intFBNr == 30)
					{
						arg_intFBNr = arg_intFBNr;
					}
					if (arg_arrlngOperandInfoSK[0, 801] < arg_intFBNr)
					{
						arg_arrlngOperandInfoSK[0, 801] = arg_intFBNr;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void SKAnalyse(ref long[,] argarrlngSKAnalyseE, ref long[,] argarrlngSKAnalyseA, ref long[,] argarrlngSKAnalyseM, ref long[,] argarrlngSKAnalyseT, ref long[,] argarrlngSKAnalyseZ, ref long[,] argarrlngSKAnalyseDBNr, ref long[,] argarrlngSKAnalyseDBByte, string argstrAWLZeile, long argintSK, string argstrTyp, string argstrUDTVariablenName, ref string[] arg_arrstrUDT99XName, ref string[] arg_arrstrUDT99XDataType, ref long[] arg_arrlngUDT99XByte)
	{
		if (!((Strings.Len(argstrAWLZeile) > 18) & (Operators.CompareString(Strings.Left(argstrAWLZeile, 5), "TITLE", TextCompare: false) != 0) & (Operators.CompareString(Strings.Left(argstrAWLZeile, 2), "//", TextCompare: false) != 0) & (Strings.InStr(argstrAWLZeile, "FUNCTION_BLOCK") == 0)))
		{
			return;
		}
		checked
		{
			switch (Strings.Mid(argstrAWLZeile, 13, 1))
			{
			case "E":
			case "I":
				FillSKAnalyseBytes(ref argarrlngSKAnalyseE, argstrAWLZeile, (int)argintSK, "E");
				break;
			case "A":
			case "Q":
				FillSKAnalyseBytes(ref argarrlngSKAnalyseA, argstrAWLZeile, (int)argintSK, "A");
				break;
			case "M":
				FillSKAnalyseBytes(ref argarrlngSKAnalyseM, argstrAWLZeile, (int)argintSK, "M");
				break;
			case "T":
				FillSKAnalyseBytes(ref argarrlngSKAnalyseT, argstrAWLZeile, (int)argintSK, "T");
				break;
			case "Z":
			case "C":
				FillSKAnalyseBytes(ref argarrlngSKAnalyseZ, argstrAWLZeile, (int)argintSK, "Z");
				break;
			case "D":
				FillSKAnalyseBytesDB(ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, argstrAWLZeile, (int)argintSK);
				break;
			case "#":
			{
				string text = "";
				string text2 = argstrUDTVariablenName;
				_ = arg_arrstrUDT99XName[1];
				string text3 = "";
				string text4 = "";
				string value = Conversions.ToString(Strings.InStr(argstrAWLZeile, "#"));
				bool flag = false;
				int num = Conversions.ToInteger(value);
				int num2 = Strings.Len(argstrAWLZeile);
				for (int i = num; i <= num2; i++)
				{
					text2 = Strings.Mid(argstrAWLZeile, i, 1);
					if (Operators.CompareString(text2, ";", TextCompare: false) == 0)
					{
						break;
					}
					if (flag)
					{
						text3 += text2;
					}
					if (Operators.CompareString(text2, ".", TextCompare: false) == 0)
					{
						flag = true;
					}
				}
				int num3 = Information.UBound(arg_arrstrUDT99XName);
				long num4 = default;
				for (int i = 1; i <= num3; i++)
				{
					if (Operators.CompareString(text3, arg_arrstrUDT99XName[i], TextCompare: false) == 0)
					{
						num4 = arg_arrlngUDT99XByte[i];
						text4 = arg_arrstrUDT99XDataType[i];
						break;
					}
				}
				long num5 = 1000 + argintSK;
				long num6 = num4;
				switch (text4)
				{
				case "Bool":
				case "Byte":
				case "Char":
				case "SInt":
				case "USInt":
					text = "      =     DB" + Conversions.ToString(num5) + ".DBB" + Conversions.ToString(num6) + "; ";
					break;
				case "Word":
				case "Int":
				case "UInt":
				case "S5Time":
					text = "      =     DB" + Conversions.ToString(num5) + ".DBW" + Conversions.ToString(num6) + "; ";
					break;
				default:
					text = "      =     DB" + Conversions.ToString(num5) + ".DBD" + Conversions.ToString(num6) + "; ";
					break;
				}
				FillSKAnalyseBytesDB(ref argarrlngSKAnalyseDBNr, ref argarrlngSKAnalyseDBByte, text, (int)argintSK);
				break;
			}
			}
		}
	}

	private void FillSKAnalyseBytes(ref long[,] arrlngSKAnalyse, string strAWLZeile, int intSK, string strTyp)
	{
		checked
		{
			try
			{
				string left = "";
				switch (Strings.Mid(strAWLZeile, 13, 1))
				{
				case "E":
				case "I":
				case "A":
				case "Q":
				case "M":
					left = Strings.Mid(strAWLZeile, 14, 1);
					break;
				}
				long num = arrlngSKAnalyse[intSK, 0];
				bool flag = false;
				bool flag2 = false;
				string text = "";
				long num2 = Strings.Len(strAWLZeile);
				for (long num3 = 13L; num3 <= num2; num3++)
				{
					if (Operators.CompareString(Strings.Mid(strAWLZeile, (int)num3, 1), " ", TextCompare: false) == 0)
					{
						flag = true;
					}
					if (flag & (Operators.CompareString(Strings.Mid(strAWLZeile, (int)num3, 1), " ", TextCompare: false) != 0))
					{
						string left2 = Strings.Mid(strAWLZeile, (int)num3, 1);
						if (Operators.CompareString(left2, "0", TextCompare: false) < 0 || Operators.CompareString(left2, "9", TextCompare: false) > 0)
						{
							flag2 = true;
							break;
						}
						text += Strings.Mid(strAWLZeile, (int)num3, 1);
					}
				}
				long num4 = default;
				long num6;
				if (flag2)
				{
					num4 = (long)Math.Round(Conversion.Val(text));
					if (num == 0L)
					{
						num++;
						arrlngSKAnalyse[intSK, 0] = num;
						arrlngSKAnalyse[intSK, (int)num] = num4;
					}
					else
					{
						flag2 = false;
						long num5 = num;
						for (long num3 = 1L; num3 <= num5; num3++)
						{
							if (arrlngSKAnalyse[intSK, (int)num3] == num4)
							{
								flag2 = true;
							}
						}
						if (!flag2)
						{
							num6 = 0L;
							long num7 = num;
							for (long num3 = 1L; num3 <= num7; num3++)
							{
								if (num4 < arrlngSKAnalyse[intSK, (int)num3])
								{
									num6 = num3;
									break;
								}
							}
							if (num6 > 0)
							{
								long num8 = num;
								long num9 = num6;
								for (long num3 = num8; num3 >= num9; num3 += -1)
								{
									arrlngSKAnalyse[intSK, (int)(num3 + 1)] = arrlngSKAnalyse[intSK, (int)num3];
								}
							}
							else
							{
								num6 = num + 1;
							}
							num++;
							arrlngSKAnalyse[intSK, 0] = num;
							arrlngSKAnalyse[intSK, (int)num6] = num4;
						}
					}
				}
				if ((Operators.CompareString(left, "W", TextCompare: false) == 0) | (Operators.CompareString(left, "D", TextCompare: false) == 0))
				{
					num4++;
					flag2 = false;
					long num10 = num;
					for (long num3 = 1L; num3 <= num10; num3++)
					{
						if (arrlngSKAnalyse[intSK, (int)num3] == num4)
						{
							flag2 = true;
						}
					}
					if (!flag2)
					{
						num6 = 0L;
						long num11 = num;
						for (long num3 = 1L; num3 <= num11; num3++)
						{
							if (num4 < arrlngSKAnalyse[intSK, (int)num3])
							{
								num6 = num3;
								break;
							}
						}
						if (num6 > 0)
						{
							long num12 = num;
							long num13 = num6;
							for (long num3 = num12; num3 >= num13; num3 += -1)
							{
								arrlngSKAnalyse[intSK, (int)(num3 + 1)] = arrlngSKAnalyse[intSK, (int)num3];
							}
						}
						else
						{
							num6 = num + 1;
						}
						num++;
						arrlngSKAnalyse[intSK, 0] = num;
						arrlngSKAnalyse[intSK, (int)num6] = num4;
					}
				}
				if (Operators.CompareString(left, "D", TextCompare: false) != 0)
				{
					return;
				}
				num4++;
				flag2 = false;
				long num14 = num;
				for (long num3 = 1L; num3 <= num14; num3++)
				{
					if (arrlngSKAnalyse[intSK, (int)num3] == num4)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					num6 = 0L;
					long num15 = num;
					for (long num3 = 1L; num3 <= num15; num3++)
					{
						if (num4 < arrlngSKAnalyse[intSK, (int)num3])
						{
							num6 = num3;
							break;
						}
					}
					if (num6 > 0)
					{
						long num16 = num;
						long num17 = num6;
						for (long num3 = num16; num3 >= num17; num3 += -1)
						{
							arrlngSKAnalyse[intSK, (int)(num3 + 1)] = arrlngSKAnalyse[intSK, (int)num3];
						}
					}
					else
					{
						num6 = num + 1;
					}
					num++;
					arrlngSKAnalyse[intSK, 0] = num;
					arrlngSKAnalyse[intSK, (int)num6] = num4;
				}
				num4++;
				flag2 = false;
				long num18 = num;
				for (long num3 = 1L; num3 <= num18; num3++)
				{
					if (arrlngSKAnalyse[intSK, (int)num3] == num4)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					return;
				}
				num6 = 0L;
				long num19 = num;
				for (long num3 = 1L; num3 <= num19; num3++)
				{
					if (num4 < arrlngSKAnalyse[intSK, (int)num3])
					{
						num6 = num3;
						break;
					}
				}
				if (num6 > 0)
				{
					long num20 = num;
					long num21 = num6;
					for (long num3 = num20; num3 >= num21; num3 += -1)
					{
						arrlngSKAnalyse[intSK, (int)(num3 + 1)] = arrlngSKAnalyse[intSK, (int)num3];
					}
				}
				else
				{
					num6 = num + 1;
				}
				num++;
				arrlngSKAnalyse[intSK, 0] = num;
				arrlngSKAnalyse[intSK, (int)num6] = num4;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void FillSKAnalyseBytesDB(ref long[,] arrlngSKAnalyseDBNr, ref long[,] arrlngSKAnalyseDBByte, string strAWLZeile, int intSK)
	{
		checked
		{
			try
			{
				long num = arrlngSKAnalyseDBByte[intSK, 0];
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				string text = "";
				string text2 = "";
				int num2 = Strings.InStr(strAWLZeile, ".DB");
				string left = Strings.Mid(strAWLZeile, num2 + 3, 1);
				long num3 = Strings.Len(strAWLZeile);
				bool flag5 = default;
				for (long num4 = 13L; num4 <= num3; num4++)
				{
					Strings.Len(strAWLZeile);
					Strings.Mid(strAWLZeile, (int)num4, 1);
					string left2 = Strings.Mid(strAWLZeile, (int)num4, 1);
					if (Operators.CompareString(left2, "0", TextCompare: false) >= 0 && Operators.CompareString(left2, "9", TextCompare: false) <= 0)
					{
						flag = true;
						if (flag & !flag2)
						{
							text2 += Strings.Mid(strAWLZeile, (int)num4, 1);
						}
						if (flag & flag2)
						{
							flag3 = true;
							text += Strings.Mid(strAWLZeile, (int)num4, 1);
						}
					}
					else
					{
						if (flag)
						{
							flag2 = true;
						}
						if (flag3)
						{
							flag5 = true;
							break;
						}
					}
				}
				if (!(flag2 & flag5))
				{
					return;
				}
				long num5 = (long)Math.Round(Conversion.Val(text2));
				long num6 = (long)Math.Round(Conversion.Val(text));
				long num8;
				if (num == 0L)
				{
					num++;
					arrlngSKAnalyseDBNr[intSK, 0] = num;
					arrlngSKAnalyseDBByte[intSK, 0] = num;
					arrlngSKAnalyseDBNr[intSK, (int)num] = num5;
					arrlngSKAnalyseDBByte[intSK, (int)num] = num6;
				}
				else
				{
					flag4 = false;
					long num7 = num;
					for (long num4 = 1L; num4 <= num7; num4++)
					{
						if ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (arrlngSKAnalyseDBByte[intSK, (int)num4] == num6))
						{
							flag4 = true;
						}
					}
					if (!flag4)
					{
						num8 = 0L;
						long num9 = num;
						for (long num4 = 1L; num4 <= num9; num4++)
						{
							if ((num5 < arrlngSKAnalyseDBNr[intSK, (int)num4]) | ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (num6 < arrlngSKAnalyseDBByte[intSK, (int)num4])))
							{
								num8 = num4;
								break;
							}
						}
						if (num8 > 0)
						{
							long num10 = num;
							long num11 = num8;
							for (long num4 = num10; num4 >= num11; num4 += -1)
							{
								arrlngSKAnalyseDBNr[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBNr[intSK, (int)num4];
								arrlngSKAnalyseDBByte[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBByte[intSK, (int)num4];
							}
						}
						else
						{
							num8 = num + 1;
						}
						num++;
						arrlngSKAnalyseDBByte[intSK, 0] = num;
						arrlngSKAnalyseDBNr[intSK, 0] = num;
						arrlngSKAnalyseDBNr[intSK, (int)num8] = num5;
						arrlngSKAnalyseDBByte[intSK, (int)num8] = num6;
					}
				}
				if ((Operators.CompareString(left, "W", TextCompare: false) == 0) | (Operators.CompareString(left, "D", TextCompare: false) == 0))
				{
					num6++;
					flag4 = false;
					long num12 = num;
					for (long num4 = 1L; num4 <= num12; num4++)
					{
						if ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (arrlngSKAnalyseDBByte[intSK, (int)num4] == num6))
						{
							flag4 = true;
						}
					}
					if (!flag4)
					{
						num8 = 0L;
						long num13 = num;
						for (long num4 = 1L; num4 <= num13; num4++)
						{
							if ((num5 < arrlngSKAnalyseDBNr[intSK, (int)num4]) | ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (num6 < arrlngSKAnalyseDBByte[intSK, (int)num4])))
							{
								num8 = num4;
								break;
							}
						}
						if (num8 > 0)
						{
							long num14 = num;
							long num15 = num8;
							for (long num4 = num14; num4 >= num15; num4 += -1)
							{
								arrlngSKAnalyseDBNr[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBNr[intSK, (int)num4];
								arrlngSKAnalyseDBByte[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBByte[intSK, (int)num4];
							}
						}
						else
						{
							num8 = num + 1;
						}
						num++;
						arrlngSKAnalyseDBByte[intSK, 0] = num;
						arrlngSKAnalyseDBNr[intSK, 0] = num;
						arrlngSKAnalyseDBNr[intSK, (int)num8] = num5;
						arrlngSKAnalyseDBByte[intSK, (int)num8] = num6;
					}
				}
				if (Operators.CompareString(left, "D", TextCompare: false) != 0)
				{
					return;
				}
				num6++;
				flag4 = false;
				long num16 = num;
				for (long num4 = 1L; num4 <= num16; num4++)
				{
					if ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (arrlngSKAnalyseDBByte[intSK, (int)num4] == num6))
					{
						flag4 = true;
					}
				}
				if (!flag4)
				{
					num8 = 0L;
					long num17 = num;
					for (long num4 = 1L; num4 <= num17; num4++)
					{
						if ((num5 < arrlngSKAnalyseDBNr[intSK, (int)num4]) | ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (num6 < arrlngSKAnalyseDBByte[intSK, (int)num4])))
						{
							num8 = num4;
							break;
						}
					}
					if (num8 > 0)
					{
						long num18 = num;
						long num19 = num8;
						for (long num4 = num18; num4 >= num19; num4 += -1)
						{
							arrlngSKAnalyseDBNr[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBNr[intSK, (int)num4];
							arrlngSKAnalyseDBByte[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBByte[intSK, (int)num4];
						}
					}
					else
					{
						num8 = num + 1;
					}
					num++;
					arrlngSKAnalyseDBByte[intSK, 0] = num;
					arrlngSKAnalyseDBNr[intSK, 0] = num;
					arrlngSKAnalyseDBNr[intSK, (int)num8] = num5;
					arrlngSKAnalyseDBByte[intSK, (int)num8] = num6;
				}
				num6++;
				flag4 = false;
				long num20 = num;
				for (long num4 = 1L; num4 <= num20; num4++)
				{
					if ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (arrlngSKAnalyseDBByte[intSK, (int)num4] == num6))
					{
						flag4 = true;
					}
				}
				if (flag4)
				{
					return;
				}
				num8 = 0L;
				long num21 = num;
				for (long num4 = 1L; num4 <= num21; num4++)
				{
					if ((num5 < arrlngSKAnalyseDBNr[intSK, (int)num4]) | ((arrlngSKAnalyseDBNr[intSK, (int)num4] == num5) & (num6 < arrlngSKAnalyseDBByte[intSK, (int)num4])))
					{
						num8 = num4;
						break;
					}
				}
				if (num8 > 0)
				{
					long num22 = num;
					long num23 = num8;
					for (long num4 = num22; num4 >= num23; num4 += -1)
					{
						arrlngSKAnalyseDBNr[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBNr[intSK, (int)num4];
						arrlngSKAnalyseDBByte[intSK, (int)(num4 + 1)] = arrlngSKAnalyseDBByte[intSK, (int)num4];
					}
				}
				else
				{
					num8 = num + 1;
				}
				num++;
				arrlngSKAnalyseDBByte[intSK, 0] = num;
				arrlngSKAnalyseDBNr[intSK, 0] = num;
				arrlngSKAnalyseDBNr[intSK, (int)num8] = num5;
				arrlngSKAnalyseDBByte[intSK, (int)num8] = num6;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void WriteCSV(string arg_strPfadNameCSV, ref string[] arg_arrText, long arg_lngAnzZeilen)
	{
		checked
		{
			try
			{
				StreamWriter streamWriter = new StreamWriter(arg_strPfadNameCSV, append: false, Encoding.Default);
				long num = arg_lngAnzZeilen - 1;
				for (long num2 = 0L; num2 <= num; num2++)
				{
					streamWriter.WriteLine(arg_arrText[(int)num2]);
				}
				streamWriter.Close();
				streamWriter.Dispose();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BackgroundWorkerConvert_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		AddListBoxStatus("End conversion XML to SDF,AWL", Clear: false);
		blnExportDBsFinished = false;
		blnExportTextlistFinished = false;
		if (bTextlistYes)
		{
			SetProgressBarMax(1);
			SetStatusStrip("DB + HMI Textlists Import ....");
		}
		else
		{
			SetProgressBarMax(1);
			SetStatusStrip("DB Import ....");
		}
		GenerateDBs();
		GenerateTextLists();
		if (blnExportDBsFinished & blnExportTextlistFinished)
		{
			SetStatusStrip("Convert to Classic Finished", bPerformStep: true);
		}
	}

	private void btnStartTIAtoClassic_Click(object sender, EventArgs e)
	{
		object[] argument = new object[1] { ExportPath };
		BackgroundWorkerConvert.RunWorkerAsync(argument);
	}

	private void btnTagsXMLtoSDFNew_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = default;
			try
			{
				num = 0;
				string text = Conversions.ToString(DateAndTime.Now);
				string text2 = "Start Symbole XML to AWL New sdf-File";
				AddListboxDetail(text2, Clear: true);
				AddListBoxStatus(text2, Clear: true);
				string text3 = txtboxXMLFileTags.Text;
				string path = Strings.Mid(text3, 1, Strings.Len(text3) - 3) + "SDF";
				string path2 = Strings.Mid(text3, 1, Strings.Len(text3) - 4) + "_Info.txt";
				AddListboxDetail(text3, Clear: false);
				AddListboxDetail(path, Clear: false);
				AddListboxDetail(path2, Clear: false);
				num = 1;
				StreamWriter streamWriter = new StreamWriter(path, append: false, Encoding.Default);
				num = 2;
				StreamWriter streamWriter2 = new StreamWriter(path2, append: false, Encoding.Default);
				num = 3;
				streamWriter2.WriteLine(text + "   Start Symbole XML to AWL New sdf-File");
				num = 4;
				streamWriter2.WriteLine(text + "   End Symbole XML to AWL New sdf-File");
				streamWriter2.Close();
				streamWriter.Close();
				text2 = "End Symbole XML to AWL New sdf-File";
				AddListboxDetail(text2, Clear: false);
				AddListBoxStatus(text2, Clear: false);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text2 = "Error: 102," + Conversions.ToString(num) + ": " + ex2.Message;
				AddListboxDetail(text2, Clear: false);
				AddListBoxStatus(text2, Clear: false);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnTagsXMLtoSDFAdd_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = default;
			try
			{
				num = 0;
				string text = Conversions.ToString(DateAndTime.Now);
				string text2 = "Start Symbole XML to AWL Add sdf-File";
				AddListboxDetail(text2, Clear: true);
				AddListBoxStatus(text2, Clear: true);
				string text3 = txtboxXMLFileTags.Text;
				string path = Strings.Mid(text3, 1, Strings.Len(text3) - 3) + "SDF";
				string path2 = Strings.Mid(text3, 1, Strings.Len(text3) - 4) + "_Info.txt";
				AddListboxDetail(text3, Clear: false);
				AddListboxDetail(path, Clear: false);
				AddListboxDetail(path2, Clear: false);
				num = 1;
				StreamWriter streamWriter = new StreamWriter(path, append: true, Encoding.Default);
				num = 2;
				StreamWriter streamWriter2 = new StreamWriter(path2, append: false, Encoding.Default);
				num = 3;
				streamWriter2.WriteLine(text + "   Start Symbole XML to AWL Add sdf-File");
				num = 4;
				streamWriter2.WriteLine(text + "   End Symbole XML to AWL Add sdf-File");
				streamWriter2.Close();
				streamWriter.Close();
				text2 = "End Symbole XML to AWL Add sdf-File";
				AddListboxDetail(text2, Clear: false);
				AddListBoxStatus(text2, Clear: false);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text2 = "Error: 103," + Conversions.ToString(num) + ": " + ex2.Message;
				AddListboxDetail(text2, Clear: false);
				AddListBoxStatus(text2, Clear: false);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnFBsXMLtoAWL_Click(object sender, EventArgs e)
	{
		_ = new string[2, 2, 2];
		_ = new string[2, 2];
		int num = 150;
		_ = new string[514, 21];
		_ = new string[2001, 21];
		checked
		{
			_ = new string[num + 1, 40001];
			_ = new string[num + 1, 40001];
			_ = new long[num + 1, 40001];
			_ = new string[256, 256];
			int num2 = default;
			try
			{
				num2 = 0;
				_ = new string[1001];
				_ = new string[1001];
				_ = new string[1001];
				_ = new string[1001];
				_ = new string[1001];
				_ = new string[256, 513, 513];
				_ = new string[256, 513];
				_ = new string[num + 1, 151];
				_ = new long[num + 1, 151];
				int num3 = 2000;
				int num4 = 803;
				(new string[50001])[0] = "0";
				(new long[num4 + 1, num3 + 1])[0, 0] = num4;
				_ = new string[41]
				{
					"2022-02-24", "KEYWORD_1", "KEYWORD_2", "KEYWORD_3", "KEYWORD_4", "KEYWORD_5", "KEYWORD_6", "KEYWORD_7", "sequence", "message",
					"KEYWORD_10", "KEYWORD_11", "KEYWORD_12", "KEYWORD_13", "KEYWORD_14", "KEYWORD_15", "KEYWORD_16", "KEYWORD_17", "KEYWORD_18", "KEYWORD_19",
					"KEYWORD_20", "KEYWORD_21", "KEYWORD_22", "KEYWORD_23", "KEYWORD_24", "KEYWORD_25", "KEYWORD_26", "KEYWORD_27", "KEYWORD_28", "KEYWORD_29",
					"KEYWORD_30", "KEYWORD_31", "KEYWORD_32", "KEYWORD_33", "KEYWORD_34", "KEYWORD_35", "KEYWORD_36", "KEYWORD_37", "KEYWORD_38", "KEYWORD_39",
					"KEYWORD_40"
				};
				string text = Conversions.ToString(DateAndTime.Now);
				string text2 = "Start Single-Program XML to AWL";
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text2, Clear: true);
				}
				else
				{
					ListBoxDetail.Items.Clear();
				}
				AddListBoxStatus(text2, Clear: true);
				string text3 = txtboxXMLFileFB.Text;
				string text4 = "";
				int num5 = Strings.Len(text3) - 1;
				for (int i = 0; i <= num5; i++)
				{
					string text5 = Strings.Mid(text3, Strings.Len(text3) - i, 1);
					if ((Operators.CompareString(text5, "\\", TextCompare: false) == 0) | (Operators.CompareString(text5, ":", TextCompare: false) == 0))
					{
						break;
					}
					text4 = text5 + text4;
				}
				string path = Strings.Mid(text3, 1, Strings.Len(text3) - 3) + "AWL";
				string path2 = Strings.Mid(text3, 1, Strings.Len(text3) - 4) + "_Info.txt";
				string path3 = Strings.Mid(text3, 1, Strings.Len(text3) - 4) + "_Message_LogFile.txt";
				string path4 = Strings.Mid(text3, 1, Strings.Len(text3) - 4) + "_Warning_LogFile.txt";
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text3, Clear: false);
				}
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(path, Clear: false);
				}
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(path2, Clear: false);
				}
				num2 = 1;
				StreamWriter streamWriter = new StreamWriter(path, append: false, Encoding.Default);
				num2 = 2;
				StreamWriter streamWriter2 = new StreamWriter(path2, append: false, Encoding.Default);
				num2 = 3;
				StreamWriter streamWriter3 = new StreamWriter(path3, append: false, Encoding.Default);
				num2 = 4;
				new StreamWriter(path4, append: false, Encoding.Default);
				num2 = 5;
				streamWriter2.WriteLine(text + "   Start Single Program XML to AWL: " + text4);
				num2 = 4;
				streamWriter2.WriteLine(text + "   End Single Program XML to AWL: " + text4);
				streamWriter2.Close();
				streamWriter.Close();
				streamWriter3.Close();
				text2 = "End Single-Program XML to AWL";
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text2, Clear: false);
				}
				AddListBoxStatus(text2, Clear: false);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text2 = "Error: 104," + Conversions.ToString(num2) + ": " + ex2.Message;
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text2, Clear: false);
				}
				AddListBoxStatus(text2, Clear: false);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnUDTsXMLtoAWL_Click(object sender, EventArgs e)
	{
		string[] arg_arrstr_KeyWords = new string[41]
		{
			"2022-02-24", "KEYWORD_1", "KEYWORD_2", "KEYWORD_3", "KEYWORD_4", "KEYWORD_5", "KEYWORD_6", "KEYWORD_7", "sequence", "message",
			"KEYWORD_10", "KEYWORD_11", "KEYWORD_12", "KEYWORD_13", "KEYWORD_14", "KEYWORD_15", "KEYWORD_16", "KEYWORD_17", "KEYWORD_18", "KEYWORD_19",
			"KEYWORD_20", "KEYWORD_21", "KEYWORD_22", "KEYWORD_23", "KEYWORD_24", "KEYWORD_25", "KEYWORD_26", "KEYWORD_27", "KEYWORD_28", "KEYWORD_29",
			"KEYWORD_30", "EYWORD_31", "KEYWORD_32", "KEYWORD_33", "KEYWORD_34", "KEYWORD_35", "KEYWORD_36", "KEYWORD_37", "KEYWORD_38", "KEYWORD_39",
			"KEYWORD_40"
		};
		string[] arg_arrstrUDT998Name = new string[101];
		string[] arg_arrstrUDT998DataTyp = new string[101];
		long[] arg_arrlngUDT998Byte = new long[101];
		string[] arg_arrstrUDT999Name = new string[101];
		string[] arg_arrstrUDT999DataTyp = new string[101];
		long[] arg_arrlngUDT999Byte = new long[101];
		checked
		{
			int num = default;
			try
			{
				num = 0;
				string text = Conversions.ToString(DateAndTime.Now);
				string text2 = "Start Single-Program UDT XML to AWL";
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text2, Clear: true);
				}
				else
				{
					ListBoxDetail.Items.Clear();
				}
				AddListBoxStatus(text2, Clear: true);
				string text3 = txtboxXMLFileFB.Text;
				string text4 = "";
				int num2 = Strings.Len(text3) - 1;
				for (int i = 0; i <= num2; i++)
				{
					string text5 = Strings.Mid(text3, Strings.Len(text3) - i, 1);
					if ((Operators.CompareString(text5, "\\", TextCompare: false) == 0) | (Operators.CompareString(text5, ":", TextCompare: false) == 0))
					{
						break;
					}
					text4 = text5 + text4;
				}
				string path = Strings.Mid(text3, 1, Strings.Len(text3) - 3) + "AWL";
				string path2 = Strings.Mid(text3, 1, Strings.Len(text3) - 4) + "_Info.txt";
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text3, Clear: false);
				}
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(path, Clear: false);
				}
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(path2, Clear: false);
				}
				num = 1;
				StreamWriter streamWriter = new StreamWriter(path, append: false, Encoding.Default);
				num = 2;
				StreamWriter InfoZielDatei = new StreamWriter(path2, append: false, Encoding.Default);
				num = 3;
				StreamWriter streamWriter2 = new StreamWriter(path, append: false, Encoding.Default);
				num = 4;
				InfoZielDatei.WriteLine(text + "   Start Single Program UDT XML to AWL: " + text4);
				MyConvertClassic.UDTXML2AWL(streamWriter, streamWriter2, ref InfoZielDatei, text3, ref arg_arrstr_KeyWords, ref arg_arrstrUDT998Name, ref arg_arrstrUDT998DataTyp, ref arg_arrlngUDT998Byte, ref arg_arrstrUDT999Name, ref arg_arrstrUDT999DataTyp, ref arg_arrlngUDT999Byte);
				num = 4;
				InfoZielDatei.WriteLine(text + "   End Single Program UDT XML to AWL: " + text4);
				InfoZielDatei.Close();
				streamWriter.Close();
				streamWriter2.Close();
				text2 = "End Single-Program UDT XML to AWL";
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text2, Clear: false);
				}
				AddListBoxStatus(text2, Clear: false);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string text2 = "Error: 106," + Conversions.ToString(num) + ": " + ex2.Message;
				if (cbExtOutput.Checked)
				{
					AddListboxDetail(text2, Clear: false);
				}
				AddListBoxStatus(text2, Clear: false);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnDBsXMLtoAWL_Click(object sender, EventArgs e)
	{
		int num = default;
		try
		{
			num = 0;
			Conversions.ToString(DateAndTime.Now);
			string text = "Start Single-Program DB XML to AWL";
			if (cbExtOutput.Checked)
			{
				AddListboxDetail(text, Clear: true);
			}
			else
			{
				ListBoxDetail.Items.Clear();
			}
			AddListBoxStatus(text, Clear: true);
			text = "End Single-Program DB XML to AWL";
			if (cbExtOutput.Checked)
			{
				AddListboxDetail(text, Clear: false);
			}
			AddListBoxStatus(text, Clear: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			string text = "Error: 105," + Conversions.ToString(num) + ": " + ex2.Message;
			if (cbExtOutput.Checked)
			{
				AddListboxDetail(text, Clear: false);
			}
			AddListBoxStatus(text, Clear: false);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSelectXMLFileFB_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.FileName = txtboxXMLFileFB.Text;
		openFileDialog.Filter = "*.XML|*.XML";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			txtboxXMLFileFB.Text = openFileDialog.FileName;
		}
		string text = txtboxXMLFileFB.Text;
		string text2 = "";
		checked
		{
			int num = Strings.Len(text) - 1;
			for (int i = 0; i <= num; i++)
			{
				string text3 = Strings.Mid(text, Strings.Len(text) - i, 1);
				if (Operators.CompareString(text3, "\\", TextCompare: false) == 0)
				{
					break;
				}
				text2 = text3 + text2;
			}
			lblFileFB.Text = "...\\" + text2;
		}
	}

	private void btnSelectXMLFileTags_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.FileName = txtboxXMLFileFB.Text;
		openFileDialog.Filter = "*.XML|*.XML";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			txtboxXMLFileTags.Text = openFileDialog.FileName;
		}
		string text = txtboxXMLFileTags.Text;
		string text2 = "";
		checked
		{
			int num = Strings.Len(text) - 1;
			for (int i = 0; i <= num; i++)
			{
				string text3 = Strings.Mid(text, Strings.Len(text) - i, 1);
				if (Operators.CompareString(text3, "\\", TextCompare: false) == 0)
				{
					break;
				}
				text2 = text3 + text2;
			}
			lblFileTags.Text = "...\\" + text2;
		}
	}

	private void buttonVarichange_Click(object sender, EventArgs e)
	{
		string text;
		using (StreamReader streamReader = new StreamReader("C:\\Users\\z002f2br\\Desktop\\DummyTrash\\User-IF message-FB.xml"))
		{
			text = streamReader.ReadToEnd();
		}
		text = text.Replace("Bool", "BOOL");
		using StreamWriter streamWriter = new StreamWriter("C:\\Users\\z002f2br\\Desktop\\DummyTrash\\User-IF message-FB.xml", append: false);
		streamWriter.Write(text);
	}

	private void rbExportOptionsWithReadOnly_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnOpenExportFolder_Click(object sender, EventArgs e)
	{
		Interaction.Shell("Explorer.exe " + tbExportPath.Text, AppWinStyle.NormalFocus);
	}

	private void ConversionAutoToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (_bExportDone)
		{
			_bConversionAuto = true;
			_bExportDone = false;
			ChangeUI_ManAuto();
			ConversionAutoToolStripMenuItem.Checked = false;
		}
		else
		{
			_bConversionAuto = false;
			_bExportDone = true;
			ChangeUI_ManAuto();
			ConversionAutoToolStripMenuItem.Checked = true;
		}
	}

	private void DelXMLaeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (DelXMLaeToolStripMenuItem.Checked)
		{
			_bDelXMLae = true;
			Interaction.MsgBox("_bDelXMLae true");
		}
		else
		{
			_bDelXMLae = false;
			Interaction.MsgBox("_bDelXMLae false");
		}
	}

	private void StatusStripMain_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	private void showOptions()
	{
		lblOptions.Text = "[Project language";
		if (MySettingsProperty.Settings.PlnGer)
		{
			lblOptions.Text += " German";
		}
		if (MySettingsProperty.Settings.PlnEng)
		{
			lblOptions.Text += " English";
		}
		if (MySettingsProperty.Settings.PlnSpa)
		{
			lblOptions.Text += " Spanish";
		}
		if (MySettingsProperty.Settings.PlnPor)
		{
			lblOptions.Text += " Portuguese";
		}
		if (MySettingsProperty.Settings.PlnIta)
		{
			lblOptions.Text += " Italian";
		}
		if (MySettingsProperty.Settings.PlnFle)
		{
			lblOptions.Text += " Flemish";
		}
		if (MySettingsProperty.Settings.PlnFre)
		{
			lblOptions.Text += " French";
		}
		if (MySettingsProperty.Settings.PlnOth)
		{
			lblOptions.Text += " Polish";
		}
		if (MySettingsProperty.Settings.PlnTur)
		{
			lblOptions.Text += " Turkish";
		}
		if (MySettingsProperty.Settings.PlnBul)
		{
			lblOptions.Text += " Bulgarian";
		}
		if (MySettingsProperty.Settings.PMCYes)
		{
			lblOptions.Text += " | PMC";
			if (MySettingsProperty.Settings.PMCBul)
			{
				lblOptions.Text += " Bulgarian";
			}
			if (MySettingsProperty.Settings.PMCTur)
			{
				lblOptions.Text += " Turkish";
			}
			if (MySettingsProperty.Settings.PMCOth)
			{
				lblOptions.Text += " Polish";
			}
			if (MySettingsProperty.Settings.PMCSpa)
			{
				lblOptions.Text += " Spanish";
			}
			if (MySettingsProperty.Settings.PMCPor)
			{
				lblOptions.Text += " Portuguese";
			}
			if (MySettingsProperty.Settings.PMCIta)
			{
				lblOptions.Text += " Italian";
			}
			if (MySettingsProperty.Settings.PMCFle)
			{
				lblOptions.Text += " Flemish";
			}
			if (MySettingsProperty.Settings.PMCFre)
			{
				lblOptions.Text += " French";
			}
			if (MySettingsProperty.Settings.PMCGer)
			{
				lblOptions.Text += " German";
			}
			if (MySettingsProperty.Settings.PMCEng)
			{
				lblOptions.Text += " English";
			}
		}
		if (MySettingsProperty.Settings.Seq_CatYes)
		{
			lblOptions.Text += " | Seq_Category";
		}
		if (MySettingsProperty.Settings.EXT_SYNCYes)
		{
			lblOptions.Text += " | Ext_Sync";
		}
		if (MySettingsProperty.Settings.CrossRefYes)
		{
			lblOptions.Text += " | extended Cross reference";
		}
		if (MySettingsProperty.Settings.TextlistYes)
		{
			lblOptions.Text += " | HMI Textlists";
		}
		lblOptions.Text += "]";
	}

	private void BackgroundWorkerGenerateDB_DoWork(object sender, DoWorkEventArgs e)
	{
		AddListBoxStatus("Start SEQ DB import", Clear: false);
		MyExportTIA.GenerateDBs(Path.Combine(ExportPath, "DB"));
	}

	private void BackgroundWorkerGenerateDB_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		AddListBoxStatus("SEQ DB import finished", Clear: false);
		if (e.Error != null)
		{
			MessageBox.Show(e.Error.Message, "Error during import", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			SetProgressBarMax(1);
		}
		else
		{
			SetProgressBarMax(1);
			SetStatusStrip("DB-Import Finished");
		}
		blnExportDBsFinished = true;
		if (Operators.CompareString(strMessagebox4, "", TextCompare: false) != 0)
		{
			Interaction.MsgBox(strMessagebox4);
		}
		if (Operators.CompareString(strMessagebox1, "", TextCompare: false) != 0)
		{
			Interaction.MsgBox(strMessagebox1);
		}
		if (Operators.CompareString(strMessagebox2, "", TextCompare: false) != 0)
		{
			Interaction.MsgBox(strMessagebox2);
		}
		if (Operators.CompareString(strMessagebox3, "", TextCompare: false) != 0)
		{
			Interaction.MsgBox(strMessagebox3);
		}
		btnOpenExportFolder.Visible = true;
		if (blnExportDBsFinished & blnExportTextlistFinished)
		{
			SetStatusStrip("Convert to Classic Finished", bPerformStep: true);
		}
	}

	private void GenerateDBs()
	{
		if ((treeViewTIA.Nodes.Count > 0) & Directory.Exists(Path.Combine(ExportPath, "DB")))
		{
			BackgroundWorkerGenerateDB.RunWorkerAsync();
		}
	}

	private void GenerateTextLists()
	{
		if (bTextlistYes)
		{
			AddListBoxStatus("Start generating textlist \"diagAddOnSequenceNames\"", Clear: false);
			HmiHelper.EditTextLists(HmiHelper.GetAllHmis((Project)tvTIA.Nodes[0].Tag), Path.Combine(ExportPath + "\\HMI"), strOverviewFbsPath);
			AddListBoxStatus("Generate textlist \"diagAddOnSequenceNames\" finished", Clear: false);
			blnExportTextlistFinished = true;
		}
		else
		{
			blnExportTextlistFinished = true;
		}
	}

	private void GenerateTextlist_Click(object sender, EventArgs e)
	{
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiagGen.FormMain));
		this._SplitContainerMain = new System.Windows.Forms.SplitContainer();
		this._btnOpenExportFolder = new System.Windows.Forms.Button();
		this._gbExportPath = new System.Windows.Forms.GroupBox();
		this._tbExportPath = new System.Windows.Forms.TextBox();
		this._btnFolderBrowserExportPath = new System.Windows.Forms.Button();
		this._treeViewTIA = new System.Windows.Forms.TreeView();
		this._buttonExportTIAXML = new System.Windows.Forms.Button();
		this._buttonOpenProject = new System.Windows.Forms.Button();
		this._PictureBoxReadTIA = new System.Windows.Forms.PictureBox();
		this._ListBoxDetail = new System.Windows.Forms.ListBox();
		this._lblFileTags = new System.Windows.Forms.Label();
		this._lblFileFB = new System.Windows.Forms.Label();
		this._btnUDTsXMLtoAWL = new System.Windows.Forms.Button();
		this._btnDBsXMLtoAWL = new System.Windows.Forms.Button();
		this._cbExtOutput = new System.Windows.Forms.CheckBox();
		this._btnTagsXMLtoSDFAdd = new System.Windows.Forms.Button();
		this._btnSelectXMLFileTags = new System.Windows.Forms.Button();
		this._txtboxXMLFileTags = new System.Windows.Forms.TextBox();
		this._lblXMLFileTags = new System.Windows.Forms.Label();
		this._btnTagsXMLtoSDFNew = new System.Windows.Forms.Button();
		this._btnSelectXMLFileFB = new System.Windows.Forms.Button();
		this._txtboxXMLFileFB = new System.Windows.Forms.TextBox();
		this._lblXMLFileFB = new System.Windows.Forms.Label();
		this._btnFBsXMLtoAWL = new System.Windows.Forms.Button();
		this._ListBoxStatus = new System.Windows.Forms.ListBox();
		this._gbTIAXML = new System.Windows.Forms.GroupBox();
		this._lblXMLFolder = new System.Windows.Forms.Label();
		this._btnStartTIAtoClassic = new System.Windows.Forms.Button();
		this._PictureBoxExportClassic = new System.Windows.Forms.PictureBox();
		this._MenuStripMain = new System.Windows.Forms.MenuStrip();
		this._DateiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._ProjektÖffnenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._CloseProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._BeendenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._ExtrasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._OptionenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._GeneratePMCMessagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._SeqCategoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._EvaluateEXTSYNCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._GenerateCrossReferenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._GenerateTextlistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._ExpertModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._DelXMLaeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._ConversionAutoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._HilfeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._InhaltToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._IndexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._SuchenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
		this._InfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this._StatusStripMain = new System.Windows.Forms.StatusStrip();
		this._ToolStripProgressBarMain = new System.Windows.Forms.ToolStripProgressBar();
		this._ToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
		this._BackgroundWorkerExportTIA = new System.ComponentModel.BackgroundWorker();
		this._BackgroundWorkerExportXML = new System.ComponentModel.BackgroundWorker();
		this._BackgroundWorkerConvert = new System.ComponentModel.BackgroundWorker();
		this._BackgroundWorkerGenerateDB = new System.ComponentModel.BackgroundWorker();
		this._BackgroundWorkerGenerateTextLists = new System.ComponentModel.BackgroundWorker();
		this._lblOptions = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._SplitContainerMain).BeginInit();
		this._SplitContainerMain.Panel1.SuspendLayout();
		this._SplitContainerMain.Panel2.SuspendLayout();
		this._SplitContainerMain.SuspendLayout();
		this._gbExportPath.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBoxReadTIA).BeginInit();
		this._gbTIAXML.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBoxExportClassic).BeginInit();
		this._MenuStripMain.SuspendLayout();
		this._StatusStripMain.SuspendLayout();
		base.SuspendLayout();
		this._SplitContainerMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._SplitContainerMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._SplitContainerMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
		this._SplitContainerMain.IsSplitterFixed = true;
		this._SplitContainerMain.Location = new System.Drawing.Point(0, 24);
		this._SplitContainerMain.Name = "SplitContainerMain";
		this._SplitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this._SplitContainerMain.Panel1.Controls.Add(this._btnOpenExportFolder);
		this._SplitContainerMain.Panel1.Controls.Add(this._gbExportPath);
		this._SplitContainerMain.Panel1.Controls.Add(this._treeViewTIA);
		this._SplitContainerMain.Panel1.Controls.Add(this._buttonExportTIAXML);
		this._SplitContainerMain.Panel1.Controls.Add(this._buttonOpenProject);
		this._SplitContainerMain.Panel1.Controls.Add(this._PictureBoxReadTIA);
		this._SplitContainerMain.Panel1MinSize = 0;
		this._SplitContainerMain.Panel2.Controls.Add(this._ListBoxDetail);
		this._SplitContainerMain.Panel2.Controls.Add(this._lblFileTags);
		this._SplitContainerMain.Panel2.Controls.Add(this._lblFileFB);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnUDTsXMLtoAWL);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnDBsXMLtoAWL);
		this._SplitContainerMain.Panel2.Controls.Add(this._cbExtOutput);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnTagsXMLtoSDFAdd);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnSelectXMLFileTags);
		this._SplitContainerMain.Panel2.Controls.Add(this._txtboxXMLFileTags);
		this._SplitContainerMain.Panel2.Controls.Add(this._lblXMLFileTags);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnTagsXMLtoSDFNew);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnSelectXMLFileFB);
		this._SplitContainerMain.Panel2.Controls.Add(this._txtboxXMLFileFB);
		this._SplitContainerMain.Panel2.Controls.Add(this._lblXMLFileFB);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnFBsXMLtoAWL);
		this._SplitContainerMain.Panel2.Controls.Add(this._ListBoxStatus);
		this._SplitContainerMain.Panel2.Controls.Add(this._gbTIAXML);
		this._SplitContainerMain.Panel2.Controls.Add(this._btnStartTIAtoClassic);
		this._SplitContainerMain.Panel2.Controls.Add(this._PictureBoxExportClassic);
		this._SplitContainerMain.Panel2MinSize = 0;
		this._SplitContainerMain.Size = new System.Drawing.Size(829, 529);
		this._SplitContainerMain.SplitterDistance = 127;
		this._SplitContainerMain.SplitterWidth = 10;
		this._SplitContainerMain.TabIndex = 0;
		this._btnOpenExportFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnOpenExportFolder.FlatAppearance.BorderSize = 2;
		this._btnOpenExportFolder.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnOpenExportFolder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnOpenExportFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOpenExportFolder.Location = new System.Drawing.Point(689, 3);
		this._btnOpenExportFolder.Name = "btnOpenExportFolder";
		this._btnOpenExportFolder.Size = new System.Drawing.Size(135, 50);
		this._btnOpenExportFolder.TabIndex = 6;
		this._btnOpenExportFolder.Text = "Open Export Folder";
		this._btnOpenExportFolder.UseVisualStyleBackColor = true;
		this._btnOpenExportFolder.Visible = false;
		this._gbExportPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._gbExportPath.Controls.Add(this._tbExportPath);
		this._gbExportPath.Controls.Add(this._btnFolderBrowserExportPath);
		this._gbExportPath.Location = new System.Drawing.Point(200, 3);
		this._gbExportPath.Name = "gbExportPath";
		this._gbExportPath.Size = new System.Drawing.Size(342, 50);
		this._gbExportPath.TabIndex = 5;
		this._gbExportPath.TabStop = false;
		this._gbExportPath.Text = "Export FolderPath";
		this._tbExportPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._tbExportPath.Enabled = false;
		this._tbExportPath.Location = new System.Drawing.Point(6, 19);
		this._tbExportPath.Name = "tbExportPath";
		this._tbExportPath.Size = new System.Drawing.Size(295, 20);
		this._tbExportPath.TabIndex = 0;
		this._tbExportPath.Text = DiagGen.My.MySettings.Default.ExportPath;
		this._btnFolderBrowserExportPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnFolderBrowserExportPath.Location = new System.Drawing.Point(307, 17);
		this._btnFolderBrowserExportPath.Name = "btnFolderBrowserExportPath";
		this._btnFolderBrowserExportPath.Size = new System.Drawing.Size(29, 23);
		this._btnFolderBrowserExportPath.TabIndex = 2;
		this._btnFolderBrowserExportPath.Text = "...";
		this._btnFolderBrowserExportPath.UseVisualStyleBackColor = true;
		this._treeViewTIA.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._treeViewTIA.CheckBoxes = true;
		this._treeViewTIA.Location = new System.Drawing.Point(3, 59);
		this._treeViewTIA.Name = "treeViewTIA";
		this._treeViewTIA.Size = new System.Drawing.Size(821, 0);
		this._treeViewTIA.TabIndex = 3;
		this._buttonExportTIAXML.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._buttonExportTIAXML.FlatAppearance.BorderSize = 2;
		this._buttonExportTIAXML.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._buttonExportTIAXML.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._buttonExportTIAXML.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._buttonExportTIAXML.Location = new System.Drawing.Point(548, 3);
		this._buttonExportTIAXML.Name = "buttonExportTIAXML";
		this._buttonExportTIAXML.Size = new System.Drawing.Size(135, 50);
		this._buttonExportTIAXML.TabIndex = 2;
		this._buttonExportTIAXML.Text = "Export TIA...";
		this._buttonExportTIAXML.UseVisualStyleBackColor = true;
		this._buttonExportTIAXML.Visible = false;
		this._buttonOpenProject.FlatAppearance.BorderSize = 2;
		this._buttonOpenProject.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._buttonOpenProject.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._buttonOpenProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._buttonOpenProject.Location = new System.Drawing.Point(59, 3);
		this._buttonOpenProject.Name = "buttonOpenProject";
		this._buttonOpenProject.Size = new System.Drawing.Size(135, 50);
		this._buttonOpenProject.TabIndex = 1;
		this._buttonOpenProject.Text = "Open project...";
		this._buttonOpenProject.UseVisualStyleBackColor = true;
		this._PictureBoxReadTIA.Image = (System.Drawing.Image)resources.GetObject("PictureBoxReadTIA.Image");
		this._PictureBoxReadTIA.Location = new System.Drawing.Point(3, 3);
		this._PictureBoxReadTIA.Name = "PictureBoxReadTIA";
		this._PictureBoxReadTIA.Size = new System.Drawing.Size(50, 50);
		this._PictureBoxReadTIA.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._PictureBoxReadTIA.TabIndex = 0;
		this._PictureBoxReadTIA.TabStop = false;
		this._ListBoxDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._ListBoxDetail.FormattingEnabled = true;
		this._ListBoxDetail.Location = new System.Drawing.Point(11, 286);
		this._ListBoxDetail.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
		this._ListBoxDetail.Name = "ListBoxDetail";
		this._ListBoxDetail.Size = new System.Drawing.Size(808, 147);
		this._ListBoxDetail.TabIndex = 129;
		this._lblFileTags.AutoSize = true;
		this._lblFileTags.Location = new System.Drawing.Point(223, 181);
		this._lblFileTags.Name = "lblFileTags";
		this._lblFileTags.Size = new System.Drawing.Size(26, 13);
		this._lblFileTags.TabIndex = 128;
		this._lblFileTags.Text = "File:";
		this._lblFileFB.AutoSize = true;
		this._lblFileFB.Location = new System.Drawing.Point(223, 231);
		this._lblFileFB.Name = "lblFileFB";
		this._lblFileFB.Size = new System.Drawing.Size(26, 13);
		this._lblFileFB.TabIndex = 127;
		this._lblFileFB.Text = "File:";
		this._btnUDTsXMLtoAWL.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnUDTsXMLtoAWL.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnUDTsXMLtoAWL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUDTsXMLtoAWL.Location = new System.Drawing.Point(11, 232);
		this._btnUDTsXMLtoAWL.Name = "btnUDTsXMLtoAWL";
		this._btnUDTsXMLtoAWL.Size = new System.Drawing.Size(127, 23);
		this._btnUDTsXMLtoAWL.TabIndex = 126;
		this._btnUDTsXMLtoAWL.Text = "UDT XML to AWL";
		this._btnUDTsXMLtoAWL.UseVisualStyleBackColor = true;
		this._btnDBsXMLtoAWL.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnDBsXMLtoAWL.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnDBsXMLtoAWL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnDBsXMLtoAWL.Location = new System.Drawing.Point(251, 257);
		this._btnDBsXMLtoAWL.Name = "btnDBsXMLtoAWL";
		this._btnDBsXMLtoAWL.Size = new System.Drawing.Size(127, 23);
		this._btnDBsXMLtoAWL.TabIndex = 125;
		this._btnDBsXMLtoAWL.Text = "DB XML to AWL";
		this._btnDBsXMLtoAWL.UseVisualStyleBackColor = true;
		this._btnDBsXMLtoAWL.Visible = false;
		this._cbExtOutput.AutoSize = true;
		this._cbExtOutput.Location = new System.Drawing.Point(11, 261);
		this._cbExtOutput.Name = "cbExtOutput";
		this._cbExtOutput.Size = new System.Drawing.Size(103, 17);
		this._cbExtOutput.TabIndex = 124;
		this._cbExtOutput.Text = "extended output";
		this._cbExtOutput.UseVisualStyleBackColor = true;
		this._btnTagsXMLtoSDFAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnTagsXMLtoSDFAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnTagsXMLtoSDFAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTagsXMLtoSDFAdd.Location = new System.Drawing.Point(11, 177);
		this._btnTagsXMLtoSDFAdd.Name = "btnTagsXMLtoSDFAdd";
		this._btnTagsXMLtoSDFAdd.Size = new System.Drawing.Size(127, 23);
		this._btnTagsXMLtoSDFAdd.TabIndex = 123;
		this._btnTagsXMLtoSDFAdd.Text = "Tags XML to SDF Add";
		this._btnTagsXMLtoSDFAdd.UseVisualStyleBackColor = true;
		this._btnSelectXMLFileTags.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnSelectXMLFileTags.Location = new System.Drawing.Point(789, 154);
		this._btnSelectXMLFileTags.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
		this._btnSelectXMLFileTags.Name = "btnSelectXMLFileTags";
		this._btnSelectXMLFileTags.Size = new System.Drawing.Size(27, 22);
		this._btnSelectXMLFileTags.TabIndex = 122;
		this._btnSelectXMLFileTags.Text = "...";
		this._btnSelectXMLFileTags.UseVisualStyleBackColor = true;
		this._txtboxXMLFileTags.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtboxXMLFileTags.DataBindings.Add(new System.Windows.Forms.Binding("Text", DiagGen.My.MySettings.Default, "strXMLFileVarible", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
		this._txtboxXMLFileTags.Location = new System.Drawing.Point(226, 158);
		this._txtboxXMLFileTags.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
		this._txtboxXMLFileTags.Name = "txtboxXMLFileTags";
		this._txtboxXMLFileTags.ReadOnly = true;
		this._txtboxXMLFileTags.Size = new System.Drawing.Size(563, 20);
		this._txtboxXMLFileTags.TabIndex = 121;
		this._txtboxXMLFileTags.Text = DiagGen.My.MySettings.Default.strXMLFileVarible;
		this._lblXMLFileTags.AutoSize = true;
		this._lblXMLFileTags.Location = new System.Drawing.Point(144, 159);
		this._lblXMLFileTags.Name = "lblXMLFileTags";
		this._lblXMLFileTags.Size = new System.Drawing.Size(75, 13);
		this._lblXMLFileTags.TabIndex = 120;
		this._lblXMLFileTags.Text = "XML-File Tags";
		this._btnTagsXMLtoSDFNew.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnTagsXMLtoSDFNew.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnTagsXMLtoSDFNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTagsXMLtoSDFNew.Location = new System.Drawing.Point(11, 153);
		this._btnTagsXMLtoSDFNew.Name = "btnTagsXMLtoSDFNew";
		this._btnTagsXMLtoSDFNew.Size = new System.Drawing.Size(127, 23);
		this._btnTagsXMLtoSDFNew.TabIndex = 119;
		this._btnTagsXMLtoSDFNew.Text = "Tags XML to SDF new";
		this._btnTagsXMLtoSDFNew.UseVisualStyleBackColor = true;
		this._btnSelectXMLFileFB.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnSelectXMLFileFB.Location = new System.Drawing.Point(789, 206);
		this._btnSelectXMLFileFB.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
		this._btnSelectXMLFileFB.Name = "btnSelectXMLFileFB";
		this._btnSelectXMLFileFB.Size = new System.Drawing.Size(27, 22);
		this._btnSelectXMLFileFB.TabIndex = 118;
		this._btnSelectXMLFileFB.Text = "...";
		this._btnSelectXMLFileFB.UseVisualStyleBackColor = true;
		this._txtboxXMLFileFB.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtboxXMLFileFB.DataBindings.Add(new System.Windows.Forms.Binding("Text", DiagGen.My.MySettings.Default, "strXMLFileFB", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
		this._txtboxXMLFileFB.Location = new System.Drawing.Point(226, 208);
		this._txtboxXMLFileFB.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
		this._txtboxXMLFileFB.Name = "txtboxXMLFileFB";
		this._txtboxXMLFileFB.ReadOnly = true;
		this._txtboxXMLFileFB.Size = new System.Drawing.Size(563, 20);
		this._txtboxXMLFileFB.TabIndex = 117;
		this._txtboxXMLFileFB.Text = DiagGen.My.MySettings.Default.strXMLFileFB;
		this._lblXMLFileFB.AutoSize = true;
		this._lblXMLFileFB.Location = new System.Drawing.Point(143, 211);
		this._lblXMLFileFB.Name = "lblXMLFileFB";
		this._lblXMLFileFB.Size = new System.Drawing.Size(64, 13);
		this._lblXMLFileFB.TabIndex = 116;
		this._lblXMLFileFB.Text = "XML-File FB";
		this._btnFBsXMLtoAWL.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnFBsXMLtoAWL.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnFBsXMLtoAWL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFBsXMLtoAWL.Location = new System.Drawing.Point(11, 208);
		this._btnFBsXMLtoAWL.Name = "btnFBsXMLtoAWL";
		this._btnFBsXMLtoAWL.Size = new System.Drawing.Size(127, 23);
		this._btnFBsXMLtoAWL.TabIndex = 115;
		this._btnFBsXMLtoAWL.Text = "FB XML to AWL";
		this._btnFBsXMLtoAWL.UseVisualStyleBackColor = true;
		this._ListBoxStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._ListBoxStatus.FormattingEnabled = true;
		this._ListBoxStatus.Location = new System.Drawing.Point(11, 59);
		this._ListBoxStatus.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
		this._ListBoxStatus.Name = "ListBoxStatus";
		this._ListBoxStatus.Size = new System.Drawing.Size(808, 82);
		this._ListBoxStatus.TabIndex = 113;
		this._gbTIAXML.Controls.Add(this._lblXMLFolder);
		this._gbTIAXML.Location = new System.Drawing.Point(200, 3);
		this._gbTIAXML.Name = "gbTIAXML";
		this._gbTIAXML.Size = new System.Drawing.Size(178, 50);
		this._gbTIAXML.TabIndex = 112;
		this._gbTIAXML.TabStop = false;
		this._gbTIAXML.Text = "Export FolderPath";
		this._lblXMLFolder.AutoSize = true;
		this._lblXMLFolder.Location = new System.Drawing.Point(6, 19);
		this._lblXMLFolder.Name = "lblXMLFolder";
		this._lblXMLFolder.Size = new System.Drawing.Size(39, 13);
		this._lblXMLFolder.TabIndex = 110;
		this._lblXMLFolder.Text = "Folder:";
		this._btnStartTIAtoClassic.FlatAppearance.BorderSize = 2;
		this._btnStartTIAtoClassic.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumTurquoise;
		this._btnStartTIAtoClassic.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnStartTIAtoClassic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnStartTIAtoClassic.Location = new System.Drawing.Point(59, 3);
		this._btnStartTIAtoClassic.Name = "btnStartTIAtoClassic";
		this._btnStartTIAtoClassic.Size = new System.Drawing.Size(135, 50);
		this._btnStartTIAtoClassic.TabIndex = 111;
		this._btnStartTIAtoClassic.Text = "Start conversion";
		this._btnStartTIAtoClassic.UseVisualStyleBackColor = true;
		this._PictureBoxExportClassic.ErrorImage = (System.Drawing.Image)resources.GetObject("PictureBoxExportClassic.ErrorImage");
		this._PictureBoxExportClassic.Image = (System.Drawing.Image)resources.GetObject("PictureBoxExportClassic.Image");
		this._PictureBoxExportClassic.Location = new System.Drawing.Point(3, 3);
		this._PictureBoxExportClassic.Name = "PictureBoxExportClassic";
		this._PictureBoxExportClassic.Size = new System.Drawing.Size(50, 50);
		this._PictureBoxExportClassic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._PictureBoxExportClassic.TabIndex = 1;
		this._PictureBoxExportClassic.TabStop = false;
		this._MenuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._DateiToolStripMenuItem, this._ExtrasToolStripMenuItem, this._HilfeToolStripMenuItem });
		this._MenuStripMain.Location = new System.Drawing.Point(0, 0);
		this._MenuStripMain.Name = "MenuStripMain";
		this._MenuStripMain.Size = new System.Drawing.Size(829, 24);
		this._MenuStripMain.TabIndex = 4;
		this._MenuStripMain.Text = "MenuStrip1";
		this._DateiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._ProjektÖffnenToolStripMenuItem, this._CloseProjectToolStripMenuItem, this._BeendenToolStripMenuItem });
		this._DateiToolStripMenuItem.Name = "DateiToolStripMenuItem";
		this._DateiToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
		this._DateiToolStripMenuItem.Text = "&File";
		this._ProjektÖffnenToolStripMenuItem.Name = "ProjektÖffnenToolStripMenuItem";
		this._ProjektÖffnenToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
		this._ProjektÖffnenToolStripMenuItem.Text = "&Open project...";
		this._CloseProjectToolStripMenuItem.Name = "CloseProjectToolStripMenuItem";
		this._CloseProjectToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
		this._CloseProjectToolStripMenuItem.Text = "&Close project";
		this._CloseProjectToolStripMenuItem.Visible = false;
		this._BeendenToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("BeendenToolStripMenuItem.Image");
		this._BeendenToolStripMenuItem.Name = "BeendenToolStripMenuItem";
		this._BeendenToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
		this._BeendenToolStripMenuItem.Text = "&Exit";
		this._ExtrasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this._OptionenToolStripMenuItem, this._GeneratePMCMessagesToolStripMenuItem, this._SeqCategoryToolStripMenuItem, this._EvaluateEXTSYNCToolStripMenuItem, this._GenerateCrossReferenceToolStripMenuItem, this._GenerateTextlistToolStripMenuItem, this._ExpertModeToolStripMenuItem });
		this._ExtrasToolStripMenuItem.Name = "ExtrasToolStripMenuItem";
		this._ExtrasToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
		this._ExtrasToolStripMenuItem.Text = "Options";
		this._OptionenToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("OptionenToolStripMenuItem.Image");
		this._OptionenToolStripMenuItem.Name = "OptionenToolStripMenuItem";
		this._OptionenToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._OptionenToolStripMenuItem.Text = "&Languages_Mnemonic";
		this._GeneratePMCMessagesToolStripMenuItem.Name = "GeneratePMCMessagesToolStripMenuItem";
		this._GeneratePMCMessagesToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._GeneratePMCMessagesToolStripMenuItem.Text = "&Generate PMC Messages";
		this._SeqCategoryToolStripMenuItem.Name = "SeqCategoryToolStripMenuItem";
		this._SeqCategoryToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._SeqCategoryToolStripMenuItem.Text = "Generate Seq_Category";
		this._EvaluateEXTSYNCToolStripMenuItem.Name = "EvaluateEXTSYNCToolStripMenuItem";
		this._EvaluateEXTSYNCToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._EvaluateEXTSYNCToolStripMenuItem.Text = "Generate EXT_SYNC";
		this._GenerateCrossReferenceToolStripMenuItem.Name = "GenerateCrossReferenceToolStripMenuItem";
		this._GenerateCrossReferenceToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._GenerateCrossReferenceToolStripMenuItem.Text = "Generate extended Cross reference";
		this._GenerateTextlistToolStripMenuItem.Name = "GenerateTextlistToolStripMenuItem";
		this._GenerateTextlistToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._GenerateTextlistToolStripMenuItem.Text = "Generate Textlist";
		this._ExpertModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._DelXMLaeToolStripMenuItem, this._ConversionAutoToolStripMenuItem });
		this._ExpertModeToolStripMenuItem.Name = "ExpertModeToolStripMenuItem";
		this._ExpertModeToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
		this._ExpertModeToolStripMenuItem.Text = "Expert Mode";
		this._DelXMLaeToolStripMenuItem.CheckOnClick = true;
		this._DelXMLaeToolStripMenuItem.Name = "DelXMLaeToolStripMenuItem";
		this._DelXMLaeToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
		this._DelXMLaeToolStripMenuItem.Text = "Delete .xml after export";
		this._DelXMLaeToolStripMenuItem.Visible = false;
		this._ConversionAutoToolStripMenuItem.Name = "ConversionAutoToolStripMenuItem";
		this._ConversionAutoToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
		this._ConversionAutoToolStripMenuItem.Text = "Conversion Auto";
		this._ConversionAutoToolStripMenuItem.Visible = false;
		this._HilfeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._InhaltToolStripMenuItem, this._IndexToolStripMenuItem, this._SuchenToolStripMenuItem, this._toolStripSeparator5, this._InfoToolStripMenuItem });
		this._HilfeToolStripMenuItem.Name = "HilfeToolStripMenuItem";
		this._HilfeToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
		this._HilfeToolStripMenuItem.Text = "&Help";
		this._HilfeToolStripMenuItem.Visible = false;
		this._InhaltToolStripMenuItem.Name = "InhaltToolStripMenuItem";
		this._InhaltToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
		this._InhaltToolStripMenuItem.Text = "I&nhalt";
		this._IndexToolStripMenuItem.Name = "IndexToolStripMenuItem";
		this._IndexToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
		this._IndexToolStripMenuItem.Text = "&Index";
		this._SuchenToolStripMenuItem.Name = "SuchenToolStripMenuItem";
		this._SuchenToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
		this._SuchenToolStripMenuItem.Text = "&Suchen";
		this._toolStripSeparator5.Name = "toolStripSeparator5";
		this._toolStripSeparator5.Size = new System.Drawing.Size(110, 6);
		this._InfoToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("InfoToolStripMenuItem.Image");
		this._InfoToolStripMenuItem.Name = "InfoToolStripMenuItem";
		this._InfoToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
		this._InfoToolStripMenuItem.Text = "Inf&o...";
		this._StatusStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._ToolStripProgressBarMain, this._ToolStripStatusLabel });
		this._StatusStripMain.Location = new System.Drawing.Point(0, 556);
		this._StatusStripMain.Name = "StatusStripMain";
		this._StatusStripMain.Size = new System.Drawing.Size(829, 22);
		this._StatusStripMain.TabIndex = 5;
		this._StatusStripMain.Text = "StatusStrip1";
		this._ToolStripProgressBarMain.AutoSize = false;
		this._ToolStripProgressBarMain.Name = "ToolStripProgressBarMain";
		this._ToolStripProgressBarMain.Size = new System.Drawing.Size(200, 16);
		this._ToolStripProgressBarMain.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
		this._ToolStripStatusLabel.Name = "ToolStripStatusLabel";
		this._ToolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
		this._ToolStripStatusLabel.Text = "Status";
		this._lblOptions.AutoSize = true;
		this._lblOptions.Font = new System.Drawing.Font("Segoe UI", 9f);
		this._lblOptions.Location = new System.Drawing.Point(206, 4);
		this._lblOptions.Name = "lblOptions";
		this._lblOptions.Size = new System.Drawing.Size(52, 15);
		this._lblOptions.TabIndex = 130;
		this._lblOptions.Text = "Options:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(829, 578);
		base.Controls.Add(this._lblOptions);
		base.Controls.Add(this._StatusStripMain);
		base.Controls.Add(this._SplitContainerMain);
		base.Controls.Add(this._MenuStripMain);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this._MenuStripMain;
		base.Name = "FormMain";
		this.Text = "DiagGen";
		this._SplitContainerMain.Panel1.ResumeLayout(false);
		this._SplitContainerMain.Panel2.ResumeLayout(false);
		this._SplitContainerMain.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._SplitContainerMain).EndInit();
		this._SplitContainerMain.ResumeLayout(false);
		this._gbExportPath.ResumeLayout(false);
		this._gbExportPath.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBoxReadTIA).EndInit();
		this._gbTIAXML.ResumeLayout(false);
		this._gbTIAXML.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBoxExportClassic).EndInit();
		this._MenuStripMain.ResumeLayout(false);
		this._MenuStripMain.PerformLayout();
		this._StatusStripMain.ResumeLayout(false);
		this._StatusStripMain.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
