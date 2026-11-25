using System;

namespace SSW.Core.Audio.Synthesis
{
    internal sealed class OnePoleLowPass
    {
        private readonly float feedback;
        private float state;

        public OnePoleLowPass(int sampleRate, float cutoffHz)
        {
            feedback = MathF.Exp(-2f * MathF.PI * cutoffHz / sampleRate);
        }

        public float Process(float input)
        {
            state = input + feedback * (state - input);
            return state;
        }
    }
}
