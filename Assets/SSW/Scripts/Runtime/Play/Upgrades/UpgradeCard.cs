using System.Collections.Generic;
using SSW.PixelUI;

namespace SSW.Play
{
    public enum UpgradeStat
    {
        MaxHealth,
        Attack,
        AttackSpeed,
        JumpHeight,
        DamageReduction,
        Defense,
        Heal,
        Levels,
        Weapon
    }

    public enum UpgradeCategory
    {
        Social,
        Media,
        Document,
        Browser,
        System,
        Tool
    }

    public sealed class UpgradeCard
    {
        public UpgradeCard(string id, string appName, string iconName, UpgradeCategory category, UpgradeStat stat, float amount, string perk = "", bool rare = false)
        {
            Id = id;
            AppName = appName;
            IconName = iconName;
            Category = category;
            Stat = stat;
            Amount = amount;
            Perk = perk;
            IsRare = rare;
        }

        public string Id { get; }
        public string AppName { get; }
        public string IconName { get; }
        public UpgradeCategory Category { get; }
        public UpgradeStat Stat { get; }
        public float Amount { get; }
        public string Perk { get; }
        public bool IsRare { get; }
        public bool IsInstant => Stat == UpgradeStat.Heal || Stat == UpgradeStat.Levels;
        public bool IsWeapon => Stat == UpgradeStat.Weapon;
    }

    public readonly struct UpgradeOffer
    {
        public const float TemporaryScale = 2f;

        public UpgradeOffer(UpgradeCard card, bool temporary)
        {
            Card = card;
            IsTemporary = temporary;
        }

        public UpgradeCard Card { get; }
        public bool IsTemporary { get; }
        public float Amount => IsTemporary ? Card.Amount * TemporaryScale : Card.Amount;
    }

    public static class UpgradeCatalog
    {
        public const int SynergyStep = 2;
        public const int MaxSynergyTier = 2;
        public const int MaxWeaponLevel = 5;
        public const string PointerId = "pointer";
        public const string FloppyId = "floppy";
        public const string PingId = "ping";
        public const string MailId = "mail";
        public const int DeleteCharges = 3;
        public const int MaxDeleteCharges = 6;

        public static readonly UpgradeCard Pointer = new UpgradeCard(PointerId, "레이저 포인터", PixelIcons.Laser, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, "가까운 적 자동 관통 레이저");
        public static readonly UpgradeCard Floppy = new UpgradeCard(FloppyId, "플로피 궤도", PixelIcons.DriveFloppy, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, "주위를 도는 디스크 타격");
        public static readonly UpgradeCard Ping = new UpgradeCard(PingId, "핑 응답", PixelIcons.Network, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, "주기적 충격 링 넉백");
        public static readonly UpgradeCard Mail = new UpgradeCard(MailId, "메일 폭탄", PixelIcons.Page, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, "유도 메일 자동 발사");

        public static readonly IReadOnlyList<UpgradeCard> All = new[]
        {
            new UpgradeCard("discord", "디스코드", PixelIcons.Chat, UpgradeCategory.Social, UpgradeStat.AttackSpeed, 0.12f, "적중 시 연쇄 번개"),
            new UpgradeCard("kakaotalk", "카카오톡", PixelIcons.Talk, UpgradeCategory.Social, UpgradeStat.MaxHealth, 6f, "알림 연사 살짝 업"),
            new UpgradeCard("spotify", "스포티파이", PixelIcons.Sound, UpgradeCategory.Media, UpgradeStat.JumpHeight, 0.3f, "적 관통 음파탄"),
            new UpgradeCard("paint", "그림판", PixelIcons.Paint, UpgradeCategory.Media, UpgradeStat.Attack, 2f, "탄환 +1발 산탄"),
            new UpgradeCard("blender", "블렌더", PixelIcons.Cube, UpgradeCategory.Media, UpgradeStat.DamageReduction, 6f, "탄 크기 확대"),
            new UpgradeCard("steam", "스팀", PixelIcons.Joystick, UpgradeCategory.Media, UpgradeStat.AttackSpeed, 0.14f, "연사 템포 업"),
            new UpgradeCard("notepad", "메모장", PixelIcons.Notepad, UpgradeCategory.Document, UpgradeStat.Defense, 1f, "Ctrl+V 복제탄"),
            new UpgradeCard("notion", "노션", PixelIcons.Page, UpgradeCategory.Document, UpgradeStat.MaxHealth, 8f, "베기 반사 범위 업"),
            new UpgradeCard("chrome", "크롬", PixelIcons.Globe, UpgradeCategory.Browser, UpgradeStat.AttackSpeed, 0.15f, "유도 탭 탄환"),
            new UpgradeCard("edge", "엣지", PixelIcons.Swirl, UpgradeCategory.Browser, UpgradeStat.JumpHeight, 0.25f, "대시 쿨 단축"),
            new UpgradeCard("explorer", "파일 관리자", PixelIcons.FolderOpen, UpgradeCategory.System, UpgradeStat.Attack, 5f, "우클릭 드래그 DEL 3회", true),
            new UpgradeCard("settings", "설정", PixelIcons.Settings, UpgradeCategory.System, UpgradeStat.DamageReduction, 8f, "창 감염 속도 업"),
            new UpgradeCard("weather", "날씨", PixelIcons.Weather, UpgradeCategory.System, UpgradeStat.Heal, 18f, "바로 체력 회복"),
            new UpgradeCard("store", "스토어", PixelIcons.Shop, UpgradeCategory.System, UpgradeStat.Levels, 2f, "레벨 즉시 +2"),
            Pointer,
            Floppy,
            Ping,
            Mail
        };

        public static UpgradeCard Find(string id)
        {
            foreach (UpgradeCard card in All)
            {
                if (card.Id == id)
                {
                    return card;
                }
            }

            return null;
        }

        public static UpgradeStat SynergyStat(UpgradeCategory category)
        {
            switch (category)
            {
                case UpgradeCategory.Social:
                    return UpgradeStat.AttackSpeed;
                case UpgradeCategory.Media:
                    return UpgradeStat.Attack;
                case UpgradeCategory.Document:
                    return UpgradeStat.Defense;
                case UpgradeCategory.Browser:
                    return UpgradeStat.JumpHeight;
                case UpgradeCategory.Tool:
                    return UpgradeStat.Weapon;
                default:
                    return UpgradeStat.MaxHealth;
            }
        }

        public static float SynergyAmount(UpgradeCategory category)
        {
            switch (category)
            {
                case UpgradeCategory.Social:
                    return 0.15f;
                case UpgradeCategory.Media:
                    return 3f;
                case UpgradeCategory.Document:
                    return 2f;
                case UpgradeCategory.Browser:
                    return 0.3f;
                case UpgradeCategory.Tool:
                    return 0.2f;
                default:
                    return 10f;
            }
        }

        public static string SynergyEffect(UpgradeCategory category)
        {
            switch (category)
            {
                case UpgradeCategory.Social:
                    return "4발마다 @멘션 유도탄";
                case UpgradeCategory.Media:
                    return "적중 시 페인트 폭발";
                case UpgradeCategory.Document:
                    return "자동 읽기전용 보호막";
                case UpgradeCategory.Browser:
                    return "대시 폭탄 + 킬 쿨감";
                case UpgradeCategory.Tool:
                    return "자동 무기 쿨타임 -20%";
                default:
                    return "감염 창+1, 반사 2분열";
            }
        }
    }
}
