using NUnit.Framework;
using SSW.Core.Audio;

namespace SSW.Tests.Core
{
    public sealed class MixerVolumeTests
    {
        [Test]
        public void FullVolume_IsZeroDecibels()
        {
            Assert.That(MixerVolume.ToDecibels(1f), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void HalfVolume_IsAboutMinusSixDecibels()
        {
            Assert.That(MixerVolume.ToDecibels(0.5f), Is.EqualTo(-6.0206f).Within(1e-3f));
        }

        [TestCase(0f)]
        [TestCase(-0.5f)]
        [TestCase(float.NaN)]
        [TestCase(float.NegativeInfinity)]
        public void ZeroOrInvalidVolume_IsSilent(float linear)
        {
            Assert.That(MixerVolume.ToDecibels(linear), Is.EqualTo(MixerVolume.SilentDecibels));
        }

        [Test]
        public void TinyVolume_IsFlooredAtSilence()
        {
            Assert.That(MixerVolume.ToDecibels(1e-6f), Is.EqualTo(-80f));
        }

        [TestCase(1.5f)]
        [TestCase(float.PositiveInfinity)]
        public void VolumeAboveOne_IsCappedAtZeroDecibels(float linear)
        {
            Assert.That(MixerVolume.ToDecibels(linear), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void Decibels_IncreaseWithVolume()
        {
            float previous = MixerVolume.ToDecibels(0.01f);
            for (int step = 2; step <= 100; step++)
            {
                float current = MixerVolume.ToDecibels(step / 100f);
                Assert.That(current, Is.GreaterThan(previous));
                previous = current;
            }
        }
    }
}
