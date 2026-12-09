using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class MachineSounds
    {
        private const float DiskLoopSeconds = 1f;
        private const float DiskCrossfadeSeconds = 0.05f;
        private const float SpindleHz = 120f;
        private const float PcSpeakerCutoffHz = 5000f;

        public static SampleBuffer BiosBeep()
        {
            var buffer = SampleBuffer.Create(0.22f);
            SynthVoices.AddTone(buffer, 0f, 0.215f, Waveform.Square, 1000f, 1000f, 0.5f, Envelope.Adsr(0.001f, 0f, 1f, 0.2f, 0.004f));
            SynthVoices.ApplyGentleLowPass(buffer, PcSpeakerCutoffHz);
            return buffer;
        }

        public static SampleBuffer DiskSeek(SynthRandom random)
        {
            float renderSeconds = DiskLoopSeconds + DiskCrossfadeSeconds;
            var buffer = SampleBuffer.Create(renderSeconds);
            SynthVoices.AddTone(buffer, 0f, renderSeconds, Waveform.Sine, SpindleHz, SpindleHz, 0.035f, Envelope.Sustained);
            SynthVoices.AddTone(buffer, 0f, renderSeconds, Waveform.Sine, SpindleHz * 2f, SpindleHz * 2f, 0.015f, Envelope.Sustained);
            SynthVoices.AddNoise(buffer, random, 0f, renderSeconds, FilterKind.LowPass, 700f, 700f, 0.7f, 0.12f, Envelope.Sustained);

            for (int cluster = 0; cluster < 4; cluster++)
            {
                AddSeekCluster(buffer, random, 0.02f + cluster * 0.24f + random.Range(0f, 0.08f));
            }

            AddGrind(buffer, random, random.Range(0.3f, 0.6f), random.Range(0.06f, 0.12f));
            return buffer.ToSeamlessLoop(DiskLoopSeconds, DiskCrossfadeSeconds);
        }

        public static SampleBuffer CrtOn(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(1.35f);
            SynthVoices.AddTone(buffer, 0f, 0.4f, Waveform.Sine, 72f, 38f, 0.8f, Envelope.Percussive(0.002f, 0.3f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.12f, FilterKind.LowPass, 450f, 450f, 0.7f, 1.2f, Envelope.Percussive(0.001f, 0.09f));
            SynthVoices.AddTone(buffer, 0.05f, 0.7f, Waveform.Triangle, 90f, 180f, 0.18f, Envelope.Percussive(0.08f, 0.55f));
            SynthVoices.AddTone(buffer, 0.1f, 1.25f, Waveform.Sine, 7000f, 14000f, 0.08f, Envelope.Adsr(0.6f, 0f, 1f, 1f, 0.15f));

            for (int i = 0; i < 28; i++)
            {
                float spread = random.NextFloat();
                float time = 0.02f + spread * spread * 0.6f;
                float gain = random.Range(0.4f, 1.4f) * (1f - time / 0.7f);
                AddCrackle(buffer, random, time, gain);
            }

            return buffer;
        }

        public static SampleBuffer Static(SynthRandom random)
        {
            const float length = 1.35f;
            var buffer = SampleBuffer.Create(length);
            SynthVoices.AddTone(buffer, 0f, length, Waveform.Square, 60f, 60f, 0.05f, Envelope.Adsr(0.01f, 0f, 1f, length - 0.15f, 0.12f), 0.5f);
            float time = 0f;
            while (time < length - 0.08f)
            {
                float burst = random.Range(0.03f, 0.11f);
                float centerHz = random.Range(900f, 3200f);
                SynthVoices.AddNoise(buffer, random, time, burst, FilterKind.BandPass, centerHz, centerHz * random.Range(0.6f, 1.4f), 0.6f, random.Range(0.25f, 0.6f), Envelope.Percussive(0.002f, burst));
                time += burst + random.Range(0f, 0.04f);
            }

            for (int i = 0; i < 10; i++)
            {
                AddCrackle(buffer, random, random.Range(0f, length - 0.05f), random.Range(0.2f, 0.5f));
            }

            SynthVoices.ApplyLowPass(buffer, 7000f);
            SynthVoices.FadeOut(buffer, 0.1f);
            return buffer;
        }

        public static SampleBuffer CrtOff(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.65f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.07f, FilterKind.BandPass, 1800f, 600f, 0.8f, 2f, Envelope.Percussive(0.0005f, 0.04f));
            SynthVoices.AddTone(buffer, 0f, 0.42f, Waveform.Saw, 2600f, 50f, 0.3f, Envelope.Percussive(0.002f, 0.38f));
            SynthVoices.AddTone(buffer, 0f, 0.47f, Waveform.Sine, 1300f, 35f, 0.35f, Envelope.Percussive(0.002f, 0.42f));

            for (int i = 0; i < 8; i++)
            {
                AddCrackle(buffer, random, random.Range(0.25f, 0.55f), random.Range(0.2f, 0.6f));
            }

            SynthVoices.ApplyLowPass(buffer, 6000f);
            return buffer;
        }

        private static void AddSeekCluster(SampleBuffer buffer, SynthRandom random, float start)
        {
            int clicks = random.Range(3, 8);
            float time = start;
            for (int i = 0; i < clicks; i++)
            {
                AddSeekClick(buffer, random, time, random.Range(0.6f, 1f));
                time += random.Range(0.012f, 0.035f);
            }
        }

        private static void AddGrind(SampleBuffer buffer, SynthRandom random, float start, float length)
        {
            float time = start;
            while (time < start + length)
            {
                AddSeekClick(buffer, random, time, random.Range(0.2f, 0.4f));
                time += random.Range(0.003f, 0.006f);
            }
        }

        private static void AddSeekClick(SampleBuffer buffer, SynthRandom random, float start, float gain)
        {
            float centerHz = random.Range(1800f, 4200f);
            SynthVoices.AddNoise(buffer, random, start, 0.012f, FilterKind.BandPass, centerHz, centerHz, 3f, 2.2f * gain, Envelope.Percussive(0.0001f, random.Range(0.004f, 0.009f)));
            SynthVoices.AddTone(buffer, start, 0.012f, Waveform.Sine, 300f, 260f, 0.12f * gain, Envelope.Percussive(0.0002f, 0.01f));
        }

        private static void AddCrackle(SampleBuffer buffer, SynthRandom random, float start, float gain)
        {
            SynthVoices.AddNoise(buffer, random, start, 0.006f, FilterKind.HighPass, 2500f, 2500f, 0.7f, gain, Envelope.Percussive(0.0001f, 0.003f));
        }
    }
}
