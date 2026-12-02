using System;
using UnityEngine;

namespace SSW.PixelUI
{
    [Serializable]
    public sealed class PixelPalette
    {
        [SerializeField] private Color32 black = new Color32(0x00, 0x00, 0x00, 0xFF);
        [SerializeField] private Color32 shadow = new Color32(0x80, 0x80, 0x80, 0xFF);
        [SerializeField] private Color32 face = new Color32(0xC0, 0xC0, 0xC0, 0xFF);
        [SerializeField] private Color32 light = new Color32(0xDF, 0xDF, 0xDF, 0xFF);
        [SerializeField] private Color32 highlight = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        [SerializeField] private Color32 navy = new Color32(0x00, 0x00, 0x80, 0xFF);
        [SerializeField] private Color32 titleBlue = new Color32(0x10, 0x84, 0xD0, 0xFF);
        [SerializeField] private Color32 desktop = new Color32(0x00, 0x80, 0x80, 0xFF);
        [SerializeField] private Color32 tooltip = new Color32(0xFF, 0xFF, 0xE1, 0xFF);
        [SerializeField] private Color32 inactiveTitleLeft = new Color32(0x80, 0x80, 0x80, 0xFF);
        [SerializeField] private Color32 inactiveTitleRight = new Color32(0xB5, 0xB5, 0xB5, 0xFF);
        [SerializeField] private Color32 inactiveTitleText = new Color32(0xC0, 0xC0, 0xC0, 0xFF);
        [SerializeField] private Color32 text = new Color32(0x00, 0x00, 0x00, 0xFF);
        [SerializeField] private Color32 disabledText = new Color32(0x80, 0x80, 0x80, 0xFF);
        [SerializeField] private Color32 disabledTextShadow = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        [SerializeField] private Color32 selectionBackground = new Color32(0x00, 0x00, 0x80, 0xFF);
        [SerializeField] private Color32 selectionText = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        [SerializeField] private Color32 textFieldSelection = new Color32(0x84, 0x8C, 0xD8, 0xFF);
        [SerializeField] private Color32 zoomOutline = new Color32(0x00, 0x00, 0x00, 0xFF);
        [SerializeField] private Color32 hotPink = new Color32(0xFF, 0x4F, 0xA3, 0xFF);
        [SerializeField] private Color32 magenta = new Color32(0xC2, 0x18, 0x5B, 0xFF);
        [SerializeField] private Color32 cyan = new Color32(0x4F, 0xD8, 0xFF, 0xFF);
        [SerializeField] private Color32 orange = new Color32(0xFF, 0x9E, 0x3D, 0xFF);
        [SerializeField] private Color32 deepPurple = new Color32(0x2A, 0x1B, 0x4F, 0xFF);
        [SerializeField] private Color32 nightNavy = new Color32(0x14, 0x14, 0x33, 0xFF);
        [SerializeField] private Color32 terminalGreen = new Color32(0x7C, 0xFF, 0x6B, 0xFF);

        public Color32 Black => black;
        public Color32 Shadow => shadow;
        public Color32 Face => face;
        public Color32 Light => light;
        public Color32 Highlight => highlight;
        public Color32 Navy => navy;
        public Color32 TitleBlue => titleBlue;
        public Color32 Desktop => desktop;
        public Color32 Tooltip => tooltip;
        public Color32 InactiveTitleLeft => inactiveTitleLeft;
        public Color32 InactiveTitleRight => inactiveTitleRight;
        public Color32 InactiveTitleText => inactiveTitleText;
        public Color32 Text => text;
        public Color32 DisabledText => disabledText;
        public Color32 DisabledTextShadow => disabledTextShadow;
        public Color32 SelectionBackground => selectionBackground;
        public Color32 SelectionText => selectionText;
        public Color32 TextFieldSelection => textFieldSelection;
        public Color32 ZoomOutline => zoomOutline;
        public Color32 HotPink => hotPink;
        public Color32 Magenta => magenta;
        public Color32 Cyan => cyan;
        public Color32 Orange => orange;
        public Color32 DeepPurple => deepPurple;
        public Color32 NightNavy => nightNavy;
        public Color32 TerminalGreen => terminalGreen;
    }
}
