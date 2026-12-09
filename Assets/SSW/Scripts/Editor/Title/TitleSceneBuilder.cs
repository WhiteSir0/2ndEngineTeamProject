using SSW.Core.Scenes;
using SSW.EditorTools.App;
using SSW.Title;
using UnityEditor;

namespace SSW.EditorTools.Title
{
    public static class TitleSceneBuilder
    {
        [MenuItem("SSW/Build/Title Scene")]
        public static void Build()
        {
            UiosSceneBuilder.Build<TitleApp>(SceneNames.Title);
        }
    }
}
