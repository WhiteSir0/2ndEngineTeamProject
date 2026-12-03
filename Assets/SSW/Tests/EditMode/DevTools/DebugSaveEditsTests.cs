using NUnit.Framework;
using SSW.Core.Save;
using SSW.DevTools;
using SSW.Stage;
using SSW.UserSelect;

namespace SSW.Tests.DevTools
{
    public sealed class DebugSaveEditsTests
    {
        [Test]
        public void CaptureNextComputer_UnlocksTheComputersOneByOne()
        {
            SaveData data = new SaveData();

            for (int captured = 1; captured <= TeacherComputers.Count; captured++)
            {
                Assert.That(DebugSaveEdits.CaptureNextComputer(data), Is.True);
                ComputerProgress progress = new ComputerProgress(data);
                Assert.That(progress.CapturedCount, Is.EqualTo(captured));
                if (captured < TeacherComputers.Count)
                {
                    Assert.That(progress.IsUnlocked(captured), Is.True);
                }
            }

            Assert.That(DebugSaveEdits.CaptureNextComputer(data), Is.False);
            Assert.That(data.tutorialCleared, Is.True);
        }

        [Test]
        public void CaptureAll_CapturesEveryComputerWithoutDuplicates()
        {
            SaveData data = new SaveData();
            data.clearedStageIds.Add(TeacherComputers.All[0].FirstStageId);

            DebugSaveEdits.CaptureAll(data);

            Assert.That(new ComputerProgress(data).AllCaptured, Is.True);
            Assert.That(data.clearedStageIds, Is.Unique);
            Assert.That(data.clearedStageIds.Count, Is.EqualTo(TeacherComputers.Count * TeacherComputers.StagesPerComputer));
        }

        [Test]
        public void ForgetCaptures_KeepsLevelsProgramsAndTutorial()
        {
            SaveData data = new SaveData { tutorialCleared = true, levels = 7, mapComputerId = "dayul", currentStageId = "dayul-2" };
            data.augments.Add(new AugmentRecord("shockwave", false));
            DebugSaveEdits.CaptureAll(data);
            data.visitedShopIds.Add("myeonghui-shop");

            DebugSaveEdits.ForgetCaptures(data);

            Assert.That(data.clearedStageIds, Is.Empty);
            Assert.That(data.visitedShopIds, Is.Empty);
            Assert.That(data.currentStageId, Is.Empty);
            Assert.That(data.mapComputerId, Is.Empty);
            Assert.That(data.levels, Is.EqualTo(7));
            Assert.That(data.augments.Count, Is.EqualTo(1));
            Assert.That(data.tutorialCleared, Is.True);
        }

        [Test]
        public void PrepareStage_PointsTheStageSceneAtTheChosenNode()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                for (int node = 0; node < TeacherComputers.StagesPerComputer; node++)
                {
                    SaveData data = new SaveData();
                    TeacherComputer target = TeacherComputers.All[computer];

                    DebugSaveEdits.PrepareStage(data, target, node);

                    StageInfo stage = StageCatalog.Resolve(data.currentStageId);
                    Assert.That(stage.ComputerIndex, Is.EqualTo(computer));
                    Assert.That(stage.Id, Is.EqualTo(target.StageIds[node]));
                    Assert.That(data.mapComputerId, Is.EqualTo(target.Id));
                    Assert.That(data.tutorialCleared, Is.True);
                }
            }
        }

        [Test]
        public void AddLevels_NeverGoesBelowZero()
        {
            SaveData data = new SaveData { levels = 3 };

            DebugSaveEdits.AddLevels(data, 10);
            Assert.That(data.levels, Is.EqualTo(13));

            DebugSaveEdits.AddLevels(data, -20);
            Assert.That(data.levels, Is.Zero);
        }
    }
}
