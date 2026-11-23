using System;

namespace SSW.Core.Audio.Synthesis
{
    internal sealed class FmOscillator
    {
        private const float TwoPi = MathF.PI * 2f;

        private readonly float sampleRate;
        private float carrierPhase;
        private float modulatorPhase;

        public FmOscillator(int sampleRate)
        {
            this.sampleRate = sampleRate;
        }

        public float Next(float carrierHz, float modulatorRatio, float modulationIndex)
        {
            float modulator = MathF.Sin(TwoPi * modulatorPhase);
            float value = MathF.Sin(TwoPi * carrierPhase + modulationIndex * modulator);
            carrierPhase = Advance(carrierPhase, carrierHz);
            modulatorPhase = Advance(modulatorPhase, carrierHz * modulatorRatio);
            return value;
        }

        private float Advance(float phase, float frequencyHz)
        {
            float next = phase + frequencyHz / sampleRate;
            return next - MathF.Floor(next);
        }
    }
}
