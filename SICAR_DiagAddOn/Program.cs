using System;
using System.Windows.Forms;
using SICAR_DiagAddOn.Forms;
using SICAR_DiagAddOn.Native;

namespace SICAR_DiagAddOn
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            S7NativeInterop.EnsureNativeSearchPath(AppDomain.CurrentDomain.BaseDirectory);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Frm00Basis());
        }
    }
}
