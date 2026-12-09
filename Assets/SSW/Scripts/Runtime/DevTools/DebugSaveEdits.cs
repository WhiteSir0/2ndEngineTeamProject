using System;
using SSW.Core.Save;
using SSW.UserSelect;

namespace SSW.DevTools
{
    internal static class DebugSaveEdits
    {
        public static void AddLevels(SaveData data, int amount)
        {
            data.levels = Math.Max(0, data.levels + amount);
        }

        public static bool CaptureNextComputer(SaveData data)
        {
            data.tutorialCleared = true;
            foreach (TeacherComputer computer in TeacherComputers.All)
            {
                if (IsCaptured(data, computer))
                {
                    continue;
                }

                Capture(data, computer);
                return true;
            }

            return false;
        }

        public static void CaptureAll(SaveData data)
        {
            data.tutorialCleared = true;
            foreach (TeacherComputer computer in TeacherComputers.All)
            {
                Capture(data, computer);
            }
        }

        public static void ForgetCaptures(SaveData data)
        {
            data.clearedStageIds.Clear();
            data.visitedShopIds.Clear();
            data.currentStageId = string.Empty;
            data.mapComputerId = string.Empty;
        }

        public static void PrepareStage(SaveData data, TeacherComputer computer, int node)
        {
            data.tutorialCleared = true;
            data.currentStageId = computer.StageIds[node];
            data.mapComputerId = computer.Id;
        }

        private static bool IsCaptured(SaveData data, TeacherComputer computer)
        {
            foreach (string stageId in computer.StageIds)
            {
                if (!data.clearedStageIds.Contains(stageId))
                {
                    return false;
                }
            }

            return true;
        }

        private static void Capture(SaveData data, TeacherComputer computer)
        {
            foreach (string stageId in computer.StageIds)
            {
                if (!data.clearedStageIds.Contains(stageId))
                {
                    data.clearedStageIds.Add(stageId);
                }
            }
        }
    }
}
