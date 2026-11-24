using System;
using System.Collections;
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
        private const int BarDirection = 1;
        private const int CopyrightTop = 330;
        private const float FadeStart = 0.55f;
        private const float FadeStep = 0.15f;
        private const string Copyright = "Copyright (C) 1981-1998 UIOS Corp.";
        private static readonly Vector2Int WordmarkOffset = new Vector2Int(52, 13);
        private static readonly Color32 CopyrightColor = new Color32(0x80, 0x80, 0x80, 0xFF);
        private static readonly Color32[] FadeLevels =
        {
            new Color32(0x40, 0x40, 0x40, 0xFF),
            new Color32(0x80, 0x80, 0x80, 0xFF),
            new Color32(0xC0, 0xC0, 0xC0, 0xFF),
            new Color32(0xFF, 0xFF, 0xFF, 0xFF)
        };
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
            sky = PixelNode.CreateImage("Sky", root, new RectInt(0, 0, 0, 0), null, Color.black);
            ground = PixelNode.CreateImage("Ground", root, new RectInt(0, 0, 0, 0), null, Color.black);
            stage = PixelNode.Create("Stage", root);
            PixelNode.CreateImage("Background", stage, new RectInt(0, 0, StageWidth, StageHeight), brand.SplashBackground, Color.white);

            RectTransform barRect = PixelNode.Create("Bar", root);
            bar = barRect.gameObject.AddComponent<RawImage>();
            bar.texture = brand.SplashBar.texture;
            bar.raycastTarget = false;

            emblem = PixelNode.CreateImage("Emblem", stage, new RectInt(LogoTopLeft.x, LogoTopLeft.y, 48, 48), brand.LogoEmblem, Color.white);
            emblem.enabled = false;
            Vector2Int wordmarkAt = LogoTopLeft + WordmarkOffset;
            wipe = PixelNode.Create("Wordmark", stage);
            PixelNode.Place(wipe, wordmarkAt.x, wordmarkAt.y, 0, 24);
            wipe.gameObject.AddComponent<RectMask2D>();
            PixelNode.CreateImage("Letters", wipe, new RectInt(0, 0, 112, 24), brand.LogoWordmark, Color.white);
            PixelLabelStyle copyrightStyle = ui.Kit.Text(CopyrightColor, PixelFontStyle.Small, PixelTextAlign.Center);
            PixelLabel.Create(stage, new RectInt(0, CopyrightTop, StageWidth, 14), copyrightStyle, Copyright, false);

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
            emblem.color = Color.black;
            emblem.enabled = true;
            for (int i = 0; i < FadeLevels.Length; i++)
            {
                yield return WaitUntil(jingle + timing.Of(FadeStart + i * FadeStep));
                emblem.color = FadeLevels[i];
            }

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
            if (root != null)
            {
                ui.Tweens.CancelAll(root);
                Object.Destroy(root.gameObject);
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
