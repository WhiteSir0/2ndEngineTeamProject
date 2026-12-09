using NUnit.Framework;
using SSW.Core.Save;
using SSW.Stage;

namespace SSW.Tests.Stage
{
    public sealed class StageProgressTests
    {
        [Test]
        public void Clear_AddsStageOnceAndAccumulatesLevels()
        {
            SaveData data = new SaveData { levels = 2, currentStageId = "myeonghui-1" };

            StageProgress.Clear(data, "myeonghui-1", 3, 80, 100);
            StageProgress.Clear(data, "myeonghui-1", 3, 80, 100);

            Assert.That(data.clearedStageIds, Is.EqualTo(new[] { "myeonghui-1" }));
            Assert.That(data.levels, Is.EqualTo(8));
            Assert.That(data.currentStageId, Is.Empty);
        }

        [Test]
        public void Clear_CarriesHealthToTheNextNode()
        {
            SaveData data = new SaveData();

            StageProgress.Clear(data, "dayul-1", 3, 47, 100);

            Assert.That(data.currentHealth, Is.EqualTo(47));
            Assert.That(data.maxHealth, Is.EqualTo(100));
        }

        [Test]
        public void StartingHealth_UsesSavedHealthOrFallsBackToMax()
        {
            Assert.That(StageProgress.StartingHealth(new SaveData { currentHealth = 35, maxHealth = 100 }, 100), Is.EqualTo(35));
            Assert.That(StageProgress.StartingHealth(new SaveData { currentHealth = 0, maxHealth = 100 }, 100), Is.EqualTo(100));
        }

        [Test]
        public void StartingHealth_KeepsTheRatioWhenEasyModeChangesTheMax()
        {
            Assert.That(StageProgress.StartingHealth(new SaveData { currentHealth = 30, maxHealth = 50 }, 100), Is.EqualTo(60));
            Assert.That(StageProgress.StartingHealth(new SaveData { currentHealth = 60, maxHealth = 100 }, 50), Is.EqualTo(30));
        }

        [Test]
        public void ScaleHealth_NeverRevivesAndNeverKills()
        {
            Assert.That(StageProgress.ScaleHealth(0, 100, 50), Is.EqualTo(0));
            Assert.That(StageProgress.ScaleHealth(1, 100, 50), Is.EqualTo(1));
            Assert.That(StageProgress.ScaleHealth(80, 64, 64), Is.EqualTo(64));
        }

        [Test]
        public void MobWaves_AreLighterThanBossWavesOnEveryComputer()
        {
            for (int computer = 0; computer < 4; computer++)
            {
                Assert.That(StageProgress.DanmakuDensityFor(computer, false), Is.LessThan(StageProgress.DanmakuDensityFor(computer, true)));
                Assert.That(StageProgress.ThreatFor(computer, false).Tempo, Is.LessThan(StageProgress.ThreatFor(computer, true).Tempo));
            }
        }
    }
}
