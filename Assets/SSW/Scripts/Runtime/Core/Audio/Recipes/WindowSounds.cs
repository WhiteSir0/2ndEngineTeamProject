using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class WindowSounds
    {
        public static SampleBuffer WindowOpen(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.27f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.26f, FilterKind.BandPass, 450f, 5200f, 1.6f, 1.6f, Envelope.Percussive(0.13f, 0.16f));
            SynthVoices.AddTone(buffer, 0f, 0.22f, Waveform.Sine, 320f, 960f, 0.12f, Envelope.Percussive(0.05f, 0.15f));
            SynthVoices.AddTone(buffer, 0.2f, 0.05f, Waveform.Triangle, 1800f, 1700f, 0.15f, Envelope.Percussive(0.0005f, 0.03f));
            return buffer;
        }

        public static SampleBuffer WindowClose(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.23f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.22f, FilterKind.BandPass, 5200f, 420f, 1.6f, 1.6f, Envelope.Percussive(0.03f, 0.18f));
            SynthVoices.AddTone(buffer, 0f, 0.2f, Waveform.Sine, 900f, 300f, 0.1f, Envelope.Percussive(0.02f, 0.15f));
            return buffer;
        }

        public static SampleBuffer Minimize(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.2f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.19f, FilterKind.BandPass, 3800f, 300f, 2.2f, 1.5f, Envelope.Percussive(0.015f, 0.16f));
            SynthVoices.AddTone(buffer, 0f, 0.18f, Waveform.Triangle, 1100f, 330f, 0.18f, Envelope.Percussive(0.005f, 0.15f));
            return buffer;
        }

        public static SampleBuffer MenuOpen(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.1f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.095f, FilterKind.BandPass, 1400f, 6500f, 1.2f, 1.2f, Envelope.Percussive(0.02f, 0.07f));
            SynthVoices.AddTone(buffer, 0f, 0.03f, Waveform.Triangle, 2400f, 2300f, 0.15f, Envelope.Percussive(0.0005f, 0.02f));
            return buffer;
        }

        public static SampleBuffer MenuClose(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.09f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.085f, FilterKind.BandPass, 6500f, 1600f, 1.2f, 1.1f, Envelope.Percussive(0.01f, 0.06f));
            return buffer;
        }
    }
}
