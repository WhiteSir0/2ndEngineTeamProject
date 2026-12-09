using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Title.Boot
{
    internal sealed class CrtBeam : System.IDisposable
    {
        private const float NoiseInterval = 0.045f;
        private const int NoiseTile = 64;
        private static readonly Color GlowColor = new Color(0.86f, 0.96f, 1f, 1f);

        private readonly PixelUi ui;
        private readonly RectTransform rect;
        private readonly Image glow;
        private readonly RawImage noise;
        private readonly IReadOnlyList<Sprite> noiseFrames;
        private float nextNoiseTime;
        private int noiseFrame;
        private Vector2Int size;

        public CrtBeam(PixelUi ui, Transform parent)
        {
            this.ui = ui;
            noiseFrames = ui.Theme.Brand.Noise;
            rect = PixelNode.Create("CrtBeam", parent);
            noise = rect.gameObject.AddComponent<RawImage>();
            noise.raycastTarget = false;
            noise.texture = noiseFrames[0].texture;
            noise.color = new Color(1f, 1f, 1f, 0f);
            glow = PixelNode.CreateStretchedImage("Glow", rect, null, new Color(GlowColor.r, GlowColor.g, GlowColor.b, 0f));
            SetSize(0, 0);
        }

        public RectTransform Rect => rect;

        public void SetSize(int width, int height)
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            size = new Vector2Int(width, height);
            PixelNode.Place(rect, (screen.x - width) / 2, (screen.y - height) / 2, width, height);
        }

        public void SetGlow(float alpha)
        {
            glow.color = new Color(GlowColor.r, GlowColor.g, GlowColor.b, alpha);
        }

        public void SetNoise(float alpha)
        {
            noise.color = new Color(1f, 1f, 1f, alpha);
            float now = Time.unscaledTime;
            if (now < nextNoiseTime)
            {
                return;
            }

            nextNoiseTime = now + NoiseInterval;
            noiseFrame = (noiseFrame + 1 + Random.Range(0, noiseFrames.Count - 1)) % noiseFrames.Count;
            noise.texture = noiseFrames[noiseFrame].texture;
            noise.uvRect = new Rect(Random.Range(0, NoiseTile) / (float)NoiseTile, Random.Range(0, NoiseTile) / (float)NoiseTile, size.x / (float)NoiseTile, size.y / (float)NoiseTile);
        }

        public IEnumerator PowerOn(SynthUiSoundPlayer sound, BootTiming timing)
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            sound.Play(UiSound.CrtOn);
            SetGlow(1f);
            yield return Animate(timing.Of(0.09f), PixelEase.OutQuad, 6, t => SetSize(Lerp(2, screen.x, t), 2));
            yield return Animate(timing.Of(0.26f), PixelEase.OutCubic, 9, t =>
            {
                SetSize(screen.x, Lerp(2, screen.y, t));
                SetGlow(1f - 0.15f * t);
                SetNoise(0.6f * t);
            });
            yield return Animate(timing.Of(0.06f), PixelEase.Linear, 2, t =>
            {
                SetGlow(0.85f + 0.15f * t);
                SetNoise(0.6f);
            });
            yield return Animate(timing.Of(0.34f), PixelEase.OutQuad, 6, t =>
            {
                SetGlow(1f - t);
                SetNoise(0.6f * (1f - t));
            });
            SetGlow(0.12f);
            yield return BootWait.Seconds(timing.Of(0.04f));
            SetGlow(0f);
            yield return BootWait.Seconds(timing.Of(0.05f));
            SetGlow(0.06f);
            yield return BootWait.Seconds(timing.Of(0.03f));
            SetGlow(0f);
            SetNoise(0f);
        }

        public IEnumerator PowerOff(SynthUiSoundPlayer sound, RectTransform picture, RectInt pictureHome)
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            sound.Play(UiSound.CrtOff);
            rect.SetAsLastSibling();
            SetSize(screen.x, screen.y);
            SetGlow(0.3f);
            yield return Animate(0.17f, PixelEase.InCubic, 7, t =>
            {
                int height = Lerp(screen.y, 2, t);
                SetSize(screen.x, height);
                SetGlow(Mathf.Lerp(0.3f, 1f, t));
                if (picture != null)
                {
                    int squashed = Mathf.RoundToInt(pictureHome.height * (height / (float)screen.y));
                    PixelNode.Place(picture, pictureHome.x, pictureHome.y + (pictureHome.height - squashed) / 2, pictureHome.width, squashed);
                }
            });
            if (picture != null)
            {
                picture.gameObject.SetActive(false);
            }

            yield return BootWait.Seconds(0.04f);
            yield return Animate(0.13f, PixelEase.InCubic, 6, t => SetSize(Lerp(screen.x, 2, t), 2));
            yield return Animate(0.5f, PixelEase.OutQuad, 5, t => SetGlow(1f - t));
            SetSize(0, 0);
        }

        public void Dispose()
        {
            if (rect != null)
            {
                ui.Tweens.CancelAll(rect);
                Object.Destroy(rect.gameObject);
            }
        }

        private IEnumerator Animate(float duration, PixelEase ease, int steps, System.Action<float> apply)
        {
            return ui.Tweens.Play(new PixelTweenSettings(duration, ease).WithSteps(steps), apply, null, rect).Wait();
        }

        private static int Lerp(int from, int to, float t)
        {
            return Mathf.RoundToInt(Mathf.LerpUnclamped(from, to, t));
        }
    }
}
