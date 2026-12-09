using System.Collections.Generic;
using NUnit.Framework;
using SSW.Core.Save;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.Tests.UserSelect
{
    public sealed class ComputerProgressTests
    {
        [Test]
        public void Catalog_ListsFourTeachersWithOrderedStageIds()
        {
            Assert.That(TeacherComputers.Count, Is.EqualTo(4));
            Assert.That(TeacherComputers.All[0].Id, Is.EqualTo("myeonghui"));
            Assert.That(TeacherComputers.All[0].Name, Is.EqualTo(Mal.myeongssam));
            Assert.That(TeacherComputers.All[1].Name, Is.EqualTo(Mal.dayulssam));
            Assert.That(TeacherComputers.All[2].Name, Is.EqualTo(Mal.seonhanssam));
            Assert.That(TeacherComputers.All[3].Id, Is.EqualTo("principal"));
            Assert.That(TeacherComputers.All[3].Name, Is.EqualTo(Mal.gyojangssam));
            Assert.That(TeacherComputers.All[1].StageIds, Is.EqualTo(new[] { "dayul-1", "dayul-2", "dayul-3", "dayul-boss" }));
        }

        [Test]
        public void EmptySave_LocksEverythingAndSelectsFirst()
        {
            ComputerProgress progress = new ComputerProgress(new SaveData());

            for (int i = 0; i < progress.Count; i++)
            {
                Assert.That(progress.IsUnlocked(i), Is.False);
                Assert.That(progress.IsCaptured(i), Is.False);
                Assert.That(progress.ClearedCount(i), Is.Zero);
            }

            Assert.That(progress.InitialSelection, Is.Zero);
            Assert.That(progress.NextStageId(0), Is.EqualTo("myeonghui-1"));
        }

        [Test]
        public void TutorialCleared_UnlocksOnlyFirstComputer()
        {
            ComputerProgress progress = new ComputerProgress(new SaveData { tutorialCleared = true });

            Assert.That(progress.IsUnlocked(0), Is.True);
            Assert.That(progress.IsUnlocked(1), Is.False);
            Assert.That(progress.InitialSelection, Is.Zero);
        }

        [Test]
        public void PartialClear_CountsStagesAndPointsToFirstUnclearedStage()
        {
            ComputerProgress progress = new ComputerProgress(Save(true, "myeonghui-1", "myeonghui-3"));

            Assert.That(progress.ClearedCount(0), Is.EqualTo(2));
            Assert.That(progress.IsCaptured(0), Is.False);
            Assert.That(progress.NextStageId(0), Is.EqualTo("myeonghui-2"));
            Assert.That(progress.IsUnlocked(1), Is.False);
        }

        [Test]
        public void CapturingComputer_UnlocksNextAndMovesInitialSelection()
        {
            ComputerProgress progress = new ComputerProgress(Save(true, Stages("myeonghui")));

            Assert.That(progress.IsCaptured(0), Is.True);
            Assert.That(progress.IsUnlocked(1), Is.True);
            Assert.That(progress.IsUnlocked(2), Is.False);
            Assert.That(progress.InitialSelection, Is.EqualTo(1));
            Assert.That(progress.NextStageId(1), Is.EqualTo("dayul-1"));
        }

        [Test]
        public void LaterComputer_UnlocksFromPreviousCaptureEvenWithoutTutorialFlag()
        {
            ComputerProgress progress = new ComputerProgress(Save(false, Stages("myeonghui")));

            Assert.That(progress.IsUnlocked(0), Is.False);
            Assert.That(progress.IsUnlocked(1), Is.True);
            Assert.That(progress.InitialSelection, Is.EqualTo(1));
        }

        [Test]
        public void AllCaptured_SelectsLastAndReplaysFromFirstStage()
        {
            List<string> all = new List<string>();
            foreach (TeacherComputer computer in TeacherComputers.All)
            {
                all.AddRange(computer.StageIds);
            }

            ComputerProgress progress = new ComputerProgress(Save(true, all.ToArray()));

            Assert.That(progress.AllCaptured, Is.True);
            Assert.That(progress.InitialSelection, Is.EqualTo(3));
            Assert.That(progress.NextStageId(3), Is.EqualTo("principal-1"));
            Assert.That(progress.ClearedCount(3), Is.EqualTo(4));
        }

        [Test]
        public void UnknownAndDuplicateIds_AreIgnored()
        {
            ComputerProgress progress = new ComputerProgress(Save(true, "myeonghui-1", "myeonghui-1", "myeonghui-9", "stranger-boss", "MYEONGHUI-2", ""));

            Assert.That(progress.ClearedCount(0), Is.EqualTo(1));
            Assert.That(progress.NextStageId(0), Is.EqualTo("myeonghui-2"));
            for (int i = 1; i < progress.Count; i++)
            {
                Assert.That(progress.ClearedCount(i), Is.Zero);
            }
        }

        [Test]
        public void Status_DescribesLockedProgressAndCapture()
        {
            Assert.That(UserSelectTexts.Status(false, false, 0), Is.EqualTo(Mal.locked));
            Assert.That(UserSelectTexts.Status(true, false, 2), Is.EqualTo(string.Format(Mal.nodeprog, 2, 4)));
            Assert.That(UserSelectTexts.Status(true, true, 4), Is.EqualTo(Mal.captured));
        }

        [Test]
        public void LockedHint_NamesPreviousTeacher()
        {
            ComputerProgress progress = new ComputerProgress(new SaveData());

            Assert.That(UserSelectTexts.LockedHint(progress, 2), Is.EqualTo(string.Format(Mal.needfirst, Mal.dayulssam)));
            Assert.That(UserSelectTexts.LockedHint(progress, 0), Is.EqualTo(Mal.tutofirst));
        }

        [Test]
        public void Entry_MissingOrCorruptSave_FallsBackToEmptyProgressRequiringTutorial()
        {
            UserSelectEntry missing = UserSelectEntry.From(SaveLoadResult.Missing());
            UserSelectEntry corrupt = UserSelectEntry.From(SaveLoadResult.FromCorruption("broken", System.IO.Path.Combine("saves", SaveStore.CorruptFileName)));
            UserSelectEntry loaded = UserSelectEntry.From(SaveLoadResult.FromData(new SaveData { tutorialCleared = true }));

            Assert.That(missing.RequiresTutorial, Is.True);
            Assert.That(missing.Problem, Is.EqualTo(SaveProblem.None));
            Assert.That(corrupt.RequiresTutorial, Is.True);
            Assert.That(corrupt.Problem, Is.EqualTo(SaveProblem.Corrupted));
            Assert.That(corrupt.ProblemFileName, Is.EqualTo(SaveStore.CorruptFileName));
            Assert.That(loaded.RequiresTutorial, Is.False);
        }

        [Test]
        public void Navigation_MovesWithinBoundsAndUsesRowsOnlyInGrid()
        {
            Assert.That(TileNavigation.Horizontal(0, 4, -1), Is.Zero);
            Assert.That(TileNavigation.Horizontal(1, 4, 1), Is.EqualTo(2));
            Assert.That(TileNavigation.Horizontal(3, 4, 1), Is.EqualTo(3));
            Assert.That(TileNavigation.Vertical(1, 4, 4, 1), Is.EqualTo(1));
            Assert.That(TileNavigation.Vertical(1, 4, 2, 1), Is.EqualTo(3));
            Assert.That(TileNavigation.Vertical(1, 4, 2, -1), Is.EqualTo(1));
        }

        [Test]
        public void Layout_UsesSingleRowOnWideScreensAndGridWhenNarrow()
        {
            UserSelectLayout wide = UserSelectLayout.Compute(new Vector2Int(640, 360), 4);
            UserSelectLayout narrow = UserSelectLayout.Compute(new Vector2Int(480, 640), 4);

            Assert.That(wide.Columns, Is.EqualTo(4));
            Assert.That(wide.TileHome(0).x, Is.EqualTo(640 - wide.TileHome(3).x - UserSelectLayout.TileWidth));
            Assert.That(wide.StartRect.yMax, Is.LessThanOrEqualTo(wide.PowerRect.y));
            Assert.That(narrow.Columns, Is.EqualTo(2));
            Assert.That(narrow.TileHome(2).y, Is.GreaterThan(narrow.TileHome(0).y));
        }

        private static SaveData Save(bool tutorialCleared, params string[] cleared)
        {
            return new SaveData { tutorialCleared = tutorialCleared, clearedStageIds = new List<string>(cleared) };
        }

        private static string[] Stages(string id)
        {
            return new[] { id + "-1", id + "-2", id + "-3", id + "-boss" };
        }
    }
}
