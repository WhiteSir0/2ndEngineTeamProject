using System;
using System.Collections.Generic;
using SSW.Core.Save;
using SSW.Play;

namespace SSW.Stage
{
    internal static class StageProgress
    {
        private static readonly float[] HealthScales = { 1f, 1.2f, 1.4f, 1.7f };
        private static readonly float[] DamageScales = { 1f, 1.15f, 1.3f, 1.5f };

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

        public static void KeepGrowth(SaveData data, IEnumerable<string> cardIds, int exp, int expLevels)
        {
            data.cardIds = new List<string>(cardIds);
            data.exp = exp;
            data.expLevels = expLevels;
        }

        public static EnemyThreat ThreatFor(int computerIndex)
        {
            int index = Math.Clamp(computerIndex, 0, HealthScales.Length - 1);
            return new EnemyThreat(HealthScales[index], DamageScales[index]);
        }
    }
}
