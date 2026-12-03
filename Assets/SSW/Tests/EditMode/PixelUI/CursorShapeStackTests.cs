using NUnit.Framework;
using SSW.PixelUI;

namespace SSW.Tests.PixelUI
{
    public sealed class CursorShapeStackTests
    {
        [Test]
        public void DefaultsToArrow()
        {
            Assert.That(new CursorShapeStack().Current, Is.EqualTo(PixelCursorShape.Arrow));
        }

        [Test]
        public void BusyOverrideBeatsHoverUntilReleased()
        {
            CursorShapeStack stack = new CursorShapeStack();
            object field = new object();
            stack.EnterHover(field, PixelCursorShape.Text);
            int busy = stack.Push(PixelCursorShape.Busy);

            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Busy));
            Assert.That(stack.Release(busy), Is.True);
            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Text));
        }

        [Test]
        public void OverridesCanBeReleasedOutOfOrder()
        {
            CursorShapeStack stack = new CursorShapeStack();
            int working = stack.Push(PixelCursorShape.Working);
            int busy = stack.Push(PixelCursorShape.Busy);

            stack.Release(working);

            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Busy));
            stack.Release(busy);
            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Arrow));
            Assert.That(stack.Release(busy), Is.False);
        }

        [Test]
        public void NestedHoverRegionsRestoreOuterShape()
        {
            CursorShapeStack stack = new CursorShapeStack();
            object outer = new object();
            object inner = new object();

            stack.EnterHover(outer, PixelCursorShape.Hand);
            stack.EnterHover(inner, PixelCursorShape.Text);
            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Text));

            stack.ExitHover(inner);
            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Hand));

            stack.ExitHover(outer);
            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Arrow));
        }

        [Test]
        public void ReenteringHoverMovesOwnerToTop()
        {
            CursorShapeStack stack = new CursorShapeStack();
            object first = new object();
            object second = new object();

            stack.EnterHover(first, PixelCursorShape.Hand);
            stack.EnterHover(second, PixelCursorShape.Move);
            stack.EnterHover(first, PixelCursorShape.Text);

            Assert.That(stack.Current, Is.EqualTo(PixelCursorShape.Text));
        }
    }
}
