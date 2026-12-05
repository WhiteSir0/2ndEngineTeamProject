using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Tutorial
{
    public sealed class GuideWindow
    {
        private const int Top = 40;
        private const int PaddingX = 9;
        private const int PaddingY = 7;
        private const int IconGap = 6;
        private const int HelpIconSize = 16;
        private const int CheckSize = 13;
        private const int CloseSize = 9;
        private const int CloseInset = 5;
        private const int CloseGap = 6;
        private const int KeyHeight = 16;
        private const int KeyGap = 3;
        private const int KeyRowGap = 5;
        private const int MinKeyWidth = 16;
        private const int KeyPadding = 5;
        private const int TextHeight = 16;
        private const int ShadowSize = 2;
        private const int ShadowCorner = 5;
        private const float SlideInSeconds = 0.9f;
        private const float SlideOutSeconds = 0.5f;
        private const float DoneHoldSeconds = 0.45f;
        private static readonly Color DoneColor = new Color32(0x00, 0x60, 0x00, 0xFF);

        private readonly PixelUi ui;
        private readonly RectTransform root;
        private readonly PixelLabel text;
        private readonly Image statusIcon;
        private readonly bool hasKeys;
        private readonly Vector2Int size;
        private PixelTweenHandle motion;

        public GuideWindow(PixelUi ui, string message, IReadOnlyList<string> keys)
        {
            this.ui = ui;
            hasKeys = keys.Count > 0;
            PixelTheme theme = ui.Theme;
            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Regular, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, message);
            PixelLabelStyle keyStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            int keysWidth = KeysWidth(keys, keyStyle);
            int iconWidth = hasKeys ? CheckSize : HelpIconSize;
            int contentWidth = Mathf.Max(textWidth, keysWidth);
            int width = PaddingX + iconWidth + IconGap + contentWidth + CloseGap + CloseSize + CloseInset;
            int height = PaddingY * 2 + TextHeight + (hasKeys ? KeyHeight + KeyRowGap : 0);
            size = new Vector2Int(width + width % 2, height);
            root = PixelNode.Create("Guide", ui.Layer(PixelLayer.Taskbar));
            PixelNode.Place(root, ui.Screen.VirtualSize.x, Top, size.x, size.y);

            RectTransform shadowBottom = PixelNode.Create("ShadowBottom", root);
            PixelNode.Place(shadowBottom, ShadowCorner, size.y, size.x - ShadowCorner - 3, ShadowSize);
            PixelNode.AddTiledImage(shadowBottom, theme.Ui.Dither50, Color.white);
            RectTransform shadowRight = PixelNode.Create("ShadowRight", root);
            PixelNode.Place(shadowRight, size.x, ShadowCorner, ShadowSize, size.y - ShadowCorner - 3);
            PixelNode.AddTiledImage(shadowRight, theme.Ui.Dither50, Color.white);

            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, size.x, size.y), theme.Ui.BalloonFrame, Color.white);
            frame.type = Image.Type.Sliced;

            Image close = PixelNode.CreateImage("Close", root, new RectInt(size.x - CloseInset - CloseSize, CloseInset, CloseSize, CloseSize), theme.Ui.BalloonClose, Color.white);
            close.type = Image.Type.Simple;

            int contentLeft = PaddingX + iconWidth + IconGap;
            int textTop = hasKeys ? PaddingY + KeyHeight + KeyRowGap : PaddingY;
            if (hasKeys)
            {
                int checkTop = textTop + (TextHeight - CheckSize) / 2;
                statusIcon = PixelNode.CreateImage("Check", root, new RectInt(PaddingX, checkTop, CheckSize, CheckSize), theme.Ui.Checkbox, Color.white);
                statusIcon.type = Image.Type.Simple;
                PixelBuilder builder = ui.Build(root);
                int keyLeft = contentLeft;
                int keyTop = PaddingY;
                for (int i = 0; i < keys.Count; i++)
                {
                    int keyWidth = KeyWidth(keys[i], keyStyle);
                    builder.Panel(new RectInt(keyLeft, keyTop, keyWidth, KeyHeight), PixelPanel.Raised);
                    builder.Label(new RectInt(keyLeft, keyTop, keyWidth, KeyHeight), keys[i], keyStyle, false);
                    keyLeft += keyWidth + KeyGap;
                }
            }
            else
            {
                int iconTop = textTop + (TextHeight - HelpIconSize) / 2;
                statusIcon = PixelNode.CreateImage("Icon", root, new RectInt(PaddingX, iconTop, HelpIconSize, HelpIconSize), theme.Icon(PixelIcons.Help, PixelIconSize.Small), Color.white);
                statusIcon.type = Image.Type.Simple;
            }

            text = PixelLabel.Create(root, new RectInt(contentLeft, textTop, contentWidth, TextHeight), style, message, false);
        }

        public void SlideIn(int rightInset = 0)
        {
            int screenWidth = ui.Screen.VirtualSize.x;
            int targetX = Mathf.Max(0, Mathf.Min((screenWidth - size.x) / 2, screenWidth - rightInset - size.x));
            ui.Sound.Play(UiSound.WindowOpen);
            motion = ui.Tweens.Move(root, new Vector2Int(ui.Screen.VirtualSize.x, Top), new Vector2Int(targetX, Top), new PixelTweenSettings(SlideInSeconds, PixelEase.OutCubic).WithSteps(14));
        }

        public void Complete(Action finished)
        {
            motion.Finish();
            text.SetColor(DoneColor);
            if (hasKeys)
            {
                statusIcon.sprite = ui.Theme.Ui.CheckboxChecked;
            }

            ui.Sound.Play(UiSound.Select);
            Vector2Int from = new Vector2Int(Mathf.RoundToInt(root.anchoredPosition.x), Top);
            ui.Tweens.Delay(DoneHoldSeconds, () =>
            {
                motion = ui.Tweens.Move(root, from, new Vector2Int(-size.x - ShadowSize - 2, Top), new PixelTweenSettings(SlideOutSeconds, PixelEase.InCubic).WithSteps(10), () =>
                {
                    Destroy();
                    finished?.Invoke();
                });
            }, root);
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private static int KeysWidth(IReadOnlyList<string> keys, PixelLabelStyle style)
        {
            int width = 0;
            for (int i = 0; i < keys.Count; i++)
            {
                width += KeyWidth(keys[i], style) + (i > 0 ? KeyGap : 0);
            }

            return width;
        }

        private static int KeyWidth(string key, PixelLabelStyle style)
        {
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, key);
            int width = Mathf.Max(MinKeyWidth, textWidth + KeyPadding * 2);
            return width + width % 2;
        }
    }
}
