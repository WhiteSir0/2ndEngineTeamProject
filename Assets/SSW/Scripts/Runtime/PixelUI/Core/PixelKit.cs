using SSW.Core.Audio;
using UnityEngine;

namespace SSW.PixelUI
{
    public sealed class PixelKit
    {
        internal PixelKit(PixelTheme theme, IUiSoundPlayer sound, PixelTweenRunner tweens, PixelCursor cursor, PixelTooltips tooltips)
        {
            Theme = theme;
            Sound = sound;
            Tweens = tweens;
            Cursor = cursor;
            Tooltips = tooltips;
        }

        public PixelTheme Theme { get; }
        public IUiSoundPlayer Sound { get; }
        public PixelTweenRunner Tweens { get; }
        public PixelCursor Cursor { get; }
        public PixelTooltips Tooltips { get; }
        public PixelUiSprites Sprites => Theme.Ui;
        public PixelPalette Palette => Theme.Palette;

        public PixelLabelStyle Text(PixelFontStyle font = PixelFontStyle.Regular, PixelTextAlign align = PixelTextAlign.Left, PixelTextVertical vertical = PixelTextVertical.Top)
        {
            return PixelLabelStyle.Of(Theme, font, Palette.Text, align, vertical);
        }

        public PixelLabelStyle Text(Color color, PixelFontStyle font = PixelFontStyle.Regular, PixelTextAlign align = PixelTextAlign.Left, PixelTextVertical vertical = PixelTextVertical.Top)
        {
            return PixelLabelStyle.Of(Theme, font, color, align, vertical);
        }
    }
}
