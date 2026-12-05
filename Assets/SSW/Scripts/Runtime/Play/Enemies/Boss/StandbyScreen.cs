using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class StandbyScreen : IPlayActor
    {
        private const int InnerRadius = 42;
        private const int OuterRadius = 58;
        private const int HoleSize = OuterRadius * 2;
        private const int BayerSize = 4;
        private const float BayerLevels = BayerSize * BayerSize;
        private const float DimSeconds = 0.8f;
        private const float WakeSeconds = 0.6f;
        private const int FadeSteps = 4;
        private const int LedSize = 2;
        private const float LedPeriod = 1.1f;
        private const float LedOnSeconds = 0.75f;
        private const float NoteSeconds = 0.32f;
        private static readonly Color32 Night = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color32 Clear = new Color32(0x00, 0x00, 0x00, 0x00);
        private static readonly Color LedColor = new Color32(0xB0, 0x78, 0x00, 0xFF);
        private static readonly Color NoteColor = new Color32(0x90, 0x90, 0x90, 0xFF);
        private static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        private readonly Playfield field;
        private readonly BossBanner banner;
        private readonly Texture2D texture;
        private readonly Sprite sprite;
        private readonly RectTransform root;
        private readonly CanvasGroup group;
        private readonly RectTransform hole;
        private readonly RectTransform north;
        private readonly RectTransform south;
        private readonly RectTransform west;
        private readonly RectTransform east;
        private readonly RectTransform led;
        private readonly ActorView note;
        private Vector2Int placedCenter = new Vector2Int(int.MinValue, int.MinValue);
        private Vector2Int placedSize;
        private Vector2Int placedLed = new Vector2Int(int.MinValue, int.MinValue);
        private float level;
        private float time;
        private float noteTime = NoteSeconds;
        private int shownStep = -1;
        private bool shownLed = true;
        private bool waking;

        public StandbyScreen(Playfield field, BossBanner banner)
        {
            this.field = field;
            this.banner = banner;
            texture = CreateHoleTexture();
            sprite = Sprite.Create(texture, new Rect(0f, 0f, HoleSize, HoleSize), Vector2.zero, PixelScreen.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = "StandbyHole";
            root = PixelNode.Create("StandbyScreen", field.ActorRoot.parent);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            root.SetAsLastSibling();
            group = root.gameObject.AddComponent<CanvasGroup>();
            hole = PixelNode.CreateImage("Hole", root, new RectInt(0, 0, HoleSize, HoleSize), sprite, Color.white).rectTransform;
            north = Shade("North");
            south = Shade("South");
            west = Shade("West");
            east = Shade("East");
            led = PixelNode.CreateImage("Led", root, new RectInt(0, 0, LedSize, LedSize), null, LedColor).rectTransform;
            note = ActorView.Centered(root, "Note");
            note.SetColor(NoteColor);
            banner.RaiseAbove(root);
            Fade(0);
            Follow();
        }

        public bool IsFinished { get; private set; }

        public void Mark(Vector2 boss)
        {
            Vector2Int point = new Vector2Int(Mathf.RoundToInt(boss.x) - LedSize / 2, Mathf.RoundToInt(boss.y) - LedSize / 2);
            if (point == placedLed)
            {
                return;
            }

            placedLed = point;
            PixelNode.Move(led, point);
        }

        public void Flash(Vector2 mouth)
        {
            noteTime = 0f;
            note.Place(mouth);
        }

        public void Release()
        {
            waking = true;
        }

        public void Tick(float deltaTime)
        {
            time += deltaTime;
            noteTime += deltaTime;
            level = Mathf.Clamp01(level + deltaTime / (waking ? -WakeSeconds : DimSeconds));
            Fade(Mathf.FloorToInt(level * FadeSteps));
            if (waking && level <= 0f)
            {
                IsFinished = true;
                return;
            }

            Follow();
            Blink();
        }

        public void Dispose()
        {
            banner.Lower();
            Object.Destroy(root.gameObject);
            Object.Destroy(sprite);
            Object.Destroy(texture);
        }

        private static Texture2D CreateHoleTexture()
        {
            Color32[] pixels = new Color32[HoleSize * HoleSize];
            float band = OuterRadius - InnerRadius;
            for (int y = 0; y < HoleSize; y++)
            {
                for (int x = 0; x < HoleSize; x++)
                {
                    float dx = x + 0.5f - OuterRadius;
                    float dy = y + 0.5f - OuterRadius;
                    float depth = (Mathf.Sqrt(dx * dx + dy * dy) - InnerRadius) / band;
                    float threshold = (Bayer[y % BayerSize * BayerSize + x % BayerSize] + 0.5f) / BayerLevels;
                    pixels[y * HoleSize + x] = depth > threshold ? Night : Clear;
                }
            }

            Texture2D hole = new Texture2D(HoleSize, HoleSize, TextureFormat.RGBA32, false)
            {
                name = "StandbyHole",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            hole.SetPixels32(pixels);
            hole.Apply(false, true);
            return hole;
        }

        private RectTransform Shade(string name)
        {
            return PixelNode.CreateImage(name, root, new RectInt(0, 0, 0, 0), null, Night).rectTransform;
        }

        private void Fade(int step)
        {
            if (step == shownStep)
            {
                return;
            }

            shownStep = step;
            group.alpha = step / (float)FadeSteps;
        }

        private void Follow()
        {
            Vector2 player = field.Player.Body.Center;
            Rect area = field.World.Area;
            Vector2Int center = new Vector2Int(Mathf.RoundToInt(player.x), Mathf.RoundToInt(player.y));
            Vector2Int size = new Vector2Int(Mathf.RoundToInt(area.width), Mathf.RoundToInt(area.height));
            if (center == placedCenter && size == placedSize)
            {
                return;
            }

            placedCenter = center;
            placedSize = size;
            int left = center.x - OuterRadius;
            int top = center.y - OuterRadius;
            int right = left + HoleSize;
            int bottom = top + HoleSize;
            PixelNode.Place(hole, left, top, HoleSize, HoleSize);
            PixelNode.Place(north, 0, 0, size.x, Mathf.Max(0, top));
            PixelNode.Place(south, 0, bottom, size.x, Mathf.Max(0, size.y - bottom));
            PixelNode.Place(west, 0, top, Mathf.Max(0, left), HoleSize);
            PixelNode.Place(east, right, top, Mathf.Max(0, size.x - right), HoleSize);
        }

        private void Blink()
        {
            bool lit = Mathf.Repeat(time, LedPeriod) < LedOnSeconds;
            if (lit != shownLed)
            {
                shownLed = lit;
                led.gameObject.SetActive(lit);
            }

            note.Show(noteTime < NoteSeconds ? FrameClock.AtProgress(field.Sprites.FxNote, noteTime / NoteSeconds) : null);
        }
    }
}
