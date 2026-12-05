using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class UpgradeCardWindow
    {
        private const int ClientWidth = 412;
        private const int Pad = 6;
        private const int BannerWidth = 60;
        private const int ContentLeft = Pad + BannerWidth + 8;
        private const int ContentWidth = ClientWidth - ContentLeft - 8;
        private const int ListTop = 38;
        private const int GroupChrome = 28;
        private const int RowHeight = 46;
        private const int NoteHeight = 52;
        private const int FooterHeight = 34;
        private const int KindWidth = 40;
        private const int ProgressClientHeight = 96;
        private const float CopySeconds = 0.7f;

        private readonly PixelUi ui;
        private readonly IReadOnlyList<UpgradeOffer> offers;
        private readonly UpgradeLoadout loadout;
        private readonly PlayerStats stats;
        private readonly Action<UpgradeOffer> chosen;
        private OsWindow window;
        private PixelRadioGroup group;
        private PixelLabel noteLine;
        private PixelLabel noteDetail;
        private PixelLabel spaceLabel;
        private bool decided;

        public UpgradeCardWindow(PixelUi ui, IReadOnlyList<UpgradeOffer> offers, UpgradeLoadout loadout, PlayerStats stats, Action<UpgradeOffer> chosen)
        {
            this.ui = ui;
            this.offers = offers;
            this.loadout = loadout;
            this.stats = stats;
            this.chosen = chosen;
        }

        private int ListHeight => GroupChrome + offers.Count * RowHeight;
        private int NoteTop => ListTop + ListHeight + 4;
        private int FooterTop => NoteTop + NoteHeight + 4;
        private int ClientHeight => FooterTop + FooterHeight;

        public void Open()
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = UpgradeTexts.WindowTitle,
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, ClientHeight),
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = UiSound.Notify
            };
            window = ui.Windows.Open(spec, Build);
        }

        private void Build(OsWindow target)
        {
            PixelTheme theme = ui.Theme;
            PixelBuilder builder = ui.Build(target);
            InstallerBanner.Build(builder, theme, new RectInt(Pad, Pad, BannerWidth, FooterTop - Pad * 2));
            builder.Label(new RectInt(ContentLeft, 6, ContentWidth, 16), UpgradeTexts.Header, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(ContentLeft, 22, ContentWidth, 13), UpgradeTexts.Hint, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);

            PixelGroupBox listBox = builder.GroupBox(new RectInt(ContentLeft, ListTop, ContentWidth, ListHeight), UpgradeTexts.ComponentsTitle);
            PixelBuilder list = builder.In(listBox.Content);
            int listWidth = ContentWidth - PixelGroupBox.ContentInset * 2;
            group = list.RadioGroup(ShowNote);
            for (int i = 0; i < offers.Count; i++)
            {
                BuildRow(list, offers[i], i, listWidth);
            }

            PixelGroupBox noteBox = builder.GroupBox(new RectInt(ContentLeft, NoteTop, ContentWidth, NoteHeight), UpgradeTexts.NoteTitle);
            PixelBuilder note = builder.In(noteBox.Content);
            int noteWidth = ContentWidth - PixelGroupBox.ContentInset * 2;
            noteLine = note.Label(new RectInt(0, 0, noteWidth, 13), string.Empty, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            noteDetail = note.Label(new RectInt(0, 13, noteWidth, 13), string.Empty, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.DisabledText, PixelTextAlign.Left, PixelTextVertical.Middle), false);

            builder.Separator(0, FooterTop, ClientWidth);
            spaceLabel = builder.Label(new RectInt(ContentLeft, FooterTop + 6, ContentWidth - 96, 22), string.Empty, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            PixelButton install = builder.Button(new RectInt(ClientWidth - 88, FooterTop + 6, 80, 22), UpgradeTexts.InstallButton, Install);
            target.DefaultButton = install;
            group.Select(0);
            builder.Focus(install);
        }

        private void BuildRow(PixelBuilder list, UpgradeOffer offer, int index, int listWidth)
        {
            PixelTheme theme = ui.Theme;
            UpgradeCard card = offer.Card;
            int top = index * RowHeight;
            if (index > 0)
            {
                list.Separator(0, top - 2, listWidth);
            }

            list.Panel(new RectInt(0, top + 3, 36, 36), PixelPanel.ThinSunken);
            list.Icon(2, top + 5, card.IconName);
            int textLeft = 42;
            int textWidth = listWidth - textLeft - KindWidth;
            list.Radio(group, new RectInt(textLeft, top + 1, textWidth, 15), string.Format(UpgradeTexts.PickFormat, card.AppName, index + 1));
            list.Label(new RectInt(listWidth - KindWidth, top + 1, KindWidth, 15), UpgradeTexts.Kind(offer), PixelLabelStyle.Of(theme, PixelFontStyle.Small, UpgradeTexts.KindColor(offer), PixelTextAlign.Right, PixelTextVertical.Middle), false);
            int picks = loadout.Picks(card);
            if (picks > 0 && !card.IsWeapon)
            {
                list.Label(new RectInt(listWidth - KindWidth, top + 16, KindWidth, 13), string.Format(UpgradeTexts.CountFormat, picks + 1), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Navy, PixelTextAlign.Right, PixelTextVertical.Middle), false);
            }

            string perk = card.Perk.Length > 0 ? card.Perk : UpgradeTexts.StatName(card.Stat);
            list.Label(new RectInt(textLeft + 17, top + 16, textWidth - 17, 13), perk, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Navy, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            BuildChange(list, offer, textLeft + 17, top + 29);
        }

        private void BuildChange(PixelBuilder list, UpgradeOffer offer, int left, int top)
        {
            PixelTheme theme = ui.Theme;
            UpgradeStat stat = offer.Card.Stat;
            PixelLabelStyle nameStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabelStyle valueStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, UpgradeTexts.StatColor(stat), PixelTextAlign.Left, PixelTextVertical.Middle);
            string name = UpgradeTexts.StatName(stat) + " ";
            string value = offer.Card.IsWeapon ? WeaponChange(offer) : UpgradeTexts.Change(stat, UpgradeLoadout.Read(stats, stat), offer.Amount);
            int nameWidth = PixelText.MeasureWidth(nameStyle.Font, nameStyle.PixelSize, name);
            int valueWidth = PixelText.MeasureWidth(valueStyle.Font, valueStyle.PixelSize, value);
            list.Label(new RectInt(left, top, nameWidth + 2, 13), name, nameStyle, false);
            list.Label(new RectInt(left + nameWidth, top, valueWidth + 2, 13), value, valueStyle, false);
        }

        private string WeaponChange(UpgradeOffer offer)
        {
            int level = loadout.WeaponLevel(offer.Card);
            return UpgradeTexts.LevelChange(level, Mathf.Min(UpgradeCatalog.MaxWeaponLevel, level + Mathf.RoundToInt(offer.Amount)));
        }

        private void ShowNote(int index)
        {
            UpgradeOffer offer = offers[index];
            UpgradeCard card = offer.Card;
            spaceLabel.SetText(string.Format(UpgradeTexts.SpaceFormat, UpgradeTexts.SizeKb(card)));
            if (offer.IsTemporary)
            {
                noteLine.SetText(UpgradeTexts.TrialNote);
                noteLine.SetColor(UpgradeTexts.TrialColor);
                noteDetail.SetText(UpgradeTexts.TrialDetail);
                return;
            }

            UpgradeCategory category = card.Category;
            int after = loadout.CategoryPicks(category) + 1;
            string categoryName = UpgradeTexts.CategoryName(category);
            string effect = UpgradeCatalog.SynergyEffect(category);
            bool ready = after % UpgradeCatalog.SynergyStep == 0 && after / UpgradeCatalog.SynergyStep <= UpgradeCatalog.MaxSynergyTier;
            if (ready)
            {
                noteLine.SetText(string.Format(UpgradeTexts.SynergyReady, categoryName, effect));
                noteLine.SetColor(ui.Theme.Palette.Navy);
            }
            else
            {
                int goal = Mathf.Min(UpgradeCatalog.MaxSynergyTier, after / UpgradeCatalog.SynergyStep + 1) * UpgradeCatalog.SynergyStep;
                noteLine.SetText(string.Format(UpgradeTexts.SynergyFormat, categoryName, Mathf.Min(after, goal), goal, effect));
                noteLine.SetColor(ui.Theme.Palette.Text);
            }

            noteDetail.SetText(NoteDetail(card));
        }

        private static string NoteDetail(UpgradeCard card)
        {
            if (card.IsWeapon)
            {
                return UpgradeTexts.WeaponDetail(card);
            }

            return card.IsRare ? UpgradeTexts.RecommendedDetail : UpgradeTexts.GenuineDetail;
        }

        private void Install()
        {
            if (decided)
            {
                return;
            }

            decided = true;
            UpgradeOffer offer = offers[Mathf.Max(0, group.SelectedIndex)];
            OsWindow old = window;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = UpgradeTexts.WindowTitle,
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, ProgressClientHeight),
                Position = old.Bounds.position,
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = null
            };
            old.Close();
            window = ui.Windows.Open(spec, target => BuildProgress(target, offer));
        }

        private void BuildProgress(OsWindow target, UpgradeOffer offer)
        {
            PixelTheme theme = ui.Theme;
            UpgradeCard card = offer.Card;
            PixelBuilder builder = ui.Build(target);
            builder.Panel(new RectInt(8, 8, 36, 36), PixelPanel.ThinSunken);
            builder.Icon(10, 10, card.IconName);
            builder.Label(new RectInt(52, 8, ClientWidth - 60, 16), string.Format(UpgradeTexts.InstallingFormat, card.AppName), PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Panel(new RectInt(52, 27, ClientWidth - 60, 17), PixelPanel.ThinSunken);
            PixelLabel file = builder.Label(new RectInt(56, 27, ClientWidth - 68, 17), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar bar = builder.ProgressBar(new RectInt(8, 52, ClientWidth - 16, PixelProgressBar.PreferredHeight));
            builder.Separator(8, 73, ClientWidth - 16);
            builder.Panel(new RectInt(8, 78, ClientWidth - 16, 14), PixelPanel.ThinSunken);
            builder.Label(new RectInt(12, 78, ClientWidth - 24, 14), UpgradeTexts.Destination, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle), false);

            string[] files = { card.Id + ".exe", card.Id + ".dll", offer.IsTemporary ? "trial.key" : "license.key", "virus.ini" };
            int shownFile = -1;
            ui.Sound.Play(UiSound.DiskSeek);
            ui.Tweens.Value(0f, 1f, new PixelTweenSettings(CopySeconds, PixelEase.InOutSine).WithSteps(10), value =>
            {
                bar.SetValue(value);
                int index = Mathf.Min(files.Length - 1, Mathf.FloorToInt(value * files.Length));
                if (index != shownFile)
                {
                    shownFile = index;
                    file.SetText(UpgradeTexts.CopyingPrefix + files[index]);
                }
            }, () => Finish(target, offer), target);
        }

        private void Finish(OsWindow target, UpgradeOffer offer)
        {
            ui.Sound.Play(UiSound.Install);
            target.Close();
            chosen(offer);
        }
    }
}
