using System.Globalization;
using UnityEngine;

namespace SSW.Play
{
    public static class UpgradeTexts
    {
        private const int MinSizeKb = 180;
        private const int SizeRangeKb = 1700;

        public static readonly Color TrialColor = new Color32(0x80, 0x00, 0x00, 0xFF);
        private static readonly Color HealthColor = new Color32(0x00, 0x80, 0x00, 0xFF);
        private static readonly Color AttackColor = new Color32(0xC8, 0x50, 0x00, 0xFF);
        private static readonly Color SpeedColor = new Color32(0x80, 0x80, 0x00, 0xFF);
        private static readonly Color JumpColor = new Color32(0x00, 0x78, 0xC8, 0xFF);
        private static readonly Color PlainColor = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color GenuineColor = new Color32(0x00, 0x00, 0x80, 0xFF);
        private static readonly Color RecommendedColor = new Color32(0x00, 0x80, 0x00, 0xFF);

        public static string Kind(UpgradeOffer offer)
        {
            if (offer.IsTemporary)
            {
                return Mal.trial;
            }

            return offer.Card.IsRare ? Mal.recommended : Mal.genuine;
        }

        public static Color KindColor(UpgradeOffer offer)
        {
            if (offer.IsTemporary)
            {
                return TrialColor;
            }

            return offer.Card.IsRare ? RecommendedColor : GenuineColor;
        }

        public static int SizeKb(UpgradeCard card)
        {
            int hash = 17;
            foreach (char c in card.Id)
            {
                hash = hash * 31 + c;
            }

            return MinSizeKb + (hash & 0x7FFFFFFF) % SizeRangeKb;
        }

        public static string StatName(UpgradeStat stat)
        {
            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                    return Mal.maxhp;
                case UpgradeStat.Attack:
                    return Mal.atk;
                case UpgradeStat.AttackSpeed:
                    return Mal.firerate;
                case UpgradeStat.JumpHeight:
                    return Mal.mobility;
                case UpgradeStat.DamageReduction:
                    return Mal.dmgcut;
                case UpgradeStat.Defense:
                    return Mal.def;
                case UpgradeStat.Heal:
                    return Mal.healstat;
                case UpgradeStat.Weapon:
                    return Mal.autoweapon;
                default:
                    return Mal.lvstat;
            }
        }

        public static string CategoryName(UpgradeCategory category)
        {
            switch (category)
            {
                case UpgradeCategory.Social:
                    return "SNS";
                case UpgradeCategory.Media:
                    return Mal.media;
                case UpgradeCategory.Document:
                    return Mal.docs;
                case UpgradeCategory.Browser:
                    return Mal.browser;
                case UpgradeCategory.Tool:
                    return Mal.tools;
                default:
                    return Mal.sysapps;
            }
        }

        public static Color StatColor(UpgradeStat stat)
        {
            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                case UpgradeStat.Heal:
                    return HealthColor;
                case UpgradeStat.Attack:
                case UpgradeStat.Weapon:
                    return AttackColor;
                case UpgradeStat.AttackSpeed:
                    return SpeedColor;
                case UpgradeStat.JumpHeight:
                    return JumpColor;
                default:
                    return PlainColor;
            }
        }

        public static string WeaponDetail(UpgradeCard card)
        {
            switch (card.Id)
            {
                case UpgradeCatalog.PointerId:
                    return Mal.laserpenlong;
                case UpgradeCatalog.FloppyId:
                    return Mal.floppyspinlong;
                case UpgradeCatalog.PingId:
                    return Mal.pingponglong;
                default:
                    return Mal.mailbomblong;
            }
        }

        public static string LevelChange(int from, int to)
        {
            return string.Format(Mal.lvup2, from, to);
        }

        public static string Change(UpgradeStat stat, float current, float amount)
        {
            switch (stat)
            {
                case UpgradeStat.Heal:
                case UpgradeStat.Levels:
                    return "+" + Number(stat, amount);
                default:
                    return Number(stat, current) + " -> " + Number(stat, current + amount);
            }
        }

        private static string Number(UpgradeStat stat, float value)
        {
            switch (stat)
            {
                case UpgradeStat.AttackSpeed:
                    return value.ToString("0.00", CultureInfo.InvariantCulture);
                case UpgradeStat.JumpHeight:
                    return value.ToString("0.0#", CultureInfo.InvariantCulture);
                case UpgradeStat.DamageReduction:
                    return Mathf.RoundToInt(value) + "%";
                default:
                    return Mathf.RoundToInt(value).ToString();
            }
        }
    }
}
