using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class UpgradeCardWindow
    {
        private const int CardWidth = 128;
        private const int CardHeight = 112;
        private const int CardGap = 6;
        private const int Margin = 6;
        private const int HeaderHeight = 18;
        private const int ButtonHeight = 22;
        private static readonly Color TemporaryColor = new Color32(0xC8, 0x56, 0x0E, 0xFF);
        private static readonly Color RareColor = new Color32(0x80, 0x00, 0x80, 0xFF);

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
                ClientSize = new Vector2Int(width, HeaderHeight + CardHeight + ButtonHeight + Margin * 2),
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = UiSound.Notify
            };
            window = ui.Windows.Open(spec, Build);
        }

        private void Build(OsWindow target)
        {
            PixelBuilder builder = ui.Build(target);
            builder.Label(new RectInt(Margin, 0, target.Bounds.width - Margin * 2, HeaderHeight), UpgradeTexts.Header, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelButton first = null;
            for (int i = 0; i < offers.Count; i++)
            {
                UpgradeOffer offer = offers[i];
                int left = Margin + i * (CardWidth + CardGap);
                BuildCard(builder, offer, left, HeaderHeight);
                PixelButton pick = builder.Button(new RectInt(left, HeaderHeight + CardHeight + Margin - 2, CardWidth, ButtonHeight), string.Format(UpgradeTexts.PickFormat, i + 1), () => Choose(offer));
                first ??= pick;
            }

            target.DefaultButton = first;
            builder.Focus(first);
        }

        private void BuildCard(PixelBuilder builder, UpgradeOffer offer, int left, int top)
        {
            UpgradeCard card = offer.Card;
            PixelTheme theme = ui.Theme;
            builder.Panel(new RectInt(left, top, CardWidth, CardHeight), PixelPanel.Sunken);
            string kind = offer.IsTemporary ? UpgradeTexts.Temporary : UpgradeTexts.Permanent;
            Color kindColor = offer.IsTemporary ? TemporaryColor : (card.IsRare ? RareColor : (Color)theme.Palette.Navy);
            builder.Label(new RectInt(left + 5, top + 3, 70, 12), kind, PixelLabelStyle.Of(theme, PixelFontStyle.Small, kindColor, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            int picks = loadout.Picks(card);
            if (picks > 0)
            {
                builder.Label(new RectInt(left + CardWidth - 45, top + 3, 40, 12), string.Format(UpgradeTexts.CountFormat, picks + 1), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Text, PixelTextAlign.Right, PixelTextVertical.Middle), false);
            }

            builder.Icon(left + (CardWidth - 32) / 2, top + 16, card.IconName);
            builder.Label(new RectInt(left + 2, top + 50, CardWidth - 4, 14), card.AppName, PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            builder.Label(new RectInt(left + 2, top + 64, CardWidth - 4, 13), UpgradeTexts.StatName(card.Stat), PixelLabelStyle.Of(theme, PixelFontStyle.Regular, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            builder.Fill(new RectInt(left + 6, top + 79, CardWidth - 12, 16), theme.Palette.NightNavy);
            string change = UpgradeTexts.Change(card.Stat, UpgradeLoadout.Read(stats, card.Stat), offer.Amount);
            builder.Label(new RectInt(left + 6, top + 79, CardWidth - 12, 16), change, PixelLabelStyle.Of(theme, PixelFontStyle.Bold, UpgradeTexts.StatColor(card.Stat), PixelTextAlign.Center, PixelTextVertical.Middle), false);
            builder.Label(new RectInt(left + 2, top + 97, CardWidth - 4, 12), SynergyLine(offer), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.DisabledText, PixelTextAlign.Center, PixelTextVertical.Middle), false);
        }

        private string SynergyLine(UpgradeOffer offer)
        {
            if (offer.IsTemporary)
            {
                return UpgradeTexts.NoSynergy;
            }

            UpgradeCategory category = offer.Card.Category;
            int after = loadout.CategoryPicks(category) + 1;
            string name = UpgradeTexts.CategoryName(category);
            if (after % UpgradeCatalog.SynergyStep == 0 && after / UpgradeCatalog.SynergyStep <= UpgradeCatalog.MaxSynergyTier)
            {
                return string.Format(UpgradeTexts.SynergyReady, name);
            }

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
