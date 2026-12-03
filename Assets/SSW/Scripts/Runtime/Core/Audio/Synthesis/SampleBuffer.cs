using System;

namespace SSW.Core.Audio.Synthesis
{
    internal sealed class SampleBuffer
    {
        public const int DefaultSampleRate = 44100;

        public SampleBuffer(int sampleRate, float seconds)
        {
            SampleRate = sampleRate;
            Samples = new float[Math.Max(1, (int)MathF.Round(seconds * sampleRate))];
        }

        public int SampleRate { get; }

        public float[] Samples { get; }

        public int Length => Samples.Length;

        public static SampleBuffer Create(float seconds)
        {
            return new SampleBuffer(DefaultSampleRate, seconds);
        }

        public int IndexAt(float seconds)
        {
            return Math.Clamp((int)MathF.Round(seconds * SampleRate), 0, Length);
        }

        public void Add(int index, float value)
        {
            Samples[index] += value;
        }

        public float Peak()
        {
            float peak = 0f;
            for (int i = 0; i < Samples.Length; i++)
            {
                peak = Math.Max(peak, MathF.Abs(Samples[i]));
            }

            return peak;
        }

        public void Normalize(float targetPeak)
        {
            float peak = Peak();
            if (peak <= 0f)
            {
                return;
            }

            float gain = targetPeak / peak;
            for (int i = 0; i < Samples.Length; i++)
            {
                Samples[i] *= gain;
            }
        }

        public SampleBuffer ToSeamlessLoop(float loopSeconds, float crossfadeSeconds)
        {
            var loop = new SampleBuffer(SampleRate, loopSeconds);
            int loopLength = loop.Length;
            int crossfadeLength = Math.Min((int)MathF.Round(crossfadeSeconds * SampleRate), Length - loopLength);
            if (crossfadeLength < 0)
            {
                throw new InvalidOperationException("The buffer is shorter than the requested loop.");
            }

            Array.Copy(Samples, loop.Samples, loopLength);
            for (int i = 0; i < crossfadeLength; i++)
            {
                float fadeIn = i / (float)crossfadeLength;
                loop.Samples[i] = Samples[i] * fadeIn + Samples[loopLength + i] * (1f - fadeIn);
            }

            return loop;
        }
    }
}
