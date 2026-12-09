using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace SSW.EditorTools.Art
{
    public static class PixelFontBuilder
    {
        public const string FontFolder = "Assets/SSW/Art/Fonts/Galmuri";

        private const GlyphRenderMode RenderMode = GlyphRenderMode.RASTER_HINTED;
        private const int AtlasSize = 1024;
        private const int Padding = 2;
        private const string AssetSuffix = " Pixel.asset";

        private static readonly PixelFontSource[] Sources =
        {
            new PixelFontSource("Galmuri11", 12),
            new PixelFontSource("Galmuri11-Bold", 12),
            new PixelFontSource("Galmuri9", 10),
            new PixelFontSource("Galmuri7", 8)
        };

        [MenuItem("SSW/Build/Pixel Fonts")]
        public static void Build()
        {
            List<string> missing = new List<string>();
            foreach (PixelFontSource source in Sources)
            {
                string fontPath = FontFolder + "/" + source.FileName + ".ttf";
                Font font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
                if (font == null)
                {
                    missing.Add(fontPath);
                    continue;
                }

                BuildFontAsset(font, source, AssetPathFor(source.FileName));
            }

            AssetDatabase.SaveAssets();
            if (missing.Count > 0)
            {
                Debug.LogError("Pixel font sources are missing: " + string.Join(", ", missing));
                return;
            }

            PixelFontAtlasBaker.Bake();
        }

        public static IEnumerable<string> AssetPaths()
        {
            foreach (PixelFontSource source in Sources)
            {
                yield return AssetPathFor(source.FileName);
            }
        }

        public static string AssetPathFor(string fontFileName)
        {
            return FontFolder + "/" + fontFileName + AssetSuffix;
        }

        private static void BuildFontAsset(Font font, PixelFontSource source, string assetPath)
        {
            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null && Matches(existing, font, source))
            {
                ApplyPointFilter(existing);
                return;
            }

            TMP_FontAsset fresh = TMP_FontAsset.CreateFontAsset(font, source.SamplingSize, Padding, RenderMode, AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic, true);
            if (fresh == null)
            {
                Debug.LogError("Pixel font asset could not be created from " + AssetDatabase.GetAssetPath(font) + ". Check that Include Font Data is enabled.");
                return;
            }

            string assetName = Path.GetFileNameWithoutExtension(assetPath);
            fresh.name = assetName;
            fresh.atlasTextures[0].name = assetName + " Atlas";
            fresh.material.name = assetName + " Material";
            fresh.atlasTextures[0].filterMode = FilterMode.Point;

            if (existing == null)
            {
                AssetDatabase.CreateAsset(fresh, assetPath);
                AssetDatabase.AddObjectToAsset(fresh.atlasTextures[0], fresh);
                AssetDatabase.AddObjectToAsset(fresh.material, fresh);
                EditorUtility.SetDirty(fresh);
                return;
            }

            ReplaceContents(existing, fresh, assetPath, assetName);
        }

        private static void ReplaceContents(TMP_FontAsset existing, TMP_FontAsset fresh, string assetPath, string assetName)
        {
            foreach (Object subAsset in AssetDatabase.LoadAllAssetRepresentationsAtPath(assetPath))
            {
                AssetDatabase.RemoveObjectFromAsset(subAsset);
                Object.DestroyImmediate(subAsset, true);
            }

            EditorUtility.CopySerialized(fresh, existing);
            existing.name = assetName;
            AssetDatabase.AddObjectToAsset(existing.atlasTextures[0], existing);
            AssetDatabase.AddObjectToAsset(existing.material, existing);
            existing.ReadFontAssetDefinition();
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(fresh);
        }

        private static bool Matches(TMP_FontAsset asset, Font font, PixelFontSource source)
        {
            return asset.atlasRenderMode == RenderMode
                && asset.atlasPadding == Padding
                && asset.atlasWidth == AtlasSize
                && asset.atlasHeight == AtlasSize
                && asset.isMultiAtlasTexturesEnabled
                && asset.sourceFontFile == font
                && Mathf.Approximately(asset.faceInfo.pointSize, source.SamplingSize)
                && asset.material != null
                && asset.atlasTextures != null
                && asset.atlasTextures.Length > 0
                && asset.atlasTextures[0] != null;
        }

        internal static void ApplyPointFilter(TMP_FontAsset asset)
        {
            foreach (Texture2D atlas in asset.atlasTextures)
            {
                if (atlas != null && atlas.filterMode != FilterMode.Point)
                {
                    atlas.filterMode = FilterMode.Point;
                    EditorUtility.SetDirty(atlas);
                }
            }
        }

        private readonly struct PixelFontSource
        {
            public PixelFontSource(string fileName, int samplingSize)
            {
                FileName = fileName;
                SamplingSize = samplingSize;
            }

            public string FileName { get; }
            public int SamplingSize { get; }
        }
    }
}
