using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class JingleSounds
    {
        private static readonly int[] StartupFirstChord = { 49, 53, 56, 60, 63 };
        private static readonly int[] StartupSecondChord = { 51, 55, 58, 65 };
        private static readonly int[] StartupHomeChord = { 44, 51, 55, 58, 60 };
        private static readonly int[] StartupArpeggio = { 68, 72, 75, 79, 82, 84 };
        private static readonly int[] LogonArpeggio = { 76, 80, 83, 88 };
        private static readonly int[] LogonChord = { 64, 68, 71 };
        private static readonly int[] ShutdownMelody = { 75, 72, 68, 65 };
        private static readonly float[] ShutdownMelodyTimes = { 0.05f, 0.28f, 0.53f, 0.86f };
        private static readonly int[] ShutdownChord = { 53, 56, 60, 63, 67 };

        public static SampleBuffer Startup(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(3.8f);
            AddChord(buffer, random, StartupFirstChord, 37, 0f, 1.05f, 0.6f, 380f, 1500f);
            AddChord(buffer, random, StartupSecondChord, 39, 0.9f, 0.75f, 0.6f, 600f, 1900f);
            AddChord(buffer, random, StartupHomeChord, 32, 1.6f, 1.2f, 1.1f, 700f, 2600f);
            SynthVoices.AddNoise(buffer, random, 0f, 1.7f, FilterKind.BandPass, 300f, 3000f, 0.8f, 0.12f, Envelope.Percussive(1.2f, 0.6f));

            for (int i = 0; i < StartupArpeggio.Length; i++)
            {
                float start = 1.62f + i * 0.11f;
                SynthVoices.AddFmNote(buffer, start, 1.2f, Pitch.NoteToHz(StartupArpeggio[i]), 0.16f, Envelope.Percussive(0.003f, 1.1f), FmTimbre.Glass);
            }

            SynthVoices.AddFmNote(buffer, 2.35f, 1.3f, Pitch.NoteToHz(87), 0.08f, Envelope.Percussive(0.004f, 1.2f), FmTimbre.Bell);
            SynthVoices.AddReverbTail(buffer, 0.35f);
            SynthVoices.FadeOut(buffer, 0.5f);
            return buffer;
        }

        public static SampleBuffer Logon(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(1.3f);
            for (int i = 0; i < LogonArpeggio.Length; i++)
            {
                SynthVoices.AddFmNote(buffer, i * 0.07f, 0.9f, Pitch.NoteToHz(LogonArpeggio[i]), 0.2f, Envelope.Percussive(0.002f, 0.7f), FmTimbre.Glass);
            }

            for (int i = 0; i < LogonChord.Length; i++)
            {
                float hz = Pitch.NoteToHz(LogonChord[i]);
                SynthVoices.AddPadNote(buffer, random, 0.18f, 0.95f, hz, 0.12f, Envelope.Adsr(0.12f, 0.3f, 0.6f, 0.5f, 0.45f), 900f, 2200f);
            }

            SynthVoices.AddReverbTail(buffer, 0.3f);
            SynthVoices.FadeOut(buffer, 0.2f);
            return buffer;
        }

        public static SampleBuffer Shutdown(SynthRandom random)
        {
            var buffer = SampleBuffer.Create(2.7f);
            AddChord(buffer, random, ShutdownChord, 41, 0f, 1.9f, 0.7f, 2000f, 350f);

            for (int i = 0; i < ShutdownMelody.Length; i++)
            {
                bool isLast = i == ShutdownMelody.Length - 1;
                float decay = isLast ? 1.3f : 0.6f;
                SynthVoices.AddFmNote(buffer, ShutdownMelodyTimes[i], decay + 0.1f, Pitch.NoteToHz(ShutdownMelody[i]), 0.28f, Envelope.Percussive(0.004f, decay), FmTimbre.ElectricPiano);
            }

            SynthVoices.AddReverbTail(buffer, 0.35f);
            SynthVoices.FadeOut(buffer, 0.4f);
            return buffer;
        }

        private static void AddChord(
            SampleBuffer buffer,
            SynthRandom random,
            int[] notes,
            int bassNote,
            float start,
            float gate,
            float release,
            float fromCutoffHz,
            float toCutoffHz)
        {
            Envelope padEnvelope = Envelope.Adsr(0.35f, 0.5f, 0.75f, gate, release);
            float length = gate + release;
            for (int i = 0; i < notes.Length; i++)
            {
                SynthVoices.AddPadNote(buffer, random, start, length, Pitch.NoteToHz(notes[i]), 0.1f, padEnvelope, fromCutoffHz, toCutoffHz);
            }

            float bassHz = Pitch.NoteToHz(bassNote);
            SynthVoices.AddTone(buffer, start, length, Waveform.Sine, bassHz, bassHz, 0.16f, padEnvelope);
        }
    }
}
