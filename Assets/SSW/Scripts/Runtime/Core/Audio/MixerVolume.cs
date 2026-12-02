using System;

namespace SSW.Core.Audio
{
    public static class MixerVolume
    {
        public const float SilentDecibels = -80f;

        public static float ToDecibels(float linear)
        {
            if (!(linear > 0f))
            {
                return SilentDecibels;
            }

            float decibels = 20f * MathF.Log10(Math.Min(linear, 1f));
            return Math.Max(decibels, SilentDecibels);
        }
    }
}
