using System;
using UnityEngine;

namespace SSW.PixelUI
{
    [Serializable]
    public sealed class PixelEffectShaders
    {
        [SerializeField, PixelAsset("Shaders/AnalogGlitch.shader")] private Shader analogGlitch;
        [SerializeField, PixelAsset("Shaders/FxGlow.shader")] private Shader fxGlow;

        public Shader AnalogGlitch => analogGlitch;
        public Shader FxGlow => fxGlow;
    }
}
