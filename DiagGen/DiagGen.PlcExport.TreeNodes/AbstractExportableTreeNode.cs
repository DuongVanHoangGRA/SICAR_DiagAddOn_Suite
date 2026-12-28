using System.IO;
using System.Windows.Forms;
using Siemens.Engineering;

namespace DiagGen.PlcExport.TreeNodes;

internal abstract class AbstractExportableTreeNode : TreeNode, IExportableNode
{
	protected abstract string ExportFile { get; }

	protected abstract void DoExport(string exportFilePath, ExportOptions exportOptions);

	public AbstractExportableTreeNode()
	{
	}

	protected string ReplaceInvalidChars(string fileName)
	{
		return string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
	}

	public void Export(string exportPath, ExportOptions exportOptions)
	{
		string text = Path.Combine(exportPath, ReplaceInvalidChars(ExportFile));
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		DoExport(text, exportOptions);
	}

	void IExportableNode.Export(string exportPath, ExportOptions exportOptions)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Export
		this.Export(exportPath, exportOptions);
	}
}
