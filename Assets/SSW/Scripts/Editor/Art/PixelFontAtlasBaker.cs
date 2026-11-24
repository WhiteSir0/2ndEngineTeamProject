using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace SSW.EditorTools.Art
{
    public static class PixelFontAtlasBaker
    {
        public const string CharsetPath = PixelFontBuilder.FontFolder + "/charset.txt";

        [MenuItem("SSW/Build/Bake Pixel Font Atlases")]
        public static string Bake()
        {
            string charset = File.ReadAllText(CharsetPath);
            List<string> report = new List<string>();
            foreach (string assetPath in PixelFontBuilder.AssetPaths())
            {
                TMP_FontAsset asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
                if (asset == null)
                {
                    throw new FileNotFoundException("Pixel font asset not found: " + assetPath, assetPath);
                }

                report.Add(BakeAsset(asset, charset));
            }

            AssetDatabase.SaveAssets();
            return string.Join("\n", report);
        }

        private static string BakeAsset(TMP_FontAsset asset, string charset)
        {
            asset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            asset.ClearFontAssetData(false);
            asset.TryAddCharacters(charset, out string missing);
            asset.atlasPopulationMode = AtlasPopulationMode.Static;
            PixelFontBuilder.ApplyPointFilter(asset);
            EditorUtility.SetDirty(asset);
            foreach (Texture2D atlas in asset.atlasTextures)
            {
                EditorUtility.SetDirty(atlas);
            }

            return asset.name + ": " + asset.characterTable.Count + " glyphs, " + asset.atlasTextures.Length + " atlas, missing " + (missing?.Length ?? 0);
        }
    }
}
