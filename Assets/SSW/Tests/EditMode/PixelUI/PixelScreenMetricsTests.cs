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
        public void ZoomOutWithoutStepsMatchesReferenceFit()
        {
            PixelScreenMetrics fit = PixelScreenMetrics.Compute(2560, 1080, 640, 360);
            PixelScreenMetrics zoomed = PixelScreenMetrics.ZoomedOut(2560, 1080, 640, 360, 0, 600);

            Assert.That(zoomed, Is.EqualTo(fit));
        }

        [Test]
        public void ZoomOutDropsOneScalePerStep()
        {
            PixelScreenMetrics first = PixelScreenMetrics.ZoomedOut(3840, 2160, 640, 360, 1, 600);
            PixelScreenMetrics second = PixelScreenMetrics.ZoomedOut(3840, 2160, 640, 360, 2, 600);

            Assert.That(first.Scale, Is.EqualTo(5));
            Assert.That(first.VirtualSize, Is.EqualTo(new Vector2Int(768, 432)));
            Assert.That(second.Scale, Is.EqualTo(4));
            Assert.That(second.VirtualSize, Is.EqualTo(new Vector2Int(960, 540)));
        }

        [Test]
        public void ZoomOutStopsBeforeVirtualHeightPassesLimit()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.ZoomedOut(1920, 1080, 640, 360, 4, 600);

            Assert.That(metrics.Scale, Is.EqualTo(2));
            Assert.That(metrics.VirtualSize, Is.EqualTo(new Vector2Int(960, 540)));
        }

        [Test]
        public void ZoomOutKeepsFitScaleWhenNextScaleWouldBeTooTall()
        {
            PixelScreenMetrics metrics = PixelScreenMetrics.ZoomedOut(1500, 850, 640, 360, 2, 600);

            Assert.That(metrics.Scale, Is.EqualTo(2));
            Assert.That(metrics.VirtualSize, Is.EqualTo(new Vector2Int(750, 424)));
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
