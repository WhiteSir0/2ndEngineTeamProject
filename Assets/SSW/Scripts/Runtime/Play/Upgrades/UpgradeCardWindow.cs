using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class UpgradeCardWindow
    {
        private const int CardWidth = 138;
        private const int CardHeight = 132;
        private const int CardGap = 6;
        private const int Margin = 8;
        private const int HeaderHeight = 26;
        private const int FooterGap = 10;
        private const int ButtonHeight = 22;
        private const int CardHeaderHeight = 15;
        private static readonly Color RareTitleTint = new Color32(0xC8, 0x38, 0xA8, 0xFF);

        private readonly PixelUi ui;
        private readonly IReadOnlyList<UpgradeOffer> offers;
        private readonly UpgradeLoadout loadout;
        private readonly PlayerStats stats;
        private readonly Action<UpgradeOffer> chosen;
        private OsWindow window;
        private bool decided;

        public UpgradeCardWindow(PixelUi ui, IReadOnlyList<UpgradeOffer> offers, UpgradeLoadout loadout, PlayerStats stats, Action<UpgradeOffer> chosen)
        {
            this.ui = ui;
            this.offers = offers;
            this.loadout = loadout;
            this.stats = stats;
            this.chosen = chosen;
        }

        public void Open()
        {
            int width = Margin * 2 + offers.Count * CardWidth + (offers.Count - 1) * CardGap;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = UpgradeTexts.WindowTitle,
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(width, HeaderHeight + CardHeight + FooterGap + ButtonHeight + Margin),
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = UiSound.Notify
            };
            window = ui.Windows.Open(spec, Build);
        }

        private void Build(OsWindow target)
        {
            int clientWidth = OsWindowMetrics.ClientSize(target.Bounds.size).x;
            PixelBuilder builder = ui.Build(target);
            builder.Icon(Margin, 4, PixelIcons.Settings, PixelIconSize.Small);
            builder.Label(new RectInt(Margin + 20, 4, clientWidth - Margin * 2 - 20, 16), UpgradeTexts.Header, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Separator(Margin, HeaderHeight - 4, clientWidth - Margin * 2);

            int separatorTop = HeaderHeight + CardHeight + 4;
            int buttonTop = HeaderHeight + CardHeight + FooterGap;
            PixelButton first = null;
            for (int i = 0; i < offers.Count; i++)
            {
                UpgradeOffer offer = offers[i];
                int left = Margin + i * (CardWidth + CardGap);
                BuildCard(builder, offer, left, HeaderHeight);
                PixelButton pick = builder.Button(new RectInt(left, buttonTop, CardWidth, ButtonHeight), string.Format(UpgradeTexts.PickFormat, i + 1), () => Choose(offer));
                first ??= pick;
            }

            builder.Separator(Margin, separatorTop, clientWidth - Margin * 2);
            target.DefaultButton = first;
            builder.Focus(first);
        }

        private void BuildCard(PixelBuilder builder, UpgradeOffer offer, int left, int top)
        {
            UpgradeCard card = offer.Card;
            PixelTheme theme = ui.Theme;
            builder.Panel(new RectInt(left, top, CardWidth, CardHeight), PixelPanel.Sunken);

            Sprite barSprite = !offer.IsTemporary && !card.IsRare ? theme.Ui.TitlebarActive : theme.Ui.TitlebarInactive;
            Color barTint = !offer.IsTemporary && card.IsRare ? RareTitleTint : Color.white;
            Image bar = PixelNode.CreateImage("HeaderBar", builder.Parent, new RectInt(left + 2, top + 2, CardWidth - 4, CardHeaderHeight), barSprite, barTint);
            bar.type = Image.Type.Simple;

            string kind = offer.IsTemporary ? UpgradeTexts.Temporary : UpgradeTexts.Permanent;
            builder.Label(new RectInt(left + 6, top + 2, 82, CardHeaderHeight), kind, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Highlight, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            int picks = loadout.Picks(card);
            if (picks > 0)
            {
                builder.Label(new RectInt(left + CardWidth - 44, top + 2, 38, CardHeaderHeight), string.Format(UpgradeTexts.CountFormat, picks + 1), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Highlight, PixelTextAlign.Right, PixelTextVertical.Middle), false);
            }

            builder.Icon(left + (CardWidth - 32) / 2, top + 20, card.IconName);
            builder.Label(new RectInt(left + 4, top + 53, CardWidth - 8, 14), card.AppName, PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            builder.Label(new RectInt(left + 4, top + 67, CardWidth - 8, 13), card.Perk.Length > 0 ? card.Perk : UpgradeTexts.StatName(card.Stat), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Navy, PixelTextAlign.Center, PixelTextVertical.Middle), false);

            builder.Panel(new RectInt(left + 6, top + 82, CardWidth - 12, 16), PixelPanel.Tooltip);
            string change = UpgradeTexts.StatName(card.Stat) + " " + UpgradeTexts.Change(card.Stat, UpgradeLoadout.Read(stats, card.Stat), offer.Amount);
            builder.Label(new RectInt(left + 6, top + 82, CardWidth - 12, 16), change, PixelLabelStyle.Of(theme, PixelFontStyle.Small, UpgradeTexts.StatColor(card.Stat), PixelTextAlign.Center, PixelTextVertical.Middle), false);

            builder.Panel(new RectInt(left + 2, top + 101, CardWidth - 4, 28), PixelPanel.ThinSunken);
            string synergy = SynergyLine(offer, out bool ready);
            Color synergyColor = offer.IsTemporary ? (Color)theme.Palette.DisabledText : ready ? (Color)theme.Palette.Navy : theme.Palette.Text;
            builder.Label(new RectInt(left + 4, top + 102, CardWidth - 8, 13), synergy, PixelLabelStyle.Of(theme, PixelFontStyle.Small, synergyColor, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            string synergyHint = offer.IsTemporary ? string.Empty : UpgradeCatalog.SynergyEffect(card.Category);
            builder.Label(new RectInt(left + 4, top + 115, CardWidth - 8, 13), synergyHint, PixelLabelStyle.Of(theme, PixelFontStyle.Tiny, theme.Palette.DisabledText, PixelTextAlign.Center, PixelTextVertical.Middle), false);
        }

        private string SynergyLine(UpgradeOffer offer, out bool ready)
        {
            if (offer.IsTemporary)
            {
                ready = false;
                return UpgradeTexts.NoSynergy;
            }

            UpgradeCategory category = offer.Card.Category;
            int after = loadout.CategoryPicks(category) + 1;
            string name = UpgradeTexts.CategoryName(category);
            if (after % UpgradeCatalog.SynergyStep == 0 && after / UpgradeCatalog.SynergyStep <= UpgradeCatalog.MaxSynergyTier)
            {
                ready = true;
                return string.Format(UpgradeTexts.SynergyReady, name);
            }

            ready = false;
            int goal = Mathf.Min(UpgradeCatalog.MaxSynergyTier, after / UpgradeCatalog.SynergyStep + 1) * UpgradeCatalog.SynergyStep;
            return string.Format(UpgradeTexts.SynergyFormat, name, Mathf.Min(after, goal), goal);
        }

        private void Choose(UpgradeOffer offer)
        {
            if (decided)
            {
                return;
            }

            decided = true;
            ui.Sound.Play(UiSound.Install);
            window.Close();
            chosen(offer);
        }
    }
}
