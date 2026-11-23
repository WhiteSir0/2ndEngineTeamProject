using NUnit.Framework;
using SSW.PixelUI;

namespace SSW.Tests.PixelUI
{
    public sealed class WidgetMathTests
    {
        [Test]
        public void SliderMapsValueToOffsetAndBack()
        {
            Assert.That(SliderMath.OffsetFromValue(5, 0, 10, 100), Is.EqualTo(50));
            Assert.That(SliderMath.ValueFromOffset(50, 0, 10, 100), Is.EqualTo(5));
            Assert.That(SliderMath.ValueFromOffset(54, 0, 10, 100), Is.EqualTo(5));
            Assert.That(SliderMath.ValueFromOffset(56, 0, 10, 100), Is.EqualTo(6));
        }

        [Test]
        public void SliderClampsOutsideTrack()
        {
            Assert.That(SliderMath.ValueFromOffset(-20, 2, 8, 60), Is.EqualTo(2));
            Assert.That(SliderMath.ValueFromOffset(500, 2, 8, 60), Is.EqualTo(8));
            Assert.That(SliderMath.OffsetFromValue(99, 0, 10, 100), Is.EqualTo(100));
        }

        [Test]
        public void SliderWithEmptyRangeStaysAtMinimum()
        {
            Assert.That(SliderMath.OffsetFromValue(3, 3, 3, 100), Is.EqualTo(0));
            Assert.That(SliderMath.ValueFromOffset(40, 3, 3, 100), Is.EqualTo(3));
        }

        [Test]
        public void ScrollThumbShrinksWithContentButRespectsMinimum()
        {
            Assert.That(ScrollMath.ThumbLength(100, 10, 40, 8), Is.EqualTo(25));
            Assert.That(ScrollMath.ThumbLength(100, 1, 1000, 8), Is.EqualTo(8));
            Assert.That(ScrollMath.ThumbLength(100, 10, 5, 8), Is.EqualTo(100));
        }

        [Test]
        public void ScrollThumbOffsetRoundTripsTopLine()
        {
            int offset = ScrollMath.ThumbOffset(15, 30, 100, 25);

            Assert.That(offset, Is.EqualTo(38));
            Assert.That(ScrollMath.TopFromThumbOffset(offset, 30, 100, 25), Is.EqualTo(15));
            Assert.That(ScrollMath.TopFromThumbOffset(1000, 30, 100, 25), Is.EqualTo(30));
            Assert.That(ScrollMath.MaxTop(5, 10), Is.EqualTo(0));
        }

        [Test]
        public void ProgressCountsWholeBlocksOnly()
        {
            int capacity = ProgressMath.Capacity(100, 6, 2);

            Assert.That(capacity, Is.EqualTo(12));
            Assert.That(ProgressMath.VisibleBlocks(0.5f, capacity), Is.EqualTo(6));
            Assert.That(ProgressMath.VisibleBlocks(0.999f, capacity), Is.EqualTo(11));
            Assert.That(ProgressMath.VisibleBlocks(1f, capacity), Is.EqualTo(12));
            Assert.That(ProgressMath.VisibleBlocks(-1f, capacity), Is.EqualTo(0));
        }
    }
}
