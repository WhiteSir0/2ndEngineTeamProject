using SSW.Core.Scenes;
using SSW.EditorTools.App;
using SSW.EditorTools.Play;
using SSW.Play;
using SSW.Tutorial;
using UnityEditor;

namespace SSW.EditorTools.Tutorial
{
    public static class TutorialSceneBuilder
    {
        [MenuItem("SSW/Build/Tutorial Scene")]
        public static void Build()
        {
            PlaySprites sprites = PlaySpritesBuilder.Build();
            UiosSceneBuilder.Build<TutorialApp>(SceneNames.Tutorial, fields => fields.FindProperty("playSprites").objectReferenceValue = sprites);
        }
    }
}
