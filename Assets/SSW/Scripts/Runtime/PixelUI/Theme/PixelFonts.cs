using System;
using TMPro;
using UnityEngine;

namespace SSW.PixelUI
{
    public enum PixelFontStyle
    {
        Regular,
        Bold,
        Small,
        Tiny
    }

    [Serializable]
    public sealed class PixelFonts
    {
        public const int RegularSize = 12;
        public const int BoldSize = 12;
        public const int SmallSize = 10;
        public const int TinySize = 8;

        [SerializeField, PixelAsset("Fonts/Galmuri/Galmuri11 Pixel.asset")] private TMP_FontAsset regular;
        [SerializeField, PixelAsset("Fonts/Galmuri/Galmuri11-Bold Pixel.asset")] private TMP_FontAsset bold;
        [SerializeField, PixelAsset("Fonts/Galmuri/Galmuri9 Pixel.asset")] private TMP_FontAsset small;
        [SerializeField, PixelAsset("Fonts/Galmuri/Galmuri7 Pixel.asset")] private TMP_FontAsset tiny;

        public TMP_FontAsset Regular => regular;
        public TMP_FontAsset Bold => bold;
        public TMP_FontAsset Small => small;
        public TMP_FontAsset Tiny => tiny;

        public TMP_FontAsset Get(PixelFontStyle style)
        {
            switch (style)
            {
                case PixelFontStyle.Bold:
                    return bold;
                case PixelFontStyle.Small:
                    return small;
                case PixelFontStyle.Tiny:
                    return tiny;
                default:
                    return regular;
            }
        }

        public static int SizeOf(PixelFontStyle style)
        {
            switch (style)
            {
                case PixelFontStyle.Bold:
                    return BoldSize;
                case PixelFontStyle.Small:
                    return SmallSize;
                case PixelFontStyle.Tiny:
                    return TinySize;
                default:
                    return RegularSize;
            }
        }
    }
}
