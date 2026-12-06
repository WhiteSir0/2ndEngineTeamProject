using System;
using System.Collections.Generic;
using UnityEngine;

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

        public event Action Changed;

        public IReadOnlyList<UpgradeCard> Permanent => permanent;
        public IReadOnlyList<UpgradeOffer> Temporary => temporary;
        public float WeaponCooldownScale => 1f - UpgradeCatalog.SynergyAmount(UpgradeCategory.Tool) * SynergyTier(UpgradeCategory.Tool);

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

            Changed?.Invoke();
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

            Changed?.Invoke();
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

        public int TrialPicks(UpgradeCard card)
        {
            int count = 0;
            foreach (UpgradeOffer offer in temporary)
            {
                if (offer.Card == card)
                {
                    count++;
                }
            }

            return count;
        }

        public int Installs(UpgradeCard card)
        {
            return Picks(card) + TrialPicks(card);
        }

        public int WeaponLevel(UpgradeCard card)
        {
            float levels = Picks(card) * card.Amount;
            foreach (UpgradeOffer offer in temporary)
            {
                if (offer.Card == card)
                {
                    levels += offer.Amount;
                }
            }

            return Math.Min(UpgradeCatalog.MaxWeaponLevel, (int)Math.Round(levels));
        }

        public bool IsMaxed(UpgradeCard card)
        {
            return card.IsWeapon && Picks(card) >= UpgradeCatalog.MaxWeaponLevel;
        }

        public void CollectApps(List<UpgradeCard> apps)
        {
            apps.Clear();
            AppendApps(apps, true);
            AppendApps(apps, false);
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
                ApplyStat(stats, card.Stat, card.Amount);
                ApplyPerk(stats, card.Id, 1f);
            }

            foreach (UpgradeOffer offer in temporary)
            {
                ApplyStat(stats, offer.Card.Stat, offer.Amount);
                ApplyPerk(stats, offer.Card.Id, 1.5f);
            }

            foreach (UpgradeCategory category in (UpgradeCategory[])Enum.GetValues(typeof(UpgradeCategory)))
            {
                int tier = SynergyTier(category);
                if (tier > 0)
                {
                    ApplyStat(stats, UpgradeCatalog.SynergyStat(category), UpgradeCatalog.SynergyAmount(category) * tier);
                    ApplySynergy(stats, category, tier);
                }
            }

            stats.ApplyEasyMode();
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

        private void AppendApps(List<UpgradeCard> apps, bool weapons)
        {
            foreach (UpgradeCard card in permanent)
            {
                AddApp(apps, card, weapons);
            }

            foreach (UpgradeOffer offer in temporary)
            {
                AddApp(apps, offer.Card, weapons);
            }
        }

        private static void AddApp(List<UpgradeCard> apps, UpgradeCard card, bool weapons)
        {
            if (card.IsWeapon == weapons && !card.IsInstant && !apps.Contains(card))
            {
                apps.Add(card);
            }
        }

        private static void ApplyStat(PlayerStats stats, UpgradeStat stat, float amount)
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
                    stats.MoveSpeedBonus += amount * 0.25f;
                    break;
                case UpgradeStat.DamageReduction:
                    stats.DamageReduction += amount;
                    break;
                case UpgradeStat.Defense:
                    stats.Defense += (int)Math.Round(amount);
                    break;
            }
        }

        private static void ApplyPerk(PlayerStats stats, string id, float scale)
        {
            switch (id)
            {
                case "discord":
                    stats.ChainCount = Mathf.Min(4, stats.ChainCount + 1);
                    break;
                case "kakaotalk":
                    stats.AttackSpeed += 0.04f * scale;
                    break;
                case "spotify":
                    stats.PierceCount = Mathf.Min(4, stats.PierceCount + 1);
                    break;
                case "paint":
                    stats.BonusShots = Mathf.Min(4, stats.BonusShots + 1);
                    break;
                case "blender":
                    stats.ShotScale = Mathf.Min(2f, stats.ShotScale + 0.22f * scale);
                    break;
                case "notepad":
                    stats.EchoChance = Mathf.Min(0.85f, stats.EchoChance + 0.25f * scale);
                    break;
                case "notion":
                    stats.SlashRadiusScale = Mathf.Min(1.8f, stats.SlashRadiusScale + 0.2f * scale);
                    break;
                case "chrome":
                    stats.HomingStrength = Mathf.Min(200f, stats.HomingStrength + 70f * scale);
                    break;
                case "edge":
                    stats.DashCooldownScale = Mathf.Max(0.45f, stats.DashCooldownScale * 0.85f);
                    break;
                case "explorer":
                    stats.DeleteCharges = stats.DeleteCharges == 0 ? UpgradeCatalog.DeleteCharges : Mathf.Min(UpgradeCatalog.MaxDeleteCharges, stats.DeleteCharges + 1);
                    break;
                case "settings":
                    stats.InfectionSpeedScale = Mathf.Min(3f, stats.InfectionSpeedScale + 0.6f * scale);
                    break;
            }
        }

        private static void ApplySynergy(PlayerStats stats, UpgradeCategory category, int tier)
        {
            switch (category)
            {
                case UpgradeCategory.Social:
                    stats.PingShotTier = tier;
                    break;
                case UpgradeCategory.Media:
                    stats.SplashRadius = 26f + tier * 14f;
                    break;
                case UpgradeCategory.Document:
                    stats.AutoShieldTier = tier;
                    break;
                case UpgradeCategory.Browser:
                    stats.DashBombTier = tier;
                    break;
                case UpgradeCategory.System:
                    stats.SystemOverloadTier = tier;
                    break;
            }
        }
    }
}
