using System.Collections;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Tutorial
{
    public sealed class ClearSequence
    {
        private const float GlitchSeconds = 1.4f;
        private const int ToastWidth = 196;
        private const int ToastHeight = 42;

        private readonly PixelUi ui;

        public ClearSequence(PixelUi ui)
        {
            this.ui = ui;
        }

        public IEnumerator PlayGlitch()
        {
            AnalogGlitch glitch = null;
            yield return AnalogGlitch.Freeze(ui, created => glitch = created);
            ui.Sound.Play(UiSound.Static);
            float elapsed = 0f;
            while (elapsed < GlitchSeconds)
            {
                float delta = Time.unscaledDeltaTime;
                elapsed += delta;
                glitch.Advance(delta, elapsed / GlitchSeconds);
                yield return null;
            }

            glitch.Dispose();
        }

        public void ShowToast()
        {
            ShowToast(TutorialTexts.ToastTitle, TutorialTexts.ToastBody);
        }

        public void ShowToast(string title, string body)
        {
            Vector2Int size = ui.Screen.VirtualSize;
            RectTransform toast = PixelNode.Create("Toast", ui.Layer(PixelLayer.Popups));
            PixelNode.Place(toast, size.x, 52, ToastWidth, ToastHeight);
            PixelBuilder builder = ui.Build(toast);
            builder.Panel(new RectInt(0, 0, ToastWidth, ToastHeight), PixelPanel.Window);
            builder.Fill(new RectInt(3, 3, 3, ToastHeight - 6), ui.Theme.Palette.Navy);
            builder.Image(new RectInt(10, 5, 32, 32), ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Large));
            builder.Label(new RectInt(48, 6, ToastWidth - 52, 16), title, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(48, 22, ToastWidth - 52, 14), body, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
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

        public void HighlightCloseButton(OsWindow window)
        {
            RectTransform frame = PixelNode.Create("CloseHighlight", ui.Layer(PixelLayer.Overlay));
            Image[] edges = new Image[4];
            for (int i = 0; i < edges.Length; i++)
            {
                edges[i] = PixelNode.CreateImage("Edge", frame, new RectInt(0, 0, 1, 1), null, Color.black);
            }

            Color32 dark = ui.Theme.Palette.Black;
            Color32 light = ui.Theme.Palette.Highlight;
            int shownPulse = -1;
            ui.Tweens.Play(new PixelTweenSettings(0.6f).WithLoop(PixelTweenLoop.Restart), t =>
            {
                RectInt bounds = window.Bounds;
                int x = bounds.xMax - OsWindowMetrics.TitleInset - OsWindowMetrics.TitleButtonRight - OsWindowMetrics.TitleButtonWidth - 2;
                int y = bounds.y + OsWindowMetrics.TitleInset + OsWindowMetrics.TitleButtonTop - 2;
                int w = OsWindowMetrics.TitleButtonWidth + 4;
                int h = OsWindowMetrics.TitleButtonHeight + 4;
                int pulse = t < 0.5f ? 0 : 1;
                if (pulse != shownPulse)
                {
                    shownPulse = pulse;
                    foreach (Image edge in edges)
                    {
                        edge.color = pulse == 0 ? dark : light;
                    }
                }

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
