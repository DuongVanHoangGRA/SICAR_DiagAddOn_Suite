using System.IO;
using Siemens.Engineering;
using Siemens.Engineering.SW.Tags;

namespace DiagGen.PlcExport.TreeNodes;

internal class TagTableNode : AbstractExportableTreeNode
{
	private PlcTagTable m_TagTable;

	protected override string ExportFile => TagTable.Name + ".xml";

	public PlcTagTable TagTable
	{
		get
		{
			return m_TagTable;
		}
		private set
		{
			m_TagTable = value;
		}
	}

	public TagTableNode(PlcTagTable tagTable)
	{
		Text = tagTable.Name;
		m_TagTable = tagTable;
	}

	protected override void DoExport(string exportFilePath, ExportOptions exportOptions)
	{
		m_TagTable.Export(new FileInfo(exportFilePath), exportOptions);
	}
}
