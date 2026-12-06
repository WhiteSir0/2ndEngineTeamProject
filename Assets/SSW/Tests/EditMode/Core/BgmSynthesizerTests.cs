using System;
using NUnit.Framework;
using SSW.Core.Audio;

namespace SSW.Tests.Core
{
    public sealed class BgmSynthesizerTests
    {
        private const int Seed = 98;

        public static readonly BgmTrack[] PlayableTracks =
        {
            BgmTrack.Desktop,
            BgmTrack.Battle,
            BgmTrack.Boss,
            BgmTrack.Principal
        };

        [Test]
        public void Render_ProducesValidNormalizedLoop([ValueSource(nameof(PlayableTracks))] BgmTrack track)
        {
            float[] samples = new BgmSynthesizer(Seed).Render(track);

            Assert.That(samples.Length, Is.GreaterThan(BgmSynthesizer.SampleRate * 8));
            int invalid = Array.FindIndex(samples, s => !(s >= -1f && s <= 1f));
            Assert.That(invalid, Is.EqualTo(-1));
            Assert.That(Peak(samples), Is.EqualTo(BgmSynthesizer.PeakLevel).Within(1e-4f));
        }

        [Test]
        public void Render_IsDeterministic([ValueSource(nameof(PlayableTracks))] BgmTrack track)
        {
            float[] first = new BgmSynthesizer(Seed).Render(track);
            float[] second = new BgmSynthesizer(Seed).Render(track);

            Assert.That(second, Is.EqualTo(first));
        }

        private static float Peak(float[] samples)
        {
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                peak = Math.Max(peak, Math.Abs(samples[i]));
            }

            return peak;
        }
    }
}
