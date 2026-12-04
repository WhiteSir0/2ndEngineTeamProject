using System.Collections.Generic;
using NUnit.Framework;
using SSW.Play;
using SSW.PixelUI;
using SSW.Stage;
using UnityEngine;

namespace SSW.Tests.Stage
{
    public sealed class ArenaLayoutTests
    {
        private const float Margin = 4f;

        [TestCase(640, 360)]
        [TestCase(600, 340)]
        [TestCase(683, 384)]
        [TestCase(640, 400)]
        [TestCase(720, 450)]
        [TestCase(756, 491)]
        [TestCase(860, 360)]
        [TestCase(1200, 719)]
        public void LockedClimb_ReachesTheTargetWithoutMovingWindows(int width, int height)
        {
            Vector2Int screen = new Vector2Int(width, height);
            float jumpSpeed = new PlayerStats().JumpSpeed;
            float jump = Height(jumpSpeed);
            foreach (IReadOnlyList<StageWindowSpec> layout in new[] { StageLayouts.Climb, StageLayouts.ClimbHard })
            {
                Ledge start = Floor(ArenaLayout.BasePosition(screen), ArenaLayout.BaseClient);
                Ledge spring = default;
                Ledge liftTop = default;
                Ledge liftBottom = default;
                foreach (StageWindowSpec spec in layout)
                {
                    Vector2Int position = ArenaLayout.LockedPosition(spec, screen);
                    Vector2Int client = ArenaLayout.LockedClientSize(spec, screen);
                    AssertInside(screen, position, client, spec.Kind.ToString());
                    if (spec.Kind == StageWindowKind.Spring)
                    {
                        spring = Floor(position, client);
                    }
                    else if (spec.Kind == StageWindowKind.Lift)
                    {
                        Vector2Int origin = ClientOrigin(position);
                        int left = origin.x + ArenaLayout.LiftInset;
                        int right = origin.x + client.x - ArenaLayout.LiftInset;
                        liftTop = new Ledge(left, right, origin.y + ArenaLayout.LiftTop);
                        liftBottom = new Ledge(left, right, origin.y + ArenaLayout.LiftBottom(client));
                    }
                }

                Vector2Int targetPosition = ArenaLayout.TargetPosition(screen);
                AssertInside(screen, targetPosition, ArenaLayout.TargetClient, "target");
                Ledge target = Floor(targetPosition, ArenaLayout.TargetClient);

                float step = start.Top - spring.Top;
                Assert.That(step, Is.LessThan(jump - Margin), "base to spring");
                Assert.That(spring.Left - start.Right, Is.LessThan(Reach(jumpSpeed, step) - Margin), "base to spring");

                float rise = spring.Top - liftBottom.Top;
                float launch = WindowSpring.LaunchSpeed;
                Assert.That(rise, Is.LessThan(Height(launch) - Margin), "spring to lift");
                float padLeft = spring.Left + ArenaLayout.SpringLeft;
                Assert.That(liftBottom.Left - padLeft - PlayerTuning.BodyWidth * 0.5f, Is.LessThan(Reach(launch, rise) - Margin), "spring to lift");

                Assert.That(liftTop.Top - target.Top, Is.LessThan(jump - Margin), "lift to target");
                Assert.That(liftTop.Right, Is.GreaterThan(target.Left), "lift to target");
            }
        }

        [Test]
        public void LiftSpeed_KeepsTheReferenceSpeedAndSpeedsUpOnTallScreens()
        {
            StageWindowSpec lift = StageLayouts.Climb[1];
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

        private static float Height(float speed)
        {
            return speed * speed / (2f * PlatformWorld.Gravity);
        }

        private static float Reach(float speed, float rise)
        {
            float airTime = (speed + Mathf.Sqrt(speed * speed - 2f * PlatformWorld.Gravity * rise)) / PlatformWorld.Gravity;
            return PlayerTuning.MoveSpeed * airTime;
        }

        private static Vector2Int ClientOrigin(Vector2Int position)
        {
            return position + new Vector2Int(OsWindowMetrics.ClientInset, OsWindowMetrics.ClientTop);
        }

        private static Ledge Floor(Vector2Int position, Vector2Int client)
        {
            Vector2Int origin = ClientOrigin(position);
            return new Ledge(origin.x, origin.x + client.x, origin.y + client.y - WindowPlatform.LedgeThickness);
        }

        private static void AssertInside(Vector2Int screen, Vector2Int position, Vector2Int client, string name)
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(client);
            Assert.That(position.x, Is.GreaterThanOrEqualTo(0), name);
            Assert.That(position.y, Is.GreaterThanOrEqualTo(0), name);
            Assert.That(position.x + frame.x, Is.LessThanOrEqualTo(screen.x), name);
            Assert.That(position.y + frame.y, Is.LessThanOrEqualTo(screen.y), name);
        }

        private readonly struct Ledge
        {
            public Ledge(float left, float right, float top)
            {
                Left = left;
                Right = right;
                Top = top;
            }

            public float Left { get; }
            public float Right { get; }
            public float Top { get; }
        }
    }
}
