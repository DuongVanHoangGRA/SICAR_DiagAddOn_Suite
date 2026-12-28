using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;

namespace DiagGen;

public class FocusHelper
{
	private const int MaxLoops = 600;

	private bool _stopRequest;

	public FocusHelper()
	{
		_stopRequest = false;
	}

	public void DoWork()
	{
		Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		IntPtr intPtr = IntPtr.Zero;
		int i = 0;
		string empty = string.Empty;
		for (; !_stopRequest & (intPtr == IntPtr.Zero) & (i < 600); i = checked(i + 1))
		{
			Thread.Sleep(200);
			if (intPtr == IntPtr.Zero)
			{
				empty = "Openness Zugriff (0033:000666)";
				intPtr = NativeMethods.FindWindow(null, empty);
			}
			if (intPtr == IntPtr.Zero)
			{
				empty = "Openness access (0033:000666)";
				intPtr = NativeMethods.FindWindow(null, empty);
			}
			if (intPtr == IntPtr.Zero)
			{
				empty = "Acc\ufffds Openness (0033:000666)";
				intPtr = NativeMethods.FindWindow(null, empty);
			}
			if (intPtr == IntPtr.Zero)
			{
				empty = "Accesso Openness (0033:000666)";
				intPtr = NativeMethods.FindWindow(null, empty);
			}
			if (intPtr == IntPtr.Zero)
			{
				empty = "Openness \ufffd\ufffd (0033:000666)";
				intPtr = NativeMethods.FindWindow(null, empty);
			}
		}
		if (!_stopRequest && !(intPtr == IntPtr.Zero))
		{
			NativeMethods.SetForegroundWindow(intPtr);
		}
	}

	public void RequestStop()
	{
		_stopRequest = true;
	}

	public static void FocusTia(int pid)
	{
		IntPtr mainWindowHandle = Process.GetProcessById(pid).MainWindowHandle;
		if (!(mainWindowHandle == IntPtr.Zero))
		{
			NativeMethods.SetForegroundWindow(mainWindowHandle);
		}
	}
}
