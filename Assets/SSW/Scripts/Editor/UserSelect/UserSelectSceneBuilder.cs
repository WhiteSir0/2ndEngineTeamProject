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
        private const string LockedAvatarName = "locked";

        [MenuItem("SSW/Build/UserSelect Scene")]
        public static void Build()
        {
            Sprite[] avatars = new Sprite[TeacherComputers.Count];
            for (int i = 0; i < avatars.Length; i++)
            {
                avatars[i] = LoadAvatar(TeacherComputers.All[i].Id);
            }

            Sprite lockedAvatar = LoadAvatar(LockedAvatarName);
            UiosSceneBuilder.Build<UserSelectApp>(SceneNames.UserSelect, fields =>
            {
                SerializedProperty list = fields.FindProperty("avatars");
                list.arraySize = avatars.Length;
                for (int i = 0; i < avatars.Length; i++)
                {
                    list.GetArrayElementAtIndex(i).objectReferenceValue = avatars[i];
                }

                fields.FindProperty("lockedAvatar").objectReferenceValue = lockedAvatar;
            });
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
