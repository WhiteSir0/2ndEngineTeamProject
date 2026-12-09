using System;
using System.IO;
using UnityEngine;

namespace SSW.EditorTools.Art
{
    [Serializable]
    internal sealed class SpriteImportManifest
    {
        public SpriteImportEntry[] sprites = new SpriteImportEntry[0];
    }

    [Serializable]
    internal sealed class SpriteImportEntry
    {
        public string file;
        public int ppu;
        public string filter;
        public string wrap;
        public bool readable;
        public float[] border;
        public float[] pivot;
        public bool sheet;
    }

    internal readonly struct SpriteImportSettings
    {
        public const int DefaultPixelsPerUnit = 16;

        private SpriteImportSettings(int pixelsPerUnit, FilterMode filter, TextureWrapMode wrap, bool readable, Vector4 border, Vector2 pivot, bool sheet)
        {
            Sheet = sheet;
            PixelsPerUnit = pixelsPerUnit;
            Filter = filter;
            Wrap = wrap;
            Readable = readable;
            Border = border;
            Pivot = pivot;
        }

        public int PixelsPerUnit { get; }
        public FilterMode Filter { get; }
        public TextureWrapMode Wrap { get; }
        public bool Readable { get; }
        public Vector4 Border { get; }
        public Vector2 Pivot { get; }
        public bool Sheet { get; }

        public static SpriteImportSettings Default => new SpriteImportSettings(DefaultPixelsPerUnit, FilterMode.Point, TextureWrapMode.Clamp, false, Vector4.zero, new Vector2(0.5f, 0.5f), false);

        public static SpriteImportSettings From(SpriteImportEntry entry)
        {
            int ppu = entry.ppu > 0 ? entry.ppu : DefaultPixelsPerUnit;
            FilterMode filter = string.Equals(entry.filter, "bilinear", StringComparison.OrdinalIgnoreCase) ? FilterMode.Bilinear : FilterMode.Point;
            TextureWrapMode wrap = string.Equals(entry.wrap, "repeat", StringComparison.OrdinalIgnoreCase) ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            Vector4 border = entry.border != null && entry.border.Length == 4
                ? new Vector4(entry.border[0], entry.border[1], entry.border[2], entry.border[3])
                : Vector4.zero;
            Vector2 pivot = entry.pivot != null && entry.pivot.Length == 2
                ? new Vector2(entry.pivot[0], entry.pivot[1])
                : new Vector2(0.5f, 0.5f);
            return new SpriteImportSettings(ppu, filter, wrap, entry.readable, border, pivot, entry.sheet);
        }
    }

    internal static class SpriteImportManifestReader
    {
        public const string FileName = "SpriteImport.json";

        public static bool IsManifest(string assetPath)
        {
            return string.Equals(Path.GetFileName(assetPath), FileName, StringComparison.Ordinal);
        }

        public static string ManifestPathFor(string assetPath)
        {
            return Path.GetDirectoryName(assetPath).Replace('\\', '/') + "/" + FileName;
        }

        public static SpriteImportSettings Resolve(string texturePath)
        {
            string manifestPath = ManifestPathFor(texturePath);
            if (!File.Exists(manifestPath))
            {
                return SpriteImportSettings.Default;
            }

            SpriteImportManifest manifest = Read(manifestPath);
            if (manifest == null || manifest.sprites == null)
            {
                return SpriteImportSettings.Default;
            }

            string fileName = Path.GetFileName(texturePath);
            foreach (SpriteImportEntry entry in manifest.sprites)
            {
                if (entry != null && string.Equals(entry.file, fileName, StringComparison.Ordinal))
                {
                    return SpriteImportSettings.From(entry);
                }
            }

            return SpriteImportSettings.Default;
        }

        private static SpriteImportManifest Read(string manifestPath)
        {
            try
            {
                return JsonUtility.FromJson<SpriteImportManifest>(File.ReadAllText(manifestPath));
            }
            catch (Exception exception) when (exception is ArgumentException || exception is IOException)
            {
                Debug.LogError("Sprite import manifest could not be read: " + manifestPath + " (" + exception.Message + ")");
                return null;
            }
        }
    }
}
