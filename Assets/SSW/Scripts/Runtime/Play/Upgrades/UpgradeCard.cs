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
        Levels
    }

    public enum UpgradeCategory
    {
        Social,
        Media,
        Document,
        Browser,
        System
    }

    public sealed class UpgradeCard
    {
        public UpgradeCard(string id, string appName, string iconName, UpgradeCategory category, UpgradeStat stat, float amount, bool rare = false)
        {
            Id = id;
            AppName = appName;
            IconName = iconName;
            Category = category;
            Stat = stat;
            Amount = amount;
            IsRare = rare;
        }

        public string Id { get; }
        public string AppName { get; }
        public string IconName { get; }
        public UpgradeCategory Category { get; }
        public UpgradeStat Stat { get; }
        public float Amount { get; }
        public bool IsRare { get; }
        public bool IsInstant => Stat == UpgradeStat.Heal || Stat == UpgradeStat.Levels;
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

        public static readonly IReadOnlyList<UpgradeCard> All = new[]
        {
            new UpgradeCard("discord", "디스코드", PixelIcons.Chat, UpgradeCategory.Social, UpgradeStat.AttackSpeed, 0.12f),
            new UpgradeCard("kakaotalk", "카카오톡", PixelIcons.Talk, UpgradeCategory.Social, UpgradeStat.MaxHealth, 12f),
            new UpgradeCard("spotify", "스포티파이", PixelIcons.Sound, UpgradeCategory.Media, UpgradeStat.JumpHeight, 0.3f),
            new UpgradeCard("paint", "그림판", PixelIcons.Paint, UpgradeCategory.Media, UpgradeStat.Attack, 2f),
            new UpgradeCard("blender", "블렌더", PixelIcons.Cube, UpgradeCategory.Media, UpgradeStat.DamageReduction, 6f),
            new UpgradeCard("steam", "스팀", PixelIcons.Joystick, UpgradeCategory.Media, UpgradeStat.AttackSpeed, 0.1f),
            new UpgradeCard("notepad", "메모장", PixelIcons.Notepad, UpgradeCategory.Document, UpgradeStat.Defense, 1f),
            new UpgradeCard("notion", "노션", PixelIcons.Page, UpgradeCategory.Document, UpgradeStat.MaxHealth, 15f),
            new UpgradeCard("chrome", "크롬", PixelIcons.Globe, UpgradeCategory.Browser, UpgradeStat.AttackSpeed, 0.15f),
            new UpgradeCard("edge", "엣지", PixelIcons.Swirl, UpgradeCategory.Browser, UpgradeStat.JumpHeight, 0.25f),
            new UpgradeCard("explorer", "파일 관리자", PixelIcons.FolderOpen, UpgradeCategory.System, UpgradeStat.Attack, 5f, true),
            new UpgradeCard("settings", "설정", PixelIcons.Settings, UpgradeCategory.System, UpgradeStat.DamageReduction, 8f),
            new UpgradeCard("weather", "날씨", PixelIcons.Weather, UpgradeCategory.System, UpgradeStat.Heal, 30f),
            new UpgradeCard("store", "마이크로소프트 스토어", PixelIcons.Shop, UpgradeCategory.System, UpgradeStat.Levels, 2f)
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
                default:
                    return 20f;
            }
        }
    }
}
