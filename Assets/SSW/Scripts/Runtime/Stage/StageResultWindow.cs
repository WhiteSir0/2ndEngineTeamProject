using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Stage
{
    internal static class StageResultWindow
    {
        private static readonly Vector2Int Client = new Vector2Int(250, 96);
        private const int ButtonWidth = 78;
        private const int ButtonHeight = 22;

        public static OsWindow Open(PixelUi ui, StageResult result, Action primary, Action secondary, Action settings)
        {
            bool choseSecondary = false;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = result.Cleared ? StageTexts.ClearTitle : StageTexts.FailTitle,
                Icon = ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Small),
                ClientSize = Client,
                Buttons = result.Cleared ? TitleBarButtons.Close : TitleBarButtons.None,
                OpenSound = result.Cleared ? UiSound.Notify : UiSound.Error
            };
            OsWindow window = ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Icon(8, 6, result.Cleared ? PixelIcons.Network : PixelIcons.Virus);
                builder.Label(new RectInt(48, 6, Client.x - 52, 16), result.NodeTitle, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
                builder.Label(new RectInt(48, 24, Client.x - 52, 14), string.Format(StageTexts.WavesFormat, result.WavesDone, result.WaveCount), PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
                string levels = result.Cleared ? string.Format(StageTexts.EarnedFormat, result.LevelsEarned, result.LevelsHeld) : string.Format(StageTexts.HeldFormat, result.LevelsHeld);
                builder.Label(new RectInt(48, 40, Client.x - 52, 14), levels, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
                int top = Client.y - ButtonHeight - 6;
                PixelButton main = builder.Button(new RectInt(Client.x - ButtonWidth * 3 - 12, top, ButtonWidth, ButtonHeight), result.Cleared ? StageTexts.MapButton : StageTexts.RetryButton, opened.Close);
                builder.Button(new RectInt(Client.x - ButtonWidth * 2 - 8, top, ButtonWidth, ButtonHeight), result.Cleared ? StageTexts.TitleButton : StageTexts.MapButton, () =>
                {
                    choseSecondary = true;
                    opened.Close();
                });
                builder.Button(new RectInt(Client.x - ButtonWidth - 4, top, ButtonWidth, ButtonHeight), StageTexts.SettingsButton, settings);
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
