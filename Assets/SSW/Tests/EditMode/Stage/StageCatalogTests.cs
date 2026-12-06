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
            Assert.That(stage.Title, Is.EqualTo(string.Format(Mal.stagenode, Mal.dayulssam, 2)));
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
            Assert.That(stage.Title, Is.EqualTo(string.Format(Mal.stageboss, Mal.seonhanssam)));
        }

        [Test]
        public void FirstBattle_OpensWithShortcutsAndWormsAndIntroducesANewThreatEachWave()
        {
            IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(0, 0);
            WaveSpawnKind[] introduced = { WaveSpawnKind.SpamSwarm, WaveSpawnKind.ZipArchive, WaveSpawnKind.ForkBomb };

            Assert.That(waves.Count, Is.EqualTo(3));
            Assert.That(waves[0].Lanes[0].Groups[0].Kind, Is.EqualTo(WaveSpawnKind.Shortcut));
            Assert.That(waves[0].Lanes[1].Groups[0].Kind, Is.EqualTo(WaveSpawnKind.FileWorm));
            for (int i = 0; i < waves.Count; i++)
            {
                Assert.That(System.Array.IndexOf(Kinds(waves[i]), introduced[i]), Is.GreaterThanOrEqualTo(0), introduced[i].ToString());
            }
        }

        [Test]
        public void BattleWaves_RunInSeveralPhasesThatAnnounceThemselves()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                for (int index = 0; index < 2; index++)
                {
                    foreach (StageWave wave in Battles(StageCatalog.WavesFor(computer, index)))
                    {
                        IReadOnlyList<WaveGroup> phases = wave.Lanes[0].Groups;

                        Assert.That(phases.Count, Is.GreaterThanOrEqualTo(2));
                        Assert.That(phases[0].Announcement, Is.Empty);
                        Assert.That(phases[phases.Count - 1].Announcement, Is.Not.Empty);
                        foreach (WavePlan lane in wave.Lanes)
                        {
                            Assert.That(lane.Groups.Count, Is.EqualTo(phases.Count));
                        }
                    }
                }
            }
        }

        [Test]
        public void BattleNodes_GrowFromThreeWavesToFive()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                Assert.That(Battles(StageCatalog.WavesFor(computer, 0)).Count, Is.EqualTo(3));
                Assert.That(Battles(StageCatalog.WavesFor(computer, 1)).Count, Is.GreaterThanOrEqualTo(4));
                Assert.That(Total(StageCatalog.WavesFor(computer, 1)), Is.GreaterThan(Total(StageCatalog.WavesFor(computer, 0))));
            }

            Assert.That(Battles(StageCatalog.WavesFor(TeacherComputers.Count - 1, 1)).Count, Is.EqualTo(5));
        }

        [Test]
        public void Waves_OpenWindowsExceptCaptureAndHaveEnemies()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                for (int index = 0; index < TeacherComputers.StagesPerComputer; index++)
                {
                    foreach (StageWave wave in StageCatalog.WavesFor(computer, index))
                    {
                        Assert.That(wave.Layout.Count, wave.Kind == StageWaveKind.Capture ? Is.EqualTo(0) : Is.InRange(1, 4));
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
                            Assert.That(wave.PlatformWindows, Is.GreaterThanOrEqualTo(1));
                        }
                    }
                }
            }
        }

        [Test]
        public void ThirdNode_CapturesThenFightsADifferentProgramEachComputer()
        {
            HashSet<BossKind> programs = new HashSet<BossKind>();
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(computer, 2);

                Assert.That(waves.Count, Is.EqualTo(2));
                Assert.That(waves[0].Kind, Is.EqualTo(StageWaveKind.Capture));
                Assert.That(waves[0].CaptureSeconds, Is.GreaterThan(0f));
                Assert.That(waves[0].Reinforcements.Count, Is.GreaterThan(0));
                Assert.That(waves[0].Reward, Is.EqualTo(StageCatalog.CaptureReward));
                Assert.That(waves[1].Kind, Is.EqualTo(StageWaveKind.Boss));
                Assert.That(waves[1].BossHealth, Is.GreaterThan(0));
                Assert.That(waves[1].BossTitle, Does.Contain(TeacherComputers.All[computer].Name));
                Assert.That(waves[1].Reward, Is.EqualTo(StageCatalog.MidBossReward));
                Assert.That(programs.Add(waves[1].BossKind), Is.True, TeacherComputers.All[computer].Name);
            }
        }

        [Test]
        public void SecondNode_BringsBackThePreviousComputersProgramStronger()
        {
            IReadOnlyList<StageWave> first = StageCatalog.WavesFor(0, 1);
            Assert.That(first[first.Count - 1].Kind, Is.EqualTo(StageWaveKind.Battle));
            for (int computer = 1; computer < TeacherComputers.Count; computer++)
            {
                IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(computer, 1);
                StageWave debut = StageCatalog.WavesFor(computer - 1, 2)[1];
                StageWave comeback = waves[waves.Count - 1];

                Assert.That(comeback.Kind, Is.EqualTo(StageWaveKind.Boss));
                Assert.That(comeback.BossKind, Is.EqualTo(debut.BossKind));
                Assert.That(comeback.BossTier, Is.GreaterThan(debut.BossTier));
                Assert.That(comeback.BossHealth, Is.GreaterThan(debut.BossHealth));
                Assert.That(comeback.BossTitle, Is.EqualTo(debut.BossTitle));
                Assert.That(comeback.Reward, Is.EqualTo(StageCatalog.MidBossReward));
            }
        }

        [Test]
        public void BossNode_EndsWithTheComputersOwnBoss()
        {
            HashSet<BossKind> kinds = new HashSet<BossKind>();
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(computer, 3);
                StageWave last = waves[waves.Count - 1];

                Assert.That(last.Kind, Is.EqualTo(StageWaveKind.Boss));
                Assert.That(last.BossHealth, Is.GreaterThan(0));
                Assert.That(last.BossTitle, Does.Contain(TeacherComputers.All[computer].Name));
                Assert.That(string.Format(last.BossStatusFormat, 50), Does.Contain("50"));
                Assert.That(last.Reward, Is.EqualTo(StageCatalog.BossReward));
                Assert.That(kinds.Add(last.BossKind), Is.True, TeacherComputers.All[computer].Name);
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
            Assert.That(StageCatalog.Resolve("myeonghui-3").TotalReward, Is.EqualTo(StageCatalog.CaptureReward + StageCatalog.MidBossReward));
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

        [Test]
        public void EveryComputer_UsesItsOwnMixOfWindowKinds()
        {
            HashSet<string> mixes = new HashSet<string>();
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                SortedSet<StageWindowKind> kinds = new SortedSet<StageWindowKind>();
                for (int index = 0; index < 2; index++)
                {
                    foreach (StageWave wave in StageCatalog.WavesFor(computer, index))
                    {
                        foreach (StageWindowSpec spec in wave.Layout)
                        {
                            kinds.Add(spec.Kind);
                        }
                    }
                }

                Assert.That(mixes.Add(string.Join(",", kinds)), Is.True, TeacherComputers.All[computer].Name);
            }
        }

        [Test]
        public void OnlyThePrincipalComputerEndsWithThePrincipal()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(computer, 3);
                StageWave boss = waves[waves.Count - 1];
                bool final = computer == TeacherComputers.Count - 1;

                Assert.That(boss.BossKind == BossKind.Principal, Is.EqualTo(final));
                Assert.That(boss.SweepInterval, Is.EqualTo(0f));
            }
        }

        [Test]
        public void VaccineSweepsStartLaterAndGrowMoreFrequent()
        {
            float previous = float.MaxValue;
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                List<StageWave> second = Battles(StageCatalog.WavesFor(computer, 1));
                float interval = second[second.Count - 1].SweepInterval;

                Assert.That(interval, Is.GreaterThan(0f), TeacherComputers.All[computer].Name);
                Assert.That(interval, Is.LessThanOrEqualTo(previous), TeacherComputers.All[computer].Name);
                previous = interval;
            }

            foreach (StageWave wave in StageCatalog.WavesFor(0, 0))
            {
                Assert.That(wave.SweepInterval, Is.EqualTo(0f));
            }

            foreach (StageWave wave in StageCatalog.WavesFor(0, 2))
            {
                Assert.That(wave.SweepInterval, Is.EqualTo(0f));
            }
        }

        [Test]
        public void Layouts_KeepEveryWindowInsideTheReferenceScreen()
        {
            for (int computer = 0; computer < TeacherComputers.Count; computer++)
            {
                for (int index = 0; index < TeacherComputers.StagesPerComputer; index++)
                {
                    foreach (StageWave wave in StageCatalog.WavesFor(computer, index))
                    {
                        foreach (StageWindowSpec spec in wave.Layout)
                        {
                            UnityEngine.Vector2Int frame = SSW.PixelUI.OsWindowMetrics.FrameSize(spec.ClientSize);
                            Assert.That(spec.Position.x, Is.GreaterThanOrEqualTo(0));
                            Assert.That(spec.Position.y, Is.GreaterThanOrEqualTo(0));
                            Assert.That(spec.Position.x + frame.x, Is.LessThanOrEqualTo(StageLayouts.ReferenceWidth), spec.Kind + " " + spec.Position);
                            Assert.That(spec.Position.y + frame.y, Is.LessThanOrEqualTo(StageLayouts.ReferenceHeight), spec.Kind + " " + spec.Position);
                        }
                    }
                }
            }
        }

        private static WaveSpawnKind[] Kinds(StageWave wave)
        {
            List<WaveSpawnKind> kinds = new List<WaveSpawnKind>();
            foreach (WavePlan lane in wave.Lanes)
            {
                foreach (WaveGroup group in lane.Groups)
                {
                    if (group.Count > 0)
                    {
                        kinds.Add(group.Kind);
                    }
                }
            }

            return kinds.ToArray();
        }

        private static List<StageWave> Battles(IReadOnlyList<StageWave> waves)
        {
            List<StageWave> battles = new List<StageWave>();
            foreach (StageWave wave in waves)
            {
                if (wave.Kind == StageWaveKind.Battle)
                {
                    battles.Add(wave);
                }
            }

            return battles;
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
