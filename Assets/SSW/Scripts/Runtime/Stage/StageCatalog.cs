using System.Collections.Generic;
using SSW.Play;
using SSW.UserSelect;
using UnityEngine;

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
            new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.ErrorPopup, WaveSpawnKind.UnityCube, WaveSpawnKind.SpamSwarm },
            new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.Studio, WaveSpawnKind.ErrorPopup, WaveSpawnKind.TaskKiller },
            new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.Bear, WaveSpawnKind.UnityCube, WaveSpawnKind.Quarantine },
            new[] { WaveSpawnKind.Studio, WaveSpawnKind.Rider, WaveSpawnKind.ErrorPopup, WaveSpawnKind.Bear, WaveSpawnKind.Vaccine }
        };

        private static readonly WaveSpawnKind[][] BossAdds =
        {
            new[] { WaveSpawnKind.UnityCube, WaveSpawnKind.MorphSlime },
            new[] { WaveSpawnKind.Studio, WaveSpawnKind.Singer },
            new[] { WaveSpawnKind.Bear, WaveSpawnKind.Rider },
            new[] { WaveSpawnKind.Studio, WaveSpawnKind.UnityCube, WaveSpawnKind.Bear, WaveSpawnKind.Rider }
        };

        private static readonly WavePhase[] GateFinale =
        {
            Intro(StageTexts.GateTip, Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.SpamSwarm, 1), Of(WaveSpawnKind.ForkBomb, 2)),
            Intro(StageTexts.GateTip, Of(WaveSpawnKind.TaskKiller, 1), Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.Firewall, 1)),
            Intro(StageTexts.GateTip, Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.Quarantine, 2), Of(WaveSpawnKind.ScreenSaver, 1)),
            Intro(StageTexts.GateTip, Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Firewall, 1), Of(WaveSpawnKind.Vaccine, 1))
        };

        private static readonly BossKind[] BossKinds = { BossKind.Morph, BossKind.Singer, BossKind.Bear, BossKind.Principal };
        private static readonly string[] BossWaves = { StageTexts.MorphBossWave, StageTexts.SingerBossWave, StageTexts.BearBossWave, StageTexts.PrincipalBossWave };
        private static readonly string[] BossTitleFormats = { StageTexts.MorphBossTitleFormat, StageTexts.SingerBossTitleFormat, StageTexts.BearBossTitleFormat, StageTexts.PrincipalBossTitleFormat };
        private static readonly string[] BossStatusFormats = { StageTexts.MonsterStatusFormat, StageTexts.MonsterStatusFormat, StageTexts.MonsterStatusFormat, StageTexts.PrincipalStatusFormat };
        private static readonly int[] BossHealth = { 2100, 4200, 5400, 12000 };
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
                        Wave(StageTexts.WormWave, StageLayouts.Low,
                            Phase(Of(WaveSpawnKind.FileWorm, 8)),
                            Intro(StageTexts.SpamTip, Of(WaveSpawnKind.SpamSwarm, 1), Of(WaveSpawnKind.FileWorm, 5))),
                        Wave(StageTexts.PopupWave, StageLayouts.Steps,
                            Phase(Of(WaveSpawnKind.ErrorPopup, 3), Of(WaveSpawnKind.FileWorm, 4)),
                            Intro(StageTexts.ZipTip, Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.FileWorm, 3)),
                            Phase(Of(WaveSpawnKind.SpamSwarm, 1), Of(WaveSpawnKind.ErrorPopup, 2))),
                        Wave(StageTexts.MixedWave, StageLayouts.Tower,
                            Phase(Of(WaveSpawnKind.FileWorm, 7), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Intro(StageTexts.ForkTip, Of(WaveSpawnKind.ForkBomb, 2), Of(WaveSpawnKind.FileWorm, 4)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.SpamSwarm, 1), Of(WaveSpawnKind.ErrorPopup, 2)))
                    };
                case 1:
                    return new[]
                    {
                        Wave(StageTexts.WormWave, StageLayouts.Low,
                            Phase(Of(WaveSpawnKind.FileWorm, 8), Of(WaveSpawnKind.SpamSwarm, 1)),
                            Intro(StageTexts.TaskTip, Of(WaveSpawnKind.TaskKiller, 1), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 1), Of(WaveSpawnKind.ForkBomb, 2), Of(WaveSpawnKind.FileWorm, 3))),
                        Wave(StageTexts.StudioWave, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.FileWorm, 4)),
                            Intro(StageTexts.FirewallTip, Of(WaveSpawnKind.Firewall, 1), Of(WaveSpawnKind.FileWorm, 4)),
                            Phase(Of(WaveSpawnKind.Studio, 1), Of(WaveSpawnKind.Firewall, 1), Of(WaveSpawnKind.SpamSwarm, 1))),
                        Wave(StageTexts.SingerWave, StageLayouts.TrashSteps,
                            Phase(Of(WaveSpawnKind.Singer, 1), Of(WaveSpawnKind.FileWorm, 6), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Intro(StageTexts.VaccineTip, Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.FileWorm, 3)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 1), Of(WaveSpawnKind.Vaccine, 1), Of(WaveSpawnKind.ZipArchive, 1)))
                    };
                case 2:
                    return new[]
                    {
                        Wave(StageTexts.BearWave, StageLayouts.LiftShaft,
                            Phase(Of(WaveSpawnKind.Bear, 1), Of(WaveSpawnKind.FileWorm, 8)),
                            Intro(StageTexts.ScanTip, Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Bear, 1), Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(StageTexts.SiteWave, StageLayouts.Steps,
                            Phase(Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.FileWorm, 7)),
                            Intro(StageTexts.QuarantineTip, Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.Quarantine, 2), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Vaccine, 2))),
                        Wave(StageTexts.RiderWave, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.Rider, 2), Of(WaveSpawnKind.UnityCube, 1), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Intro(StageTexts.SaverTip, Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.Rider, 1), Of(WaveSpawnKind.Quarantine, 2), Of(WaveSpawnKind.Firewall, 2)))
                    };
                default:
                    return new[]
                    {
                        Wave(StageTexts.GuardWave, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.SecurityGuard, 3), Of(WaveSpawnKind.FileWorm, 8)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.SpamSwarm, 3)),
                            Phase(Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.FileWorm, 6))),
                        Wave(StageTexts.StudioWave, StageLayouts.SpringTower,
                            Phase(Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.Rider, 2)),
                            Phase(Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.ForkBomb, 4), Of(WaveSpawnKind.Studio, 1))),
                        Wave(StageTexts.CubeWave, StageLayouts.Tower,
                            Phase(Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.Singer, 1), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.TaskKiller, 3)),
                            Phase(Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.SpamSwarm, 3)))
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
                        Wave(StageTexts.RiderWave, StageLayouts.Springs,
                            Phase(Of(WaveSpawnKind.FileWorm, 6), Of(WaveSpawnKind.Rider, 1)),
                            Phase(Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.Rider, 1)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.FileWorm, 4))),
                        Wave(StageTexts.GuardWave, StageLayouts.Steps,
                            Phase(Of(WaveSpawnKind.SecurityGuard, 2), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.ForkBomb, 2), Of(WaveSpawnKind.SecurityGuard, 1)),
                            Phase(Of(WaveSpawnKind.SpamSwarm, 1), Of(WaveSpawnKind.SecurityGuard, 2), Of(WaveSpawnKind.FileWorm, 3))),
                        Wave(StageTexts.CubeWave, StageLayouts.SpringTower,
                            Phase(Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 2)),
                            Phase(Of(WaveSpawnKind.UnityCube, 1), Of(WaveSpawnKind.ForkBomb, 2), Of(WaveSpawnKind.SpamSwarm, 1))),
                        Wave(StageTexts.SlimeWave, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.MorphSlime, 3), Of(WaveSpawnKind.Rider, 1)),
                            Phase(Of(WaveSpawnKind.ForkBomb, 3), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.MorphSlime, 2), Of(WaveSpawnKind.SpamSwarm, 1)))
                    };
                case 1:
                    return new[]
                    {
                        Wave(StageTexts.StudioWave, StageLayouts.Trash,
                            Phase(Of(WaveSpawnKind.Studio, 3)),
                            Phase(Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.FileWorm, 4)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Studio, 1))),
                        Wave(StageTexts.GuardWave, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.SecurityGuard, 3), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.Singer, 1)),
                            Phase(Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.TaskKiller, 1), Of(WaveSpawnKind.SpamSwarm, 1))),
                        Wave(StageTexts.PopupWave, StageLayouts.TrashSteps,
                            Phase(Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.Firewall, 1)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.ErrorPopup, 2), Of(WaveSpawnKind.ForkBomb, 2))),
                        Wave(StageTexts.SingerWave, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.Singer, 2), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.Firewall, 1), Of(WaveSpawnKind.Studio, 1)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.Singer, 1)))
                    };
                case 2:
                    return new[]
                    {
                        Wave(StageTexts.BearWave, StageLayouts.LiftShaft,
                            Phase(Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.Rider, 1)),
                            Phase(Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.Quarantine, 2), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.Bear, 1))),
                        Wave(StageTexts.SiteWave, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.SecurityGuard, 3)),
                            Phase(Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.RealtimeScan, 1)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.Quarantine, 3))),
                        Wave(StageTexts.CubeWave, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.Bear, 1), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.ForkBomb, 3)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(StageTexts.SiteWave, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.ClubSite, 2), Of(WaveSpawnKind.Rider, 2)),
                            Phase(Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.Quarantine, 2)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.FileWorm, 6)))
                    };
                default:
                    return new[]
                    {
                        Wave(StageTexts.BearWave, StageLayouts.Trash,
                            Phase(Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.MorphSlime, 3)),
                            Phase(Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.SpamSwarm, 3)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.Vaccine, 2))),
                        Wave(StageTexts.SiteWave, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.SecurityGuard, 3)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.Quarantine, 3)),
                            Phase(Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.ForkBomb, 4))),
                        Wave(StageTexts.SingerWave, StageLayouts.SpringTower,
                            Phase(Of(WaveSpawnKind.Singer, 2), Of(WaveSpawnKind.Rider, 2), Of(WaveSpawnKind.FileWorm, 8)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.Vaccine, 3)),
                            Phase(Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.SpamSwarm, 3))),
                        Wave(StageTexts.CubeWave, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.Bear, 1), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Phase(Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.Quarantine, 2), Of(WaveSpawnKind.ForkBomb, 3)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 2), Of(WaveSpawnKind.Firewall, 2))),
                        Wave(StageTexts.MixedWave, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.MorphSlime, 3), Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.SecurityGuard, 2)),
                            Phase(Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.Vaccine, 3)),
                            Phase(Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.SpamSwarm, 3)))
                    };
            }
        }

        private static IReadOnlyList<StageWave> BossNode(int computer)
        {
            TeacherComputer owner = TeacherComputers.All[computer];
            WaveSpawnKind[] adds = BossAdds[computer];
            BossKind kind = BossKinds[computer];
            StageWave gate = Wave(StageTexts.BossGateWave, StageLayouts.Steps,
                Phase(Of(adds[0], 2), Of(WaveSpawnKind.SecurityGuard, 2), Of(WaveSpawnKind.FileWorm, 3)),
                GateFinale[computer]);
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

        private static StageWave Wave(string description, IReadOnlyList<StageWindowSpec> layout, params WavePhase[] phases)
        {
            int laneCount = 0;
            foreach (WavePhase phase in phases)
            {
                laneCount = Mathf.Max(laneCount, phase.Squads.Length);
            }

            WavePlan[] lanes = new WavePlan[laneCount];
            for (int lane = 0; lane < laneCount; lane++)
            {
                WaveGroup[] groups = new WaveGroup[phases.Length];
                for (int index = 0; index < phases.Length; index++)
                {
                    groups[index] = GroupFor(phases[index], lane, index);
                }

                lanes[lane] = new WavePlan(string.Empty, groups);
            }

            return StageWave.Battle(description, lanes, layout);
        }

        private static WaveGroup GroupFor(WavePhase phase, int lane, int index)
        {
            if (lane >= phase.Squads.Length)
            {
                return new WaveGroup(WaveSpawnKind.FileWorm, 0, 0f, string.Empty);
            }

            Squad squad = phase.Squads[lane];
            string announcement = lane == 0 && index > 0 ? phase.Tip : string.Empty;
            return new WaveGroup(squad.Kind, squad.Count, Interval(squad.Kind), announcement);
        }

        private static WavePhase Phase(params Squad[] squads)
        {
            return new WavePhase(StageTexts.ReinforceTip, squads);
        }

        private static WavePhase Intro(string tip, params Squad[] squads)
        {
            return new WavePhase(tip, squads);
        }

        private static Squad Of(WaveSpawnKind kind, int count)
        {
            return new Squad(kind, count);
        }

        private static float Interval(WaveSpawnKind kind)
        {
            switch (kind)
            {
                case WaveSpawnKind.FileWorm:
                    return 0.45f;
                case WaveSpawnKind.ErrorPopup:
                    return 1.0f;
                case WaveSpawnKind.SecurityGuard:
                    return 0.45f;
                case WaveSpawnKind.ClubSite:
                    return 4f;
                case WaveSpawnKind.SpamSwarm:
                    return 2.6f;
                case WaveSpawnKind.ScreenSaver:
                    return 3f;
                case WaveSpawnKind.ZipArchive:
                case WaveSpawnKind.RealtimeScan:
                case WaveSpawnKind.Firewall:
                    return 2f;
                case WaveSpawnKind.TaskKiller:
                case WaveSpawnKind.Vaccine:
                case WaveSpawnKind.Quarantine:
                    return 1.4f;
                default:
                    return 1.1f;
            }
        }

        private readonly struct Squad
        {
            public Squad(WaveSpawnKind kind, int count)
            {
                Kind = kind;
                Count = count;
            }

            public WaveSpawnKind Kind { get; }
            public int Count { get; }
        }

        private readonly struct WavePhase
        {
            public WavePhase(string tip, Squad[] squads)
            {
                Tip = tip;
                Squads = squads;
            }

            public string Tip { get; }
            public Squad[] Squads { get; }
        }
    }
}
