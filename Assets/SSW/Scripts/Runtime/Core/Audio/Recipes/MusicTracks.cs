using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio.Recipes
{
    internal static class MusicTracks
    {
        private const float LoopTailSeconds = 0.6f;
        private const float CrossfadeSeconds = 0.12f;

        public static SampleBuffer Desktop(SynthRandom random)
        {
            float bpm = 118f;
            float step = 60f / bpm / 4f;
            int steps = 128;
            float loopSeconds = steps * step;
            SampleBuffer buffer = SampleBuffer.Create(loopSeconds + LoopTailSeconds);

            int[][] chords =
            {
                new[] { 53, 57, 60, 64 },
                new[] { 55, 59, 62, 64 },
                new[] { 52, 55, 59, 62 },
                new[] { 57, 60, 64, 67 },
                new[] { 50, 53, 57, 60 },
                new[] { 55, 59, 62, 65 },
                new[] { 48, 52, 55, 59 },
                new[] { 48, 52, 55, 58 }
            };
            int[] bassRoots = { 41, 43, 40, 45, 38, 43, 36, 36 };
            int[] melody =
            {
                72, 0, 74, 0, 76, 0, 72, 0, 79, 0, 0, 76, 74, 0, 72, 0,
                71, 0, 72, 0, 74, 0, 71, 0, 76, 0, 0, 74, 72, 0, 67, 0,
                71, 0, 74, 0, 76, 0, 79, 0, 76, 0, 74, 0, 71, 0, 0, 0,
                72, 0, 76, 0, 79, 0, 81, 0, 79, 0, 76, 0, 72, 0, 0, 0,
                74, 0, 77, 0, 81, 0, 79, 0, 77, 0, 76, 0, 74, 0, 72, 0,
                71, 0, 74, 0, 79, 0, 77, 0, 74, 0, 72, 0, 71, 0, 67, 0,
                72, 0, 76, 0, 79, 0, 84, 0, 81, 0, 79, 0, 76, 0, 74, 0,
                72, 0, 0, 74, 76, 0, 79, 0, 76, 0, 74, 0, 72, 0, 0, 0
            };

            for (int bar = 0; bar < 8; bar++)
            {
                float barStart = bar * 16 * step;
                AddChordFm(buffer, barStart, 15.5f * step, chords[bar], 0.14f, FmTimbre.ElectricPiano);
                AddChordFm(buffer, barStart + 10 * step, 5.5f * step, chords[bar], 0.08f, FmTimbre.ElectricPiano);

                int root = bassRoots[bar];
                AddBass(buffer, barStart, 3.5f * step, root, Waveform.Triangle, 0.34f);
                AddBass(buffer, barStart + 6 * step, 2f * step, root + 12, Waveform.Triangle, 0.24f);
                AddBass(buffer, barStart + 8 * step, 3.5f * step, root, Waveform.Triangle, 0.32f);
                AddBass(buffer, barStart + 14 * step, 1.8f * step, root + 7, Waveform.Triangle, 0.24f);

                for (int s = 0; s < 16; s++)
                {
                    float t = barStart + s * step;
                    if (s == 0 || s == 10)
                    {
                        AddKick(buffer, t, 0.36f);
                    }

                    if (s == 4 || s == 12)
                    {
                        AddSoftRim(buffer, random, t, 0.16f);
                    }

                    if (s % 2 == 0)
                    {
                        AddHat(buffer, random, t, s % 4 == 2 ? 0.09f : 0.05f, 0.035f);
                    }
                }
            }

            for (int i = 0; i < steps; i++)
            {
                int note = melody[i];
                if (note > 0)
                {
                    SynthVoices.AddFmNote(buffer, i * step, 2.2f * step, Pitch.NoteToHz(note), 0.19f, Envelope.Percussive(0.008f, 0.26f), FmTimbre.Glass);
                }
            }

            SynthVoices.AddReverbTail(buffer, 0.14f);
            SynthVoices.ApplyGentleLowPass(buffer, 6500f);
            return buffer.ToSeamlessLoop(loopSeconds, CrossfadeSeconds);
        }

        public static SampleBuffer Battle(SynthRandom random)
        {
            float bpm = 140f;
            float step = 60f / bpm / 4f;
            int steps = 128;
            float loopSeconds = steps * step;
            SampleBuffer buffer = SampleBuffer.Create(loopSeconds + LoopTailSeconds);

            int[][] chords =
            {
                new[] { 50, 53, 57 },
                new[] { 46, 50, 53 },
                new[] { 48, 52, 55 },
                new[] { 45, 48, 52 },
                new[] { 50, 53, 57 },
                new[] { 46, 50, 53 },
                new[] { 43, 46, 50 },
                new[] { 45, 49, 52 }
            };
            int[] bassRoots = { 38, 34, 36, 33, 38, 34, 31, 33 };
            int[] lead =
            {
                74, 0, 77, 0, 81, 0, 79, 77, 74, 0, 72, 0, 74, 0, 0, 0,
                70, 0, 74, 0, 77, 0, 74, 0, 72, 0, 70, 0, 69, 0, 0, 0,
                72, 0, 76, 0, 79, 0, 76, 74, 72, 0, 74, 0, 76, 0, 0, 0,
                69, 0, 72, 0, 76, 0, 74, 72, 69, 0, 67, 0, 69, 0, 0, 0,
                74, 0, 77, 81, 86, 0, 84, 81, 79, 0, 77, 0, 74, 0, 77, 0,
                70, 0, 74, 77, 82, 0, 81, 77, 74, 0, 72, 0, 70, 0, 0, 0,
                79, 0, 77, 0, 74, 0, 70, 0, 74, 0, 77, 0, 79, 0, 81, 0,
                81, 0, 79, 76, 73, 0, 76, 0, 79, 0, 81, 0, 85, 0, 0, 0
            };

            for (int bar = 0; bar < 8; bar++)
            {
                float barStart = bar * 16 * step;
                int root = bassRoots[bar];
                int[] chord = chords[bar];
                for (int s = 0; s < 16; s++)
                {
                    float t = barStart + s * step;
                    if (s == 0 || s == 6 || s == 8 || (bar % 2 == 1 && s == 14))
                    {
                        AddKick(buffer, t, 0.5f);
                    }

                    if (s == 4 || s == 12)
                    {
                        AddSnare(buffer, random, t, 0.34f);
                    }

                    AddHat(buffer, random, t, s % 4 == 2 ? 0.13f : 0.06f, s % 4 == 2 ? 0.05f : 0.025f);

                    if (s % 2 == 0)
                    {
                        int bassNote = s % 4 == 2 ? root + 12 : root;
                        AddBass(buffer, t, 1.8f * step, bassNote, Waveform.Saw, 0.25f);
                    }

                    int arpNote = chord[s % chord.Length] + 12;
                    SynthVoices.AddTone(buffer, t, 0.85f * step, Waveform.Square, Pitch.NoteToHz(arpNote), Pitch.NoteToHz(arpNote), 0.075f, Envelope.Percussive(0.004f, 0.08f), 0.25f);
                }
            }

            for (int i = 0; i < steps; i++)
            {
                int note = lead[i];
                if (note > 0)
                {
                    float hz = Pitch.NoteToHz(note);
                    SynthVoices.AddTone(buffer, i * step, 1.8f * step, Waveform.Square, hz, hz, 0.21f, Envelope.Adsr(0.006f, 0.06f, 0.65f, 1.3f * step, 0.07f), 0.25f);
                }
            }

            SynthVoices.ApplyGentleLowPass(buffer, 7600f);
            return buffer.ToSeamlessLoop(loopSeconds, CrossfadeSeconds);
        }

        public static SampleBuffer Boss(SynthRandom random)
        {
            float bpm = 152f;
            float step = 60f / bpm / 4f;
            int steps = 128;
            float loopSeconds = steps * step;
            SampleBuffer buffer = SampleBuffer.Create(loopSeconds + LoopTailSeconds);

            int[][] chords =
            {
                new[] { 52, 55, 59 },
                new[] { 48, 52, 55 },
                new[] { 50, 54, 57 },
                new[] { 47, 50, 54 },
                new[] { 52, 55, 59 },
                new[] { 48, 52, 55 },
                new[] { 45, 48, 52 },
                new[] { 47, 51, 54 }
            };
            int[] bassRoots = { 40, 36, 38, 35, 40, 36, 33, 35 };
            int[] lead =
            {
                76, 0, 79, 0, 83, 0, 82, 79, 76, 0, 74, 0, 76, 0, 79, 0,
                72, 0, 76, 0, 79, 0, 76, 74, 72, 0, 71, 0, 72, 0, 0, 0,
                74, 0, 78, 0, 81, 0, 78, 76, 74, 0, 72, 0, 74, 0, 78, 0,
                71, 0, 74, 0, 78, 0, 74, 0, 71, 0, 74, 78, 83, 0, 0, 0,
                88, 0, 86, 83, 79, 0, 83, 0, 86, 0, 83, 79, 76, 0, 79, 0,
                84, 0, 83, 79, 76, 0, 79, 0, 83, 0, 79, 76, 72, 0, 0, 0,
                81, 0, 79, 76, 72, 0, 76, 0, 81, 0, 84, 0, 83, 0, 81, 0,
                83, 0, 78, 0, 75, 0, 78, 0, 83, 0, 87, 0, 91, 0, 0, 0
            };

            for (int bar = 0; bar < 8; bar++)
            {
                float barStart = bar * 16 * step;
                int root = bassRoots[bar];
                AddChordFm(buffer, barStart, 6f * step, chords[bar], 0.12f, FmTimbre.Brass);
                AddChordFm(buffer, barStart + 10 * step, 5f * step, chords[bar], 0.09f, FmTimbre.Brass);
                for (int s = 0; s < 16; s++)
                {
                    float t = barStart + s * step;
                    if (s == 0 || s == 3 || s == 6 || s == 8 || s == 11 || s == 14)
                    {
                        AddKick(buffer, t, s % 4 == 0 ? 0.54f : 0.36f);
                    }

                    if (s == 4 || s == 12 || (bar == 7 && s == 15))
                    {
                        AddSnare(buffer, random, t, 0.38f);
                    }

                    AddHat(buffer, random, t, s % 2 == 0 ? 0.11f : 0.07f, 0.024f);
                    int bassNote = s % 4 == 2 ? root + 12 : s % 4 == 3 ? root + 7 : root;
                    AddBass(buffer, t, 0.9f * step, bassNote, Waveform.Saw, 0.24f);
                }
            }

            for (int i = 0; i < steps; i++)
            {
                int note = lead[i];
                if (note > 0)
                {
                    float hz = Pitch.NoteToHz(note);
                    SynthVoices.AddTone(buffer, i * step, 1.7f * step, Waveform.Square, hz, hz, 0.23f, Envelope.Adsr(0.004f, 0.05f, 0.7f, 1.2f * step, 0.06f), 0.3f);
                }
            }

            SynthVoices.ApplyGentleLowPass(buffer, 7800f);
            return buffer.ToSeamlessLoop(loopSeconds, CrossfadeSeconds);
        }

        public static SampleBuffer Principal(SynthRandom random)
        {
            float bpm = 154f;
            float step = 60f / bpm / 4f;
            int steps = 128;
            float loopSeconds = steps * step;
            SampleBuffer buffer = SampleBuffer.Create(loopSeconds + LoopTailSeconds);

            int[] chimeNotes = { 71, 67, 69, 62, 62, 69, 71, 67 };
            for (int c = 0; c < chimeNotes.Length; c++)
            {
                float t = c * 4 * step;
                SynthVoices.AddFmNote(buffer, t, 3.8f * step, Pitch.NoteToHz(chimeNotes[c]), 0.32f, Envelope.Percussive(0.005f, 0.55f), FmTimbre.Bell);
            }

            int[][] chords =
            {
                new[] { 55, 59, 62 },
                new[] { 50, 54, 57 },
                new[] { 52, 55, 59 },
                new[] { 48, 52, 55 },
                new[] { 55, 59, 62 },
                new[] { 47, 51, 54 },
                new[] { 48, 52, 55 },
                new[] { 47, 51, 54 }
            };
            int[] bassRoots = { 43, 38, 40, 36, 43, 35, 36, 35 };
            int[] lead =
            {
                0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                0, 0, 0, 0, 0, 0, 0, 0, 79, 0, 81, 0, 83, 0, 86, 0,
                88, 0, 86, 83, 79, 0, 83, 0, 88, 0, 86, 83, 79, 0, 76, 0,
                84, 0, 83, 79, 76, 0, 79, 0, 84, 0, 86, 0, 88, 0, 0, 0,
                91, 0, 88, 86, 83, 0, 86, 0, 91, 0, 88, 86, 83, 0, 79, 0,
                87, 0, 83, 78, 75, 0, 78, 0, 83, 0, 87, 0, 91, 0, 87, 0,
                84, 0, 83, 79, 76, 0, 79, 0, 86, 0, 84, 81, 78, 0, 81, 0,
                83, 0, 87, 0, 91, 0, 87, 83, 78, 0, 83, 0, 87, 0, 0, 0
            };

            for (int bar = 0; bar < 8; bar++)
            {
                float barStart = bar * 16 * step;
                int root = bassRoots[bar];
                int[] chord = chords[bar];
                AddChordFm(buffer, barStart, 7f * step, chord, 0.12f, FmTimbre.Brass);
                for (int s = 0; s < 16; s++)
                {
                    float t = barStart + s * step;
                    if (s == 0 || s == 3 || s == 6 || s == 8 || s == 10 || s == 14)
                    {
                        AddKick(buffer, t, s % 4 == 0 ? 0.56f : 0.36f);
                    }

                    if (s == 4 || s == 12 || (bar >= 2 && s == 15 && bar % 2 == 1))
                    {
                        AddSnare(buffer, random, t, 0.4f);
                    }

                    AddHat(buffer, random, t, s % 2 == 0 ? 0.12f : 0.07f, 0.024f);
                    int bassNote = s % 4 == 2 ? root + 12 : s % 4 == 1 ? root + 7 : root;
                    AddBass(buffer, t, 0.9f * step, bassNote, Waveform.Saw, 0.25f);

                    if (bar >= 2)
                    {
                        int arp = chord[s % chord.Length] + 12;
                        SynthVoices.AddTone(buffer, t, 0.8f * step, Waveform.Square, Pitch.NoteToHz(arp), Pitch.NoteToHz(arp), 0.08f, Envelope.Percussive(0.003f, 0.07f), 0.25f);
                    }
                }
            }

            for (int i = 0; i < steps; i++)
            {
                int note = lead[i];
                if (note > 0)
                {
                    float hz = Pitch.NoteToHz(note);
                    SynthVoices.AddTone(buffer, i * step, 1.7f * step, Waveform.Square, hz, hz, 0.24f, Envelope.Adsr(0.004f, 0.05f, 0.72f, 1.2f * step, 0.06f), 0.25f);
                }
            }

            SynthVoices.AddReverbTail(buffer, 0.1f);
            SynthVoices.ApplyGentleLowPass(buffer, 8000f);
            return buffer.ToSeamlessLoop(loopSeconds, CrossfadeSeconds);
        }

        private static void AddChordFm(SampleBuffer buffer, float start, float length, int[] notes, float gain, FmTimbre timbre)
        {
            float perNote = gain / notes.Length;
            Envelope env = Envelope.Adsr(0.015f, 0.18f, 0.55f, length * 0.75f, 0.2f);
            for (int i = 0; i < notes.Length; i++)
            {
                SynthVoices.AddFmNote(buffer, start, length, Pitch.NoteToHz(notes[i]), perNote, env, timbre);
            }
        }

        private static void AddBass(SampleBuffer buffer, float start, float length, int midiNote, Waveform wave, float gain)
        {
            float hz = Pitch.NoteToHz(midiNote);
            SynthVoices.AddTone(buffer, start, length, wave, hz, hz, gain, Envelope.Adsr(0.005f, 0.06f, 0.6f, length * 0.7f, 0.05f));
        }

        private static void AddKick(SampleBuffer buffer, float start, float gain)
        {
            SynthVoices.AddTone(buffer, start, 0.12f, Waveform.Sine, 155f, 44f, gain, Envelope.Percussive(0.002f, 0.1f));
        }

        private static void AddSnare(SampleBuffer buffer, SynthRandom random, float start, float gain)
        {
            SynthVoices.AddTone(buffer, start, 0.08f, Waveform.Triangle, 210f, 130f, gain * 0.55f, Envelope.Percussive(0.002f, 0.06f));
            SynthVoices.AddNoise(buffer, random, start, 0.11f, FilterKind.BandPass, 2600f, 1400f, 1.1f, gain, Envelope.Percussive(0.002f, 0.09f));
        }

        private static void AddSoftRim(SampleBuffer buffer, SynthRandom random, float start, float gain)
        {
            SynthVoices.AddNoise(buffer, random, start, 0.045f, FilterKind.BandPass, 1900f, 1200f, 1.6f, gain, Envelope.Percussive(0.001f, 0.035f));
        }

        private static void AddHat(SampleBuffer buffer, SynthRandom random, float start, float gain, float length)
        {
            SynthVoices.AddNoise(buffer, random, start, length, FilterKind.HighPass, 7200f, 8400f, 0.9f, gain, Envelope.Percussive(0.001f, length * 0.85f));
        }
    }
}
