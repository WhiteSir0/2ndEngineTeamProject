using NUnit.Framework;
using SSW.Play;
using UnityEngine;

namespace SSW.Tests.Play
{
    public sealed class MeleeReachTests
    {
        private const float Floor = 360f;
        private static readonly Vector2 WormSize = new Vector2(16f, 11f);
        private static readonly Vector2 PlayerSize = new Vector2(12f, 16f);

        [TestCase(0f)]
        [TestCase(8f)]
        [TestCase(-14f)]
        public void SharesLevel_WhenTheBodiesOverlapVertically(float playerLift)
        {
            Rect worm = Standing(WormSize, 100f, Floor);
            Rect player = Standing(PlayerSize, 140f, Floor - playerLift);

            Assert.That(MeleeReach.SharesLevel(worm, player), Is.True);
            Assert.That(MeleeReach.IsAbove(worm, player), Is.False);
        }

        [TestCase(11f)]
        [TestCase(16f)]
        [TestCase(34f)]
        public void IsAbove_WhenThePlayerStandsHigherThanTheAttackerIsTall(float playerLift)
        {
            Rect worm = Standing(WormSize, 100f, Floor);
            Rect player = Standing(PlayerSize, 140f, Floor - playerLift);

            Assert.That(MeleeReach.SharesLevel(worm, player), Is.False);
            Assert.That(MeleeReach.IsAbove(worm, player), Is.True);
        }

        [Test]
        public void PlayerFarBelow_IsNeitherLevelNorAbove()
        {
            Rect worm = Standing(WormSize, 100f, 200f);
            Rect player = Standing(PlayerSize, 140f, Floor);

            Assert.That(MeleeReach.SharesLevel(worm, player), Is.False);
            Assert.That(MeleeReach.IsAbove(worm, player), Is.False);
        }

        private static Rect Standing(Vector2 size, float centerX, float feetY)
        {
            return new Rect(centerX - size.x * 0.5f, feetY - size.y, size.x, size.y);
        }
    }
}
