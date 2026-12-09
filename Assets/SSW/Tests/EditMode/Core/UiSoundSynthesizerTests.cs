using System;
using NUnit.Framework;
using SSW.Core.Audio;

namespace SSW.Tests.Core
{
    public sealed class UiSoundSynthesizerTests
    {
        private const int Seed = 98;
        private const float MaxClipSeconds = 5f;

        public static readonly UiSound[] AllSounds = (UiSound[])Enum.GetValues(typeof(UiSound));

        [Test]
        public void Render_ProducesNonEmptyClipShorterThanLimit([ValueSource(nameof(AllSounds))] UiSound sound)
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(sound);

            Assert.That(samples.Length, Is.GreaterThan(0));
            Assert.That(samples.Length, Is.LessThanOrEqualTo((int)(MaxClipSeconds * UiSoundSynthesizer.SampleRate)));
        }

        [Test]
        public void Render_ProducesFiniteSamplesWithinUnitRange([ValueSource(nameof(AllSounds))] UiSound sound)
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(sound);

            int firstInvalid = Array.FindIndex(samples, sample => !(sample >= -1f && sample <= 1f));

            Assert.That(firstInvalid, Is.EqualTo(-1), "A sample is not finite or lies outside [-1, 1].");
        }

        [Test]
        public void Render_IsAudibleAndNormalized([ValueSource(nameof(AllSounds))] UiSound sound)
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(sound);

            Assert.That(Peak(samples), Is.EqualTo(UiSoundSynthesizer.PeakLevel).Within(1e-4f));
        }

        [Test]
        public void Render_WithSameSeed_IsDeterministic([ValueSource(nameof(AllSounds))] UiSound sound)
        {
            float[] first = new UiSoundSynthesizer(Seed).Render(sound);
            float[] second = new UiSoundSynthesizer(Seed).Render(sound);

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void Render_DoesNotDependOnRenderOrder()
        {
            var fresh = new UiSoundSynthesizer(Seed);
            var used = new UiSoundSynthesizer(Seed);
            used.Render(UiSound.DiskSeek);
            used.Render(UiSound.Click);

            Assert.That(used.Render(UiSound.KeyPress), Is.EqualTo(fresh.Render(UiSound.KeyPress)));
        }

        [Test]
        public void Render_WithDifferentSeed_ChangesNoiseBasedSound()
        {
            float[] first = new UiSoundSynthesizer(Seed).Render(UiSound.KeyPress);
            float[] second = new UiSoundSynthesizer(Seed + 1).Render(UiSound.KeyPress);

            Assert.That(second, Is.Not.EqualTo(first));
        }

        [Test]
        public void DiskSeek_IsExactlyOneSecondAndLoopsWithoutJump()
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(UiSound.DiskSeek);

            Assert.That(samples.Length, Is.EqualTo(UiSoundSynthesizer.SampleRate));

            float largestInteriorJump = 0f;
            for (int i = 1; i < samples.Length; i++)
            {
                largestInteriorJump = Math.Max(largestInteriorJump, Math.Abs(samples[i] - samples[i - 1]));
            }

            float seamJump = Math.Abs(samples[0] - samples[samples.Length - 1]);
            Assert.That(seamJump, Is.LessThanOrEqualTo(largestInteriorJump * 0.5f));
        }

        [Test]
        public void BiosBeep_IsShortSquareNearOneKilohertz()
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(UiSound.BiosBeep);
            int sampleRate = UiSoundSynthesizer.SampleRate;
            int from = (int)(0.02f * sampleRate);
            int to = (int)(0.18f * sampleRate);

            int crossings = 0;
            for (int i = from + 1; i < to; i++)
            {
                if (Math.Sign(samples[i]) != Math.Sign(samples[i - 1]))
                {
                    crossings++;
                }
            }

            float measuredHz = crossings / 2f / ((to - from) / (float)sampleRate);
            Assert.That(samples.Length / (float)sampleRate, Is.InRange(0.15f, 0.3f));
            Assert.That(measuredHz, Is.EqualTo(1000f).Within(15f));
        }

        [Test]
        public void Startup_IsAboutThreeSecondsWithSoftAttack()
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(UiSound.Startup);
            int sampleRate = UiSoundSynthesizer.SampleRate;

            Assert.That(samples.Length / (float)sampleRate, Is.InRange(2.5f, 4.5f));
            Assert.That(Peak(samples, 0, sampleRate / 20), Is.LessThan(0.1f));
            Assert.That(Peak(samples, samples.Length - sampleRate / 100, samples.Length), Is.LessThan(0.01f));
        }

        [TestCase(UiSound.Click)]
        [TestCase(UiSound.Hover)]
        [TestCase(UiSound.KeyPress)]
        [TestCase(UiSound.SliderTick)]
        public void InterfaceTicks_AreVeryShort(UiSound sound)
        {
            float[] samples = new UiSoundSynthesizer(Seed).Render(sound);

            Assert.That(samples.Length / (float)UiSoundSynthesizer.SampleRate, Is.LessThanOrEqualTo(0.08f));
        }

        private static float Peak(float[] samples)
        {
            return Peak(samples, 0, samples.Length);
        }

        private static float Peak(float[] samples, int from, int to)
        {
            float peak = 0f;
            for (int i = from; i < to; i++)
            {
                peak = Math.Max(peak, Math.Abs(samples[i]));
            }

            return peak;
        }
    }
}
