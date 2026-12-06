using NUnit.Framework;
using SSW.PixelUI;
using SSW.Stage;
using UnityEngine;

namespace SSW.Tests.Stage
{
    public sealed class ArenaLayoutTests
    {
        [TestCase(640, 360)]
        [TestCase(600, 340)]
        [TestCase(683, 384)]
        [TestCase(640, 400)]
        [TestCase(720, 450)]
        [TestCase(756, 491)]
        [TestCase(860, 360)]
        [TestCase(1200, 719)]
        public void CaptureTarget_SitsMidScreenClearOfTheBaseWindow(int width, int height)
        {
            Vector2Int screen = new Vector2Int(width, height);
            Vector2Int position = ArenaLayout.TargetPosition(screen);
            Vector2Int frame = OsWindowMetrics.FrameSize(ArenaLayout.TargetClient);
            RectInt target = new RectInt(position, frame);
            RectInt baseWindow = new RectInt(ArenaLayout.BasePosition(screen), OsWindowMetrics.FrameSize(ArenaLayout.BaseClient));

            AssertInside(screen, position, ArenaLayout.TargetClient, "target");
            Assert.That(target.Overlaps(baseWindow), Is.False);
            Assert.That(Mathf.Abs(target.center.x - screen.x * 0.5f), Is.LessThanOrEqualTo(1f));
            Assert.That(Mathf.Abs(target.center.y - screen.y * 0.5f), Is.LessThanOrEqualTo(1f));
        }

        [Test]
        public void LiftSpeed_KeepsTheReferenceSpeedAndSpeedsUpOnTallScreens()
        {
            StageWindowSpec lift = StageLayouts.LiftShaft[0];
            float reference = ArenaLayout.LiftSpeedFor(lift.ClientSize);
            float tall = ArenaLayout.LiftSpeedFor(ArenaLayout.LockedClientSize(lift, new Vector2Int(640, 500)));

            Assert.That(reference, Is.EqualTo(34f));
            Assert.That(tall, Is.GreaterThan(reference));
        }

        [TestCase(640, 360)]
        [TestCase(600, 340)]
        [TestCase(860, 360)]
        public void BaseWindow_ClearsBottomTaskbarHeight(int width, int height)
        {
            Vector2Int screen = new Vector2Int(width, height);
            Vector2Int position = ArenaLayout.BasePosition(screen);
            Vector2Int frame = OsWindowMetrics.FrameSize(ArenaLayout.BaseClient);

            Assert.That(position.y + frame.y, Is.LessThanOrEqualTo(screen.y - 28));
        }

        private static void AssertInside(Vector2Int screen, Vector2Int position, Vector2Int client, string name)
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(client);
            Assert.That(position.x, Is.GreaterThanOrEqualTo(0), name);
            Assert.That(position.y, Is.GreaterThanOrEqualTo(0), name);
            Assert.That(position.x + frame.x, Is.LessThanOrEqualTo(screen.x), name);
            Assert.That(position.y + frame.y, Is.LessThanOrEqualTo(screen.y), name);
        }
    }
}
