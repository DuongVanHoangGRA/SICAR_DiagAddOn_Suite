using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml;
using Microsoft.VisualBasic.CompilerServices;
using Siemens.Engineering;
using Siemens.Engineering.HW;
using Siemens.Engineering.HW.Features;
using Siemens.Engineering.Hmi;
using Siemens.Engineering.Hmi.TextGraphicList;

namespace DiagGen;

[StandardModule]
internal sealed class HmiHelper
{
	private class CSharpImpl
	{
		[Obsolete("Please refactor calling code to use normal Visual Basic assignment")]
		public static T __Assign<T>(ref T target, T value)
		{
			target = value;
			return value;
		}
	}

	public static Project AttachOrOpen(string projectPath)
	{
		TiaPortal tiaPortal = null;
		Project result = null;
		foreach (TiaPortalProcess process in TiaPortal.GetProcesses())
		{
			if (Operators.CompareString(process.ProjectPath.FullName, projectPath, TextCompare: false) == 0)
			{
				tiaPortal = process.Attach();
				result = tiaPortal.Projects.First();
				break;
			}
		}
		if (tiaPortal == null)
		{
			tiaPortal = new TiaPortal();
			result = tiaPortal.Projects.Open(new FileInfo(projectPath));
		}
		return result;
	}

	public static IEnumerable<DeviceItem> GetAllHmis(Project project)
	{
		List<DeviceItem> list = new List<DeviceItem>();
		foreach (Device device in project.Devices)
		{
			foreach (DeviceItem deviceItem in device.DeviceItems)
			{
				SoftwareContainer service = deviceItem.GetService<SoftwareContainer>();
				if (service != null && service.Software is HmiTarget)
				{
					list.Add(deviceItem);
				}
			}
		}
		return list;
	}

	public static void EditTextLists(IEnumerable<DeviceItem> hmis, string exportPath, string csvPath)
	{
		foreach (DeviceItem hmi in hmis)
		{
			string path = Path.Combine(Conversions.ToString(Operators.ConcatenateObject(exportPath + "\\", hmi.Parent.GetAttribute("Name"))));
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
			DirectoryInfo directoryInfo = Directory.CreateDirectory(path);
			SoftwareContainer service = hmi.GetService<SoftwareContainer>();
			if (service == null)
			{
				continue;
			}
			HmiTarget hmiTarget = service.Software as HmiTarget;
			if (hmiTarget.TextLists.Any([SpecialName] (TextList t) => Operators.CompareString(t.Name, "diagAddOnSequenceNames", TextCompare: false) == 0))
			{
				TextList textList = hmiTarget.TextLists.First([SpecialName] (TextList t) => Operators.CompareString(t.Name, "diagAddOnSequenceNames", TextCompare: false) == 0);
				string text = Path.Combine(directoryInfo.FullName + "\\" + textList.Name + ".xml");
				string text2 = Path.Combine(directoryInfo.FullName + "\\" + textList.Name + "_old.xml");
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				textList.Export(new FileInfo(text), ExportOptions.None);
				textList.Export(new FileInfo(text2), ExportOptions.None);
				SetNames(text, csvPath);
				hmiTarget.TextLists.Import(new FileInfo(text), ImportOptions.Override);
			}
			else
			{
				FileStream stream = File.Create(Path.Combine(directoryInfo.FullName + "\\log.txt"));
				using StreamWriter streamWriter = new StreamWriter(stream);
				streamWriter.WriteLine("No textlist with the name \"diagAddOnSequenceNames\" found");
			}
		}
	}

	private static void SetNames(string simaticMlFilePath, string csvFilePath)
	{
		using StreamReader streamReader = new StreamReader(csvFilePath);
		string target = default;
		while (CSharpImpl.__Assign(ref target, streamReader.ReadLine()) != null)
		{
			if (int.TryParse(target.Split(';').First(), out var result))
			{
				string text = target.Split(';')[2];
				if ((Operators.CompareString(text, "", TextCompare: false) == 0) & (result >= 1) & (result <= 255))
				{
					text = "sequence " + Conversions.ToString(result);
				}
				EditSimaticMlFile(simaticMlFilePath, result, text);
			}
		}
	}

	private static void EditSimaticMlFile(string simaticMlFilePath, int number, string name)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(simaticMlFilePath);
		foreach (XmlNode item in xmlDocument.SelectNodes("//Hmi.TextGraphicList.TextListEntry"))
		{
			XmlNode xmlNode2 = item.SelectSingleNode(".//From");
			XmlNode xmlNode3 = item.SelectSingleNode(".//To");
			if (!int.TryParse(xmlNode2.InnerText, out var result) || !int.TryParse(xmlNode3.InnerText, out var result2) || result != number || result2 != number)
			{
				continue;
			}
			foreach (XmlNode item2 in item.SelectNodes(".//Text"))
			{
				item2.InnerText = "<body><p>" + name + "</p></body>";
			}
		}
		xmlDocument.Save(simaticMlFilePath);
	}
}
