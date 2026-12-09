using System.IO;
using System.Text;

namespace SSW.Core.Storage
{
    internal static class AtomicFile
    {
        private const string TemporarySuffix = ".tmp";
        private static readonly Encoding Utf8WithoutBom = new UTF8Encoding(false);

        public static void WriteAllText(string path, string contents)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporaryPath = path + TemporarySuffix;
            File.WriteAllText(temporaryPath, contents, Utf8WithoutBom);

            if (File.Exists(path))
            {
                File.Replace(temporaryPath, path, null);
                return;
            }

            File.Move(temporaryPath, path);
        }
    }
}
