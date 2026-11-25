using System;

namespace SSW.Core.Audio.Synthesis
{
    internal sealed class Oscillator
    {
        private const float TwoPi = MathF.PI * 2f;

        private readonly Waveform waveform;
        private readonly float sampleRate;
        private readonly float pulseWidth;
        private float phase;

        public Oscillator(Waveform waveform, int sampleRate, float pulseWidth = 0.5f, float initialPhase = 0f)
        {
            this.waveform = waveform;
            this.sampleRate = sampleRate;
            this.pulseWidth = pulseWidth;
            phase = Fraction(initialPhase);
        }

        public float Next(float frequencyHz)
        {
            float increment = frequencyHz / sampleRate;
            float value = Evaluate(phase, increment);
            phase = Fraction(phase + increment);
            return value;
        }

        private float Evaluate(float t, float increment)
        {
            switch (waveform)
            {
                case Waveform.Sine:
                    return MathF.Sin(TwoPi * t);
                case Waveform.Triangle:
                    return 1f - 4f * MathF.Abs(Fraction(t + 0.25f) - 0.5f);
                case Waveform.Saw:
                    return 2f * t - 1f - PolyBlep(t, increment);
                case Waveform.Square:
                    float naive = t < pulseWidth ? 1f : -1f;
                    return naive + PolyBlep(t, increment) - PolyBlep(Fraction(t + 1f - pulseWidth), increment);
                default:
                    throw new ArgumentOutOfRangeException(nameof(waveform), waveform, null);
            }
        }

        private static float PolyBlep(float t, float increment)
        {
            if (t < increment)
            {
                float x = t / increment;
                return x + x - x * x - 1f;
            }

            if (t > 1f - increment)
            {
                float x = (t - 1f) / increment;
                return x * x + x + x + 1f;
            }

            return 0f;
        }

        private static float Fraction(float value)
        {
            return value - MathF.Floor(value);
        }
    }
}
