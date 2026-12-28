using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DiagGen.PlcExport.TreeNodes;
using Microsoft.VisualBasic.CompilerServices;
using Siemens.Engineering;
using Siemens.Engineering.Compiler;
using Siemens.Engineering.HW;
using Siemens.Engineering.HW.Features;
using Siemens.Engineering.SW;
using Siemens.Engineering.SW.Blocks;
using Siemens.Engineering.SW.ExternalSources;
using Siemens.Engineering.SW.Tags;
using Siemens.Engineering.SW.Types;

namespace DiagGen;

public class TIA2XML
{
	public delegate void InitTV(string FileName);

	public delegate void GenDBs(string Path);

	public delegate void GenTextLists();

	private FormMain GUI;

	public TIA2XML(ref FormMain inGUI)
	{
		GUI = inGUI;
	}

	public void InitializeTreeView(string FileName)
	{
		TreeView treeView = new TreeView();
		int num = 0;
		int num2 = 0;
		if (GUI.tvTIA.InvokeRequired)
		{
			GUI.tvTIA.Invoke(new InitTV(InitializeTreeView), FileName);
			return;
		}
		TiaPortal tiaPortal = null;
		Project project = default;
		try
		{
			if (GUI.tvTIA.TopNode != null)
			{
				((TiaPortal)((Project)GUI.tvTIA.TopNode.Tag).Parent).Dispose();
				GUI.tvTIA.Nodes.Clear();
			}
			treeView = GUI.tvTIA;
			GUI.SetStatusStrip("Connect to TIA...");
			foreach (TiaPortalProcess process in TiaPortal.GetProcesses())
			{
				if (Operators.CompareString(process.ProjectPath.FullName, FileName, TextCompare: false) == 0)
				{
					FocusHelper focusHelper = new FocusHelper();
					new Thread(focusHelper.DoWork).Start();
					try
					{
						tiaPortal = process.Attach();
						focusHelper.RequestStop();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						focusHelper.RequestStop();
						throw;
					}
					project = tiaPortal.Projects.First();
				}
			}
			if (tiaPortal == null)
			{
				FocusHelper focusHelper2 = new FocusHelper();
				new Thread(focusHelper2.DoWork).Start();
				try
				{
					tiaPortal = new TiaPortal();
					focusHelper2.RequestStop();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					focusHelper2.RequestStop();
					throw;
				}
				GUI.SetStatusStrip("Read Project \"" + FileName + "\"...");
				project = tiaPortal.Projects.Open(new FileInfo(FileName));
			}
			treeView.Nodes.Add(Path.GetFileName(project.Path.FullName)).Tag = project;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			MessageBox.Show("Fehler(TIA.Open): " + ex6.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
			return;
		}
		checked
		{
			try
			{
				foreach (Device device in project.Devices)
				{
					string name = device.Name;
					GUI.SetProgressBarMax(device.DeviceItems.Count);
					num2 = 0;
					num++;
					foreach (DeviceItem deviceItem in device.DeviceItems)
					{
						num2++;
						GUI.SetStatusStrip("Device " + name + "(" + num + "/" + Conversions.ToString(project.Devices.Count) + ") : item " + num2 + " of " + device.DeviceItems.Count, bPerformStep: true);
						SoftwareContainer service = deviceItem.GetService<SoftwareContainer>();
						if (service != null && service.Software is PlcSoftware plcSoftware)
						{
							TreeNode treeNode = treeView.TopNode.Nodes.Add(plcSoftware.Name + " [" + plcSoftware.GetType().ToString() + "]");
							treeNode.Tag = plcSoftware;
							try
							{
								TreeNode parentNode = treeNode.Nodes.Add("Program blocks");
								AddBlockNodesRecursive(ref parentNode, plcSoftware.BlockGroup.Blocks, plcSoftware.BlockGroup.Groups, tiaPortal);
							}
							catch (Exception ex7)
							{
								ProjectData.SetProjectError(ex7);
								Exception ex8 = ex7;
								MessageBox.Show("Fehler (GetProgramBlocks): " + ex8.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								ProjectData.ClearProjectError();
							}
							try
							{
								TreeNode parentNode2 = treeNode.Nodes.Add("Datatypes");
								AddUdtNodesRecursive(ref parentNode2, plcSoftware.TypeGroup.Types, plcSoftware.TypeGroup.Groups, tiaPortal);
							}
							catch (Exception ex9)
							{
								ProjectData.SetProjectError(ex9);
								Exception ex10 = ex9;
								MessageBox.Show("Fehler (GetDatatypes): " + ex10.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								ProjectData.ClearProjectError();
							}
							try
							{
								TreeNode parentNode3 = treeNode.Nodes.Add("PLC tags");
								AddTagTableNodesRecursive(ref parentNode3, plcSoftware.TagTableGroup.TagTables, plcSoftware.TagTableGroup.Groups);
							}
							catch (Exception ex11)
							{
								ProjectData.SetProjectError(ex11);
								Exception ex12 = ex11;
								MessageBox.Show("Fehler (GetPLCTags): " + ex12.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								ProjectData.ClearProjectError();
							}
						}
					}
				}
				treeView.TreeViewNodeSorter = new NodeSorter();
				treeView.Sort();
				treeView.TopNode.Expand();
				GUI.tvTIA = treeView;
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				MessageBox.Show("Fehler (initialize TreeView): " + ex14.Message + "\r\nDevice " + num + "/" + Conversions.ToString(project.Devices.Count) + " : item " + num2, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private IEnumerable<DeviceItem> GetAllHmis(string projectPath)
	{
		return new List<DeviceItem>();
	}

	private void AddTagTableNodesRecursive(ref TreeNode parentNode, PlcTagTableComposition tagTables, PlcTagTableUserGroupComposition folders)
	{
		foreach (PlcTagTableUserGroup folder in folders)
		{
			TreeNode parentNode2 = parentNode.Nodes.Add(folder.Name);
			parentNode2.Tag = folder;
			AddTagTableNodesRecursive(ref parentNode2, folder.TagTables, folder.Groups);
		}
		foreach (PlcTagTable tagTable in tagTables)
		{
			parentNode.Nodes.Add(new TagTableNode(tagTable));
		}
	}

	private void AddUdtNodesRecursive(ref TreeNode parentNode, PlcTypeComposition datatypes, PlcTypeUserGroupComposition folders, TiaPortal portal)
	{
		foreach (PlcTypeUserGroup folder in folders)
		{
			TreeNode parentNode2 = parentNode.Nodes.Add(folder.Name);
			parentNode2.Tag = folder;
			AddUdtNodesRecursive(ref parentNode2, folder.Types, folder.Groups, portal);
		}
		foreach (PlcType datatype in datatypes)
		{
			if (!datatype.IsConsistent)
			{
				FocusHelper.FocusTia(portal.GetCurrentProcess().Id);
				IEngineeringObject engineeringObject = datatype;
				while (!(engineeringObject is PlcSoftware))
				{
					engineeringObject = engineeringObject.Parent;
				}
				CompilerResult result = (engineeringObject as PlcSoftware)?.GetService<ICompilable>()?.Compile();
				if (result.ErrorCount > 0)
				{
					PostCompileResult(ref result);
					break;
				}
			}
			parentNode.Nodes.Add(new DataTypeNode(datatype));
		}
	}

	private void AddBlockNodesRecursive(ref TreeNode parentNode, PlcBlockComposition blocks, PlcBlockUserGroupComposition folders, TiaPortal portal)
	{
		foreach (PlcBlockUserGroup folder in folders)
		{
			TreeNode parentNode2 = parentNode.Nodes.Add(folder.Name);
			parentNode2.Tag = folder;
			AddBlockNodesRecursive(ref parentNode2, folder.Blocks, folder.Groups, portal);
		}
		foreach (PlcBlock block in blocks)
		{
			if (!block.IsConsistent)
			{
				FocusHelper.FocusTia(portal.GetCurrentProcess().Id);
				IEngineeringObject engineeringObject = block;
				while (!(engineeringObject is PlcSoftware))
				{
					engineeringObject = engineeringObject.Parent;
				}
				CompilerResult result = (engineeringObject as PlcSoftware)?.GetService<ICompilable>()?.Compile();
				if (result.ErrorCount > 0)
				{
					PostCompileResult(ref result);
					break;
				}
			}
			parentNode.Nodes.Add(new BlockNode(block));
		}
	}

	private void AddSystemBlockNodesRecursive(ref TreeNode parentNode, PlcBlockComposition blocks, PlcSystemBlockGroupComposition folders)
	{
		foreach (PlcSystemBlockGroup folder in folders)
		{
			TreeNode parentNode2 = parentNode.Nodes.Add(folder.Name);
			parentNode2.Tag = folder;
			AddSystemBlockNodesRecursive(ref parentNode2, folder.Blocks, folder.Groups);
		}
		if (blocks == null)
		{
			return;
		}
		foreach (PlcBlock block in blocks)
		{
			parentNode.Nodes.Add(new BlockNode(block));
		}
	}

	public void ExportTreeView()
	{
		if (GUI.tvTIA.InvokeRequired)
		{
			GUI.tvTIA.Invoke(new Action(ExportTreeView), new object[0]);
			return;
		}
		GUI.SetProgressBarMax(GUI.tvTIA.GetNodeCount(includeSubTrees: true));
		ExportNodesRecursive(GUI.tvTIA.Nodes[0]);
	}

	private void ExportNodesRecursive(TreeNode parentNode)
	{
		foreach (TreeNode node in parentNode.Nodes)
		{
			GUI.SetStatusStrip("Export... (" + node.Text + ")", bPerformStep: true);
			if (node.Checked && node is IExportableNode exportableNode)
			{
				exportableNode.Export(GUI.ExportPath, (ExportOptions)GUI.GetSelectedExportOption());
			}
			ExportNodesRecursive(node);
		}
	}

	private void PostCompileResult(ref CompilerResult result)
	{
		StringBuilder builder = new StringBuilder();
		foreach (CompilerResultMessage message in result.Messages)
		{
			CompilerResultMessage msg = message;
			RecursiveMessageEvaluation("", ref msg, ref builder);
		}
		MessageBox.Show(builder.ToString(), "Compile finished with errors", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	private void RecursiveMessageEvaluation(string path, ref CompilerResultMessage msg, ref StringBuilder builder)
	{
		string text = (string.IsNullOrEmpty(path) ? msg.Path : (path + "/" + msg.Path));
		if (!string.IsNullOrEmpty(msg.Description))
		{
			builder.AppendLine(text + " : " + msg.Description);
		}
		foreach (CompilerResultMessage message in msg.Messages)
		{
			CompilerResultMessage msg2 = message;
			RecursiveMessageEvaluation(text, ref msg2, ref builder);
		}
	}

	public void GenerateDBs(string path)
	{
		if (GUI.tvTIA.InvokeRequired)
		{
			GUI.tvTIA.Invoke(new GenDBs(GenerateDBs), path);
		}
		else
		{
			TreeNode parentNode = GUI.tvTIA.Nodes[0];
			RecursiveSearchPlc(ref parentNode, path);
		}
	}

	public void GenerateTextLists()
	{
		MessageBox.Show("Generating textlists...");
		HmiHelper.GetAllHmis((Project)GUI.tvTIA.Nodes[0].Tag);
	}

	private void RecursiveSearchPlc(ref TreeNode parentNode, string path)
	{
		foreach (TreeNode node in parentNode.Nodes)
		{
			TreeNode parentNode2 = node;
			if (parentNode2.Checked & (parentNode2.Tag is PlcSoftware))
			{
				PlcSoftware plcSoftware = (PlcSoftware)parentNode2.Tag;
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				string text;
				using (StreamReader streamReader = new StreamReader(executingAssembly.GetManifestResourceStream("DiagGen.DbDummy.xml")))
				{
					text = streamReader.ReadToEnd();
				}
				string[] files = Directory.GetFiles(path, "*.db");
				foreach (string path2 in files)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
					plcSoftware.ExternalSourceGroup.ExternalSources.Find(fileNameWithoutExtension)?.Delete();
					PlcExternalSource plcExternalSource = plcSoftware.ExternalSourceGroup.ExternalSources.CreateFromFile(fileNameWithoutExtension, path2);
					string contents = text.Replace("%%DBNAME%%", fileNameWithoutExtension);
					File.WriteAllText(Path.Combine(path, fileNameWithoutExtension + ".xml"), contents);
					plcExternalSource.GenerateBlocksFromSource();
					plcExternalSource.Delete();
				}
				IEngineeringObject engineeringObject = plcSoftware;
				while (engineeringObject.Parent != null)
				{
					engineeringObject = engineeringObject.Parent;
					if (engineeringObject is Project)
					{
						((Project)engineeringObject).Save();
					}
				}
				break;
			}
			RecursiveSearchPlc(ref parentNode2, path);
		}
	}
}
