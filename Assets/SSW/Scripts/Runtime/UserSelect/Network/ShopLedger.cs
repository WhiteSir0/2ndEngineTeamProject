using System;
using System.Collections.Generic;
using SSW.Core.Save;
using SSW.Play;

namespace SSW.UserSelect
{
    internal sealed class ShopLedger
    {
        public const int HealAmount = 40;
        public const int HealCost = 2;

        private readonly SaveData data;
        private readonly List<AugmentInfo> stock = new List<AugmentInfo>(8);
        private bool healed;

        public ShopLedger(SaveData data, ICollection<string> capturedComputerIds)
        {
            this.data = data;
            foreach (AugmentInfo info in AugmentCatalog.All)
            {
                if (!info.IsTeacherProgram || capturedComputerIds.Contains(info.OwnerId))
                {
                    stock.Add(info);
                }
            }
        }

        public IReadOnlyList<AugmentInfo> Stock => stock;
        public int Levels => data.levels;
        public int Health => data.currentHealth;
        public int MaxHealth => data.maxHealth;
        public bool CanHeal => !healed && data.levels >= HealCost && data.currentHealth < data.maxHealth;
        public bool HasHealed => healed;

        public bool Owns(AugmentInfo info)
        {
            foreach (AugmentRecord record in data.augments)
            {
                if (record.id == info.Id)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CanInstall(AugmentInfo info)
        {
            return !Owns(info) && data.levels >= info.Cost;
        }

        public bool TryInstall(AugmentInfo info)
        {
            if (!CanInstall(info))
            {
                return false;
            }

            data.levels -= info.Cost;
            data.augments.Add(new AugmentRecord(info.Id, info.IsTeacherProgram));
            return true;
        }

        public bool TryHeal()
        {
            if (!CanHeal)
            {
                return false;
            }

            data.levels -= HealCost;
            data.currentHealth = Math.Min(data.maxHealth, data.currentHealth + HealAmount);
            healed = true;
            return true;
        }

        public void MarkVisited(string shopId)
        {
            if (!data.visitedShopIds.Contains(shopId))
            {
                data.visitedShopIds.Add(shopId);
            }
        }
    }
}
