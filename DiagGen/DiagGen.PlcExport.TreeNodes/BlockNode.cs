using System;
using System.IO;
using Microsoft.VisualBasic.CompilerServices;
using Siemens.Engineering;
using Siemens.Engineering.SW.Blocks;

namespace DiagGen.PlcExport.TreeNodes;

internal class BlockNode : AbstractExportableTreeNode
{
	private PlcBlock m_Block;

	protected override string ExportFile
	{
		get
		{
			string text = Block.GetType().ToString().Substring(new string(Conversions.ToCharArrayRankOne("siemens.engineering.sw.blocks.")).Length);
			if (text.ToLower().StartsWith("instancedb"))
			{
				text = text.Substring(8);
			}
			else if (text.ToLower().StartsWith("globaldb"))
			{
				text = text.Substring(6);
			}
			else if (text.ToLower().StartsWith("arraydb"))
			{
				text = text.Substring(5);
			}
			return $"{text}{Block.Number:D4}_{Block.Name}.xml";
		}
	}

	public PlcBlock Block
	{
		get
		{
			return m_Block;
		}
		private set
		{
			m_Block = value;
		}
	}

	public BlockNode(PlcBlock block)
	{
		Text = $"{block.Name} [{block.GetType()}{block.Number}]";
		m_Block = block;
	}

	protected override void DoExport(string exportFilePath, ExportOptions exportOptions)
	{
		try
		{
			m_Block.Export(new FileInfo(exportFilePath), exportOptions);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
