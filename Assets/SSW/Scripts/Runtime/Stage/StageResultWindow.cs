using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Stage
{
    internal static class StageResultWindow
    {
        private static readonly Vector2Int Client = new Vector2Int(268, 128);
        private const int Margin = 8;
        private const int ButtonWidth = 80;
        private const int ButtonHeight = 22;
        private const int ButtonGap = 6;
        private static readonly Color FailTitleColor = new Color32(0x80, 0x00, 0x00, 0xFF);
        private static readonly Color EarnedColor = new Color32(0x00, 0x60, 0x00, 0xFF);

        public static OsWindow Open(PixelUi ui, StageResult result, Action primary, Action secondary, Action settings)
        {
            bool choseSecondary = false;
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

                builder.Separator(Margin, Client.y - ButtonHeight - 16, Client.x - Margin * 2);
                int top = Client.y - ButtonHeight - Margin;
                PixelButton main = builder.Button(new RectInt(Margin, top, ButtonWidth, ButtonHeight), result.Cleared ? StageTexts.MapButton : StageTexts.RetryButton, opened.Close);
                builder.Button(new RectInt(Margin + ButtonWidth + ButtonGap, top, ButtonWidth, ButtonHeight), result.Cleared ? StageTexts.TitleButton : StageTexts.MapButton, () =>
                {
                    choseSecondary = true;
                    opened.Close();
                });
                builder.Button(new RectInt(Margin + (ButtonWidth + ButtonGap) * 2, top, ButtonWidth, ButtonHeight), StageTexts.SettingsButton, settings);
                opened.DefaultButton = main;
                builder.Focus(main);
            });
            window.Closed += _ =>
            {
                if (choseSecondary)
                {
                    secondary();
                }
                else
                {
                    primary();
                }
            };
            return window;
        }
    }
}
