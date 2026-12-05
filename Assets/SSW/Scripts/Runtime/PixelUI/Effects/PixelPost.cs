using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SSW.PixelUI
{
    public sealed class PixelPost : MonoBehaviour
    {
        private const float BloomThreshold = 1.15f;
        private const float BloomIntensity = 2.1f;
        private const float BloomScatter = 0.72f;
        private const float VignetteSmoothness = 0.55f;
        private const float KickDecayPerSecond = 2.6f;
        private const float KickAberration = 0.16f;
        private const float KickBloom = 1.4f;
        private static readonly Color VignetteColor = new Color(0.01f, 0.01f, 0.05f, 1f);
        private static readonly int ShapeId = Shader.PropertyToID("_Shape");

        private VolumeProfile profile;
        private Bloom bloom;
        private Vignette vignette;
        private ChromaticAberration aberration;
        private Material[] materials;
        private float kick;

        public Material Fx(PixelFxShape shape)
        {
            return materials[(int)shape];
        }

        public void SetVignette(float intensity)
        {
            vignette.intensity.value = intensity;
        }

        public void Kick(float strength)
        {
            kick = Mathf.Max(kick, Mathf.Clamp01(strength));
            ApplyKick();
        }

        internal static PixelPost Create(PixelScreen screen, PixelTheme theme)
        {
            Camera camera = screen.UiCamera;
            camera.allowHDR = true;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            GameObject host = new GameObject("PixelPost");
            host.transform.SetParent(screen.transform, false);
            PixelPost post = host.AddComponent<PixelPost>();
            post.BuildProfile();
            post.BuildMaterials(theme.Effects.FxGlow);
            Volume volume = host.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = post.profile;
            return post;
        }

        private void BuildProfile()
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = profile.Add<Bloom>();
            bloom.threshold.Override(BloomThreshold);
            bloom.intensity.Override(BloomIntensity);
            bloom.scatter.Override(BloomScatter);
            bloom.highQualityFiltering.Override(true);
            vignette = profile.Add<Vignette>();
            vignette.color.Override(VignetteColor);
            vignette.smoothness.Override(VignetteSmoothness);
            vignette.intensity.Override(0f);
            aberration = profile.Add<ChromaticAberration>();
            aberration.intensity.Override(0f);
        }

        private void BuildMaterials(Shader shader)
        {
            PixelFxShape[] shapes = (PixelFxShape[])Enum.GetValues(typeof(PixelFxShape));
            materials = new Material[shapes.Length];
            foreach (PixelFxShape shape in shapes)
            {
                Material material = new Material(shader) { name = "Fx" + shape };
                material.SetFloat(ShapeId, (int)shape);
                materials[(int)shape] = material;
            }
        }

        private void Update()
        {
            if (kick <= 0f)
            {
                return;
            }

            kick = Mathf.Max(0f, kick - KickDecayPerSecond * Time.unscaledDeltaTime);
            ApplyKick();
        }

        private void ApplyKick()
        {
            aberration.intensity.value = kick * KickAberration;
            bloom.intensity.value = BloomIntensity + kick * KickBloom;
        }

        private void OnDestroy()
        {
            foreach (VolumeComponent component in profile.components)
            {
                Destroy(component);
            }

            Destroy(profile);
            foreach (Material material in materials)
            {
                Destroy(material);
            }
        }
    }
}
