using System.Collections.Generic;
using SSW.Play;
using SSW.UserSelect;

namespace SSW.Stage
{
    internal static class StageCatalog
    {
        public const int CaptureReward = 3;
        public const int BossReward = 5;
        private const float CaptureSeconds = 14f;
        private const float GateSweepInterval = 15f;

        private static readonly WaveSpawnKind[][] CaptureGuards =
        {
            new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.ErrorPopup, WaveSpawnKind.UnityCube },
            new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.Studio, WaveSpawnKind.ErrorPopup },
            new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.Bear, WaveSpawnKind.UnityCube },
            new[] { WaveSpawnKind.Studio, WaveSpawnKind.Rider, WaveSpawnKind.ErrorPopup, WaveSpawnKind.Bear }
        };

        private static readonly WaveSpawnKind[][] BossAdds =
        {
            new[] { WaveSpawnKind.UnityCube, WaveSpawnKind.MorphSlime },
            new[] { WaveSpawnKind.Studio, WaveSpawnKind.Singer },
            new[] { WaveSpawnKind.Bear, WaveSpawnKind.Rider },
            new[] { WaveSpawnKind.Studio, WaveSpawnKind.UnityCube, WaveSpawnKind.Bear, WaveSpawnKind.Rider }
        };

        private static readonly BossKind[] BossKinds = { BossKind.Morph, BossKind.Singer, BossKind.Bear, BossKind.Principal };
        private static readonly string[] BossWaves = { StageTexts.MorphBossWave, StageTexts.SingerBossWave, StageTexts.BearBossWave, StageTexts.PrincipalBossWave };
        private static readonly string[] BossTitleFormats = { StageTexts.MorphBossTitleFormat, StageTexts.SingerBossTitleFormat, StageTexts.BearBossTitleFormat, StageTexts.PrincipalBossTitleFormat };
        private static readonly string[] BossStatusFormats = { StageTexts.MonsterStatusFormat, StageTexts.MonsterStatusFormat, StageTexts.MonsterStatusFormat, StageTexts.PrincipalStatusFormat };
        private static readonly int[] BossHealth = { 560, 520, 540, 640 };
        private static readonly int[] FirstNodeSweepFrom = { int.MaxValue, 2, 1, 0 };
        private static readonly int[] SecondNodeSweepFrom = { 2, 1, 0, 0 };
        private static readonly float[] SweepIntervals = { 16f, 15f, 14f, 13f };

        public static StageInfo Resolve(string stageId)
        {
            for (int c = 0; c < TeacherComputers.Count; c++)
            {
                TeacherComputer computer = TeacherComputers.All[c];
                for (int i = 0; i < computer.StageIds.Count; i++)
                {
                    if (computer.StageIds[i] == stageId)
                    {
                        return new StageInfo(computer, i, WavesFor(c, i));
                    }
                }
            }

            return new StageInfo(TeacherComputers.All[0], 0, WavesFor(0, 0));
        }

        public static IReadOnlyList<StageWave> WavesFor(int computer, int index)
        {
            switch (index)
            {
                case 0:
                    return Sweeping(FirstNode(computer), FirstNodeSweepFrom[computer], SweepIntervals[computer]);
                case 1:
                    return Sweeping(SecondNode(computer), SecondNodeSweepFrom[computer], SweepIntervals[computer]);
                case 2:
                    return new[] { StageWave.Capture(StageTexts.CaptureWave, CaptureSeconds, CaptureGuards[computer], computer < 2 ? StageLayouts.Climb : StageLayouts.ClimbHard, CaptureReward) };
                default:
                    return BossNode(computer);
            }
        }

        private static IReadOnlyList<StageWave> FirstNode(int computer)
        {
            switch (computer)
            {
                case 0:
                    return new[]
                    {
                        Wave(StageTexts.WormWave, StageLayouts.Low, Lane(WaveSpawnKind.FileWorm, 6)),
                        Wave(StageTexts.PopupWave, StageLayouts.Steps, Lane(WaveSpawnKind.ErrorPopup, 3)),
                        Wave(StageTexts.MixedWave, StageLayouts.Tower, Lane(WaveSpawnKind.FileWorm, 5), Lane(WaveSpawnKind.ErrorPopup, 2))
                    };
                case 1:
                    return new[]
                    {
                        Wave(StageTexts.WormWave, StageLayouts.Low, Lane(WaveSpawnKind.FileWorm, 5)),
                        Wave(StageTexts.StudioWave, StageLayouts.ScanRoom, Lane(WaveSpawnKind.Studio, 2), Lane(WaveSpawnKind.FileWorm, 2)),
                        Wave(StageTexts.SingerWave, StageLayouts.TrashSteps, Lane(WaveSpawnKind.Singer, 1), Lane(WaveSpawnKind.FileWorm, 4), Lane(WaveSpawnKind.ErrorPopup, 2))
                    };
                case 2:
                    return new[]
                    {
                        Wave(StageTexts.BearWave, StageLayouts.LiftShaft, Lane(WaveSpawnKind.Bear, 1), Lane(WaveSpawnKind.FileWorm, 4)),
                        Wave(StageTexts.SiteWave, StageLayouts.Steps, Lane(WaveSpawnKind.ClubSite, 1), Lane(WaveSpawnKind.FileWorm, 3)),
                        Wave(StageTexts.RiderWave, StageLayouts.LiftTower, Lane(WaveSpawnKind.Rider, 2), Lane(WaveSpawnKind.UnityCube, 1), Lane(WaveSpawnKind.ErrorPopup, 2))
                    };
                default:
                    return new[]
                    {
                        Wave(StageTexts.GuardWave, StageLayouts.ScanRoom, Lane(WaveSpawnKind.SecurityGuard, 2), Lane(WaveSpawnKind.FileWorm, 5)),
                        Wave(StageTexts.StudioWave, StageLayouts.SpringTower, Lane(WaveSpawnKind.Studio, 2), Lane(WaveSpawnKind.Rider, 2)),
                        Wave(StageTexts.CubeWave, StageLayouts.Tower, Lane(WaveSpawnKind.UnityCube, 2), Lane(WaveSpawnKind.Singer, 1), Lane(WaveSpawnKind.ErrorPopup, 2))
                    };
            }
        }

        private static IReadOnlyList<StageWave> SecondNode(int computer)
        {
            switch (computer)
            {
                case 0:
                    return new[]
                    {
                        Wave(StageTexts.RiderWave, StageLayouts.Springs, Lane(WaveSpawnKind.FileWorm, 4), Lane(WaveSpawnKind.Rider, 1)),
                        Wave(StageTexts.GuardWave, StageLayouts.Steps, Lane(WaveSpawnKind.SecurityGuard, 2), Lane(WaveSpawnKind.FileWorm, 3)),
                        Wave(StageTexts.CubeWave, StageLayouts.SpringTower, Lane(WaveSpawnKind.UnityCube, 2), Lane(WaveSpawnKind.FileWorm, 3)),
                        Wave(StageTexts.SlimeWave, StageLayouts.LiftTower, Lane(WaveSpawnKind.MorphSlime, 3), Lane(WaveSpawnKind.Rider, 2), Lane(WaveSpawnKind.ErrorPopup, 1))
                    };
                case 1:
                    return new[]
                    {
                        Wave(StageTexts.StudioWave, StageLayouts.Trash, Lane(WaveSpawnKind.Studio, 3)),
                        Wave(StageTexts.GuardWave, StageLayouts.ScanRoom, Lane(WaveSpawnKind.SecurityGuard, 2), Lane(WaveSpawnKind.Singer, 1), Lane(WaveSpawnKind.FileWorm, 3)),
                        Wave(StageTexts.PopupWave, StageLayouts.TrashSteps, Lane(WaveSpawnKind.Studio, 2), Lane(WaveSpawnKind.ErrorPopup, 3)),
                        Wave(StageTexts.SingerWave, StageLayouts.ScanTower, Lane(WaveSpawnKind.Singer, 2), Lane(WaveSpawnKind.Studio, 3), Lane(WaveSpawnKind.FileWorm, 3))
                    };
                case 2:
                    return new[]
                    {
                        Wave(StageTexts.BearWave, StageLayouts.LiftShaft, Lane(WaveSpawnKind.Bear, 2), Lane(WaveSpawnKind.Rider, 1)),
                        Wave(StageTexts.SiteWave, StageLayouts.ScanRoom, Lane(WaveSpawnKind.ClubSite, 1), Lane(WaveSpawnKind.SecurityGuard, 2)),
                        Wave(StageTexts.CubeWave, StageLayouts.LiftTower, Lane(WaveSpawnKind.UnityCube, 2), Lane(WaveSpawnKind.Bear, 1), Lane(WaveSpawnKind.FileWorm, 3)),
                        Wave(StageTexts.SiteWave, StageLayouts.ScanTower, Lane(WaveSpawnKind.ClubSite, 2), Lane(WaveSpawnKind.Rider, 2), Lane(WaveSpawnKind.FileWorm, 3))
                    };
                default:
                    return new[]
                    {
                        Wave(StageTexts.BearWave, StageLayouts.Trash, Lane(WaveSpawnKind.Bear, 2), Lane(WaveSpawnKind.MorphSlime, 3)),
                        Wave(StageTexts.SiteWave, StageLayouts.ScanTower, Lane(WaveSpawnKind.ClubSite, 1), Lane(WaveSpawnKind.Studio, 2), Lane(WaveSpawnKind.SecurityGuard, 2)),
                        Wave(StageTexts.SingerWave, StageLayouts.SpringTower, Lane(WaveSpawnKind.Singer, 2), Lane(WaveSpawnKind.Rider, 2), Lane(WaveSpawnKind.FileWorm, 4)),
                        Wave(StageTexts.CubeWave, StageLayouts.LiftTower, Lane(WaveSpawnKind.UnityCube, 2), Lane(WaveSpawnKind.Bear, 1), Lane(WaveSpawnKind.ErrorPopup, 3)),
                        Wave(StageTexts.MixedWave, StageLayouts.ScanTower, Lane(WaveSpawnKind.ClubSite, 1), Lane(WaveSpawnKind.MorphSlime, 3), Lane(WaveSpawnKind.Studio, 2), Lane(WaveSpawnKind.SecurityGuard, 2))
                    };
            }
        }

        private static IReadOnlyList<StageWave> BossNode(int computer)
        {
            TeacherComputer owner = TeacherComputers.All[computer];
            WaveSpawnKind[] adds = BossAdds[computer];
            BossKind kind = BossKinds[computer];
            StageWave gate = Wave(StageTexts.BossGateWave, StageLayouts.Steps, Lane(adds[0], 2), Lane(WaveSpawnKind.SecurityGuard, 2), Lane(WaveSpawnKind.FileWorm, 3));
            if (computer > 0)
            {
                gate.WithSweeps(GateSweepInterval);
            }

            return new[]
            {
                gate,
                StageWave.Boss(BossWaves[computer], kind, string.Format(BossTitleFormats[computer], owner.Name), BossStatusFormats[computer], BossHealth[computer], adds, kind == BossKind.Principal ? StageLayouts.PrincipalHall : StageLayouts.Arena, BossReward)
            };
        }

        private static IReadOnlyList<StageWave> Sweeping(IReadOnlyList<StageWave> waves, int from, float interval)
        {
            for (int i = from; i < waves.Count; i++)
            {
                waves[i].WithSweeps(interval);
            }

            return waves;
        }

        private static StageWave Wave(string description, IReadOnlyList<StageWindowSpec> layout, params WavePlan[] lanes)
        {
            return StageWave.Battle(description, lanes, layout);
        }

        private static WavePlan Lane(WaveSpawnKind kind, int count)
        {
            return new WavePlan(string.Empty, new[] { new WaveGroup(kind, count, Interval(kind), string.Empty) });
        }

        private static float Interval(WaveSpawnKind kind)
        {
            switch (kind)
            {
                case WaveSpawnKind.FileWorm:
                    return 0.65f;
                case WaveSpawnKind.ErrorPopup:
                    return 1.35f;
                case WaveSpawnKind.SecurityGuard:
                    return 0.55f;
                case WaveSpawnKind.ClubSite:
                    return 4f;
                default:
                    return 1.45f;
            }
        }
    }
}
