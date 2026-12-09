using UnityEngine;

namespace SSW.PixelUI
{
    public enum PixelButtonLayout
    {
        Center,
        Left
    }

    public struct PixelButtonSkin
    {
        public Sprite Normal { get; set; }
        public Sprite Hover { get; set; }
        public Sprite Pressed { get; set; }
        public Sprite Default { get; set; }
        public Sprite DefaultPressed { get; set; }
        public int FocusInset { get; set; }
        public bool ShowsFocus { get; set; }
        public bool TileFrame { get; set; }
        public bool HasDefaultLook => Default != null;

        public static PixelButtonSkin Push(PixelTheme theme)
        {
            PixelUiSprites ui = theme.Ui;
            return new PixelButtonSkin
            {
                Normal = ui.ButtonNormal,
                Hover = ui.ButtonHover,
                Pressed = ui.ButtonPressed,
                Default = ui.ButtonDefault,
                DefaultPressed = ui.ButtonDefaultPressed,
                FocusInset = 4,
                ShowsFocus = true
            };
        }

        public static PixelButtonSkin Task(PixelTheme theme)
        {
            PixelUiSprites ui = theme.Ui;
            return new PixelButtonSkin
            {
                Normal = ui.TaskButton,
                Hover = ui.TaskButton,
                Pressed = ui.TaskButtonActive,
                FocusInset = 3,
                ShowsFocus = false,
                TileFrame = true
            };
        }

        public static PixelButtonSkin Flat(Sprite normal, Sprite pressed)
        {
            return new PixelButtonSkin
            {
                Normal = normal,
                Hover = normal,
                Pressed = pressed,
                FocusInset = 3,
                ShowsFocus = false,
                TileFrame = true
            };
        }
    }
}
