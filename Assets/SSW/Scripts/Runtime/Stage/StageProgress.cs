using System;
using System.Collections.Generic;
using SSW.Core.Save;
using SSW.Play;

namespace SSW.Stage
{
    internal static class StageProgress
    {
        private static readonly float[] HealthScales = { 1.1f, 1.35f, 1.6f, 1.9f };
        private static readonly float[] DamageScales = { 1.15f, 1.35f, 1.55f, 1.8f };
        private static readonly float[] BossTempos = { 1.1f, 1.18f, 1.26f, 1.34f };
        private static readonly float[] MobTempos = { 1f, 1.05f, 1.1f, 1.15f };
        private static readonly float[] BossDensities = { 1f, 1.2f, 1.45f, 1.7f };
        private static readonly float[] MobDensities = { 0.75f, 0.85f, 1f, 1.15f };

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

        public static int StartingHealth(SaveData data, int maxHealth)
        {
            int current = data.currentHealth > 0 ? data.currentHealth : data.maxHealth;
            return ScaleHealth(current, data.maxHealth, maxHealth);
        }

        public static int ScaleHealth(int health, int fromMax, int toMax)
        {
            if (fromMax <= 0 || fromMax == toMax)
            {
                return Math.Clamp(health, 0, toMax);
            }

            int scaled = (int)Math.Round(health * (double)toMax / fromMax);
            return Math.Clamp(scaled, health > 0 ? 1 : 0, toMax);
        }

        public static void KeepGrowth(SaveData data, IEnumerable<string> cardIds, int exp, int expLevels)
        {
            data.cardIds = new List<string>(cardIds);
            data.exp = exp;
            data.expLevels = expLevels;
        }

        public static float DanmakuDensityFor(int computerIndex, bool bossWave)
        {
            float[] densities = bossWave ? BossDensities : MobDensities;
            return densities[Level(computerIndex)];
        }

        public static EnemyThreat ThreatFor(int computerIndex, bool bossWave)
        {
            int level = Level(computerIndex);
            float tempo = bossWave ? BossTempos[level] : MobTempos[level];
            return new EnemyThreat(HealthScales[level], DamageScales[level], tempo);
        }

        private static int Level(int computerIndex)
        {
            return Math.Clamp(computerIndex, 0, HealthScales.Length - 1);
        }
    }
}
