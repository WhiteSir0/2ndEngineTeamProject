using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class GameplaySounds
    {
        public static SampleBuffer Jump()
        {
            var buffer = SampleBuffer.Create(0.14f);
            SynthVoices.AddTone(buffer, 0f, 0.12f, Waveform.Square, 320f, 760f, 0.32f, Envelope.Percussive(0.002f, 0.1f), 0.25f);
            return buffer;
        }

        public static SampleBuffer Land(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.08f);
            SynthVoices.AddTone(buffer, 0f, 0.07f, Waveform.Sine, 150f, 70f, 0.5f, Envelope.Percussive(0.001f, 0.06f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.04f, FilterKind.LowPass, 900f, 300f, 0.5f, 0.4f, Envelope.Percussive(0.0005f, 0.03f));
            return buffer;
        }

        public static SampleBuffer Dash(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.2f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.18f, FilterKind.BandPass, 2600f, 500f, 0.8f, 0.7f, Envelope.Percussive(0.004f, 0.16f));
            SynthVoices.AddTone(buffer, 0f, 0.12f, Waveform.Saw, 220f, 110f, 0.18f, Envelope.Percussive(0.002f, 0.1f));
            return buffer;
        }

        public static SampleBuffer Slash(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.13f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.11f, FilterKind.HighPass, 5200f, 1400f, 0.6f, 0.8f, Envelope.Percussive(0.003f, 0.09f));
            SynthVoices.AddTone(buffer, 0f, 0.05f, Waveform.Square, 1500f, 900f, 0.14f, Envelope.Percussive(0.001f, 0.04f), 0.3f);
            return buffer;
        }

        public static SampleBuffer Hit(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.12f);
            SynthVoices.AddTone(buffer, 0f, 0.09f, Waveform.Square, 980f, 180f, 0.32f, Envelope.Percussive(0.0005f, 0.08f), 0.4f);
            SynthVoices.AddNoise(buffer, random, 0f, 0.05f, FilterKind.BandPass, 3000f, 900f, 0.7f, 0.7f, Envelope.Percussive(0.0003f, 0.04f));
            return buffer;
        }

        public static SampleBuffer Hurt()
        {
            var buffer = SampleBuffer.Create(0.28f);
            SynthVoices.AddTone(buffer, 0f, 0.1f, Waveform.Square, 520f, 300f, 0.3f, Envelope.Percussive(0.001f, 0.09f), 0.35f);
            SynthVoices.AddTone(buffer, 0.1f, 0.16f, Waveform.Square, 300f, 150f, 0.3f, Envelope.Percussive(0.001f, 0.15f), 0.35f);
            SynthVoices.AddTone(buffer, 0f, 0.26f, Waveform.Triangle, 140f, 90f, 0.25f, Envelope.Percussive(0.002f, 0.24f));
            return buffer;
        }

        public static SampleBuffer EnemyDie(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.36f);
            float[] notes = { 76f, 71f, 64f, 59f };
            for (int i = 0; i < notes.Length; i++)
            {
                float hz = Pitch.NoteToHz((int)notes[i]);
                SynthVoices.AddTone(buffer, i * 0.06f, 0.07f, Waveform.Square, hz, hz * 0.94f, 0.24f, Envelope.Percussive(0.001f, 0.06f), 0.5f);
            }

            SynthVoices.AddNoise(buffer, random, 0.04f, 0.3f, FilterKind.LowPass, 3000f, 400f, 0.4f, 0.45f, Envelope.Percussive(0.002f, 0.28f));
            return buffer;
        }

        public static SampleBuffer Shoot()
        {
            var buffer = SampleBuffer.Create(0.1f);
            SynthVoices.AddTone(buffer, 0f, 0.09f, Waveform.Square, 1300f, 420f, 0.26f, Envelope.Percussive(0.001f, 0.08f), 0.25f);
            return buffer;
        }

        public static SampleBuffer Spawn(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.36f);
            SynthVoices.AddTone(buffer, 0f, 0.3f, Waveform.Triangle, 180f, 900f, 0.25f, Envelope.Adsr(0.01f, 0.05f, 0.7f, 0.24f, 0.05f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.32f, FilterKind.BandPass, 400f, 4000f, 0.8f, 0.35f, Envelope.Adsr(0.02f, 0.05f, 0.6f, 0.25f, 0.05f));
            return buffer;
        }

        public static SampleBuffer Shockwave(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(0.6f);
            SynthVoices.AddTone(buffer, 0f, 0.5f, Waveform.Sine, 160f, 38f, 0.7f, Envelope.Percussive(0.002f, 0.48f));
            SynthVoices.AddNoise(buffer, random, 0f, 0.45f, FilterKind.LowPass, 5000f, 200f, 0.3f, 0.55f, Envelope.Percussive(0.002f, 0.42f));
            SynthVoices.AddTone(buffer, 0f, 0.2f, Waveform.Square, 900f, 120f, 0.15f, Envelope.Percussive(0.001f, 0.18f), 0.3f);
            return buffer;
        }

        public static SampleBuffer PowerUp()
        {
            var buffer = SampleBuffer.Create(0.42f);
            int[] notes = { 72, 76, 79, 84, 88 };
            for (int i = 0; i < notes.Length; i++)
            {
                float hz = Pitch.NoteToHz(notes[i]);
                SynthVoices.AddTone(buffer, i * 0.05f, 0.08f, Waveform.Square, hz, hz, 0.22f, Envelope.Percussive(0.001f, 0.07f), 0.25f);
            }

            SynthVoices.AddTone(buffer, 0.25f, 0.15f, Waveform.Triangle, Pitch.NoteToHz(96), Pitch.NoteToHz(96), 0.18f, Envelope.Percussive(0.002f, 0.14f));
            return buffer;
        }

        public static SampleBuffer Install()
        {
            var buffer = SampleBuffer.Create(0.7f);
            SynthVoices.AddFmNote(buffer, 0f, 0.3f, Pitch.NoteToHz(79), 0.3f, Envelope.Percussive(0.002f, 0.28f), FmTimbre.Bell);
            SynthVoices.AddFmNote(buffer, 0.12f, 0.5f, Pitch.NoteToHz(86), 0.3f, Envelope.Percussive(0.002f, 0.45f), FmTimbre.Bell);
            SynthVoices.AddReverbTail(buffer, 0.2f);
            SynthVoices.FadeOut(buffer, 0.1f);
            return buffer;
        }

        public static SampleBuffer Alarm()
        {
            var buffer = SampleBuffer.Create(0.7f);
            for (int i = 0; i < 4; i++)
            {
                float hz = i % 2 == 0 ? 880f : 660f;
                SynthVoices.AddTone(buffer, i * 0.15f, 0.14f, Waveform.Square, hz, hz, 0.22f, Envelope.Adsr(0.003f, 0.02f, 0.8f, 0.11f, 0.02f), 0.5f);
            }

            return buffer;
        }

        public static SampleBuffer Victory()
        {
            var buffer = SampleBuffer.Create(1.3f);
            int[] notes = { 72, 76, 79, 84 };
            for (int i = 0; i < notes.Length; i++)
            {
                float length = i == notes.Length - 1 ? 0.7f : 0.14f;
                SynthVoices.AddFmNote(buffer, i * 0.13f, length, Pitch.NoteToHz(notes[i]), 0.3f, Envelope.Percussive(0.003f, length * 0.9f), FmTimbre.ElectricPiano);
                SynthVoices.AddTone(buffer, i * 0.13f, length, Waveform.Square, Pitch.NoteToHz(notes[i] - 12), Pitch.NoteToHz(notes[i] - 12), 0.1f, Envelope.Percussive(0.003f, length * 0.8f), 0.25f);
            }

            SynthVoices.AddReverbTail(buffer, 0.25f);
            SynthVoices.FadeOut(buffer, 0.15f);
            return buffer;
        }
    }
}
