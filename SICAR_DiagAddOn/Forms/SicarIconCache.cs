using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace SICAR_DiagAddOn.Forms
{
    /// <summary>
    /// Loads and caches the 352 authentic 32x32 Siemens SICAR icons extracted from lp_system.res.
    /// </summary>
    public sealed class SicarIconCache : IDisposable
    {
        private readonly Dictionary<string, Bitmap> _bitmaps = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _filesByName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public SicarIconCache(string baseDir)
        {
            string iconsDir = Path.Combine(baseDir ?? "", "Icons");
            if (Directory.Exists(iconsDir))
            {
                foreach (string file in Directory.GetFiles(iconsDir, "*.ico"))
                {
                    string key = Path.GetFileNameWithoutExtension(file);
                    _filesByName[key] = file;
                }
            }
        }

        public Bitmap GetBitmap(string symbolName, int variant = 1)
        {
            if (string.IsNullOrWhiteSpace(symbolName)) return null;

            string trimmed = symbolName.Trim();
            if (trimmed.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
                trimmed = Path.GetFileNameWithoutExtension(trimmed);

            string candidateKey = trimmed.EndsWith("-1") || trimmed.EndsWith("-2") || trimmed.EndsWith("-3")
                ? trimmed
                : $"{trimmed}-{variant}";

            if (_bitmaps.TryGetValue(candidateKey, out Bitmap cached))
                return cached;

            if (!_filesByName.TryGetValue(candidateKey, out string path) &&
                !_filesByName.TryGetValue(trimmed + "-1", out path) &&
                !_filesByName.TryGetValue(trimmed, out path))
            {
                return null;
            }

            try
            {
                using (var ico = new Icon(path, 32, 32))
                {
                    Bitmap bmp = ico.ToBitmap();
                    _bitmaps[candidateKey] = bmp;
                    return bmp;
                }
            }
            catch
            {
                return null;
            }
        }

        public void Dispose()
        {
            foreach (Bitmap bmp in _bitmaps.Values)
                bmp?.Dispose();
            _bitmaps.Clear();
        }
    }
}
