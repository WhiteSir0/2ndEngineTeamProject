using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class InterfaceSounds
    {
        public static SampleBuffer Click(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.05f);
            SynthVoices.AddTone(buffer, 0f, 0.03f, Waveform.Square, 2100f, 1350f, 0.35f, Envelope.Percussive(0.0004f, 0.02f), 0.3f);
            SynthVoices.AddTone(buffer, 0f, 0.045f, Waveform.Sine, 190f, 110f, 0.45f, Envelope.Percussive(0.001f, 0.035f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.01f, FilterKind.HighPass, 3200f, 3200f, 0.7f, 0.8f, Envelope.Percussive(0.0002f, 0.006f));
            return buffer;
        }

        public static SampleBuffer Hover()
        {
            var buffer = SampleBuffer.Create(0.03f);
            SynthVoices.AddTone(buffer, 0f, 0.028f, Waveform.Triangle, 2700f, 2450f, 0.5f, Envelope.Percussive(0.0015f, 0.018f));
            return buffer;
        }

        public static SampleBuffer Select()
        {
            var buffer = SampleBuffer.Create(0.14f);
            AddBlip(buffer, 0f, Pitch.NoteToHz(84));
            AddBlip(buffer, 0.05f, Pitch.NoteToHz(91));
            return buffer;
        }

        public static SampleBuffer Toggle(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.07f);
            SynthVoices.AddTone(buffer, 0f, 0.022f, Waveform.Triangle, 1900f, 1600f, 0.45f, Envelope.Percussive(0.0005f, 0.015f));
            SynthVoices.AddTone(buffer, 0.03f, 0.035f, Waveform.Square, 1250f, 1050f, 0.25f, Envelope.Percussive(0.0005f, 0.025f), 0.3f);
            SynthVoices.AddNoise(buffer, random, 0.03f, 0.008f, FilterKind.HighPass, 2500f, 2500f, 0.7f, 0.5f, Envelope.Percussive(0.0002f, 0.005f));
            return buffer;
        }

        public static SampleBuffer SliderTick(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.02f);
            SynthVoices.AddTone(buffer, 0f, 0.018f, Waveform.Triangle, 3300f, 3100f, 0.5f, Envelope.Percussive(0.0003f, 0.009f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.005f, FilterKind.HighPass, 4000f, 4000f, 0.7f, 0.4f, Envelope.Percussive(0.0001f, 0.003f));
            return buffer;
        }

        public static SampleBuffer KeyPress(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.075f);
            float pressHz = random.Range(3400f, 4600f);
            float thockHz = random.Range(165f, 215f);
            float releaseTime = random.Range(0.028f, 0.04f);

            SynthVoices.AddNoise(buffer, random, 0f, 0.015f, FilterKind.BandPass, pressHz, pressHz * 0.8f, 1.2f, 2.4f, Envelope.Percussive(0.0002f, 0.008f));
            SynthVoices.AddTone(buffer, 0f, 0.05f, Waveform.Sine, thockHz, thockHz * 0.8f, 0.35f, Envelope.Percussive(0.001f, 0.035f));
            SynthVoices.AddNoise(buffer, random, releaseTime, 0.012f, FilterKind.BandPass, pressHz * 0.6f, pressHz * 0.6f, 1.5f, 1.1f, Envelope.Percussive(0.0002f, 0.006f));
            return buffer;
        }

        public static SampleBuffer Drag(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.1f);
            SynthVoices.AddTone(buffer, 0f, 0.09f, Waveform.Triangle, 420f, 780f, 0.35f, Envelope.Percussive(0.01f, 0.07f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.09f, FilterKind.BandPass, 800f, 2600f, 1f, 0.6f, Envelope.Percussive(0.02f, 0.06f));
            return buffer;
        }

        public static SampleBuffer Drop(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.12f);
            SynthVoices.AddTone(buffer, 0f, 0.11f, Waveform.Triangle, 720f, 280f, 0.35f, Envelope.Percussive(0.002f, 0.08f));
            SynthVoices.AddTone(buffer, 0f, 0.08f, Waveform.Sine, 150f, 70f, 0.45f, Envelope.Percussive(0.001f, 0.06f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.015f, FilterKind.LowPass, 1400f, 1400f, 0.7f, 0.7f, Envelope.Percussive(0.0003f, 0.01f));
            return buffer;
        }

        private static void AddBlip(SampleBuffer buffer, float start, float hz)
        {
            SynthVoices.AddTone(buffer, start, 0.08f, Waveform.Square, hz, hz, 0.25f, Envelope.Percussive(0.001f, 0.06f));
            SynthVoices.AddTone(buffer, start, 0.08f, Waveform.Triangle, hz * 0.5f, hz * 0.5f, 0.3f, Envelope.Percussive(0.001f, 0.07f));
        }
    }
}
