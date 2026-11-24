using SSW.Core.Save;

namespace SSW.Stage
{
    internal static class StageProgress
    {
        public static SaveData Clear(SaveData data, string stageId, int levelsEarned, int currentHealth, int maxHealth)
        {
            if (!data.clearedStageIds.Contains(stageId))
            {
                data.clearedStageIds.Add(stageId);
            }

            data.levels += levelsEarned;
            data.maxHealth = maxHealth;
            data.currentHealth = currentHealth;
            data.currentStageId = string.Empty;
            return data;
        }

        public static int StartingHealth(SaveData data)
        {
            return data.currentHealth > 0 ? data.currentHealth : data.maxHealth;
        }
    }
}
