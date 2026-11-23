using System;
using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Title.Boot
{
    internal sealed class SplashScreen : IDisposable
    {
        public const int StageWidth = 640;
        public const int StageHeight = 360;
        public static readonly Vector2Int LogoTopLeft = new Vector2Int(238, 100);

        private const int BarTop = 354;
        private const int BarHeight = 4;
        private const int BarTile = 64;
        private const int BlockSize = 4;
        private const int EmblemSize = 48;
        private const float BlockFlight = 0.75f;
        private const float BlockStagger = 0.55f;
        private const int BarDirection = 1;
        private static readonly Vector2Int WordmarkOffset = new Vector2Int(52, 13);
        private static readonly Color SkyEdge = new Color32(0x08, 0x08, 0x1C, 0xFF);
        private static readonly Color GroundEdge = new Color32(0x07, 0x07, 0x1A, 0xFF);
        private static readonly int[] WordmarkEdges = { 19, 34, 53, 74, 96, 112 };

        private readonly PixelUi ui;
        private readonly SynthUiSoundPlayer sound;
        private readonly BootTiming timing;
        private readonly RectTransform root;
        private readonly RectTransform stage;
        private readonly Image sky;
        private readonly Image ground;
        private readonly RawImage bar;
        private readonly Image emblem;
        private readonly RectTransform wipe;
        private readonly List<LogoBlock> blocks = new List<LogoBlock>();
        private readonly List<Sprite> blockSprites = new List<Sprite>();
        private int barOffset;
        private int stageTop;

        public SplashScreen(PixelUi ui, SynthUiSoundPlayer sound, Transform parent, BootTiming timing)
        {
            this.ui = ui;
            this.sound = sound;
            this.timing = timing;
            PixelBrandSprites brand = ui.Theme.Brand;
            root = PixelNode.Create("Splash", parent);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            sky = PixelNode.CreateImage("Sky", root, new RectInt(0, 0, 0, 0), null, SkyEdge);
            ground = PixelNode.CreateImage("Ground", root, new RectInt(0, 0, 0, 0), null, GroundEdge);
            stage = PixelNode.Create("Stage", root);
            PixelNode.CreateImage("Background", stage, new RectInt(0, 0, StageWidth, StageHeight), brand.SplashBackground, Color.white);

            RectTransform barRect = PixelNode.Create("Bar", root);
            bar = barRect.gameObject.AddComponent<RawImage>();
            bar.texture = brand.SplashBar.texture;
            bar.raycastTarget = false;

            emblem = PixelNode.CreateImage("Emblem", stage, new RectInt(LogoTopLeft.x, LogoTopLeft.y, 48, 48), brand.LogoEmblem, Color.white);
            emblem.enabled = false;
            CreateBlocks(brand.LogoEmblem);
            Vector2Int wordmarkAt = LogoTopLeft + WordmarkOffset;
            wipe = PixelNode.Create("Wordmark", stage);
            PixelNode.Place(wipe, wordmarkAt.x, wordmarkAt.y, 0, 24);
            wipe.gameObject.AddComponent<RectMask2D>();
            PixelNode.CreateImage("Letters", wipe, new RectInt(0, 0, 112, 24), brand.LogoWordmark, Color.white);

            ui.Screen.MetricsChanged += Layout;
            Layout(ui.Screen.Metrics);
        }

        public IEnumerator Play()
        {
            sound.Prewarm(UiSound.Logon);
            ui.Transition.Cover(Color.black);
            ui.Tweens.Pixels(0, BarTile, new PixelTweenSettings(1.06f).WithLoop(PixelTweenLoop.Restart), SetBarOffset, null, root);
            ui.Transition.FadeIn(timing.Of(0.5f));
            yield return timing.Wait(0.25f);

            sound.Play(UiSound.Startup);
            float jingle = Time.unscaledTime;
            yield return AssembleBlocks();
            emblem.enabled = true;
            DestroyBlocks();
            ui.Sound.Play(UiSound.Select);

            for (int i = 0; i < WordmarkEdges.Length; i++)
            {
                yield return WaitUntil(jingle + timing.Of(1.62f + i * 0.11f));
                wipe.sizeDelta = new Vector2(WordmarkEdges[i], 24f);
            }

            yield return WaitUntil(jingle + timing.Of(3.6f));
        }

        public void Dispose()
        {
            ui.Screen.MetricsChanged -= Layout;
            DestroyBlocks();
            for (int i = 0; i < blockSprites.Count; i++)
            {
                Object.Destroy(blockSprites[i]);
            }

            blockSprites.Clear();
            if (root != null)
            {
                ui.Tweens.CancelAll(root);
                Object.Destroy(root.gameObject);
            }
        }

        private void CreateBlocks(Sprite source)
        {
            Texture2D texture = source.texture;
            Rect area = source.rect;
            Color32[] pixels = texture.GetPixels32();
            int textureWidth = texture.width;
            int count = EmblemSize / BlockSize;
            System.Random random = new System.Random(98);
            for (int row = 0; row < count; row++)
            {
                for (int column = 0; column < count; column++)
                {
                    int textureX = (int)area.x + column * BlockSize;
                    int textureY = (int)area.y + EmblemSize - (row + 1) * BlockSize;
                    if (!HasVisiblePixel(pixels, textureWidth, textureX, textureY))
                    {
                        continue;
                    }

                    Sprite piece = Sprite.Create(texture, new Rect(textureX, textureY, BlockSize, BlockSize), new Vector2(0.5f, 0.5f), 16f);
                    blockSprites.Add(piece);
                    Vector2Int home = new Vector2Int(LogoTopLeft.x + column * BlockSize, LogoTopLeft.y + row * BlockSize);
                    Vector2Int start = new Vector2Int(home.x - 120 - random.Next(0, 220), home.y + random.Next(-70, 71));
                    Image image = PixelNode.CreateImage("Block", stage, new RectInt(start.x, start.y, BlockSize, BlockSize), piece, Color.white);
                    image.enabled = false;
                    float delay = (column / (float)count) * BlockStagger * 0.6f + (float)random.NextDouble() * BlockStagger * 0.4f;
                    blocks.Add(new LogoBlock(image, start, home, delay));
                }
            }
        }

        private static bool HasVisiblePixel(Color32[] pixels, int textureWidth, int x, int y)
        {
            for (int yy = 0; yy < BlockSize; yy++)
            {
                for (int xx = 0; xx < BlockSize; xx++)
                {
                    if (pixels[(y + yy) * textureWidth + x + xx].a > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private IEnumerator AssembleBlocks()
        {
            float flight = timing.Of(BlockFlight);
            for (int i = 0; i < blocks.Count; i++)
            {
                LogoBlock block = blocks[i];
                block.Image.enabled = true;
                PixelTweenSettings settings = new PixelTweenSettings(flight, PixelEase.OutCubic).WithDelay(timing.Of(block.Delay)).WithSteps(10);
                ui.Tweens.Pixels(0, 1000, settings, progress => block.MoveTo(progress / 1000f), null, block.Image);
            }

            yield return timing.Wait(BlockStagger + BlockFlight + 0.05f);
        }

        private void DestroyBlocks()
        {
            for (int i = 0; i < blocks.Count; i++)
            {
                if (blocks[i].Image != null)
                {
                    ui.Tweens.CancelAll(blocks[i].Image);
                    Object.Destroy(blocks[i].Image.gameObject);
                }
            }

            blocks.Clear();
        }

        private sealed class LogoBlock
        {
            public LogoBlock(Image image, Vector2Int start, Vector2Int home, float delay)
            {
                Image = image;
                Start = start;
                Home = home;
                Delay = delay;
            }

            public Image Image { get; }
            public Vector2Int Start { get; }
            public Vector2Int Home { get; }
            public float Delay { get; }

            public void MoveTo(float t)
            {
                Vector2 position = Vector2.LerpUnclamped(Start, Home, t);
                PixelNode.Move(Image.rectTransform, new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y)));
            }
        }

        private static IEnumerator WaitUntil(float time)
        {
            while (Time.unscaledTime < time)
            {
                yield return null;
            }
        }

        private void Layout(PixelScreenMetrics metrics)
        {
            Vector2Int size = metrics.VirtualSize;
            int left = (size.x - StageWidth) / 2;
            stageTop = (size.y - StageHeight) / 2;
            PixelNode.Place(stage, left, stageTop, StageWidth, StageHeight);
            PixelNode.Place(sky.rectTransform, 0, 0, size.x, Mathf.Max(0, stageTop));
            int groundTop = stageTop + StageHeight;
            PixelNode.Place(ground.rectTransform, 0, groundTop - BarHeight * 2, size.x, Mathf.Max(0, size.y - groundTop + BarHeight * 2));
            PixelNode.Place(bar.rectTransform, 0, stageTop + BarTop, size.x, BarHeight);
            SetBarOffset(barOffset);
        }

        private void SetBarOffset(int offset)
        {
            barOffset = offset;
            float width = bar.rectTransform.sizeDelta.x;
            bar.uvRect = new Rect(-BarDirection * offset / (float)BarTile, 0f, width / BarTile, 1f);
        }
    }
}
