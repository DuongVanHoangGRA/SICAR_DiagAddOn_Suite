using Siemens.Engineering;

namespace DiagGen.PlcExport.TreeNodes;

internal interface IExportableNode
{
	void Export(string exportPath, ExportOptions exportOptions);
}
