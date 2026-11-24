using System;
using UnityEngine;

namespace SSW.PixelUI
{
    [Serializable]
    public sealed class PixelEffectShaders
    {
        [SerializeField, PixelAsset("Shaders/AnalogGlitch.shader")] private Shader analogGlitch;

        public Shader AnalogGlitch => analogGlitch;
    }
}
