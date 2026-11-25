using System.IO;
using SSW.Core.Save;
using UnityEngine;

namespace SSW.UserSelect
{
    internal enum SaveProblem
    {
        None,
        Corrupted,
        ReadFailed
    }

    internal readonly struct UserSelectEntry
    {
        private UserSelectEntry(SaveData data, SaveProblem problem, string problemFileName)
        {
            Data = data;
            Problem = problem;
            ProblemFileName = problemFileName;
        }

        public SaveData Data { get; }
        public SaveProblem Problem { get; }
        public string ProblemFileName { get; }
        public bool RequiresTutorial => !Data.tutorialCleared;

        public static UserSelectEntry Load(SaveStore saves)
        {
            try
            {
                return From(saves.Load());
            }
            catch (SaveStoreException exception)
            {
                Debug.LogException(exception);
                return ReadFailed(exception.FilePath);
            }
        }

        public static UserSelectEntry From(SaveLoadResult result)
        {
            switch (result.Status)
            {
                case SaveLoadStatus.Loaded:
                    return new UserSelectEntry(result.Data, SaveProblem.None, string.Empty);
                case SaveLoadStatus.Corrupted:
                    return new UserSelectEntry(new SaveData(), SaveProblem.Corrupted, Path.GetFileName(result.CorruptFilePath));
                default:
                    return new UserSelectEntry(new SaveData(), SaveProblem.None, string.Empty);
            }
        }

        public static UserSelectEntry ReadFailed(string filePath)
        {
            return new UserSelectEntry(new SaveData(), SaveProblem.ReadFailed, Path.GetFileName(filePath));
        }
    }
}
