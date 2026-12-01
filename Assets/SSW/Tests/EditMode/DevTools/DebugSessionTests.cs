using NUnit.Framework;
using SSW.DevTools;

namespace SSW.Tests.DevTools
{
    public sealed class DebugSessionTests
    {
        [TearDown]
        public void Relock()
        {
            DebugSession.Lock();
        }

        [TestCase("mikutetoneru")]
        [TestCase("  MikuTetoNeru ")]
        public void TryUnlock_AcceptsThePasswordIgnoringCaseAndSpaces(string input)
        {
            Assert.That(DebugSession.TryUnlock(input), Is.True);
            Assert.That(DebugSession.Unlocked, Is.True);
        }

        [TestCase("")]
        [TestCase("miku")]
        [TestCase("mikutetoneru1")]
        public void TryUnlock_RejectsOtherText(string input)
        {
            Assert.That(DebugSession.TryUnlock(input), Is.False);
            Assert.That(DebugSession.Unlocked, Is.False);
        }

        [Test]
        public void Lock_TurnsEveryCheatAndSpeedBackToNormal()
        {
            DebugSession.TryUnlock(DebugSession.Password);
            DebugSession.Cheats.Invincible = true;
            DebugSession.Cheats.FreezeEnemies = true;
            DebugSession.Cheats.MoveScale = 2.5f;
            DebugSession.GameSpeed = 3f;
            DebugSession.ShowHitboxes = true;

            DebugSession.Lock();

            Assert.That(DebugSession.Unlocked, Is.False);
            Assert.That(DebugSession.Cheats.AnyActive, Is.False);
            Assert.That(DebugSession.GameSpeed, Is.EqualTo(DebugSession.NormalSpeed));
            Assert.That(DebugSession.ShowHitboxes, Is.False);
        }
    }
}
