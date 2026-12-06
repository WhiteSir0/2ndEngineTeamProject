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

        public static readonly UpgradeCard Pointer = new UpgradeCard(PointerId, Mal.laserpen, PixelIcons.Laser, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, Mal.laserpendesc);
        public static readonly UpgradeCard Floppy = new UpgradeCard(FloppyId, Mal.floppyspin, PixelIcons.DriveFloppy, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, Mal.floppyspindesc);
        public static readonly UpgradeCard Ping = new UpgradeCard(PingId, Mal.pingpong, PixelIcons.Network, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, Mal.pingpongdesc);
        public static readonly UpgradeCard Mail = new UpgradeCard(MailId, Mal.mailbomb, PixelIcons.Page, UpgradeCategory.Tool, UpgradeStat.Weapon, 1f, Mal.mailbombdesc);

        public static readonly IReadOnlyList<UpgradeCard> All = new[]
        {
            new UpgradeCard("discord", Mal.discord, PixelIcons.Chat, UpgradeCategory.Social, UpgradeStat.AttackSpeed, 0.12f, Mal.discorddesc),
            new UpgradeCard("kakaotalk", Mal.kakao, PixelIcons.Talk, UpgradeCategory.Social, UpgradeStat.MaxHealth, 6f, Mal.kakaodesc),
            new UpgradeCard("spotify", Mal.spotify, PixelIcons.Sound, UpgradeCategory.Media, UpgradeStat.JumpHeight, 0.3f, Mal.spotifydesc),
            new UpgradeCard("paint", Mal.paint, PixelIcons.Paint, UpgradeCategory.Media, UpgradeStat.Attack, 2f, Mal.paintdesc),
            new UpgradeCard("blender", Mal.blender, PixelIcons.Cube, UpgradeCategory.Media, UpgradeStat.DamageReduction, 6f, Mal.blenderdesc),
            new UpgradeCard("steam", Mal.steam, PixelIcons.Joystick, UpgradeCategory.Media, UpgradeStat.AttackSpeed, 0.14f, Mal.steamdesc),
            new UpgradeCard("notepad", Mal.notepad, PixelIcons.Notepad, UpgradeCategory.Document, UpgradeStat.Defense, 1f, Mal.notepaddesc),
            new UpgradeCard("notion", Mal.notion, PixelIcons.Page, UpgradeCategory.Document, UpgradeStat.MaxHealth, 8f, Mal.notiondesc),
            new UpgradeCard("chrome", Mal.chrome, PixelIcons.Globe, UpgradeCategory.Browser, UpgradeStat.AttackSpeed, 0.15f, Mal.chromedesc),
            new UpgradeCard("edge", Mal.edge, PixelIcons.Swirl, UpgradeCategory.Browser, UpgradeStat.JumpHeight, 0.25f, Mal.edgedesc),
            new UpgradeCard("explorer", Mal.explorer, PixelIcons.FolderOpen, UpgradeCategory.System, UpgradeStat.Attack, 5f, Mal.explorerdesc, true),
            new UpgradeCard("settings", Mal.settings, PixelIcons.Settings, UpgradeCategory.System, UpgradeStat.DamageReduction, 8f, Mal.settingsdesc),
            new UpgradeCard("weather", Mal.weather, PixelIcons.Weather, UpgradeCategory.System, UpgradeStat.Heal, 18f, Mal.weatherdesc),
            new UpgradeCard("store", Mal.store, PixelIcons.Shop, UpgradeCategory.System, UpgradeStat.Levels, 2f, Mal.storedesc),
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
                    return Mal.synsocial;
                case UpgradeCategory.Media:
                    return Mal.synmedia;
                case UpgradeCategory.Document:
                    return Mal.syndoc;
                case UpgradeCategory.Browser:
                    return Mal.synbrowser;
                case UpgradeCategory.Tool:
                    return Mal.syntool;
                default:
                    return Mal.synsystem;
            }
        }
    }
}
