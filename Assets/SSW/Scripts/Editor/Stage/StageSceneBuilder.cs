using SSW.Core.Scenes;
using SSW.EditorTools.App;
using SSW.EditorTools.Play;
using SSW.Play;
using SSW.Stage;
using UnityEditor;

namespace SSW.EditorTools.Stage
{
    public static class StageSceneBuilder
    {
        [MenuItem("SSW/Build/Stage Scene")]
        public static void Build()
        {
            PlaySpritesBuilder.Build();
            UiosSceneBuilder.Build<StageApp>(SceneNames.Stage, fields => fields.FindProperty("playSprites").objectReferenceValue = AssetDatabase.LoadAssetAtPath<PlaySprites>(PlaySpritesBuilder.AssetPath));
        }
    }
}
