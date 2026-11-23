using System;
using NUnit.Framework;
using SSW.PixelUI;

namespace SSW.Tests.PixelUI
{
    public sealed class PixelEasingTests
    {
        private static readonly PixelEase[] AllEases = (PixelEase[])Enum.GetValues(typeof(PixelEase));

        [Test]
        public void EveryEaseStartsAtZeroAndEndsAtOne([ValueSource(nameof(AllEases))] PixelEase ease)
        {
            Assert.That(PixelEasing.Evaluate(ease, 0f), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(PixelEasing.Evaluate(ease, 1f), Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void EvaluateClampsTimeOutsideUnitRange()
        {
            Assert.That(PixelEasing.Evaluate(PixelEase.OutQuad, -2f), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(PixelEasing.Evaluate(PixelEase.OutQuad, 3f), Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void OutBackOvershootsBeforeSettling()
        {
            Assert.That(PixelEasing.Evaluate(PixelEase.OutBack, 0.7f), Is.GreaterThan(1f));
        }

        [Test]
        public void OutBounceStaysInsideUnitRange()
        {
            for (int i = 0; i <= 100; i++)
            {
                float value = PixelEasing.Evaluate(PixelEase.OutBounce, i / 100f);
                Assert.That(value, Is.InRange(-0.0001f, 1.0001f));
            }
        }

        [Test]
        public void QuantizeSnapsDownToStepBoundaries()
        {
            Assert.That(PixelEasing.Quantize(0.24f, 4), Is.EqualTo(0f));
            Assert.That(PixelEasing.Quantize(0.25f, 4), Is.EqualTo(0.25f));
            Assert.That(PixelEasing.Quantize(0.99f, 4), Is.EqualTo(0.75f));
            Assert.That(PixelEasing.Quantize(1f, 4), Is.EqualTo(1f));
        }

        [Test]
        public void QuantizeWithoutStepsKeepsValue()
        {
            Assert.That(PixelEasing.Quantize(0.37f, 0), Is.EqualTo(0.37f));
        }
    }
}
