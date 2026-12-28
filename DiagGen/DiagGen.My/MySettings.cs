using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen.My;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "14.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	public static MySettings Default => defaultInstance;

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("%USERPROFILE%\\Documents")]
	public string ExportPath
	{
		get
		{
			return Conversions.ToString(this["ExportPath"]);
		}
		set
		{
			this["ExportPath"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2")]
	public int ExportOptions
	{
		get
		{
			return Conversions.ToInteger(this["ExportOptions"]);
		}
		set
		{
			this["ExportOptions"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string strStorgeFolder
	{
		get
		{
			return Conversions.ToString(this["strStorgeFolder"]);
		}
		set
		{
			this["strStorgeFolder"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string strXMLFileFB
	{
		get
		{
			return Conversions.ToString(this["strXMLFileFB"]);
		}
		set
		{
			this["strXMLFileFB"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string strXMLFileVarible
	{
		get
		{
			return Conversions.ToString(this["strXMLFileVarible"]);
		}
		set
		{
			this["strXMLFileVarible"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ExtOutput
	{
		get
		{
			return Conversions.ToBoolean(this["ExtOutput"]);
		}
		set
		{
			this["ExtOutput"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool MneInt
	{
		get
		{
			return Conversions.ToBoolean(this["MneInt"]);
		}
		set
		{
			this["MneInt"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool MneGer
	{
		get
		{
			return Conversions.ToBoolean(this["MneGer"]);
		}
		set
		{
			this["MneGer"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("DE-de")]
	public string language
	{
		get
		{
			return Conversions.ToString(this["language"]);
		}
		set
		{
			this["language"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("C:\\Program Files\\SIEMENS\\Automation\\Portal V15\\PublicAPI\\V15")]
	public string OpennessLibPath
	{
		get
		{
			return Conversions.ToString(this["OpennessLibPath"]);
		}
		set
		{
			this["OpennessLibPath"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoConv
	{
		get
		{
			return Conversions.ToBoolean(this["AutoConv"]);
		}
		set
		{
			this["AutoConv"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnGer
	{
		get
		{
			return Conversions.ToBoolean(this["PlnGer"]);
		}
		set
		{
			this["PlnGer"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool PlnEng
	{
		get
		{
			return Conversions.ToBoolean(this["PlnEng"]);
		}
		set
		{
			this["PlnEng"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("%USERPROFILE%\\Documents")]
	public string ImportPath
	{
		get
		{
			return Conversions.ToString(this["ImportPath"]);
		}
		set
		{
			this["ImportPath"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("0")]
	public int ProjectLanguage
	{
		get
		{
			return Conversions.ToInteger(this["ProjectLanguage"]);
		}
		set
		{
			this["ProjectLanguage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnOth
	{
		get
		{
			return Conversions.ToBoolean(this["PlnOth"]);
		}
		set
		{
			this["PlnOth"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnSpa
	{
		get
		{
			return Conversions.ToBoolean(this["PlnSpa"]);
		}
		set
		{
			this["PlnSpa"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnPor
	{
		get
		{
			return Conversions.ToBoolean(this["PlnPor"]);
		}
		set
		{
			this["PlnPor"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnIta
	{
		get
		{
			return Conversions.ToBoolean(this["PlnIta"]);
		}
		set
		{
			this["PlnIta"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnFle
	{
		get
		{
			return Conversions.ToBoolean(this["PlnFle"]);
		}
		set
		{
			this["PlnFle"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnFre
	{
		get
		{
			return Conversions.ToBoolean(this["PlnFre"]);
		}
		set
		{
			this["PlnFre"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("0")]
	public sbyte Setting
	{
		get
		{
			return Conversions.ToSByte(this["Setting"]);
		}
		set
		{
			this["Setting"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("DiagGenExports")]
	public string ExportFolderName
	{
		get
		{
			return Conversions.ToString(this["ExportFolderName"]);
		}
		set
		{
			this["ExportFolderName"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCOth
	{
		get
		{
			return Conversions.ToBoolean(this["PMCOth"]);
		}
		set
		{
			this["PMCOth"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCSpa
	{
		get
		{
			return Conversions.ToBoolean(this["PMCSpa"]);
		}
		set
		{
			this["PMCSpa"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCPor
	{
		get
		{
			return Conversions.ToBoolean(this["PMCPor"]);
		}
		set
		{
			this["PMCPor"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCIta
	{
		get
		{
			return Conversions.ToBoolean(this["PMCIta"]);
		}
		set
		{
			this["PMCIta"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCFle
	{
		get
		{
			return Conversions.ToBoolean(this["PMCFle"]);
		}
		set
		{
			this["PMCFle"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCFre
	{
		get
		{
			return Conversions.ToBoolean(this["PMCFre"]);
		}
		set
		{
			this["PMCFre"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCGer
	{
		get
		{
			return Conversions.ToBoolean(this["PMCGer"]);
		}
		set
		{
			this["PMCGer"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool PMCEng
	{
		get
		{
			return Conversions.ToBoolean(this["PMCEng"]);
		}
		set
		{
			this["PMCEng"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCYes
	{
		get
		{
			return Conversions.ToBoolean(this["PMCYes"]);
		}
		set
		{
			this["PMCYes"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool PMCNo
	{
		get
		{
			return Conversions.ToBoolean(this["PMCNo"]);
		}
		set
		{
			this["PMCNo"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool Seq_CatYes
	{
		get
		{
			return Conversions.ToBoolean(this["Seq_CatYes"]);
		}
		set
		{
			this["Seq_CatYes"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool Seq_CatNo
	{
		get
		{
			return Conversions.ToBoolean(this["Seq_CatNo"]);
		}
		set
		{
			this["Seq_CatNo"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool EXT_SYNCYes
	{
		get
		{
			return Conversions.ToBoolean(this["EXT_SYNCYes"]);
		}
		set
		{
			this["EXT_SYNCYes"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool EXT_SYNCNo
	{
		get
		{
			return Conversions.ToBoolean(this["EXT_SYNCNo"]);
		}
		set
		{
			this["EXT_SYNCNo"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnTur
	{
		get
		{
			return Conversions.ToBoolean(this["PlnTur"]);
		}
		set
		{
			this["PlnTur"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PlnBul
	{
		get
		{
			return Conversions.ToBoolean(this["PlnBul"]);
		}
		set
		{
			this["PlnBul"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCTur
	{
		get
		{
			return Conversions.ToBoolean(this["PMCTur"]);
		}
		set
		{
			this["PMCTur"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool PMCBul
	{
		get
		{
			return Conversions.ToBoolean(this["PMCBul"]);
		}
		set
		{
			this["PMCBul"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool TextlistYes
	{
		get
		{
			return Conversions.ToBoolean(this["TextlistYes"]);
		}
		set
		{
			this["TextlistYes"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool TextlistNo
	{
		get
		{
			return Conversions.ToBoolean(this["TextlistNo"]);
		}
		set
		{
			this["TextlistNo"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("300")]
	public long NoOfMaxPartsPerLADNetwork
	{
		get
		{
			return Conversions.ToLong(this["NoOfMaxPartsPerLADNetwork"]);
		}
		set
		{
			this["NoOfMaxPartsPerLADNetwork"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("500")]
	public long NoOfMaxWiresPerLADNetwork
	{
		get
		{
			return Conversions.ToLong(this["NoOfMaxWiresPerLADNetwork"]);
		}
		set
		{
			this["NoOfMaxWiresPerLADNetwork"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2048")]
	public long NoOfMaxSTLLinesPerNetwork
	{
		get
		{
			return Conversions.ToLong(this["NoOfMaxSTLLinesPerNetwork"]);
		}
		set
		{
			this["NoOfMaxSTLLinesPerNetwork"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2048")]
	public long NoOfMaxSTLLinesPerCrossReference
	{
		get
		{
			return Conversions.ToLong(this["NoOfMaxSTLLinesPerCrossReference"]);
		}
		set
		{
			this["NoOfMaxSTLLinesPerCrossReference"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool CrossRefYes
	{
		get
		{
			return Conversions.ToBoolean(this["CrossRefYes"]);
		}
		set
		{
			this["CrossRefYes"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool CrossRefNo
	{
		get
		{
			return Conversions.ToBoolean(this["CrossRefNo"]);
		}
		set
		{
			this["CrossRefNo"] = value;
		}
	}
}
