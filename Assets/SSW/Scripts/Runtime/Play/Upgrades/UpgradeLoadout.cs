using System;
using System.Collections.Generic;

namespace SSW.Play
{
    public sealed class UpgradeLoadout
    {
        private readonly List<UpgradeCard> permanent = new List<UpgradeCard>(16);
        private readonly List<UpgradeOffer> temporary = new List<UpgradeOffer>(4);

        public UpgradeLoadout(IEnumerable<string> permanentIds)
        {
            Restore(permanentIds);
        }

        public IReadOnlyList<UpgradeCard> Permanent => permanent;

        public void Restore(IEnumerable<string> permanentIds)
        {
            permanent.Clear();
            temporary.Clear();
            foreach (string id in permanentIds)
            {
                UpgradeCard card = UpgradeCatalog.Find(id);
                if (card != null)
                {
                    permanent.Add(card);
                }
            }
        }

        public void Add(UpgradeOffer offer)
        {
            if (offer.IsTemporary)
            {
                temporary.Add(offer);
            }
            else
            {
                permanent.Add(offer.Card);
            }
        }

        public int Picks(UpgradeCard card)
        {
            int count = 0;
            foreach (UpgradeCard owned in permanent)
            {
                if (owned == card)
                {
                    count++;
                }
            }

            return count;
        }

        public int CategoryPicks(UpgradeCategory category)
        {
            int count = 0;
            foreach (UpgradeCard owned in permanent)
            {
                if (owned.Category == category)
                {
                    count++;
                }
            }

            return count;
        }

        public int SynergyTier(UpgradeCategory category)
        {
            return Math.Min(UpgradeCatalog.MaxSynergyTier, CategoryPicks(category) / UpgradeCatalog.SynergyStep);
        }

        public List<string> PermanentIds()
        {
            List<string> ids = new List<string>(permanent.Count);
            foreach (UpgradeCard card in permanent)
            {
                ids.Add(card.Id);
            }

            return ids;
        }

        public void Apply(PlayerStats stats)
        {
            stats.Reset();
            foreach (UpgradeCard card in permanent)
            {
                Apply(stats, card.Stat, card.Amount);
            }

            foreach (UpgradeOffer offer in temporary)
            {
                Apply(stats, offer.Card.Stat, offer.Amount);
            }

            foreach (UpgradeCategory category in (UpgradeCategory[])Enum.GetValues(typeof(UpgradeCategory)))
            {
                int tier = SynergyTier(category);
                if (tier > 0)
                {
                    Apply(stats, UpgradeCatalog.SynergyStat(category), UpgradeCatalog.SynergyAmount(category) * tier);
                }
            }
        }

        public static float Read(PlayerStats stats, UpgradeStat stat)
        {
            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                    return stats.MaxHealth;
                case UpgradeStat.Attack:
                    return stats.Attack;
                case UpgradeStat.AttackSpeed:
                    return stats.AttackSpeed;
                case UpgradeStat.JumpHeight:
                    return stats.JumpHeight;
                case UpgradeStat.DamageReduction:
                    return stats.DamageReduction;
                case UpgradeStat.Defense:
                    return stats.Defense;
                default:
                    return 0f;
            }
        }

        private static void Apply(PlayerStats stats, UpgradeStat stat, float amount)
        {
            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                    stats.MaxHealth += (int)Math.Round(amount);
                    break;
                case UpgradeStat.Attack:
                    stats.Attack += (int)Math.Round(amount);
                    break;
                case UpgradeStat.AttackSpeed:
                    stats.AttackSpeed += amount;
                    break;
                case UpgradeStat.JumpHeight:
                    stats.JumpHeight += amount;
                    break;
                case UpgradeStat.DamageReduction:
                    stats.DamageReduction += amount;
                    break;
                case UpgradeStat.Defense:
                    stats.Defense += (int)Math.Round(amount);
                    break;
            }
        }
    }
}
