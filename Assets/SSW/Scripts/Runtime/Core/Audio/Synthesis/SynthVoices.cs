using System;

namespace SSW.Core.Audio.Synthesis
{
    internal static class SynthVoices
    {
        private const float EndFadeSeconds = 0.003f;
        private const float PadDetuneCents = 8f;
        private const float FlatResonance = 0.7071f;
        private const float ReverbFeedback = 0.55f;
        private const float ReverbDamping = 0.35f;
        private static readonly float[] ReverbDelaySeconds = { 0.0731f, 0.1093f, 0.1517f };

        public static void AddTone(
            SampleBuffer buffer,
            float start,
            float length,
            Waveform waveform,
            float fromHz,
            float toHz,
            float gain,
            Envelope envelope,
            float pulseWidth = 0.5f)
        {
            var oscillator = new Oscillator(waveform, buffer.SampleRate, pulseWidth);
            int first = buffer.IndexAt(start);
            int count = buffer.IndexAt(start + length) - first;
            float secondsPerSample = 1f / buffer.SampleRate;

            for (int i = 0; i < count; i++)
            {
                float time = i * secondsPerSample;
                float frequency = Pitch.Glide(fromHz, toHz, time / length);
                buffer.Add(first + i, oscillator.Next(frequency) * gain * Shape(envelope, time, length));
            }
        }

        public static void AddNoise(
            SampleBuffer buffer,
            SynthRandom random,
            float start,
            float length,
            FilterKind filter,
            float fromHz,
            float toHz,
            float resonance,
            float gain,
            Envelope envelope)
        {
            var noiseFilter = new StateVariableFilter(buffer.SampleRate, filter);
            int first = buffer.IndexAt(start);
            int count = buffer.IndexAt(start + length) - first;
            float secondsPerSample = 1f / buffer.SampleRate;

            for (int i = 0; i < count; i++)
            {
                float time = i * secondsPerSample;
                float cutoff = Pitch.Glide(fromHz, toHz, time / length);
                float filtered = noiseFilter.Process(random.NextSigned(), cutoff, resonance);
                buffer.Add(first + i, filtered * gain * Shape(envelope, time, length));
            }
        }

        public static void AddFmNote(
            SampleBuffer buffer,
            float start,
            float length,
            float hz,
            float gain,
            Envelope envelope,
            FmTimbre timbre)
        {
            var oscillator = new FmOscillator(buffer.SampleRate);
            int first = buffer.IndexAt(start);
            int count = buffer.IndexAt(start + length) - first;
            float secondsPerSample = 1f / buffer.SampleRate;

            for (int i = 0; i < count; i++)
            {
                float time = i * secondsPerSample;
                float index = timbre.Index * MathF.Exp(-time / timbre.IndexDecaySeconds);
                float value = oscillator.Next(hz, timbre.Ratio, index);
                buffer.Add(first + i, value * gain * Shape(envelope, time, length));
            }
        }

        public static void AddPadNote(
            SampleBuffer buffer,
            SynthRandom random,
            float start,
            float length,
            float hz,
            float gain,
            Envelope envelope,
            float fromCutoffHz,
            float toCutoffHz)
        {
            var low = new Oscillator(Waveform.Saw, buffer.SampleRate, initialPhase: random.NextFloat());
            var center = new Oscillator(Waveform.Saw, buffer.SampleRate, initialPhase: random.NextFloat());
            var high = new Oscillator(Waveform.Saw, buffer.SampleRate, initialPhase: random.NextFloat());
            var tone = new StateVariableFilter(buffer.SampleRate, FilterKind.LowPass);
            float lowHz = Pitch.Detune(hz, -PadDetuneCents);
            float highHz = Pitch.Detune(hz, PadDetuneCents);
            int first = buffer.IndexAt(start);
            int count = buffer.IndexAt(start + length) - first;
            float secondsPerSample = 1f / buffer.SampleRate;

            for (int i = 0; i < count; i++)
            {
                float time = i * secondsPerSample;
                float raw = (low.Next(lowHz) + center.Next(hz) + high.Next(highHz)) / 3f;
                float cutoff = Pitch.Glide(fromCutoffHz, toCutoffHz, time / length);
                float filtered = tone.Process(raw, cutoff, FlatResonance);
                buffer.Add(first + i, filtered * gain * Shape(envelope, time, length));
            }
        }

        public static void ApplyLowPass(SampleBuffer buffer, float cutoffHz)
        {
            var filter = new StateVariableFilter(buffer.SampleRate, FilterKind.LowPass);
            float[] samples = buffer.Samples;
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = filter.Process(samples[i], cutoffHz, FlatResonance);
            }
        }

        public static void ApplyGentleLowPass(SampleBuffer buffer, float cutoffHz)
        {
            var filter = new OnePoleLowPass(buffer.SampleRate, cutoffHz);
            float[] samples = buffer.Samples;
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = filter.Process(samples[i]);
            }
        }

        public static void AddReverbTail(SampleBuffer buffer, float mix)
        {
            var delays = new FeedbackDelay[ReverbDelaySeconds.Length];
            for (int d = 0; d < delays.Length; d++)
            {
                int delaySamples = (int)(ReverbDelaySeconds[d] * buffer.SampleRate);
                delays[d] = new FeedbackDelay(delaySamples, ReverbFeedback, ReverbDamping);
            }

            float wetGain = mix / delays.Length;
            float[] samples = buffer.Samples;
            for (int i = 0; i < samples.Length; i++)
            {
                float dry = samples[i];
                float wet = 0f;
                for (int d = 0; d < delays.Length; d++)
                {
                    wet += delays[d].Process(dry);
                }

                samples[i] = dry + wet * wetGain;
            }
        }

        public static void FadeOut(SampleBuffer buffer, float seconds)
        {
            float[] samples = buffer.Samples;
            int fadeLength = Math.Min(samples.Length, (int)(seconds * buffer.SampleRate));
            int fadeStart = samples.Length - fadeLength;
            for (int i = 0; i < fadeLength; i++)
            {
                float remaining = 1f - (i + 1f) / fadeLength;
                samples[fadeStart + i] *= remaining * remaining;
            }
        }

        private static float Shape(Envelope envelope, float time, float length)
        {
            return envelope.Evaluate(time) * Envelope.EndFade(time, length, EndFadeSeconds);
        }
    }
}
