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
        private static readonly Vector2Int Client = new Vector2Int(330, 150);
        private const int StatWidth = 124;
        private const int RowHeight = 15;

        public static OsWindow Open(PixelUi ui, PlayerStats stats, UpgradeLoadout loadout, int levels)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = StageTexts.StatsTitle,
                Icon = ui.Theme.Icon(PixelIcons.Computer, PixelIconSize.Small),
                ClientSize = Client,
                Buttons = TitleBarButtons.Close,
                Modal = true,
                OpenSound = UiSound.WindowOpen
            };
            return ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Icon(8, 6, PixelIcons.Virus);
                builder.Label(new RectInt(46, 6, StatWidth, 14), StageTexts.StatsHeader, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
                builder.Label(new RectInt(46, 20, StatWidth, 14), string.Format(StageTexts.HeldFormat, levels), PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
                string[] lines = StatLines(stats);
                for (int i = 0; i < lines.Length; i++)
                {
                    builder.Label(new RectInt(10, 42 + i * RowHeight, StatWidth, RowHeight), lines[i], PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
                }

                builder.Panel(new RectInt(StatWidth + 16, 6, Client.x - StatWidth - 22, Client.y - 38), PixelPanel.Sunken);
                builder.Label(new RectInt(StatWidth + 22, 9, Client.x - StatWidth - 34, Client.y - 44), CardLines(loadout), PixelFontStyle.Small);
                PixelButton close = builder.Button(new RectInt(Client.x - 84, Client.y - 26, 80, 22), MessageBoxes.OkText, opened.Close);
                opened.DefaultButton = close;
                opened.CancelButton = close;
                builder.Focus(close);
            });
        }

        private static string[] StatLines(PlayerStats stats)
        {
            return new[]
            {
                UpgradeTexts.StatName(UpgradeStat.MaxHealth) + "  " + stats.MaxHealth,
                UpgradeTexts.StatName(UpgradeStat.Attack) + "  " + stats.Attack,
                UpgradeTexts.StatName(UpgradeStat.AttackSpeed) + "  " + stats.AttacksPerSecond.ToString("0.00", CultureInfo.InvariantCulture),
                UpgradeTexts.StatName(UpgradeStat.JumpHeight) + "  " + stats.JumpHeight.ToString("0.0#", CultureInfo.InvariantCulture),
                UpgradeTexts.StatName(UpgradeStat.DamageReduction) + "  " + Mathf.RoundToInt(stats.DamageReduction) + "%",
                UpgradeTexts.StatName(UpgradeStat.Defense) + "  " + stats.Defense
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
    }
}
