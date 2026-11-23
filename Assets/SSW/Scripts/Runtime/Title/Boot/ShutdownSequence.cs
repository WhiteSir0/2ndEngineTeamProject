using System;
using System.Collections;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Title.Boot
{
    public sealed class ShutdownSequence : IDisposable
    {
        private const string Caption = "UIOS를 종료하는 중입니다...";
        private const string Headline = "이제 전원을 꺼도 괜찮습니다.";
        private const string Farewell = "바이러스가 잠들었습니다. 다음에 또 만나요!";
        private const int CaptionDots = 3;
        private static readonly Color CaptionShadow = new Color32(0x0B, 0x0B, 0x1E, 0xFF);
        private static readonly Color FarewellColor = new Color32(0xB8, 0xC0, 0xE5, 0xFF);

        private readonly PixelUi ui;
        private readonly SynthUiSoundPlayer sound;
        private RectTransform surface;
        private BootSkipInput skip;
        private SplashBackdrop backdrop;
        private CrtBeam beam;
        private PixelCursorRequest busy;

        public ShutdownSequence(PixelUi ui, SynthUiSoundPlayer sound, MonoBehaviour host)
        {
            this.ui = ui;
            this.sound = sound;
        }

        public IEnumerator Run()
        {
            sound.Prewarm(UiSound.Shutdown);
            sound.Prewarm(UiSound.CrtOff);
            skip = new BootSkipInput(ui.Keys, ui.Layer(PixelLayer.Overlay));
            busy = ui.Cursor.Push(PixelCursorShape.Busy);
            yield return ui.Transition.FadeOutRoutine(0.35f, Color.black);

            surface = PixelNode.Create("Shutdown", ui.Layer(PixelLayer.Overlay));
            PixelNode.Stretch(surface, 0, 0, 0, 0);
            PixelNode.CreateStretchedImage("Black", surface, null, Color.black);
            backdrop = new SplashBackdrop(ui, surface);
            BuildShuttingDown(backdrop.Stage);
            sound.Play(UiSound.Shutdown);
            yield return ui.Transition.FadeInRoutine(0.35f);
            yield return skip.Skippable(BootWait.Seconds(2.2f));

            ui.Transition.Cover(Color.black);
            backdrop.Dispose();
            backdrop = null;
            busy.Release();
            BootCursor.Hide(ui);

            SplashBackdrop card = new SplashBackdrop(ui, surface, ui.Theme.Brand.ShutdownSafe);
            backdrop = card;
            PixelLabel headline = CenteredLabel(card.Stage, 240, Headline, ui.Theme.Palette.Orange, PixelFontStyle.Bold);
            PixelLabel farewell = CenteredLabel(card.Stage, 264, Farewell, FarewellColor, PixelFontStyle.Small);
            farewell.Text.maxVisibleCharacters = 0;
            yield return BootWait.Seconds(0.35f);
            ui.Transition.Clear();
            yield return skip.Skippable(Present(farewell));

            headline.gameObject.SetActive(false);
            farewell.gameObject.SetActive(false);
            beam = new CrtBeam(ui, surface);
            yield return beam.PowerOff(sound, card.Picture, card.PictureHome);
            ui.Transition.Cover(Color.black);
            beam.Dispose();
            beam = null;
            skip.Dispose();
            skip = null;
        }

        public void Dispose()
        {
            busy.Release();
            beam?.Dispose();
            beam = null;
            backdrop?.Dispose();
            backdrop = null;
            skip?.Dispose();
            skip = null;
            if (surface != null)
            {
                Object.Destroy(surface.gameObject);
            }

            surface = null;
            BootCursor.Show(ui);
        }

        private void BuildShuttingDown(RectTransform stage)
        {
            Vector2Int logo = SplashScreen.LogoTopLeft;
            PixelNode.CreateImage("Logo", stage, new RectInt(logo.x, logo.y, 164, 48), ui.Theme.Brand.LogoLarge, Color.white);
            PixelLabel shadow = CenteredLabel(stage, 167, Caption, CaptionShadow, PixelFontStyle.Regular);
            PixelLabel caption = CenteredLabel(stage, 166, Caption, ui.Theme.Palette.Highlight, PixelFontStyle.Regular);
            PixelNode.Move(shadow.Box, new Vector2Int(1, 167));
            int baseLength = Caption.Length - CaptionDots;
            ui.Tweens.Pixels(0, CaptionDots + 1, new PixelTweenSettings(1.2f).WithLoop(PixelTweenLoop.Restart), dots =>
            {
                int visible = baseLength + Mathf.Min(dots, CaptionDots);
                caption.Text.maxVisibleCharacters = visible;
                shadow.Text.maxVisibleCharacters = visible;
            }, null, caption);

            Image track = PixelNode.CreateImage("Track", stage, new RectInt(269, 190, 102, 6), null, new Color32(0x45, 0x45, 0x7A, 0xFF));
            PixelNode.CreateImage("TrackInner", track.rectTransform, new RectInt(1, 1, 100, 4), null, CaptionShadow);
            RectTransform runnerRect = PixelNode.Create("Runner", track.rectTransform);
            RawImage runner = runnerRect.gameObject.AddComponent<RawImage>();
            runner.texture = ui.Theme.Brand.SplashBar.texture;
            runner.uvRect = new Rect(0.25f, 0f, 0.5f, 1f);
            runner.raycastTarget = false;
            PixelNode.Place(runnerRect, 1, 1, 32, 4);
            PixelTweenSettings sweep = new PixelTweenSettings(0.9f, PixelEase.InOutSine).WithSteps(17).WithLoop(PixelTweenLoop.PingPong);
            ui.Tweens.Move(runnerRect, new Vector2Int(1, 1), new Vector2Int(69, 1), sweep);
        }

        private IEnumerator Present(PixelLabel farewell)
        {
            yield return BootWait.Seconds(0.5f);
            for (int i = 1; i <= Farewell.Length; i++)
            {
                farewell.Text.maxVisibleCharacters = i;
                yield return BootWait.Seconds(0.04f);
            }

            yield return BootWait.Seconds(1.8f);
        }

        private PixelLabel CenteredLabel(RectTransform stage, int y, string text, Color color, PixelFontStyle font)
        {
            PixelLabelStyle style = ui.Kit.Text(color, font, PixelTextAlign.Center);
            return PixelLabel.Create(stage, new RectInt(0, y, SplashScreen.StageWidth, 16), style, text, false);
        }
    }

    internal sealed class SplashBackdrop : IDisposable
    {
        private static readonly Color SkyEdge = new Color32(0x08, 0x08, 0x1C, 0xFF);

        private readonly PixelScreen screen;
        private readonly RectTransform root;
        private readonly RectTransform stage;

        public SplashBackdrop(PixelUi ui, Transform parent, Sprite picture = null)
        {
            screen = ui.Screen;
            bool card = picture != null;
            root = PixelNode.Create("Backdrop", parent);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            PixelNode.CreateStretchedImage("Fill", root, null, card ? Color.black : SkyEdge);
            stage = PixelNode.Create("Stage", root);
            Sprite art = card ? picture : ui.Theme.Brand.SplashBackground;
            PictureHome = new RectInt(0, 0, SplashScreen.StageWidth, SplashScreen.StageHeight);
            if (art != null)
            {
                Picture = PixelNode.CreateImage("Picture", stage, PictureHome, art, Color.white).rectTransform;
            }

            screen.MetricsChanged += Layout;
            Layout(screen.Metrics);
        }

        public RectTransform Stage => stage;
        public RectTransform Picture { get; }
        public RectInt PictureHome { get; }

        public void Dispose()
        {
            screen.MetricsChanged -= Layout;
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void Layout(PixelScreenMetrics metrics)
        {
            Vector2Int size = metrics.VirtualSize;
            PixelNode.Place(stage, (size.x - SplashScreen.StageWidth) / 2, (size.y - SplashScreen.StageHeight) / 2, SplashScreen.StageWidth, SplashScreen.StageHeight);
        }
    }
}
