using System.Globalization;
using UnityEngine;

namespace SSW.Play
{
    public static class UpgradeTexts
    {
        public const string WindowTitle = "앱 설치";
        public const string Header = "하나 골라 설치하세요 (전투 중 Tab: 내 스탯)";
        public const string Permanent = "영구";
        public const string Temporary = "이번만 x2";
        public const string PickFormat = "설치(&{0})";
        public const string CountFormat = "x{0}";
        public const string SynergyFormat = "{0} {1}/{2}";
        public const string SynergyReady = "{0} 시너지 ON!";
        public const string NoSynergy = "단발 효과";
        public const string LevelUp = "LEVEL UP!";

        private static readonly Color HealthColor = new Color32(0x00, 0x60, 0x00, 0xFF);
        private static readonly Color AttackColor = new Color32(0x80, 0x00, 0x00, 0xFF);
        private static readonly Color SpeedColor = new Color32(0x80, 0x50, 0x00, 0xFF);
        private static readonly Color JumpColor = new Color32(0x00, 0x00, 0x80, 0xFF);
        private static readonly Color PlainColor = new Color32(0x00, 0x00, 0x00, 0xFF);

        public static string StatName(UpgradeStat stat)
        {
            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                    return "최대 체력";
                case UpgradeStat.Attack:
                    return "공격력";
                case UpgradeStat.AttackSpeed:
                    return "연사 속도";
                case UpgradeStat.JumpHeight:
                    return "기동력";
                case UpgradeStat.DamageReduction:
                    return "피해 감소";
                case UpgradeStat.Defense:
                    return "방어력";
                case UpgradeStat.Heal:
                    return "체력 회복";
                default:
                    return "레벨";
            }
        }

        public static string CategoryName(UpgradeCategory category)
        {
            switch (category)
            {
                case UpgradeCategory.Social:
                    return "SNS";
                case UpgradeCategory.Media:
                    return "미디어";
                case UpgradeCategory.Document:
                    return "문서";
                case UpgradeCategory.Browser:
                    return "브라우저";
                default:
                    return "시스템";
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
                    return AttackColor;
                case UpgradeStat.AttackSpeed:
                    return SpeedColor;
                case UpgradeStat.JumpHeight:
                    return JumpColor;
                default:
                    return PlainColor;
            }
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
