using System.Globalization;
using UnityEngine;

namespace SSW.Play
{
    public static class UpgradeTexts
    {
        public const string WindowTitle = "응용 프로그램 설치";
        public const string Header = "설치할 프로그램을 하나 고르세요.";
        public const string Hint = "숫자 키로 고르고 Enter로 설치합니다. (전투 중 Tab: 내 스탯)";
        public const string ComponentsTitle = "구성 요소";
        public const string NoteTitle = "설명";
        public const string PickFormat = "{0}(&{1})";
        public const string CountFormat = "x{0}";
        public const string LevelFormat = "Lv{0}";
        public const string LevelChangeFormat = "Lv{0} -> Lv{1}";
        public const string Trial = "평가판";
        public const string InstallButton = "설치(&I)";
        public const string SpaceFormat = "필요한 디스크 공간: {0:N0}KB";
        public const string SynergyFormat = "{0} 앱 {1}/{2}개 모으면: {3}";
        public const string SynergyReady = "{0} 시너지 ON! {1}";
        public const string TrialNote = "평가판: 이번 노드에서만 효과 2배";
        public const string TrialDetail = "노드가 끝나면 사라지고 시너지에도 안 들어갑니다.";
        public const string GenuineDetail = "정품: 끝까지 유지되고 같은 계열을 모으면 시너지가 켜집니다.";
        public const string RecommendedDetail = "권장 구성 요소: 잘 안 나오는 정품입니다.";
        public const string InstallingFormat = "{0} 설치 중...";
        public const string CopyingPrefix = "복사 중: ";
        public const string Destination = "대상 폴더: C:\\UIOS\\APPS";
        public const string LevelUp = "LEVEL UP!";

        private const string Genuine = "정품";
        private const string Recommended = "권장";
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
                return Trial;
            }

            return offer.Card.IsRare ? Recommended : Genuine;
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
                case UpgradeStat.Weapon:
                    return "자동 무기";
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
                case UpgradeCategory.Tool:
                    return "도구";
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
                    return "2.4초마다 관통 레이저. Lv3 2갈래, Lv5 3갈래";
                case UpgradeCatalog.FloppyId:
                    return "레벨만큼 디스크 회전(최대 4). Lv3부터 적 탄 삭제";
                case UpgradeCatalog.PingId:
                    return "3.2초마다 주변 충격 링. 레벨마다 범위 증가";
                default:
                    return "2.8초마다 유도 메일. 닿으면 주변까지 폭발";
            }
        }

        public static string LevelChange(int from, int to)
        {
            return string.Format(LevelChangeFormat, from, to);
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
