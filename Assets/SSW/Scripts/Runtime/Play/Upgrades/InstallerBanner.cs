using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public static class InstallerBanner
    {
        private const int UpperHeight = 52;
        private const string BrandStamp = "UIOS 98";

        public static void Build(PixelBuilder builder, PixelTheme theme, RectInt area)
        {
            builder.Panel(area, PixelPanel.SunkenFace);
            int innerLeft = area.x + 2;
            int innerTop = area.y + 2;
            int innerWidth = area.width - 4;
            int innerHeight = area.height - 4;
            builder.Fill(new RectInt(innerLeft, innerTop, innerWidth, innerHeight), theme.Palette.Navy);
            builder.Fill(new RectInt(innerLeft, innerTop, innerWidth, UpperHeight), theme.Palette.TitleBlue);
            builder.Fill(new RectInt(innerLeft, innerTop + UpperHeight, innerWidth, 1), theme.Palette.Highlight);
            builder.Fill(new RectInt(innerLeft, innerTop + UpperHeight + 1, innerWidth, 1), theme.Palette.Black);
            int shadeHeight = Mathf.Max(0, innerHeight - UpperHeight - 24);
            if (shadeHeight > 0)
            {
                builder.Tiled(new RectInt(innerLeft, innerTop + innerHeight - shadeHeight, innerWidth, shadeHeight), theme.Ui.Dither50, Color.white);
            }

            builder.Icon(innerLeft + (innerWidth - 32) / 2, innerTop + 10, PixelIcons.Virus);
            PixelLabelStyle stampStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Highlight, PixelTextAlign.Center, PixelTextVertical.Middle);
            builder.Label(new RectInt(innerLeft, innerTop + innerHeight - 18, innerWidth, 14), BrandStamp, stampStyle, false);
        }
    }
}
