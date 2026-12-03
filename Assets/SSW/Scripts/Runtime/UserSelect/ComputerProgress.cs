using System.Collections.Generic;
using SSW.Core.Save;

namespace SSW.UserSelect
{
    internal sealed class ComputerProgress
    {
        private readonly bool tutorialCleared;
        private readonly int[] clearedCounts;
        private readonly string[] nextStageIds;

        public ComputerProgress(SaveData data)
        {
            tutorialCleared = data.tutorialCleared;
            HashSet<string> cleared = new HashSet<string>(data.clearedStageIds);
            int count = TeacherComputers.Count;
            clearedCounts = new int[count];
            nextStageIds = new string[count];
            for (int i = 0; i < count; i++)
            {
                TeacherComputer computer = TeacherComputers.All[i];
                clearedCounts[i] = CountCleared(computer, cleared);
                nextStageIds[i] = FirstUncleared(computer, cleared);
            }

            InitialSelection = FindInitialSelection();
        }

        public int Count => clearedCounts.Length;
        public int InitialSelection { get; }
        public bool AllCaptured => CapturedCount == Count;

        public int CapturedCount
        {
            get
            {
                int captured = 0;
                for (int i = 0; i < Count; i++)
                {
                    if (IsCaptured(i))
                    {
                        captured++;
                    }
                }

                return captured;
            }
        }

        public TeacherComputer Computer(int index)
        {
            return TeacherComputers.All[index];
        }

        public int ClearedCount(int index)
        {
            return clearedCounts[index];
        }

        public bool IsCaptured(int index)
        {
            return clearedCounts[index] == TeacherComputers.StagesPerComputer;
        }

        public bool IsUnlocked(int index)
        {
            return index == 0 ? tutorialCleared : IsCaptured(index - 1);
        }

        public string NextStageId(int index)
        {
            return nextStageIds[index];
        }

        private int FindInitialSelection()
        {
            for (int i = 0; i < Count; i++)
            {
                if (IsUnlocked(i) && !IsCaptured(i))
                {
                    return i;
                }
            }

            return AllCaptured ? Count - 1 : 0;
        }

        private static int CountCleared(TeacherComputer computer, HashSet<string> cleared)
        {
            int total = 0;
            foreach (string stageId in computer.StageIds)
            {
                if (cleared.Contains(stageId))
                {
                    total++;
                }
            }

            return total;
        }

        private static string FirstUncleared(TeacherComputer computer, HashSet<string> cleared)
        {
            foreach (string stageId in computer.StageIds)
            {
                if (!cleared.Contains(stageId))
                {
                    return stageId;
                }
            }

            return computer.FirstStageId;
        }
    }
}
