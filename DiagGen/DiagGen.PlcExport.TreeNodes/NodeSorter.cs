using System.Collections;
using System.Windows.Forms;

namespace DiagGen.PlcExport.TreeNodes;

internal class NodeSorter : IComparer
{
	public int Compare(object x, object y)
	{
		TreeNode treeNode = x as TreeNode;
		TreeNode treeNode2 = y as TreeNode;
		if (treeNode is IExportableNode && !(treeNode2 is IExportableNode))
		{
			return 1;
		}
		if (treeNode2 is IExportableNode && !(treeNode is IExportableNode))
		{
			return -1;
		}
		return string.Compare(treeNode.Text, treeNode2.Text);
	}

	int IComparer.Compare(object x, object y)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Compare
		return this.Compare(x, y);
	}
}
