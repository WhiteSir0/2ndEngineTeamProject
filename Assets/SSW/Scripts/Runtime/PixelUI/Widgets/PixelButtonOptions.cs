using UnityEngine;

namespace SSW.PixelUI
{
    public struct PixelButtonOptions
    {
        public PixelButtonSkin Skin { get; set; }
        public Sprite Icon { get; set; }
        public PixelFontStyle Font { get; set; }
        public PixelButtonLayout Layout { get; set; }

        public static PixelButtonOptions Push(PixelTheme theme, Sprite icon = null, PixelFontStyle font = PixelFontStyle.Regular)
        {
            return new PixelButtonOptions
            {
                Skin = PixelButtonSkin.Push(theme),
                Icon = icon,
                Font = font,
                Layout = PixelButtonLayout.Center
            };
        }

        public static PixelButtonOptions Task(PixelTheme theme, Sprite icon, PixelFontStyle font = PixelFontStyle.Regular)
        {
            return new PixelButtonOptions
            {
                Skin = PixelButtonSkin.Task(theme),
                Icon = icon,
                Font = font,
                Layout = PixelButtonLayout.Left
            };
        }
    }
}
