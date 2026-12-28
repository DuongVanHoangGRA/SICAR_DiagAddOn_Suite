using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

[StandardModule]
internal sealed class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		try
		{
			Application.Run(new FormMain(args));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Application.Exit();
			ProjectData.ClearProjectError();
		}
	}
}
