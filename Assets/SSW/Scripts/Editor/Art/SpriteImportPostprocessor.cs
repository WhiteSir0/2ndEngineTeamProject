using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SSW.EditorTools.Art
{
    internal sealed class SpriteImportPostprocessor : AssetPostprocessor
    {
        private const string ArtRoot = "Assets/SSW/Art/";
        private const uint Version = 2;

        public override uint GetVersion()
        {
            return Version;
        }

        private void OnPreprocessTexture()
        {
            if (!IsManagedTexture(assetPath))
            {
                return;
            }

            Apply((TextureImporter)assetImporter, SpriteImportManifestReader.Resolve(assetPath));
        }

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            HashSet<string> folders = new HashSet<string>();
            CollectManifestFolders(importedAssets, folders);
            CollectManifestFolders(deletedAssets, folders);
            CollectManifestFolders(movedAssets, folders);
            CollectManifestFolders(movedFromAssetPaths, folders);
            if (folders.Count == 0)
            {
                return;
            }

            EditorApplication.delayCall += () => ReimportTextures(folders);
        }

        private static bool IsManagedTexture(string path)
        {
            return path.StartsWith(ArtRoot, StringComparison.Ordinal)
                && string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase);
        }

        private static void CollectManifestFolders(string[] paths, HashSet<string> folders)
        {
            foreach (string path in paths)
            {
                if (path.StartsWith(ArtRoot, StringComparison.Ordinal) && SpriteImportManifestReader.IsManifest(path))
                {
                    folders.Add(Path.GetDirectoryName(path).Replace('\\', '/'));
                }
            }
        }

        private static void ReimportTextures(IEnumerable<string> folders)
        {
            List<string> textures = new List<string>();
            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(folder, "*.png", SearchOption.TopDirectoryOnly))
                {
                    textures.Add(file.Replace('\\', '/'));
                }
            }

            if (textures.Count == 0)
            {
                return;
            }

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string texture in textures)
                {
                    AssetDatabase.ImportAsset(texture, ImportAssetOptions.ForceUpdate);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
        }

        private static void Apply(TextureImporter importer, SpriteImportSettings settings)
        {
            TextureImporterSettings textureSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(textureSettings);
            textureSettings.textureType = TextureImporterType.Sprite;
            textureSettings.spriteMode = (int)(settings.Sheet ? SpriteImportMode.Multiple : SpriteImportMode.Single);
            textureSettings.spritePixelsPerUnit = settings.PixelsPerUnit;
            textureSettings.spriteMeshType = SpriteMeshType.FullRect;
            textureSettings.spriteExtrude = 0;
            textureSettings.spriteGenerateFallbackPhysicsShape = false;
            if (!settings.Sheet)
            {
                textureSettings.spriteAlignment = (int)SpriteAlignment.Custom;
                textureSettings.spritePivot = settings.Pivot;
                textureSettings.spriteBorder = settings.Border;
            }

            textureSettings.filterMode = settings.Filter;
            textureSettings.wrapMode = settings.Wrap;
            textureSettings.mipmapEnabled = false;
            textureSettings.alphaIsTransparency = true;
            textureSettings.alphaSource = TextureImporterAlphaSource.FromInput;
            textureSettings.readable = settings.Readable;
            textureSettings.sRGBTexture = true;
            textureSettings.npotScale = TextureImporterNPOTScale.None;
            importer.SetTextureSettings(textureSettings);

            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.crunchedCompression = false;
        }
    }
}
