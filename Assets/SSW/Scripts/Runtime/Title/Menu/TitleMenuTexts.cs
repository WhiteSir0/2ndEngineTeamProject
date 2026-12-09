using SSW.Core.Scenes;

namespace SSW.Title.Menu
{
    internal static class TitleMenuTexts
    {
        public static string ProgramName(string sceneName)
        {
            switch (sceneName)
            {
                case SceneNames.Tutorial:
                    return Mal.tutoapp;
                case SceneNames.UserSelect:
                    return Mal.pickuserapp;
                default:
                    return sceneName;
            }
        }
    }
}
