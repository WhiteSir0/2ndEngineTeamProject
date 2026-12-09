using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class BroadcastShutdown
    {
        public const float ClosedAt = 2.3f;
        private const float GlitchAt = 0.45f;
        private const float CollapseAt = 1.55f;
        private const float CloseAt = 1.95f;
        private const float SquashShare = 0.55f;
        private const int CollapseSteps = 8;
        private const int LineThickness = 2;
        private const int ThinSignal = 6;
        private const int OutlineCount = 4;
        private const float OutlineLag = 0.12f;
        private const int OutlineSteps = 12;

        private readonly Playfield field;
        private readonly RectTransform window;
        private readonly Image portrait;
        private readonly Sprite still;
        private readonly Vector2Int size;
        private readonly RectTransform signal;
        private readonly Image line;
        private readonly RectTransform outlineRoot;
        private readonly Image[] outlines = new Image[OutlineCount];
        private AnalogGlitch glitch;
        private float last = -1f;

        public BroadcastShutdown(Playfield field, RectTransform window, RectTransform screen, Image portrait, Sprite still)
        {
            this.field = field;
            this.window = window;
            this.portrait = portrait;
            this.still = still;
            size = PixelNode.NativeSize(still);
            PixelKit kit = field.Ui.Kit;
            signal = PixelNode.Create("Signal", screen);
            PixelNode.Place(signal, 0, 0, size.x, size.y);
            line = PixelNode.CreateImage("ScanLine", screen, new RectInt(0, 0, size.x, LineThickness), kit.Sprites.White, Color.white);
            line.type = Image.Type.Simple;
            line.gameObject.SetActive(false);
            outlineRoot = PixelNode.Create("CloseZoom", window.parent);
            PixelNode.Stretch(outlineRoot, 0, 0, 0, 0);
            for (int i = 0; i < OutlineCount; i++)
            {
                Image outline = PixelNode.AddImage(PixelNode.Create("Outline", outlineRoot), kit.Sprites.White, kit.Palette.ZoomOutline);
                outline.type = Image.Type.Sliced;
                outline.fillCenter = false;
                outline.enabled = false;
                outlines[i] = outline;
            }
        }

        public void Tick(float elapsed, float deltaTime, RectInt bounds, RectInt closeButton)
        {
            if (Crossed(GlitchAt, elapsed))
            {
                StartGlitch();
            }

            if (Crossed(CollapseAt, elapsed))
            {
                field.Play(UiSound.CrtOff);
            }

            if (Crossed(CloseAt, elapsed))
            {
                window.gameObject.SetActive(false);
                field.Play(UiSound.WindowClose);
            }

            last = elapsed;
            if (elapsed >= CloseAt)
            {
                Zoom(bounds, closeButton, (elapsed - CloseAt) / (ClosedAt - CloseAt));
                return;
            }

            if (glitch == null)
            {
                return;
            }

            glitch.Advance(deltaTime, (elapsed - GlitchAt) / (CollapseAt - GlitchAt));
            if (elapsed >= CollapseAt)
            {
                Collapse((elapsed - CollapseAt) / (CloseAt - CollapseAt));
            }
        }

        public void Destroy()
        {
            glitch?.Dispose();
            Object.Destroy(outlineRoot.gameObject);
        }

        private bool Crossed(float mark, float elapsed)
        {
            return last < mark && elapsed >= mark;
        }

        private void StartGlitch()
        {
            Texture sheet = still.texture;
            Rect area = still.textureRect;
            RenderTexture copy = new RenderTexture(size.x, size.y, 0);
            Graphics.Blit(sheet, copy, new Vector2(area.width / sheet.width, area.height / sheet.height), new Vector2(area.x / sheet.width, area.y / sheet.height));
            portrait.enabled = false;
            glitch = AnalogGlitch.Cover(field.Ui, signal, copy);
            field.Play(UiSound.Static);
        }

        private void Collapse(float progress)
        {
            float stepped = Mathf.Floor(Mathf.Clamp01(progress) * CollapseSteps) / CollapseSteps;
            int height = LineThickness;
            int width = size.x;
            if (stepped < SquashShare)
            {
                height = Mathf.RoundToInt(Mathf.Lerp(size.y, LineThickness, stepped / SquashShare));
            }
            else
            {
                width = Mathf.RoundToInt(Mathf.Lerp(size.x, LineThickness, (stepped - SquashShare) / (1f - SquashShare)));
            }

            RectInt box = new RectInt((size.x - width) / 2, (size.y - height) / 2, width, height);
            bool thin = height <= ThinSignal;
            signal.gameObject.SetActive(!thin);
            line.gameObject.SetActive(thin);
            PixelNode.Place(thin ? line.rectTransform : signal, box);
        }

        private void Zoom(RectInt from, RectInt to, float progress)
        {
            float stepped = Mathf.Floor(Mathf.Clamp01(progress) * OutlineSteps) / OutlineSteps;
            float lead = stepped * (1f + OutlineLag * (OutlineCount - 1));
            for (int i = 0; i < OutlineCount; i++)
            {
                float local = lead - OutlineLag * i;
                bool visible = local > 0f && local < 1f;
                Image outline = outlines[i];
                outline.enabled = visible;
                if (visible)
                {
                    PixelNode.Place(outline.rectTransform, PixelRectMath.Lerp(from, to, local));
                }
            }
        }
    }
}
