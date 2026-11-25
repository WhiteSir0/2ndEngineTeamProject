using System;

namespace SSW.Core.Audio.Synthesis
{
    internal sealed class StateVariableFilter
    {
        private const float MinCutoffHz = 10f;
        private const float MaxCutoffRatio = 0.45f;

        private readonly float sampleRate;
        private readonly FilterKind kind;
        private float integrator1;
        private float integrator2;

        public StateVariableFilter(int sampleRate, FilterKind kind)
        {
            this.sampleRate = sampleRate;
            this.kind = kind;
        }

        public float Process(float input, float cutoffHz, float resonance)
        {
            float cutoff = Math.Clamp(cutoffHz, MinCutoffHz, sampleRate * MaxCutoffRatio);
            float g = MathF.Tan(MathF.PI * cutoff / sampleRate);
            float k = 1f / resonance;
            float a1 = 1f / (1f + g * (g + k));
            float a2 = g * a1;
            float a3 = g * a2;

            float v3 = input - integrator2;
            float band = a1 * integrator1 + a2 * v3;
            float low = integrator2 + a2 * integrator1 + a3 * v3;
            integrator1 = 2f * band - integrator1;
            integrator2 = 2f * low - integrator2;

            switch (kind)
            {
                case FilterKind.LowPass:
                    return low;
                case FilterKind.BandPass:
                    return k * band;
                case FilterKind.HighPass:
                    return input - k * band - low;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }
    }
}
