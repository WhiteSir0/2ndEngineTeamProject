using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SSW.Core.Audio;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Stage
{
    internal static class StageStatsWindow
    {
        private static readonly Vector2Int Client = new Vector2Int(376, 196);
        private const int Margin = 8;
        private const int LeftWidth = 168;
        private const int RightLeft = 184;
        private const int RightWidth = 184;
        private const int RowHeight = 13;
        private const int ListHeaderHeight = 16;
        private const string StatsGroupTitle = "능력치";
        private const string UpgradesHeader = "설치된 증강";

        public static OsWindow Open(PixelUi ui, PlayerStats stats, UpgradeLoadout loadout, int levels)
        {
            PixelTheme theme = ui.Theme;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = StageTexts.StatsTitle,
                Icon = theme.Icon(PixelIcons.Computer, PixelIconSize.Small),
                ClientSize = Client,
                Buttons = TitleBarButtons.Close,
                Modal = true,
                OpenSound = UiSound.WindowOpen
            };
            return ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Panel(new RectInt(Margin, Margin, 40, 40), PixelPanel.SunkenFace);
                builder.Icon(Margin + 4, Margin + 4, PixelIcons.Virus);
                builder.Label(new RectInt(56, Margin, LeftWidth - 48, 16), StageTexts.StatsHeader, PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Navy, PixelTextAlign.Left, PixelTextVertical.Middle), false);
                builder.Panel(new RectInt(56, 28, LeftWidth - 48, 18), PixelPanel.ThinSunken);
                builder.Label(new RectInt(62, 28, LeftWidth - 60, 18), string.Format(StageTexts.HeldFormat, levels), PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);

                PixelGroupBox statsGroup = builder.GroupBox(new RectInt(Margin, 52, LeftWidth, 108), StatsGroupTitle);
                PixelBuilder statBuilder = builder.In(statsGroup.Content);
                int statInnerWidth = LeftWidth - PixelGroupBox.ContentInset * 2;
                PixelLabelStyle nameStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
                PixelLabelStyle valueStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Navy, PixelTextAlign.Right, PixelTextVertical.Middle);
                StatRow[] rows = StatRows(stats);
                for (int i = 0; i < rows.Length; i++)
                {
                    int top = i * RowHeight;
                    statBuilder.Label(new RectInt(0, top, statInnerWidth - 52, RowHeight), rows[i].Name, nameStyle, false);
                    statBuilder.Label(new RectInt(statInnerWidth - 52, top, 52, RowHeight), rows[i].Value, valueStyle, false);
                }

                builder.Panel(new RectInt(RightLeft, Margin, RightWidth, 152), PixelPanel.Sunken);
                builder.Panel(new RectInt(RightLeft + 2, Margin + 2, RightWidth - 4, ListHeaderHeight), PixelPanel.Raised);
                builder.Label(new RectInt(RightLeft + 7, Margin + 2, RightWidth - 14, ListHeaderHeight), UpgradesHeader, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
                builder.Label(new RectInt(RightLeft + 6, Margin + ListHeaderHeight + 5, RightWidth - 12, 128), CardLines(loadout), PixelFontStyle.Small);

                builder.Separator(Margin, Client.y - 32, Client.x - Margin * 2);
                PixelButton close = builder.Button(new RectInt(Client.x - 88, Client.y - 26, 80, 22), MessageBoxes.OkText, opened.Close);
                opened.DefaultButton = close;
                opened.CancelButton = close;
                builder.Focus(close);
            });
        }

        private static StatRow[] StatRows(PlayerStats stats)
        {
            return new[]
            {
                new StatRow(UpgradeTexts.StatName(UpgradeStat.MaxHealth), stats.MaxHealth.ToString()),
                new StatRow(UpgradeTexts.StatName(UpgradeStat.Attack), stats.Attack.ToString()),
                new StatRow(UpgradeTexts.StatName(UpgradeStat.AttackSpeed), stats.AttacksPerSecond.ToString("0.00", CultureInfo.InvariantCulture)),
                new StatRow(UpgradeTexts.StatName(UpgradeStat.JumpHeight), stats.JumpHeight.ToString("0.0#", CultureInfo.InvariantCulture)),
                new StatRow(UpgradeTexts.StatName(UpgradeStat.DamageReduction), Mathf.RoundToInt(stats.DamageReduction) + "%"),
                new StatRow(UpgradeTexts.StatName(UpgradeStat.Defense), stats.Defense.ToString())
            };
        }

        private static string CardLines(UpgradeLoadout loadout)
        {
            if (loadout.Permanent.Count == 0)
            {
                return StageTexts.StatsNoCards;
            }

            StringBuilder text = new StringBuilder();
            foreach (UpgradeCategory category in (UpgradeCategory[])Enum.GetValues(typeof(UpgradeCategory)))
            {
                int picks = loadout.CategoryPicks(category);
                if (picks == 0)
                {
                    continue;
                }

                text.Append(string.Format(StageTexts.StatsCategoryFormat, UpgradeTexts.CategoryName(category), picks, loadout.SynergyTier(category)));
                text.Append('\n');
                text.Append("  ");
                text.Append(Names(loadout, category));
                text.Append('\n');
            }

            return text.ToString();
        }

        private static string Names(UpgradeLoadout loadout, UpgradeCategory category)
        {
            List<string> names = new List<string>();
            foreach (UpgradeCard card in UpgradeCatalog.All)
            {
                int picks = card.Category == category ? loadout.Picks(card) : 0;
                if (picks > 0)
                {
                    names.Add(picks > 1 ? card.AppName + " x" + picks : card.AppName);
                }
            }

            return string.Join(", ", names);
        }

        private readonly struct StatRow
        {
            public StatRow(string name, string value)
            {
                Name = name;
                Value = value;
            }

            public string Name { get; }
            public string Value { get; }
        }
    }
}
