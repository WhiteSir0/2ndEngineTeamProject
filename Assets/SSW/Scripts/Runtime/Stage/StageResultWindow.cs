using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Stage
{
    internal static class StageResultWindow
    {
        private static readonly Vector2Int Client = new Vector2Int(268, 200);
        private const int ReportTop = 86;
        private const int ReportRow = 14;
        private const int Margin = 8;
        private const int ButtonWidth = 80;
        private const int ButtonHeight = 22;
        private const int ButtonGap = 6;
        private static readonly Color FailTitleColor = new Color32(0x80, 0x00, 0x00, 0xFF);
        private static readonly Color EarnedColor = new Color32(0x00, 0x60, 0x00, 0xFF);
        private static readonly Color GradeS = new Color32(0x80, 0x00, 0x80, 0xFF);
        private static readonly Color GradeA = new Color32(0x00, 0x00, 0x80, 0xFF);
        private static readonly Color GradeB = new Color32(0x00, 0x80, 0x00, 0xFF);
        private static readonly Color GradeC = new Color32(0x80, 0x00, 0x00, 0xFF);

        public static OsWindow Open(PixelUi ui, StageResult result, Action primary, Action secondary, Action settings, Action next = null)
        {
            Action chosen = primary;
            PixelTheme theme = ui.Theme;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = result.Cleared ? StageTexts.ClearTitle : StageTexts.FailTitle,
                Icon = theme.Icon(result.Cleared ? PixelIcons.Network : PixelIcons.Virus, PixelIconSize.Small),
                ClientSize = Client,
                Buttons = result.Cleared ? TitleBarButtons.Close : TitleBarButtons.None,
                OpenSound = result.Cleared ? UiSound.Notify : UiSound.Error
            };
            OsWindow window = ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Image(new RectInt(12, 12, 32, 32), result.Cleared ? theme.Ui.MessageInfo : theme.Ui.MessageError);
                Color titleColor = result.Cleared ? (Color)theme.Palette.Navy : FailTitleColor;
                builder.Label(new RectInt(54, 10, Client.x - 62, 16), result.NodeTitle, PixelLabelStyle.Of(theme, PixelFontStyle.Bold, titleColor, PixelTextAlign.Left, PixelTextVertical.Middle), false);

                builder.Panel(new RectInt(54, 30, Client.x - 62, 50), PixelPanel.Sunken);
                builder.Icon(60, 35, result.Cleared ? PixelIcons.Network : PixelIcons.Virus, PixelIconSize.Small);
                builder.Label(new RectInt(80, 35, Client.x - 94, 16), string.Format(StageTexts.WavesFormat, result.WavesDone, result.WaveCount), PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
                builder.Fill(new RectInt(60, 54, Client.x - 74, 1), theme.Palette.Light);
                builder.Icon(60, 58, PixelIcons.Continue, PixelIconSize.Small);
                string levels = result.Cleared ? string.Format(StageTexts.EarnedFormat, result.LevelsEarned, result.LevelsHeld) : string.Format(StageTexts.HeldFormat, result.LevelsHeld);
                Color levelColor = result.Cleared ? EarnedColor : (Color)theme.Palette.Text;
                builder.Label(new RectInt(80, 58, Client.x - 94, 16), levels, PixelLabelStyle.Of(theme, PixelFontStyle.Regular, levelColor, PixelTextAlign.Left, PixelTextVertical.Middle), false);
                BuildReport(builder, theme, result);

                builder.Separator(Margin, Client.y - ButtonHeight - 16, Client.x - Margin * 2);
                int top = Client.y - ButtonHeight - Margin;
                Action Pick(Action action) => () =>
                {
                    chosen = action;
                    opened.Close();
                };
                PixelButton main = builder.Button(ButtonRect(0, top), result.Cleared ? StageTexts.MapButton : StageTexts.RetryButton, Pick(primary));
                builder.Button(ButtonRect(1, top), result.Cleared ? StageTexts.TitleButton : StageTexts.MapButton, Pick(secondary));
                if (next != null)
                {
                    opened.DefaultButton = builder.Button(ButtonRect(2, top), StageTexts.NextButton, Pick(next));
                }
                else
                {
                    builder.Button(ButtonRect(2, top), StageTexts.SettingsButton, settings);
                    opened.DefaultButton = main;
                }

                builder.Focus(opened.DefaultButton);
            });
            window.Closed += _ => chosen();
            return window;
        }

        private static RectInt ButtonRect(int slot, int top)
        {
            return new RectInt(Margin + slot * (ButtonWidth + ButtonGap), top, ButtonWidth, ButtonHeight);
        }

        private static void BuildReport(PixelBuilder builder, PixelTheme theme, StageResult result)
        {
            StageRecord record = result.Record;
            int width = Client.x - 62;
            builder.Panel(new RectInt(54, ReportTop, width, ReportRow * 4 + 8), PixelPanel.Sunken);
            string[] names = { StageTexts.ReportKills, StageTexts.ReportCombo, StageTexts.ReportDamage, StageTexts.ReportTime };
            string[] values =
            {
                record.Kills.ToString(),
                record.BestCombo.ToString(),
                record.DamageTaken.ToString(),
                string.Format(StageTexts.TimeFormat, Mathf.FloorToInt(record.Seconds / 60f), Mathf.FloorToInt(record.Seconds % 60f))
            };
            PixelLabelStyle nameStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabelStyle valueStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Navy, PixelTextAlign.Right, PixelTextVertical.Middle);
            for (int i = 0; i < names.Length; i++)
            {
                int top = ReportTop + 4 + i * ReportRow;
                builder.Label(new RectInt(62, top, width - 20, ReportRow), names[i], nameStyle, false);
                builder.Label(new RectInt(62, top, width - 20, ReportRow), values[i], valueStyle, false);
            }

            builder.Panel(new RectInt(10, ReportTop, 36, ReportRow * 4 + 8), PixelPanel.Raised);
            builder.Label(new RectInt(10, ReportTop + 6, 36, 13), StageTexts.GradeLabel, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            string grade = result.Cleared ? record.Grade(result.MaxHealth) : "-";
            builder.Label(new RectInt(10, ReportTop + 24, 36, 20), grade, PixelLabelStyle.Of(theme, PixelFontStyle.Bold, GradeColor(grade), PixelTextAlign.Center, PixelTextVertical.Middle), false);
        }

        private static Color GradeColor(string grade)
        {
            switch (grade)
            {
                case "S":
                    return GradeS;
                case "A":
                    return GradeA;
                case "B":
                    return GradeB;
                default:
                    return GradeC;
            }
        }
    }
}
