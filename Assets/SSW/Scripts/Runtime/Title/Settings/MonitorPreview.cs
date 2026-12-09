using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Title.Settings
{
    internal sealed class MonitorPreview
    {
        public const int Width = 104;
        public const int Height = 90;

        private const float ModeBlinkSeconds = 0.22f;
        private const float CrtBlinkSeconds = 0.06f;
        private const float ShakeSeconds = 0.35f;
        private const int ShakeAmplitude = 2;
        private const float ShakeCycles = 3f;

        private static readonly RectInt ScreenArea = new RectInt(9, 8, 86, 62);
        private static readonly RectInt FullArea = new RectInt(0, 0, 86, 62);
        private static readonly RectInt WindowedArea = new RectInt(10, 10, 66, 44);
        private static readonly Color32 CaseLight = new Color32(0xF4, 0xEE, 0xD9, 0xFF);
        private static readonly Color32 CaseFace = new Color32(0xD9, 0xD0, 0xB4, 0xFF);
        private static readonly Color32 CaseShadow = new Color32(0xA9, 0x9F, 0x80, 0xFF);

        private readonly PixelTweenRunner tweens;
        private readonly RectTransform root;
        private readonly Vector2Int origin;
        private readonly MiniDesktop desktop;
        private readonly GameObject windowFrame;
        private readonly GameObject crtLayer;
        private readonly Image blink;
        private readonly Color flashColor;
        private PixelTweenHandle blinkHandle;
        private PixelTweenHandle shakeHandle;

        public MonitorPreview(PixelUi ui, PixelBuilder parent, Vector2Int topLeft)
        {
            tweens = ui.Tweens;
            origin = topLeft;
            PixelPalette palette = ui.Theme.Palette;
            flashColor = palette.Light;
            root = parent.Node(new RectInt(topLeft.x, topLeft.y, Width, Height), "MonitorPreview");
            PixelBuilder body = parent.In(root);
            BuildCase(body, palette);
            RectTransform screen = body.Node(ScreenArea, "Screen");
            PixelBuilder glass = body.In(screen);
            glass.Fill(FullArea, palette.NightNavy);
            windowFrame = BuildWindowFrame(glass, palette);
            desktop = new MiniDesktop(glass, palette);
            crtLayer = BuildCrt(glass, ui.Theme.Brand);
            blink = glass.Fill(FullArea, Color.black);
            blink.enabled = false;
        }

        public void Show(bool fullscreen, bool crtFilter)
        {
            windowFrame.SetActive(!fullscreen);
            desktop.Arrange(fullscreen ? FullArea : WindowedArea);
            crtLayer.SetActive(crtFilter);
        }

        public void SwitchFullscreen(bool fullscreen, bool crtFilter)
        {
            Show(fullscreen, crtFilter);
            Blink(Color.black, ModeBlinkSeconds);
        }

        public void SwitchCrtFilter(bool fullscreen, bool crtFilter)
        {
            Show(fullscreen, crtFilter);
            Blink(flashColor, CrtBlinkSeconds);
        }

        public void Shake()
        {
            shakeHandle.Cancel();
            shakeHandle = tweens.Play(new PixelTweenSettings(ShakeSeconds), ApplyShake, ResetShake, root);
        }

        private void ApplyShake(float t)
        {
            int offset = Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI * 2f * ShakeCycles) * ShakeAmplitude * (1f - t));
            PixelNode.Move(root, new Vector2Int(origin.x + offset, origin.y));
        }

        private void ResetShake()
        {
            PixelNode.Move(root, origin);
        }

        private void Blink(Color color, float seconds)
        {
            blinkHandle.Cancel();
            blink.color = color;
            blink.enabled = true;
            blinkHandle = tweens.Delay(seconds, HideBlink, blink);
        }

        private void HideBlink()
        {
            blink.enabled = false;
        }

        private static void BuildCase(PixelBuilder body, PixelPalette palette)
        {
            body.Fill(new RectInt(0, 0, Width, 80), palette.Black);
            body.Fill(new RectInt(1, 1, Width - 2, 78), CaseFace);
            body.Fill(new RectInt(1, 1, Width - 2, 1), CaseLight);
            body.Fill(new RectInt(1, 1, 1, 78), CaseLight);
            body.Fill(new RectInt(1, 78, Width - 2, 1), CaseShadow);
            body.Fill(new RectInt(Width - 2, 1, 1, 78), CaseShadow);
            body.Fill(new RectInt(ScreenArea.x - 2, ScreenArea.y - 2, ScreenArea.width + 4, 1), CaseShadow);
            body.Fill(new RectInt(ScreenArea.x - 2, ScreenArea.y - 2, 1, ScreenArea.height + 4), CaseShadow);
            body.Fill(new RectInt(ScreenArea.x - 2, ScreenArea.yMax + 1, ScreenArea.width + 4, 1), CaseLight);
            body.Fill(new RectInt(ScreenArea.xMax + 1, ScreenArea.y - 2, 1, ScreenArea.height + 4), CaseLight);
            body.Fill(new RectInt(ScreenArea.x - 1, ScreenArea.y - 1, ScreenArea.width + 2, ScreenArea.height + 2), palette.Black);
            body.Fill(new RectInt(10, 74, 2, 2), palette.HotPink);
            body.Fill(new RectInt(13, 74, 12, 2), CaseShadow);
            body.Fill(new RectInt(78, 74, 4, 2), CaseShadow);
            body.Fill(new RectInt(84, 74, 4, 2), CaseShadow);
            body.Fill(new RectInt(92, 74, 3, 2), palette.TerminalGreen);
            body.Fill(new RectInt(36, 80, 32, 4), palette.Black);
            body.Fill(new RectInt(37, 80, 30, 3), CaseShadow);
            body.Fill(new RectInt(20, 84, 64, 6), palette.Black);
            body.Fill(new RectInt(21, 85, 62, 4), CaseFace);
            body.Fill(new RectInt(21, 85, 62, 1), CaseLight);
            body.Fill(new RectInt(21, 88, 62, 1), CaseShadow);
        }

        private static GameObject BuildWindowFrame(PixelBuilder glass, PixelPalette palette)
        {
            RectTransform node = glass.Node(FullArea, "WindowFrame");
            PixelBuilder frame = glass.In(node);
            RectInt area = WindowedArea;
            frame.Fill(new RectInt(area.x + 1, area.y - 3, area.width + 2, area.height + 5), palette.Black);
            frame.Fill(new RectInt(area.x - 1, area.y - 4, area.width + 2, area.height + 5), palette.Face);
            frame.Fill(new RectInt(area.x, area.y - 3, area.width, 2), palette.Navy);
            frame.Fill(new RectInt(area.xMax - 3, area.y - 3, 2, 2), palette.Face);
            return node.gameObject;
        }

        private static GameObject BuildCrt(PixelBuilder glass, PixelBrandSprites brand)
        {
            RectTransform node = glass.Node(FullArea, "Crt");
            PixelBuilder crt = glass.In(node);
            crt.Tiled(FullArea, brand.CrtScanline, Color.white);
            crt.Image(FullArea, brand.CrtVignette);
            return node.gameObject;
        }
    }
}
