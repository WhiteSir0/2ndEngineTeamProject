using System;
using NUnit.Framework;
using SSW.Core.Audio.Synthesis;

namespace SSW.Tests.Core
{
    public sealed class SynthesisPrimitiveTests
    {
        private const int SampleRate = 44100;

        [Test]
        public void Oscillator_ProducesRequestedFrequencyWithinUnitRange()
        {
            foreach (Waveform waveform in Enum.GetValues(typeof(Waveform)))
            {
                var oscillator = new Oscillator(waveform, SampleRate, initialPhase: 0.1f);
                float previous = oscillator.Next(100f);
                float peak = MathF.Abs(previous);
                int crossings = 0;

                for (int i = 1; i < SampleRate; i++)
                {
                    float current = oscillator.Next(100f);
                    peak = Math.Max(peak, MathF.Abs(current));
                    if (previous < 0f && current >= 0f)
                    {
                        crossings++;
                    }

                    previous = current;
                }

                Assert.That(crossings, Is.InRange(99, 101), waveform.ToString());
                Assert.That(peak, Is.LessThanOrEqualTo(1.0001f), waveform.ToString());
            }
        }

        [Test]
        public void Envelope_Percussive_PeaksAfterAttackAndFallsSixtyDecibelsAfterDecay()
        {
            Envelope envelope = Envelope.Percussive(0.01f, 0.1f);

            Assert.That(envelope.Evaluate(-0.01f), Is.EqualTo(0f));
            Assert.That(envelope.Evaluate(0f), Is.EqualTo(0f));
            Assert.That(envelope.Evaluate(0.01f), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(envelope.Evaluate(0.11f), Is.EqualTo(0.001f).Within(1e-4f));
        }

        [Test]
        public void Envelope_Adsr_HoldsSustainUntilGateThenReleases()
        {
            Envelope envelope = Envelope.Adsr(0.01f, 0.05f, 0.5f, 0.5f, 0.2f);

            Assert.That(envelope.Evaluate(0.4f), Is.EqualTo(0.5f).Within(1e-3f));
            Assert.That(envelope.Evaluate(0.7f), Is.EqualTo(0.0005f).Within(1e-4f));
        }

        [Test]
        public void StateVariableFilter_LowPass_PassesLowAndRejectsHighFrequencies()
        {
            float lowGain = MeasureGain(FilterKind.LowPass, 100f, 500f);
            float highGain = MeasureGain(FilterKind.LowPass, 8000f, 500f);

            Assert.That(lowGain, Is.GreaterThan(0.9f));
            Assert.That(highGain, Is.LessThan(0.05f));
        }

        [Test]
        public void StateVariableFilter_HighPass_RejectsLowFrequencies()
        {
            float lowGain = MeasureGain(FilterKind.HighPass, 100f, 4000f);
            float highGain = MeasureGain(FilterKind.HighPass, 12000f, 4000f);

            Assert.That(lowGain, Is.LessThan(0.05f));
            Assert.That(highGain, Is.GreaterThan(0.9f));
        }

        [Test]
        public void StateVariableFilter_BandPass_HasUnityGainAtCenter()
        {
            Assert.That(MeasureGain(FilterKind.BandPass, 1000f, 1000f), Is.EqualTo(1f).Within(0.05f));
        }

        [Test]
        public void OnePoleLowPass_SettlesOnConstantInput()
        {
            var filter = new OnePoleLowPass(SampleRate, 100f);
            float output = 0f;
            for (int i = 0; i < SampleRate; i++)
            {
                output = filter.Process(1f);
            }

            Assert.That(output, Is.EqualTo(1f).Within(1e-3f));
        }

        [Test]
        public void FeedbackDelay_RepeatsImpulseWithDecayingEchoes()
        {
            var delay = new FeedbackDelay(10, 0.5f, 0f);
            var output = new float[35];
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = delay.Process(i == 0 ? 1f : 0f);
            }

            Assert.That(output[0], Is.EqualTo(0f));
            Assert.That(output[10], Is.EqualTo(1f));
            Assert.That(output[20], Is.EqualTo(0.5f));
            Assert.That(output[30], Is.EqualTo(0.25f));
            Assert.That(output[15], Is.EqualTo(0f));
        }

        [Test]
        public void SynthRandom_WithSameSeed_RepeatsSequenceInUnitRange()
        {
            var first = new SynthRandom(42);
            var second = new SynthRandom(42);

            for (int i = 0; i < 1000; i++)
            {
                float value = first.NextFloat();
                Assert.That(value, Is.EqualTo(second.NextFloat()));
                Assert.That(value, Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
            }
        }

        [Test]
        public void SampleBuffer_ToSeamlessLoop_KeepsRequestedLength()
        {
            var buffer = new SampleBuffer(SampleRate, 1.1f);
            var oscillator = new Oscillator(Waveform.Sine, SampleRate);
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer.Add(i, oscillator.Next(37f));
            }

            SampleBuffer loop = buffer.ToSeamlessLoop(1f, 0.05f);

            Assert.That(loop.Length, Is.EqualTo(SampleRate));
            Assert.That(Math.Abs(loop.Samples[0] - loop.Samples[loop.Length - 1]), Is.LessThan(0.01f));
        }

        private static float MeasureGain(FilterKind kind, float signalHz, float cutoffHz)
        {
            var filter = new StateVariableFilter(SampleRate, kind);
            var oscillator = new Oscillator(Waveform.Sine, SampleRate);
            int settle = SampleRate / 4;
            double inputEnergy = 0d;
            double outputEnergy = 0d;

            for (int i = 0; i < SampleRate / 2; i++)
            {
                float input = oscillator.Next(signalHz);
                float output = filter.Process(input, cutoffHz, 0.7071f);
                if (i < settle)
                {
                    continue;
                }

                inputEnergy += input * input;
                outputEnergy += output * output;
            }

            return (float)Math.Sqrt(outputEnergy / inputEnergy);
        }
    }
}
