using System.IO;
using SSW.Core.Scenes;
using SSW.EditorTools.App;
using SSW.EditorTools.Art;
using SSW.UserSelect;
using UnityEditor;
using UnityEngine;

namespace SSW.EditorTools.UserSelect
{
    public static class UserSelectSceneBuilder
    {
        private const string AvatarFolder = "Assets/SSW/Art/Avatars";
        private const string LockedSuffix = "_locked";

        [MenuItem("SSW/Build/UserSelect Scene")]
        public static void Build()
        {
            Sprite[] avatars = LoadAvatars(string.Empty);
            Sprite[] lockedAvatars = LoadAvatars(LockedSuffix);
            UiosSceneBuilder.Build<UserSelectApp>(SceneNames.UserSelect, fields =>
            {
                Assign(fields.FindProperty("avatars"), avatars);
                Assign(fields.FindProperty("lockedAvatars"), lockedAvatars);
            });
        }

        private static Sprite[] LoadAvatars(string suffix)
        {
            Sprite[] sprites = new Sprite[TeacherComputers.Count];
            for (int i = 0; i < sprites.Length; i++)
            {
                sprites[i] = LoadAvatar(TeacherComputers.All[i].Id + suffix);
            }

            return sprites;
        }

        private static void Assign(SerializedProperty list, Sprite[] sprites)
        {
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            }
        }

        private static Sprite LoadAvatar(string name)
        {
            string path = AvatarFolder + "/avatar_" + name + ".png";
            Sprite sprite = ArtSpriteLocator.Load(path);
            if (sprite == null)
            {
                throw new FileNotFoundException("Avatar sprite not found: " + path, path);
            }

            return sprite;
        }
    }
}
