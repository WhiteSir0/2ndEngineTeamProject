using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Tutorial
{
    public sealed class ClearSequence
    {
        private const float SlowSeconds = 1.3f;
        private const float MinTimeScale = 0.08f;
        private const float GlitchStep = 0.06f;
        private const int GlitchBars = 7;
        private const int ToastWidth = 196;
        private const int ToastHeight = 42;
        private static readonly Color[] BarColors =
        {
            new Color32(0xFF, 0x4F, 0xA3, 0x99),
            new Color32(0x4F, 0xD8, 0xFF, 0x99),
            new Color32(0xFF, 0xFF, 0xFF, 0x66)
        };
        private static readonly Color HighlightColor = new Color32(0xFF, 0x4F, 0xA3, 0xFF);

        private readonly PixelUi ui;
        private readonly System.Random random = new System.Random(98);

        public ClearSequence(PixelUi ui)
        {
            this.ui = ui;
        }

        public IEnumerator PlayGlitch()
        {
            RectTransform overlay = PixelNode.Create("Glitch", ui.Layer(PixelLayer.Overlay));
            PixelNode.Stretch(overlay, 0, 0, 0, 0);
            Image noise = PixelNode.AddTiledImage(overlay, ui.Theme.Brand.Noise[0], new Color(1f, 1f, 1f, 0.16f));
            List<RectTransform> bars = new List<RectTransform>(GlitchBars);
            for (int i = 0; i < GlitchBars; i++)
            {
                Image bar = PixelNode.CreateImage("Bar", overlay, new RectInt(0, 0, 1, 1), null, BarColors[i % BarColors.Length]);
                bars.Add(bar.rectTransform);
            }

            ui.Sound.Play(UiSound.Spawn);
            float elapsed = 0f;
            float stepTimer = 0f;
            Vector2Int size = ui.Screen.VirtualSize;
            while (elapsed < SlowSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                stepTimer -= Time.unscaledDeltaTime;
                Time.timeScale = Mathf.Lerp(1f, MinTimeScale, elapsed / SlowSeconds);
                if (stepTimer <= 0f)
                {
                    stepTimer = GlitchStep;
                    noise.sprite = ui.Theme.Brand.Noise[random.Next(ui.Theme.Brand.Noise.Count)];
                    foreach (RectTransform bar in bars)
                    {
                        int height = 1 + random.Next(4);
                        int width = 40 + random.Next(size.x - 40);
                        PixelNode.Place(bar, random.Next(size.x - width + 1), random.Next(size.y), width, height);
                    }
                }

                yield return null;
            }

            Time.timeScale = 1f;
            Object.Destroy(overlay.gameObject);
        }

        public void ShowToast()
        {
            Vector2Int size = ui.Screen.VirtualSize;
            RectTransform toast = PixelNode.Create("Toast", ui.Layer(PixelLayer.Popups));
            PixelNode.Place(toast, size.x, 52, ToastWidth, ToastHeight);
            PixelBuilder builder = ui.Build(toast);
            builder.Panel(new RectInt(0, 0, ToastWidth, ToastHeight), PixelPanel.Window);
            builder.Fill(new RectInt(3, 3, 3, ToastHeight - 6), HighlightColor);
            builder.Image(new RectInt(10, 5, 32, 32), ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Large));
            builder.Label(new RectInt(48, 6, ToastWidth - 52, 16), TutorialTexts.ToastTitle, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(48, 22, ToastWidth - 52, 14), TutorialTexts.ToastBody, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            ui.Tweens.Move(toast, new Vector2Int(size.x, 52), new Vector2Int(size.x - ToastWidth - 6, 52), new PixelTweenSettings(0.45f, PixelEase.OutBack).WithSteps(9));
            ui.Sound.Play(UiSound.Victory);
        }

        public OsWindow OpenExitWindow(System.Action proceed)
        {
            Vector2Int client = new Vector2Int(250, 82);
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = TutorialTexts.ClearWindowTitle,
                Icon = ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Small),
                ClientSize = client,
                Buttons = TitleBarButtons.Close,
                OpenSound = UiSound.Notify
            };
            OsWindow window = ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Icon(8, 6, PixelIcons.Network);
                builder.Label(new RectInt(48, 6, client.x - 52, 48), TutorialTexts.ClearWindowBody, PixelFontStyle.Regular);
                PixelButton go = builder.Button(new RectInt(client.x - 84, client.y - 26, 80, 22), TutorialTexts.ClearWindowButton, opened.Close);
                opened.DefaultButton = go;
                builder.Focus(go);
            });
            HighlightCloseButton(window);
            window.Closed += _ => proceed();
            return window;
        }

        private void HighlightCloseButton(OsWindow window)
        {
            RectTransform frame = PixelNode.Create("CloseHighlight", ui.Layer(PixelLayer.Overlay));
            Image[] edges = new Image[4];
            for (int i = 0; i < edges.Length; i++)
            {
                edges[i] = PixelNode.CreateImage("Edge", frame, new RectInt(0, 0, 1, 1), null, HighlightColor);
            }

            ui.Tweens.Play(new PixelTweenSettings(0.6f).WithLoop(PixelTweenLoop.Restart), t =>
            {
                RectInt bounds = window.Bounds;
                int x = bounds.xMax - OsWindowMetrics.TitleInset - OsWindowMetrics.TitleButtonRight - OsWindowMetrics.TitleButtonWidth - 2;
                int y = bounds.y + OsWindowMetrics.TitleInset + OsWindowMetrics.TitleButtonTop - 2;
                int w = OsWindowMetrics.TitleButtonWidth + 4;
                int h = OsWindowMetrics.TitleButtonHeight + 4;
                int pulse = t < 0.5f ? 0 : 1;
                PixelNode.Place(frame, x - pulse, y - pulse, w + pulse * 2, h + pulse * 2);
                PixelNode.Place(edges[0].rectTransform, 0, 0, w + pulse * 2, 2);
                PixelNode.Place(edges[1].rectTransform, 0, h + pulse * 2 - 2, w + pulse * 2, 2);
                PixelNode.Place(edges[2].rectTransform, 0, 0, 2, h + pulse * 2);
                PixelNode.Place(edges[3].rectTransform, w + pulse * 2 - 2, 0, 2, h + pulse * 2);
            }, null, window);
            window.Closed += _ => Object.Destroy(frame.gameObject);
        }
    }
}
