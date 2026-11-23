using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class AlertSounds
    {
        private const float AlertReverbMix = 0.22f;

        public static SampleBuffer Notify()
        {
            var buffer = SampleBuffer.Create(0.8f);
            SynthVoices.AddFmNote(buffer, 0f, 0.6f, Pitch.NoteToHz(81), 0.35f, Envelope.Percussive(0.002f, 0.5f), FmTimbre.Glass);
            SynthVoices.AddFmNote(buffer, 0.09f, 0.65f, Pitch.NoteToHz(88), 0.35f, Envelope.Percussive(0.002f, 0.55f), FmTimbre.Glass);
            return Finish(buffer);
        }

        public static SampleBuffer Warning()
        {
            var buffer = SampleBuffer.Create(0.8f);
            SynthVoices.AddFmNote(buffer, 0f, 0.3f, Pitch.NoteToHz(86), 0.3f, Envelope.Percussive(0.002f, 0.25f), FmTimbre.ElectricPiano);
            SynthVoices.AddFmNote(buffer, 0.13f, 0.3f, Pitch.NoteToHz(86), 0.3f, Envelope.Percussive(0.002f, 0.25f), FmTimbre.ElectricPiano);
            SynthVoices.AddFmNote(buffer, 0.26f, 0.45f, Pitch.NoteToHz(79), 0.32f, Envelope.Percussive(0.002f, 0.4f), FmTimbre.ElectricPiano);
            SynthVoices.AddTone(buffer, 0.26f, 0.4f, Waveform.Triangle, Pitch.NoteToHz(67), Pitch.NoteToHz(67), 0.15f, Envelope.Percussive(0.004f, 0.35f));
            return Finish(buffer);
        }

        public static SampleBuffer Error()
        {
            var buffer = SampleBuffer.Create(0.75f);
            float firstHz = Pitch.NoteToHz(77);
            float secondHz = Pitch.NoteToHz(71);
            SynthVoices.AddFmNote(buffer, 0f, 0.18f, firstHz, 0.3f, Envelope.Adsr(0.003f, 0.08f, 0.6f, 0.12f, 0.05f), FmTimbre.Brass);
            SynthVoices.AddFmNote(buffer, 0.15f, 0.5f, secondHz, 0.32f, Envelope.Adsr(0.004f, 0.1f, 0.5f, 0.22f, 0.2f), FmTimbre.Brass);
            SynthVoices.AddTone(buffer, 0.15f, 0.5f, Waveform.Triangle, secondHz * 0.5f, secondHz * 0.5f, 0.15f, Envelope.Adsr(0.004f, 0.1f, 0.6f, 0.22f, 0.2f));
            return Finish(buffer);
        }

        public static SampleBuffer Deny()
        {
            var buffer = SampleBuffer.Create(0.26f);
            AddBuzz(buffer, 0f);
            AddBuzz(buffer, 0.12f);
            SynthVoices.ApplyLowPass(buffer, 2200f);
            return buffer;
        }

        private static void AddBuzz(SampleBuffer buffer, float start)
        {
            Envelope envelope = Envelope.Adsr(0.003f, 0.02f, 0.85f, 0.075f, 0.015f);
            SynthVoices.AddTone(buffer, start, 0.1f, Waveform.Saw, 116f, 112f, 0.3f, envelope);
            SynthVoices.AddTone(buffer, start, 0.1f, Waveform.Square, 122.5f, 118f, 0.22f, envelope);
        }

        private static SampleBuffer Finish(SampleBuffer buffer)
        {
            SynthVoices.AddReverbTail(buffer, AlertReverbMix);
            SynthVoices.FadeOut(buffer, 0.12f);
            return buffer;
        }
    }
}
