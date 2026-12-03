using System.IO;
using SSW.Core.Save;
using SSW.Core.Scenes;

namespace SSW.Title.Menu
{
    internal enum NewGameStep
    {
        NotInstalled,
        ConfirmOverwrite,
        Begin
    }

    internal enum ContinueOutcome
    {
        Launch,
        Corrupted,
        Missing
    }

    internal readonly struct ContinuePlan
    {
        public ContinuePlan(ContinueOutcome outcome, string sceneName, string corruptFileName)
        {
            Outcome = outcome;
            SceneName = sceneName;
            CorruptFileName = corruptFileName;
        }

        public ContinueOutcome Outcome { get; }
        public string SceneName { get; }
        public string CorruptFileName { get; }
    }

    internal static class TitleRoutes
    {
        public static NewGameStep ForNewGame(bool tutorialAvailable, bool hasSave)
        {
            if (!tutorialAvailable)
            {
                return NewGameStep.NotInstalled;
            }

            return hasSave ? NewGameStep.ConfirmOverwrite : NewGameStep.Begin;
        }

        public static ContinuePlan ForContinue(SaveLoadResult result)
        {
            switch (result.Status)
            {
                case SaveLoadStatus.Loaded:
                    return new ContinuePlan(ContinueOutcome.Launch, SceneAfter(result.Data), string.Empty);
                case SaveLoadStatus.Corrupted:
                    return new ContinuePlan(ContinueOutcome.Corrupted, string.Empty, Path.GetFileName(result.CorruptFilePath));
                default:
                    return new ContinuePlan(ContinueOutcome.Missing, string.Empty, string.Empty);
            }
        }

        public static string SceneAfter(SaveData data)
        {
            return data.tutorialCleared ? SceneNames.UserSelect : SceneNames.Tutorial;
        }
    }
}
