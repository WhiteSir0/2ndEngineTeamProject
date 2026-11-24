using System;
using System.Collections.Generic;
using System.Reflection;
using SSW.EditorTools.Art;
using SSW.PixelUI;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.EditorTools.PixelUI
{
    public static class PixelThemeBuilder
    {
        public const string ThemePath = "Assets/SSW/Data/PixelTheme.asset";

        private const string DataParent = "Assets/SSW";
        private const string DataFolderName = "Data";
        private const string IconsProperty = "icons";
        private const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        [MenuItem("SSW/Build/Pixel Theme")]
        public static void Build()
        {
            EnsureDataFolder();
            PixelTheme theme = AssetDatabase.LoadAssetAtPath<PixelTheme>(ThemePath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<PixelTheme>();
                AssetDatabase.CreateAsset(theme, ThemePath);
            }

            SerializedObject serialized = new SerializedObject(theme);
            List<string> missing = new List<string>();
            AssignTaggedFields(serialized, typeof(PixelTheme), string.Empty, missing);
            AssignIcons(serialized.FindProperty(IconsProperty), missing);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();

            if (missing.Count > 0)
            {
                Debug.LogError("Pixel theme is missing " + missing.Count + " asset(s):\n" + string.Join("\n", missing), theme);
            }
        }

        private static void EnsureDataFolder()
        {
            if (!AssetDatabase.IsValidFolder(DataParent + "/" + DataFolderName))
            {
                AssetDatabase.CreateFolder(DataParent, DataFolderName);
            }
        }

        private static void AssignTaggedFields(SerializedObject serialized, Type type, string prefix, List<string> missing)
        {
            foreach (FieldInfo field in type.GetFields(FieldFlags))
            {
                string propertyPath = prefix + field.Name;
                PixelAssetAttribute contract = field.GetCustomAttribute<PixelAssetAttribute>();
                if (contract != null)
                {
                    AssignContract(serialized.FindProperty(propertyPath), field.FieldType, contract, missing);
                    continue;
                }

                if (IsThemeGroup(field))
                {
                    AssignTaggedFields(serialized, field.FieldType, propertyPath + ".", missing);
                }
            }
        }

        private static bool IsThemeGroup(FieldInfo field)
        {
            Type fieldType = field.FieldType;
            return fieldType.IsClass
                && fieldType.Namespace == typeof(PixelTheme).Namespace
                && fieldType.IsDefined(typeof(SerializableAttribute), false)
                && field.IsDefined(typeof(SerializeField), false);
        }

        private static void AssignContract(SerializedProperty property, Type fieldType, PixelAssetAttribute contract, List<string> missing)
        {
            if (contract.Count <= 0)
            {
                property.objectReferenceValue = Load(contract.ResolvePath(0), fieldType, contract.Optional, missing);
                return;
            }

            Type elementType = fieldType.GetElementType();
            property.arraySize = contract.Count;
            for (int i = 0; i < contract.Count; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = Load(contract.ResolvePath(i), elementType, contract.Optional, missing);
            }
        }

        private static void AssignIcons(SerializedProperty icons, List<string> missing)
        {
            List<IconSource> sources = new List<IconSource>();
            foreach (string name in PixelIcons.Standard)
            {
                sources.Add(new IconSource(name, PixelIcons.IconsFolder, true));
            }

            foreach (string name in PixelIcons.BrandIcons)
            {
                sources.Add(new IconSource(name, PixelIcons.BrandFolder, true));
            }

            foreach (string name in PixelIcons.SmallOnly)
            {
                sources.Add(new IconSource(name, PixelIcons.IconsFolder, false));
            }

            icons.arraySize = sources.Count;
            for (int i = 0; i < sources.Count; i++)
            {
                IconSource source = sources[i];
                SerializedProperty entry = icons.GetArrayElementAtIndex(i);
                string folder = PixelAssetAttribute.ArtRoot + source.Folder + "/";
                entry.FindPropertyRelative("name").stringValue = source.Name;
                entry.FindPropertyRelative("small").objectReferenceValue = Load(folder + PixelIcons.SmallFileName(source.Name), typeof(Sprite), false, missing);
                entry.FindPropertyRelative("large").objectReferenceValue = source.HasLarge
                    ? Load(folder + PixelIcons.LargeFileName(source.Name), typeof(Sprite), false, missing)
                    : null;
            }
        }

        private static Object Load(string path, Type type, bool optional, List<string> missing)
        {
            Object asset = type == typeof(Sprite) ? ArtSpriteLocator.Load(path) : AssetDatabase.LoadAssetAtPath(path, type);
            if (asset == null && !optional)
            {
                missing.Add(path);
            }

            return asset;
        }

        private readonly struct IconSource
        {
            public IconSource(string name, string folder, bool hasLarge)
            {
                Name = name;
                Folder = folder;
                HasLarge = hasLarge;
            }

            public string Name { get; }
            public string Folder { get; }
            public bool HasLarge { get; }
        }
    }
}
