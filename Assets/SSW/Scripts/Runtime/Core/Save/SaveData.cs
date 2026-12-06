using System;
using System.Collections.Generic;

namespace SSW.Core.Save
{
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        public const int DefaultMaxHealth = 50;

        public int version = CurrentVersion;
        public bool tutorialCleared;
        public List<string> clearedStageIds = new List<string>();
        public string currentStageId = string.Empty;
        public List<AugmentRecord> augments = new List<AugmentRecord>();
        public int levels;
        public int maxHealth = DefaultMaxHealth;
        public int currentHealth = DefaultMaxHealth;
        public List<string> visitedShopIds = new List<string>();
        public List<string> healedShopIds = new List<string>();
        public string mapComputerId = string.Empty;
        public List<string> cardIds = new List<string>();
        public int exp;
        public int expLevels;

        internal void Normalize()
        {
            clearedStageIds ??= new List<string>();
            currentStageId ??= string.Empty;
            augments ??= new List<AugmentRecord>();
            augments.RemoveAll(augment => augment == null);
            visitedShopIds ??= new List<string>();
            healedShopIds ??= new List<string>();
            mapComputerId ??= string.Empty;
            cardIds ??= new List<string>();
        }
    }
}
