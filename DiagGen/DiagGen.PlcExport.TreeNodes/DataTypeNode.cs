using System.IO;
using Siemens.Engineering;
using Siemens.Engineering.SW.Types;

namespace DiagGen.PlcExport.TreeNodes;

internal class DataTypeNode : AbstractExportableTreeNode
{
	private PlcType m_DataType;

	protected override string ExportFile => DataType.Name + ".xml";

	public PlcType DataType
	{
		get
		{
			return m_DataType;
		}
		private set
		{
			m_DataType = value;
		}
	}

	public DataTypeNode(PlcType dataType)
	{
		Text = dataType.Name;
		m_DataType = dataType;
	}

	protected override void DoExport(string exportFilePath, ExportOptions exportOptions)
	{
		m_DataType.Export(new FileInfo(exportFilePath), exportOptions);
	}
}
