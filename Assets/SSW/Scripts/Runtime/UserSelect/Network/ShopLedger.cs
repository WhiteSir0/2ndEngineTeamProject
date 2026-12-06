using System;
using System.Collections.Generic;
using SSW.Core.Save;
using SSW.Play;

namespace SSW.UserSelect
{
    internal sealed class ShopLedger
    {
        public const int HealAmount = 20;
        public const int HealCost = 2;

        private readonly SaveData data;
        private readonly List<AugmentInfo> stock = new List<AugmentInfo>(8);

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

        public static ShopLedger For(SaveData data)
        {
            ComputerProgress progress = new ComputerProgress(data);
            List<string> captured = new List<string>(progress.Count);
            for (int i = 0; i < progress.Count; i++)
            {
                if (progress.IsCaptured(i))
                {
                    captured.Add(progress.Computer(i).Id);
                }
            }

            return new ShopLedger(data, captured);
        }

        public IReadOnlyList<AugmentInfo> Stock => stock;
        public int Levels => data.levels;
        public int Health => data.currentHealth;
        public int MaxHealth => data.maxHealth;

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

        public List<AugmentInfo> Featured(int count)
        {
            List<AugmentInfo> picked = new List<AugmentInfo>(count);
            AddUnowned(picked, count, true);
            AddUnowned(picked, count, false);
            return picked;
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

        public bool HasHealed(string shopId)
        {
            return data.healedShopIds.Contains(shopId);
        }

        public bool CanHeal(string shopId)
        {
            return !HasHealed(shopId) && data.levels >= HealCost && data.currentHealth < data.maxHealth;
        }

        public bool TryHeal(string shopId)
        {
            if (!CanHeal(shopId))
            {
                return false;
            }

            data.levels -= HealCost;
            data.currentHealth = Math.Min(data.maxHealth, data.currentHealth + HealAmount);
            data.healedShopIds.Add(shopId);
            return true;
        }

        private void AddUnowned(List<AugmentInfo> picked, int count, bool teacherPrograms)
        {
            foreach (AugmentInfo info in stock)
            {
                if (picked.Count == count)
                {
                    return;
                }

                if (info.IsTeacherProgram == teacherPrograms && !Owns(info))
                {
                    picked.Add(info);
                }
            }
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
