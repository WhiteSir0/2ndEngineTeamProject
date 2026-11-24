using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Tutorial
{
    public sealed class GuideWindow
    {
        private const int Top = 40;
        private const int Padding = 8;
        private const int KeyHeight = 16;
        private const int KeyGap = 3;
        private const int MinKeyWidth = 16;
        private const int KeyPadding = 5;
        private const float SlideInSeconds = 0.9f;
        private const float SlideOutSeconds = 0.5f;
        private const float DoneHoldSeconds = 0.45f;
        private static readonly Color Background = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color Border = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        private static readonly Color DoneColor = new Color32(0x7C, 0xFF, 0x6B, 0xFF);

        private readonly PixelUi ui;
        private readonly RectTransform root;
        private readonly PixelLabel text;
        private readonly Vector2Int size;
        private PixelTweenHandle motion;

        public GuideWindow(PixelUi ui, string message, IReadOnlyList<string> keys)
        {
            this.ui = ui;
            PixelLabelStyle style = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Regular, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle);
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, message);
            PixelLabelStyle keyStyle = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, ui.Theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            int keysWidth = KeysWidth(keys, keyStyle);
            int width = Mathf.Max(textWidth, keysWidth) + Padding * 2;
            int height = Padding * 2 + 16 + (keys.Count > 0 ? KeyHeight + 6 : 0);
            size = new Vector2Int(width + width % 2, height);
            root = PixelNode.Create("Guide", ui.Layer(PixelLayer.Taskbar));
            PixelNode.Place(root, ui.Screen.VirtualSize.x, Top, size.x, size.y);
            PixelBuilder builder = ui.Build(root);
            builder.Fill(new RectInt(0, 0, size.x, size.y), Border);
            builder.Fill(new RectInt(1, 1, size.x - 2, size.y - 2), Background);
            int keyLeft = (size.x - keysWidth) / 2;
            int keyTop = Padding;
            for (int i = 0; i < keys.Count; i++)
            {
                int keyWidth = KeyWidth(keys[i], keyStyle);
                builder.Panel(new RectInt(keyLeft, keyTop, keyWidth, KeyHeight), PixelPanel.Raised);
                builder.Label(new RectInt(keyLeft, keyTop, keyWidth, KeyHeight), keys[i], keyStyle, false);
                keyLeft += keyWidth + KeyGap;
            }

            int textTop = keys.Count > 0 ? Padding + KeyHeight + 6 : Padding;
            text = builder.Label(new RectInt(Padding, textTop, size.x - Padding * 2, 16), message, style.With(PixelTextAlign.Center, PixelTextVertical.Middle), false);
        }

        public void SlideIn()
        {
            int targetX = (ui.Screen.VirtualSize.x - size.x) / 2;
            ui.Sound.Play(UiSound.WindowOpen);
            motion = ui.Tweens.Move(root, new Vector2Int(ui.Screen.VirtualSize.x, Top), new Vector2Int(targetX, Top), new PixelTweenSettings(SlideInSeconds, PixelEase.OutCubic).WithSteps(14));
        }

        public void Complete(Action finished)
        {
            motion.Finish();
            text.SetColor(DoneColor);
            ui.Sound.Play(UiSound.Select);
            Vector2Int from = new Vector2Int(Mathf.RoundToInt(root.anchoredPosition.x), Top);
            ui.Tweens.Delay(DoneHoldSeconds, () =>
            {
                motion = ui.Tweens.Move(root, from, new Vector2Int(-size.x - 2, Top), new PixelTweenSettings(SlideOutSeconds, PixelEase.InCubic).WithSteps(10), () =>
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
