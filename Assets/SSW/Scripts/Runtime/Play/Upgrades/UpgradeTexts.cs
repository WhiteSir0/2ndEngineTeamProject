using System.Globalization;
using UnityEngine;

namespace SSW.Play
{
    public static class UpgradeTexts
    {
        public const string WindowTitle = "증강 선택";
        public const string Header = "설치할 증강을 하나 고르십시오.  (전투 중 Tab 키: 내 스탯)";
        public const string Permanent = "영구";
        public const string Temporary = "이번 노드만";
        public const string PickFormat = "선택(&{0})";
        public const string CountFormat = "x{0}";
        public const string SynergyFormat = "{0} 시너지 {1}/{2}";
        public const string SynergyReady = "{0} 시너지 발동!";
        public const string NoSynergy = "시너지 없음";
        public const string LevelUp = "LEVEL UP";

        private static readonly Color HealthColor = new Color32(0x7C, 0xFF, 0x6B, 0xFF);
        private static readonly Color AttackColor = new Color32(0xFF, 0x9E, 0x3D, 0xFF);
        private static readonly Color SpeedColor = new Color32(0xFF, 0xE1, 0x4D, 0xFF);
        private static readonly Color JumpColor = new Color32(0x6F, 0xD8, 0xFF, 0xFF);
        private static readonly Color PlainColor = new Color32(0xFF, 0xFF, 0xFF, 0xFF);

        public static string StatName(UpgradeStat stat)
        {
            switch (stat)
            {
                case UpgradeStat.MaxHealth:
                    return "최대 체력";
                case UpgradeStat.Attack:
                    return "공격력";
                case UpgradeStat.AttackSpeed:
                    return "공격 속도";
                case UpgradeStat.JumpHeight:
                    return "점프 높이";
                case UpgradeStat.DamageReduction:
                    return "피해 감소율";
                case UpgradeStat.Defense:
                    return "방어력";
                case UpgradeStat.Heal:
                    return "체력 회복";
                default:
                    return "레벨 획득";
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
                    return Number(stat, current) + " → " + Number(stat, current + amount);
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
