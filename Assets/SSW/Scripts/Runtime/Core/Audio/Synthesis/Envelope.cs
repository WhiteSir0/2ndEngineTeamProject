using System;

namespace SSW.Core.Audio.Synthesis
{
    internal readonly struct Envelope
    {
        private const float SixtyDecibelRate = 6.9077554f;

        private readonly float attack;
        private readonly float decay;
        private readonly float sustain;
        private readonly float gate;
        private readonly float release;

        private Envelope(float attack, float decay, float sustain, float gate, float release)
        {
            this.attack = attack;
            this.decay = decay;
            this.sustain = sustain;
            this.gate = gate;
            this.release = release;
        }

        public static Envelope Sustained => new Envelope(0f, 0f, 1f, float.PositiveInfinity, 0f);

        public static Envelope Percussive(float attack, float decay)
        {
            return new Envelope(attack, decay, 0f, float.PositiveInfinity, 0f);
        }

        public static Envelope Adsr(float attack, float decay, float sustain, float gate, float release)
        {
            return new Envelope(attack, decay, sustain, gate, release);
        }

        public static float EndFade(float time, float length, float fadeSeconds)
        {
            return Math.Clamp((length - time) / fadeSeconds, 0f, 1f);
        }

        public float Evaluate(float time)
        {
            if (time < 0f)
            {
                return 0f;
            }

            if (time < gate)
            {
                return Held(time);
            }

            return Held(gate) * Fall(time - gate, release);
        }

        private float Held(float time)
        {
            if (time < attack)
            {
                float x = time / attack;
                return x * x * (3f - 2f * x);
            }

            return sustain + (1f - sustain) * Fall(time - attack, decay);
        }

        private static float Fall(float elapsed, float sixtyDecibelTime)
        {
            return sixtyDecibelTime > 0f ? MathF.Exp(-SixtyDecibelRate * elapsed / sixtyDecibelTime) : 0f;
        }
    }
}
