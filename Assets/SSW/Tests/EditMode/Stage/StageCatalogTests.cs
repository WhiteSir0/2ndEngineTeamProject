using System.Collections.Generic;
using NUnit.Framework;
using SSW.Play;
using SSW.Stage;
using SSW.UserSelect;

namespace SSW.Tests.Stage
{
    public sealed class StageCatalogTests
    {
        [Test]
        public void Resolve_FindsComputerAndNodeFromStageId()
        {
            StageInfo stage = StageCatalog.Resolve("dayul-2");

            Assert.That(stage.Computer.Id, Is.EqualTo("dayul"));
            Assert.That(stage.Index, Is.EqualTo(1));
            Assert.That(stage.Id, Is.EqualTo("dayul-2"));
            Assert.That(stage.IsBoss, Is.False);
            Assert.That(stage.Title, Is.EqualTo("다율쌤 컴퓨터 · 2번 노드"));
        }

        [Test]
        public void Resolve_UnknownIdFallsBackToFirstNode()
        {
            StageInfo stage = StageCatalog.Resolve(string.Empty);

            Assert.That(stage.Id, Is.EqualTo("myeonghui-1"));
            Assert.That(stage.Waves.Count, Is.EqualTo(3));
        }

        [Test]
        public void Resolve_BossNodeIsMarkedAsFinal()
        {
            StageInfo stage = StageCatalog.Resolve("seonhan-boss");

            Assert.That(stage.IsBoss, Is.True);
            Assert.That(stage.Title, Is.EqualTo("선한쌤 컴퓨터 · 최종 노드"));
        }

        [Test]
        public void FirstBattle_GoesWormsThenPopupsThenBoth()
        {
            IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(0, 0);

            Assert.That(waves.Count, Is.EqualTo(3));
            Assert.That(Kinds(waves[0]), Is.EqualTo(new[] { WaveSpawnKind.FileWorm }));
            Assert.That(Kinds(waves[1]), Is.EqualTo(new[] { WaveSpawnKind.ErrorPopup }));
            Assert.That(Kinds(waves[2]), Is.EqualTo(new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.ErrorPopup }));
        }

        [Test]
        public void BattleNodes_GrowFromThreeWavesToFive()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                Assert.That(StageCatalog.WavesFor(computer, 0).Count, Is.EqualTo(3));
                Assert.That(StageCatalog.WavesFor(computer, 1).Count, Is.GreaterThanOrEqualTo(4));
                Assert.That(Total(StageCatalog.WavesFor(computer, 1)), Is.GreaterThan(Total(StageCatalog.WavesFor(computer, 0))));
            }

            Assert.That(StageCatalog.WavesFor(TeacherComputers.Count - 1, 1).Count, Is.EqualTo(5));
        }

        [Test]
        public void BattleWaves_OpenWindowsAndHaveEnemies()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                for (int index = 0; index < TeacherComputers.StagesPerComputer; index++)
                {
                    foreach (StageWave wave in StageCatalog.WavesFor(computer, index))
                    {
                        Assert.That(wave.Windows, Is.InRange(1, 3));
                        Assert.That(wave.Reward, Is.GreaterThan(0));
                        if (wave.Kind == StageWaveKind.Battle)
                        {
                            Assert.That(wave.EnemyCount, Is.GreaterThan(0));
                        }
                    }
                }
            }
        }

        [Test]
        public void GuardWaves_AlwaysHaveAWindowToStandOn()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                for (int index = 0; index < TeacherComputers.StagesPerComputer; index++)
                {
                    foreach (StageWave wave in StageCatalog.WavesFor(computer, index))
                    {
                        if (System.Array.IndexOf(Kinds(wave), WaveSpawnKind.SecurityGuard) >= 0)
                        {
                            Assert.That(wave.Windows, Is.GreaterThanOrEqualTo(2));
                        }
                    }
                }
            }
        }

        [Test]
        public void ThirdNode_IsASingleCaptureObjective()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(computer, 2);

                Assert.That(waves.Count, Is.EqualTo(1));
                Assert.That(waves[0].Kind, Is.EqualTo(StageWaveKind.Capture));
                Assert.That(waves[0].CaptureSeconds, Is.GreaterThan(0f));
                Assert.That(waves[0].Reinforcements.Count, Is.GreaterThan(0));
                Assert.That(waves[0].Reward, Is.EqualTo(StageCatalog.CaptureReward));
            }
        }

        [Test]
        public void BossNode_EndsWithAStrongerBossOnLaterComputers()
        {
            int previousHealth = 0;
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(computer, 3);
                StageWave last = waves[waves.Count - 1];

                Assert.That(last.Kind, Is.EqualTo(StageWaveKind.Boss));
                Assert.That(last.BossHealth, Is.GreaterThan(previousHealth));
                Assert.That(last.BossTitle, Does.Contain(TeacherComputers.All[computer].Name));
                Assert.That(last.Reward, Is.EqualTo(StageCatalog.BossReward));
                previousHealth = last.BossHealth;
            }
        }

        [Test]
        public void Retry_RestartsAtTheBossOnceItWasReached()
        {
            StageInfo boss = StageCatalog.Resolve("myeonghui-boss");
            StageInfo battle = StageCatalog.Resolve("myeonghui-2");

            Assert.That(boss.RetryWaveIndex(0), Is.Zero);
            Assert.That(boss.RetryWaveIndex(boss.Waves.Count - 1), Is.EqualTo(boss.Waves.Count - 1));
            Assert.That(battle.RetryWaveIndex(3), Is.Zero);
        }

        [Test]
        public void TotalReward_SumsEveryWave()
        {
            Assert.That(StageCatalog.Resolve("myeonghui-1").TotalReward, Is.EqualTo(3));
            Assert.That(StageCatalog.Resolve("myeonghui-3").TotalReward, Is.EqualTo(StageCatalog.CaptureReward));
            Assert.That(StageCatalog.Resolve("myeonghui-boss").TotalReward, Is.EqualTo(1 + StageCatalog.BossReward));
        }

        [Test]
        public void MorphTarget_PicksAWalkerFromTheSameWave()
        {
            IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(0, 1);
            StageWave slimeWave = waves[waves.Count - 1];

            Assert.That(slimeWave.TryFindMorphTarget(out WaveSpawnKind kind), Is.True);
            Assert.That(kind, Is.EqualTo(WaveSpawnKind.Rider));
            Assert.That(EnemySpawner.CanMorphInto(WaveSpawnKind.MorphSlime), Is.False);
            Assert.That(EnemySpawner.CanMorphInto(WaveSpawnKind.ErrorPopup), Is.False);
        }

        private static WaveSpawnKind[] Kinds(StageWave wave)
        {
            List<WaveSpawnKind> kinds = new List<WaveSpawnKind>();
            foreach (WavePlan lane in wave.Lanes)
            {
                foreach (WaveGroup group in lane.Groups)
                {
                    kinds.Add(group.Kind);
                }
            }

            return kinds.ToArray();
        }

        private static int Total(IReadOnlyList<StageWave> waves)
        {
            int total = 0;
            foreach (StageWave wave in waves)
            {
                total += wave.EnemyCount;
            }

            return total;
        }
    }
}
