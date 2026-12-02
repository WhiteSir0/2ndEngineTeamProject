using System.IO;
using UnityEditor;
using UnityEngine;

namespace SSW.EditorTools.Art
{
    internal static class ArtSpriteLocator
    {
        public static Sprite Load(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            return sprite != null ? sprite : FindInSheets(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileNameWithoutExtension(path));
        }

        private static Sprite FindInSheets(string folder, string spriteName)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                return null;
            }

            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                string sheetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetDirectoryName(sheetPath).Replace('\\', '/') != folder)
                {
                    continue;
                }

                foreach (Object asset in AssetDatabase.LoadAllAssetRepresentationsAtPath(sheetPath))
                {
                    if (asset is Sprite sprite && sprite.name == spriteName)
                    {
                        return sprite;
                    }
                }
            }

            return null;
        }
    }
}
