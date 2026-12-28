using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SICAR_DiagAddOn.Native
{
    /// <summary>
    /// Direct x86 __stdcall P/Invoke bindings to Siemens' native C++ libraries:
    /// - S7Symbolik.dll (v3.0.0.9, Siemens A&amp;D PT32)
    /// - S7Trans.dll    (v6.0.0.5, S7 STL/AWL Analyzer &amp; Live RLO/VKE Engine)
    /// Signatures verified against x86 disassembly (stdcall ret N byte counts) and VB6 ExternalTable.
    /// </summary>
    public static class S7NativeInterop
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        // ====================================================================
        // S7Symbolik.dll (3 exports)
        // ====================================================================
        [DllImport("S7Symbolik.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern int InitS7Structure(string s7lOrSdfPath); // ret 4 (1 arg)

        [DllImport("S7Symbolik.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern int GetS7Symbols(string symbolQuery, StringBuilder outBuffer, int modeOrMaxLen); // ret 12 (3 args)

        [DllImport("S7Symbolik.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int ExitS7Structure(); // ret (0 args)

        // ====================================================================
        // S7Trans.dll (17 exports)
        // Note: Disassembly at RVA 0x15D0 & 0x1630 confirms InitS7Analyse & ExitS7Analyse
        // are void routines initializing/freeing the 228 (0xE4) S7B block slots & 230 (0xE6) buffers.
        // ====================================================================
        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern void InitS7Analyse(); // void (0 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern void ExitS7Analyse(); // void (0 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int FCAnalyseS7File(); // ret 0 (0 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern int GetNumS7Lines(
            string s7FilePath, int blockType, int blockNo, int networkNo,
            out int numLines, out int maxStep, int flags); // ret 28 (7 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern int TranslateS7File(
            string s7FilePath, string sdfFilePath, int blockType, int blockNo,
            int stepNo, int mode, int langId, IntPtr outLineBuf,
            IntPtr outOperandBuf, IntPtr outStatusBuf, int maxLines, out int actualLines); // ret 48 (12 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int GetNumFBMessages(
            int fbNo, int stepNo, int mode, out int msgCount, IntPtr reserved1, IntPtr reserved2); // ret 24 (6 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int GetFBMessageInfo(
            int fbNo, int msgIdx, out int msgNo, out int category,
            IntPtr textBuf, int textBufLen, IntPtr commentBuf, int commentBufLen, int flags); // ret 36 (9 args)

        [DllImport("S7Trans.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int GetMFBCommands(
            int fbNo, int msgNo, int lineIdx, IntPtr cmdBuf, int cmdLen,
            IntPtr opBuf, int opLen, out int byteAddr, out int bitAddr,
            out int operandType, out int rloStatus, int flags); // ret 48 (12 args)

        public static void EnsureNativeSearchPath(string baseDirectory)
        {
            if (!string.IsNullOrEmpty(baseDirectory) && Directory.Exists(baseDirectory))
            {
                SetDllDirectory(baseDirectory);
            }
        }

        /// <summary>
        /// Verifies that both native 32-bit DLLs load cleanly into the x86 process and executes
        /// a safe Init/Exit lifecycle handshake against S7Trans.dll and S7Symbolik.dll.
        /// </summary>
        public static (bool Loaded, int TransInitCode, int SymInitCode, string Detail) ProbeNativeEngines(
            string baseDir, string sampleS7lPath)
        {
            if (IntPtr.Size != 4)
            {
                return (false, -1, -1, "Process must run as 32-bit (x86) to load S7Trans.dll and S7Symbolik.dll.");
            }

            EnsureNativeSearchPath(baseDir);
            string symDll = Path.Combine(baseDir, "S7Symbolik.dll");
            string transDll = Path.Combine(baseDir, "S7Trans.dll");

            IntPtr hSym = LoadLibrary(symDll);
            IntPtr hTrans = LoadLibrary(transDll);
            if (hSym == IntPtr.Zero || hTrans == IntPtr.Zero)
            {
                return (false, -1, -1, $"LoadLibrary failed (hSym=0x{hSym.ToInt32():X}, hTrans=0x{hTrans.ToInt32():X})");
            }

            InitS7Analyse();
            ExitS7Analyse();

            int symInit = 0;
            int symExit = 0;
            if (!string.IsNullOrEmpty(sampleS7lPath) && File.Exists(sampleS7lPath))
            {
                // Note: S7Symbolik.dll enforces a 30,000-line (0x7530) per-file limit (returns flag 0x20 if exceeded),
                // which is why s7l_Sub.s7l_Datei_splitten splits monolithic .s7l files into UDT/block slices first.
                string targetPath = sampleS7lPath;
                string tempSlice = null;
                try
                {
                    if (new FileInfo(sampleS7lPath).Length > 500000)
                    {
                        tempSlice = Path.Combine(Path.GetTempPath(), "sicar_udt_slice_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".s7l");
                        using (var sr = new StreamReader(sampleS7lPath, Encoding.Default))
                        using (var sw = new StreamWriter(tempSlice, false, Encoding.Default))
                        {
                            for (int lineNo = 0; lineNo < 5000 && !sr.EndOfStream; lineNo++)
                                sw.WriteLine(sr.ReadLine());
                        }
                        targetPath = tempSlice;
                    }
                    symInit = InitS7Structure(targetPath);
                    symExit = ExitS7Structure();
                }
                finally
                {
                    if (tempSlice != null && File.Exists(tempSlice))
                    {
                        try { File.Delete(tempSlice); } catch { }
                    }
                }
            }

            return (true, 0, symInit,
                $"S7Trans.dll (228-slot S7B engine initialized) & S7Symbolik.dll (Init={symInit}, Exit={symExit}) active in x86 runtime.");
        }
    }
}
