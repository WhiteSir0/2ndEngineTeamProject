using TMPro;
using UnityEngine;

namespace SSW.PixelUI
{
    public struct PixelLabelStyle
    {
        public TMP_FontAsset Font { get; set; }
        public int PixelSize { get; set; }
        public Color Color { get; set; }
        public Color ShadowColor { get; set; }
        public PixelTextAlign Align { get; set; }
        public PixelTextVertical Vertical { get; set; }

        public static PixelLabelStyle Of(PixelTheme theme, PixelFontStyle font, Color color, PixelTextAlign align = PixelTextAlign.Left, PixelTextVertical vertical = PixelTextVertical.Top)
        {
            return new PixelLabelStyle
            {
                Font = theme.Fonts.Get(font),
                PixelSize = PixelFonts.SizeOf(font),
                Color = color,
                ShadowColor = theme.Palette.DisabledTextShadow,
                Align = align,
                Vertical = vertical
            };
        }

        public PixelLabelStyle With(PixelTextAlign align, PixelTextVertical vertical)
        {
            PixelLabelStyle copy = this;
            copy.Align = align;
            copy.Vertical = vertical;
            return copy;
        }
    }
}
