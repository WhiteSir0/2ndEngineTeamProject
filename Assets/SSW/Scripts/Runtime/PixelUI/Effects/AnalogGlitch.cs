using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.PixelUI
{
    public sealed class AnalogGlitch : IDisposable
    {
        private const float StepSeconds = 1f / 15f;
        private const float RollStart = 0.62f;
        private const float FadeStart = 0.9f;
        private static readonly int VirtualSizeId = Shader.PropertyToID("_VirtualSize");
        private static readonly int SeedId = Shader.PropertyToID("_Seed");
        private static readonly int JitterId = Shader.PropertyToID("_Jitter");
        private static readonly int JumpId = Shader.PropertyToID("_Jump");
        private static readonly int ShakeId = Shader.PropertyToID("_Shake");
        private static readonly int DriftId = Shader.PropertyToID("_Drift");
        private static readonly int BlocksId = Shader.PropertyToID("_Blocks");
        private static readonly int TrackingId = Shader.PropertyToID("_Tracking");
        private static readonly int FadeId = Shader.PropertyToID("_Fade");

        private readonly RectTransform root;
        private readonly Material material;
        private readonly Texture frame;
        private readonly System.Random random = new System.Random(1998);
        private float stepTimer;
        private float roll;

        private AnalogGlitch(Shader shader, RectTransform parent, Texture frame, Vector2Int size)
        {
            this.frame = frame;
            frame.filterMode = FilterMode.Point;
            frame.wrapMode = TextureWrapMode.Clamp;
            material = new Material(shader);
            material.SetVector(VirtualSizeId, new Vector4(size.x, size.y, 0f, 0f));
            root = PixelNode.Create("AnalogGlitch", parent);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            RawImage image = root.gameObject.AddComponent<RawImage>();
            image.texture = frame;
            image.material = material;
            Advance(StepSeconds, 0f);
        }

        public static AnalogGlitch Cover(PixelUi ui, RectTransform parent, Texture frame)
        {
            return new AnalogGlitch(ui.Theme.Effects.AnalogGlitch, parent, frame, new Vector2Int(frame.width, frame.height));
        }

        public static IEnumerator Freeze(PixelUi ui, Action<AnalogGlitch> created)
        {
            bool crtVisible = ui.Crt.IsVisible;
            ui.Crt.SetVisible(false);
            yield return new WaitForEndOfFrame();
            Texture2D captured = ScreenCapture.CaptureScreenshotAsTexture();
            ui.Crt.SetVisible(crtVisible);
            Texture2D frame = new Texture2D(captured.width, captured.height, TextureFormat.RGBA32, false, false);
            frame.SetPixels32(captured.GetPixels32());
            frame.Apply(false, true);
            Object.Destroy(captured);
            created(new AnalogGlitch(ui.Theme.Effects.AnalogGlitch, ui.Layer(PixelLayer.Overlay), frame, ui.Screen.VirtualSize));
        }

        public void Advance(float deltaTime, float progress)
        {
            stepTimer -= deltaTime;
            if (stepTimer > 0f)
            {
                return;
            }

            stepTimer = StepSeconds;
            float t = Mathf.Clamp01(progress);
            bool spike = Chance(0.2f + 0.4f * t);
            material.SetFloat(SeedId, Range(0f, 100f));
            material.SetFloat(JitterId, Mathf.Clamp01(Mathf.Lerp(0.1f, 0.55f, t) + (spike ? 0.35f : 0f)));
            material.SetFloat(ShakeId, Chance(0.2f) ? Mathf.Round(Range(-8f, 8f) * t) : 0f);
            material.SetFloat(DriftId, 1f + Mathf.Floor(t * 2.5f));
            material.SetFloat(BlocksId, spike ? Mathf.Clamp01(Range(0.2f, 1f) * (0.3f + t)) : 0f);
            roll = t > RollStart ? Mathf.Repeat(roll + (t - RollStart) * 0.8f, 1f) : (Chance(0.1f) ? Range(0f, 0.04f) : 0f);
            material.SetFloat(JumpId, roll);
            material.SetVector(TrackingId, new Vector4(Mathf.Lerp(-0.05f, 1.1f, t), Range(0.012f, 0.03f), 0.85f, 0f));
            material.SetFloat(FadeId, Mathf.Clamp01((t - FadeStart) / (1f - FadeStart)));
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
            Object.Destroy(material);
            Object.Destroy(frame);
        }

        private bool Chance(float probability)
        {
            return random.NextDouble() < probability;
        }

        private float Range(float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}
