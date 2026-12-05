using System;
using System.Collections.Generic;
using SSW.PixelUI;
using SSW.Shell;
using UnityEngine;

namespace SSW.Play
{
    public sealed class InstalledAppsDesktop : IDisposable
    {
        private const int BadgeHeight = 13;
        private const int BadgePadding = 3;
        private const int BadgeOverhang = 4;
        private const int TagHeight = 11;
        private const int TagPadding = 2;
        private const int DropHeight = 10;
        private const int DropSteps = 7;
        private const float DropSeconds = 0.35f;
        private const string WidestLevel = "Lv5";
        private const string WidestCount = "x99";
        private static readonly Vector2Int Unplaced = new Vector2Int(-1, -1);

        private readonly PixelUi ui;
        private readonly ShellSprites sprites;
        private readonly RectTransform root;
        private readonly UpgradeLoadout loadout;
        private readonly WeaponRuntime weapons;
        private readonly AugmentDesktop programs;
        private readonly PixelLabelStyle badgeStyle;
        private readonly PixelLabelStyle tagStyle;
        private readonly int badgeWidth;
        private readonly int tagWidth;
        private readonly List<UpgradeCard> installed = new List<UpgradeCard>(16);
        private readonly List<AppSlot> slots = new List<AppSlot>(16);
        private readonly List<AppSlot> ordered = new List<AppSlot>(16);
        private readonly List<AppSlot> bounced = new List<AppSlot>(4);
        private readonly List<CooldownShade> shades = new List<CooldownShade>(4);

        public InstalledAppsDesktop(PixelUi ui, RectTransform root, UpgradeLoadout loadout, WeaponRuntime weapons, AugmentDesktop programs)
        {
            this.ui = ui;
            this.root = root;
            this.loadout = loadout;
            this.weapons = weapons;
            this.programs = programs;
            sprites = new ShellSprites();
            badgeStyle = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Tiny, ui.Theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            tagStyle = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Tiny, UpgradeTexts.TrialColor, PixelTextAlign.Center, PixelTextVertical.Middle);
            badgeWidth = Mathf.Max(Measure(badgeStyle, WidestLevel), Measure(badgeStyle, WidestCount)) + BadgePadding * 2;
            tagWidth = Measure(tagStyle, UpgradeTexts.Trial) + TagPadding * 2;
            loadout.Changed += Rebuild;
            programs.Added += Relayout;
            Rebuild();
        }

        public RectInt Area => AugmentDesktop.AreaOf(programs.Count + slots.Count);

        public void Tick()
        {
            for (int i = 0; i < shades.Count; i++)
            {
                shades[i].Refresh();
            }
        }

        public void Dispose()
        {
            loadout.Changed -= Rebuild;
            programs.Added -= Relayout;
            foreach (AppSlot slot in slots)
            {
                slot.View.Destroy();
            }

            slots.Clear();
            shades.Clear();
            sprites.Dispose();
        }

        private static int Measure(PixelLabelStyle style, string text)
        {
            return PixelText.MeasureWidth(style.Font, style.PixelSize, text);
        }

        private void Rebuild()
        {
            loadout.CollectApps(installed);
            RemoveUninstalled();
            ordered.Clear();
            bounced.Clear();
            shades.Clear();
            foreach (UpgradeCard card in installed)
            {
                AppSlot slot = FindSlot(card) ?? CreateSlot(card);
                if (slot.Show(BadgeText(card), loadout.TrialPicks(card) > 0))
                {
                    bounced.Add(slot);
                }

                if (card.IsWeapon)
                {
                    shades.Add(slot.Shade);
                }

                ordered.Add(slot);
            }

            slots.Clear();
            slots.AddRange(ordered);
            Relayout();
            foreach (AppSlot slot in bounced)
            {
                Bounce(slot);
            }
        }

        private void RemoveUninstalled()
        {
            for (int i = slots.Count - 1; i >= 0; i--)
            {
                AppSlot slot = slots[i];
                if (installed.Contains(slot.Card))
                {
                    continue;
                }

                slot.View.Destroy();
                slots.RemoveAt(i);
            }
        }

        private AppSlot FindSlot(UpgradeCard card)
        {
            foreach (AppSlot slot in slots)
            {
                if (slot.Card == card)
                {
                    return slot;
                }
            }

            return null;
        }

        private AppSlot CreateSlot(UpgradeCard card)
        {
            ShellIconView view = new ShellIconView(ui, sprites, root, ui.Theme.Icon(card.IconName, PixelIconSize.Large), card.AppName, Color.white);
            view.Root.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            CooldownShade shade = card.IsWeapon ? CreateShade(view, weapons.Find(card)) : null;
            RectInt picture = ShellIconView.PictureRect;
            RectInt badgeBox = new RectInt(picture.xMax + BadgeOverhang - badgeWidth, picture.yMax - BadgeHeight, badgeWidth, BadgeHeight);
            PixelBuilder builder = ui.Build(view.Root);
            builder.Panel(badgeBox, PixelPanel.Raised);
            PixelLabel badge = builder.Label(badgeBox, string.Empty, badgeStyle, false);
            return new AppSlot(card, view, badge, CreateTrialTag(view, picture), shade);
        }

        private CooldownShade CreateShade(ShellIconView view, IAutoWeapon weapon)
        {
            RectInt picture = ShellIconView.PictureRect;
            RectTransform rect = PixelNode.Create("Cooldown", view.Root);
            PixelNode.Place(rect, picture.x, picture.y, picture.width, 0);
            PixelNode.AddTiledImage(rect, ui.Theme.Ui.Dither50, Color.white);
            return new CooldownShade(weapon, rect);
        }

        private GameObject CreateTrialTag(ShellIconView view, RectInt picture)
        {
            RectTransform tag = PixelNode.Create("TrialTag", view.Root);
            PixelNode.Place(tag, picture.x + (picture.width - tagWidth) / 2, picture.y, tagWidth, TagHeight);
            PixelBuilder builder = ui.Build(tag);
            RectInt box = new RectInt(0, 0, tagWidth, TagHeight);
            builder.Panel(box, PixelPanel.Tooltip);
            builder.Label(box, UpgradeTexts.Trial, tagStyle, false);
            tag.gameObject.SetActive(false);
            return tag.gameObject;
        }

        private string BadgeText(UpgradeCard card)
        {
            return card.IsWeapon
                ? string.Format(UpgradeTexts.LevelFormat, loadout.WeaponLevel(card))
                : string.Format(UpgradeTexts.CountFormat, loadout.Installs(card));
        }

        private void Relayout()
        {
            int first = programs.Count;
            for (int i = 0; i < slots.Count; i++)
            {
                AppSlot slot = slots[i];
                Vector2Int home = AugmentDesktop.SlotPosition(first + i);
                if (slot.Home == home)
                {
                    continue;
                }

                slot.Drop.Cancel();
                slot.Home = home;
                slot.View.MoveTo(home);
            }
        }

        private void Bounce(AppSlot slot)
        {
            slot.Drop.Cancel();
            slot.Drop = ui.Tweens.Move(slot.View.Root, slot.Home + new Vector2Int(0, -DropHeight), slot.Home, new PixelTweenSettings(DropSeconds, PixelEase.OutBounce).WithSteps(DropSteps));
        }

        private sealed class AppSlot
        {
            private readonly PixelLabel badge;
            private readonly GameObject trialTag;
            private string shownBadge;

            public AppSlot(UpgradeCard card, ShellIconView view, PixelLabel badge, GameObject trialTag, CooldownShade shade)
            {
                Card = card;
                View = view;
                this.badge = badge;
                this.trialTag = trialTag;
                Shade = shade;
            }

            public UpgradeCard Card { get; }
            public ShellIconView View { get; }
            public CooldownShade Shade { get; }
            public Vector2Int Home { get; set; } = Unplaced;
            public PixelTweenHandle Drop { get; set; }

            public bool Show(string badgeText, bool trial)
            {
                if (badgeText == shownBadge && trial == trialTag.activeSelf)
                {
                    return false;
                }

                shownBadge = badgeText;
                badge.SetText(badgeText);
                trialTag.SetActive(trial);
                return true;
            }
        }

        private sealed class CooldownShade
        {
            private readonly IAutoWeapon weapon;
            private readonly RectTransform rect;
            private int shownHeight;

            public CooldownShade(IAutoWeapon weapon, RectTransform rect)
            {
                this.weapon = weapon;
                this.rect = rect;
            }

            public void Refresh()
            {
                RectInt picture = ShellIconView.PictureRect;
                int height = Mathf.CeilToInt(picture.height * Mathf.Clamp01(weapon.CooldownRatio));
                if (height == shownHeight)
                {
                    return;
                }

                shownHeight = height;
                PixelNode.Place(rect, picture.x, picture.y, picture.width, height);
            }
        }
    }
}
