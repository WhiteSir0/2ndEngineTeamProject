using System;

namespace SSW.Core.Audio.Synthesis
{
    internal static class Pitch
    {
        private const float ReferenceHz = 440f;
        private const int ReferenceNote = 69;

        public static float NoteToHz(int midiNote)
        {
            return ReferenceHz * MathF.Pow(2f, (midiNote - ReferenceNote) / 12f);
        }

        public static float Detune(float hz, float cents)
        {
            return hz * MathF.Pow(2f, cents / 1200f);
        }

        public static float Glide(float fromHz, float toHz, float progress)
        {
            return fromHz * MathF.Pow(toHz / fromHz, Math.Clamp(progress, 0f, 1f));
        }
    }
}
