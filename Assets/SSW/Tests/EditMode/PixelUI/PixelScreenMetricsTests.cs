using NUnit.Framework;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Tests.PixelUI
{
    public sealed class PixelScreenMetricsTests
    {
        [Test]
        public void FullHdUsesTripleScaleAndReferenceSize()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.Compute(1920, 1080, 640, 360);

            Assert.That(metrics.Scale, Is.EqualTo(3));
            Assert.That(metrics.VirtualSize, Is.EqualTo(new Vector2Int(640, 360)));
            Assert.That(metrics.Offset, Is.EqualTo(Vector2Int.zero));
        }

        [Test]
        public void UltraWideKeepsScaleAndWidensVirtualScreenToEvenSize()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.Compute(2560, 1080, 640, 360);

            Assert.That(metrics.Scale, Is.EqualTo(3));
            Assert.That(metrics.VirtualSize, Is.EqualTo(new Vector2Int(852, 360)));
            Assert.That(metrics.Offset, Is.EqualTo(new Vector2Int(2, 0)));
        }

        [Test]
        public void LaptopResolutionCentersRemainder()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.Compute(1366, 768, 640, 360);

            Assert.That(metrics.Scale, Is.EqualTo(2));
            Assert.That(metrics.VirtualSize, Is.EqualTo(new Vector2Int(682, 384)));
            Assert.That(metrics.Offset, Is.EqualTo(new Vector2Int(1, 0)));
        }

        [Test]
        public void SmallWindowFallsBackToNativeSize()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.Compute(800, 600, 640, 360);

            Assert.That(metrics.Scale, Is.EqualTo(1));
            Assert.That(metrics.VirtualSize, Is.EqualTo(new Vector2Int(800, 600)));
        }

        [Test]
        public void ScreenToVirtualUsesTopLeftOrigin()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.Compute(1920, 1080, 640, 360);

            Assert.That(metrics.ScreenToVirtual(new Vector2(0f, 0f)), Is.EqualTo(new Vector2Int(0, 359)));
            Assert.That(metrics.ScreenToVirtual(new Vector2(1919f, 1079f)), Is.EqualTo(new Vector2Int(639, 0)));
            Assert.That(metrics.ScreenToVirtual(new Vector2(4.5f, 1077f)), Is.EqualTo(new Vector2Int(1, 0)));
        }

        [Test]
        public void ScreenToVirtualAccountsForCenteringOffset()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.Compute(2560, 1080, 640, 360);

            Assert.That(metrics.ScreenToVirtual(new Vector2(2f, 1079f)), Is.EqualTo(new Vector2Int(0, 0)));
            Assert.That(metrics.ScreenToVirtual(new Vector2(1f, 1079f)).x, Is.EqualTo(-1));
        }
    }
}
