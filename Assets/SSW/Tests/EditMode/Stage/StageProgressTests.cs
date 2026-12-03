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
            Assert.That(StageProgress.StartingHealth(new SaveData { currentHealth = 35, maxHealth = 100 }), Is.EqualTo(35));
            Assert.That(StageProgress.StartingHealth(new SaveData { currentHealth = 0, maxHealth = 100 }), Is.EqualTo(100));
        }
    }
}
