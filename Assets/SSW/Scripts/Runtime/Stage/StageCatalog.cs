using System;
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
        public const int MidBossReward = 3;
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
            Intro(Mal.lastwall, Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.ForkBomb, 3)),
            Intro(Mal.lastwall, Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.Firewall, 2)),
            Intro(Mal.lastwall, Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.ScreenSaver, 1)),
            Intro(Mal.lastwall, Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.Vaccine, 2))
        };

        private static readonly BossKind[] BossKinds = { BossKind.Morph, BossKind.Singer, BossKind.Bear, BossKind.Principal };
        private static readonly string[] BossWaves = { Mal.mhwave, Mal.dywave, Mal.shwave, Mal.principalwave };
        private static readonly string[] BossTitleFormats = { Mal.mhtitle, Mal.dytitle, Mal.shtitle, Mal.principaltitle };
        private static readonly string[] BossStatusFormats = { Mal.bosshp, Mal.bosshp, Mal.bosshp, Mal.principalhp };
        private static readonly int[] BossHealth = { 3300, 7200, 13000, 14500 };
        private static readonly int[] FirstNodeSweepFrom = { int.MaxValue, 2, 1, 0 };
        private static readonly int[] SecondNodeSweepFrom = { 2, 1, 0, 0 };
        private static readonly float[] SweepIntervals = { 16f, 15f, 14f, 13f };

        private static readonly MidBoss[] CaptureNodeMidBosses =
        {
            new MidBoss(BossKind.Editor, Mal.unitywave, Mal.unitytitle, 2100, 0),
            new MidBoss(BossKind.CodeEditor, Mal.vswave, Mal.vstitle, 3800, 0),
            new MidBoss(BossKind.RiderIde, Mal.riderwave, Mal.ridertitle, 8000, 0),
            new MidBoss(BossKind.Printer, Mal.printerwave, Mal.printertitle, 10500, 1)
        };

        private static readonly MidBoss[] ReturnMidBosses =
        {
            new MidBoss(BossKind.Editor, Mal.unityagain, Mal.unitytitle, 2800, 1),
            new MidBoss(BossKind.CodeEditor, Mal.vsagain, Mal.vstitle, 6300, 1),
            new MidBoss(BossKind.RiderIde, Mal.rideragain, Mal.ridertitle, 10000, 1)
        };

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
                    return SecondNodeWaves(computer);
                case 2:
                    return new[]
                    {
                        StageWave.Capture(Mal.unzipme, CaptureSeconds, CaptureGuards[computer], Array.Empty<StageWindowSpec>(), CaptureReward),
                        MidBossWave(computer, CaptureNodeMidBosses[computer])
                    };
                default:
                    return BossNode(computer);
            }
        }

        private static IReadOnlyList<StageWave> SecondNodeWaves(int computer)
        {
            IReadOnlyList<StageWave> waves = Sweeping(SecondNode(computer), SecondNodeSweepFrom[computer], SweepIntervals[computer]);
            if (computer == 0)
            {
                return waves;
            }

            StageWave[] withMidBoss = new StageWave[waves.Count + 1];
            for (int i = 0; i < waves.Count; i++)
            {
                withMidBoss[i] = waves[i];
            }

            withMidBoss[waves.Count] = MidBossWave(computer - 1, ReturnMidBosses[computer - 1]);
            return withMidBoss;
        }

        private static StageWave MidBossWave(int owner, MidBoss midBoss)
        {
            string title = string.Format(midBoss.TitleFormat, TeacherComputers.All[owner].Name);
            return StageWave.Boss(midBoss.WaveText, midBoss.Kind, title, Mal.programhp, midBoss.Health, Array.Empty<WaveSpawnKind>(), StageLayouts.Arena, MidBossReward)
                .WithBossTier(midBoss.Tier);
        }

        private static IReadOnlyList<StageWave> FirstNode(int computer)
        {
            switch (computer)
            {
                case 0:
                    return new[]
                    {
                        Wave(Mal.shortcutsquad, StageLayouts.Low,
                            Phase(Of(WaveSpawnKind.Shortcut, 8), Of(WaveSpawnKind.FileWorm, 8)),
                            Intro(Mal.shortcutweak, Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.FileWorm, 6)),
                            Intro(Mal.spamtrain, Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.SecurityGuard, 1))),
                        Wave(Mal.popuprush, StageLayouts.Steps,
                            Phase(Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.ErrorPopup, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Intro(Mal.zipsplit, Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.ErrorPopup, 3))),
                        Wave(Mal.mixbag, StageLayouts.Tower,
                            Phase(Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.FileWorm, 8), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Intro(Mal.forkbomb, Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ForkBomb, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.ErrorPopup, 2)))
                    };
                case 1:
                    return new[]
                    {
                        Wave(Mal.shortcutsquad, StageLayouts.Low,
                            Phase(Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.FileWorm, 10), Of(WaveSpawnKind.SpamSwarm, 2)),
                            Intro(Mal.sniper, Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.ForkBomb, 3), Of(WaveSpawnKind.FileWorm, 5))),
                        Wave(Mal.vsrush, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Studio, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Intro(Mal.spinwall, Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(Mal.singerballoon, StageLayouts.TrashSteps,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Singer, 2), Of(WaveSpawnKind.FileWorm, 8), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Intro(Mal.vaxback, Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.FileWorm, 5)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.ZipArchive, 1)))
                    };
                case 2:
                    return new[]
                    {
                        Wave(Mal.bearbeam, StageLayouts.LiftShaft,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.FileWorm, 10)),
                            Intro(Mal.scanspin, Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.FileWorm, 8)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.RealtimeScan, 1), Of(WaveSpawnKind.SpamSwarm, 3))),
                        Wave(Mal.clubsite, StageLayouts.Steps,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.FileWorm, 9), Of(WaveSpawnKind.SecurityGuard, 2)),
                            Intro(Mal.cagedrone, Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.FileWorm, 7)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Vaccine, 2))),
                        Wave(Mal.riderthrow, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Rider, 3), Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Intro(Mal.dvdlogo, Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.FileWorm, 8)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Rider, 2), Of(WaveSpawnKind.Quarantine, 2), Of(WaveSpawnKind.Firewall, 2)))
                    };
                default:
                    return new[]
                    {
                        Wave(Mal.guardsup, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.SecurityGuard, 4), Of(WaveSpawnKind.FileWorm, 10)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.SpamSwarm, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.FileWorm, 8))),
                        Wave(Mal.vsrush, StageLayouts.SpringTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Studio, 3), Of(WaveSpawnKind.Rider, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.FileWorm, 7)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.ForkBomb, 4), Of(WaveSpawnKind.Studio, 2))),
                        Wave(Mal.cubewarp, StageLayouts.Tower,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.UnityCube, 3), Of(WaveSpawnKind.Singer, 2), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 2), Of(WaveSpawnKind.TaskKiller, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.SpamSwarm, 3)))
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
                        Wave(Mal.riderthrow, StageLayouts.Springs,
                            Phase(Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.FileWorm, 8), Of(WaveSpawnKind.Rider, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.Rider, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.FileWorm, 6), Of(WaveSpawnKind.SecurityGuard, 1))),
                        Wave(Mal.guardsup, StageLayouts.Steps,
                            Phase(Of(WaveSpawnKind.Shortcut, 10), Of(WaveSpawnKind.SecurityGuard, 3), Of(WaveSpawnKind.FileWorm, 7)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ForkBomb, 3), Of(WaveSpawnKind.SecurityGuard, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.SecurityGuard, 3), Of(WaveSpawnKind.FileWorm, 5))),
                        Wave(Mal.cubewarp, StageLayouts.SpringTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.FileWorm, 7)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.UnityCube, 2), Of(WaveSpawnKind.ForkBomb, 3), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(Mal.jellywave, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.MorphSlime, 4), Of(WaveSpawnKind.Rider, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.ForkBomb, 3), Of(WaveSpawnKind.ErrorPopup, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.MorphSlime, 3), Of(WaveSpawnKind.SpamSwarm, 2)))
                    };
                case 1:
                    return new[]
                    {
                        Wave(Mal.vsrush, StageLayouts.Trash,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Studio, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(Mal.guardsup, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.SecurityGuard, 4), Of(WaveSpawnKind.FileWorm, 7)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.Singer, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(Mal.popuprush, StageLayouts.TrashSteps,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Studio, 2), Of(WaveSpawnKind.ErrorPopup, 4)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.Firewall, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.ErrorPopup, 3), Of(WaveSpawnKind.ForkBomb, 3))),
                        Wave(Mal.singerballoon, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 12), Of(WaveSpawnKind.Singer, 2), Of(WaveSpawnKind.FileWorm, 7), Of(WaveSpawnKind.SecurityGuard, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Vaccine, 2), Of(WaveSpawnKind.Firewall, 2), Of(WaveSpawnKind.Studio, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.TaskKiller, 2), Of(WaveSpawnKind.SpamSwarm, 2), Of(WaveSpawnKind.Singer, 2)))
                    };
                case 2:
                    return new[]
                    {
                        Wave(Mal.bearbeam, StageLayouts.LiftShaft,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.Rider, 2), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.FileWorm, 6)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(Mal.clubsite, StageLayouts.ScanRoom,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.SecurityGuard, 4)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.RealtimeScan, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.SecurityGuard, 2))),
                        Wave(Mal.cubewarp, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.UnityCube, 3), Of(WaveSpawnKind.Bear, 1), Of(WaveSpawnKind.FileWorm, 8)),
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.ForkBomb, 4), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.SpamSwarm, 3))),
                        Wave(Mal.clubsite, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ClubSite, 2), Of(WaveSpawnKind.Rider, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.Quarantine, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 1), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.FileWorm, 8)))
                    };
                default:
                    return new[]
                    {
                        Wave(Mal.bearbeam, StageLayouts.Trash,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.MorphSlime, 4), Of(WaveSpawnKind.SecurityGuard, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.SpamSwarm, 4)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.UnityCube, 2))),
                        Wave(Mal.clubsite, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 14), Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.Studio, 3), Of(WaveSpawnKind.SecurityGuard, 4)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.Singer, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.ForkBomb, 4), Of(WaveSpawnKind.SpamSwarm, 2))),
                        Wave(Mal.singerballoon, StageLayouts.SpringTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.Singer, 3), Of(WaveSpawnKind.Rider, 3), Of(WaveSpawnKind.FileWorm, 10)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 2), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.ErrorPopup, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.SpamSwarm, 3))),
                        Wave(Mal.cubewarp, StageLayouts.LiftTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.UnityCube, 3), Of(WaveSpawnKind.Bear, 2), Of(WaveSpawnKind.ErrorPopup, 4)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ZipArchive, 2), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.ForkBomb, 4)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 2), Of(WaveSpawnKind.Firewall, 3), Of(WaveSpawnKind.SecurityGuard, 2))),
                        Wave(Mal.mixbag, StageLayouts.ScanTower,
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ClubSite, 1), Of(WaveSpawnKind.MorphSlime, 4), Of(WaveSpawnKind.Studio, 3), Of(WaveSpawnKind.SecurityGuard, 3)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.TaskKiller, 3), Of(WaveSpawnKind.RealtimeScan, 2), Of(WaveSpawnKind.Vaccine, 3), Of(WaveSpawnKind.Singer, 2)),
                            Phase(Of(WaveSpawnKind.Shortcut, 16), Of(WaveSpawnKind.ScreenSaver, 2), Of(WaveSpawnKind.ZipArchive, 1), Of(WaveSpawnKind.Quarantine, 3), Of(WaveSpawnKind.SpamSwarm, 3)))
                    };
            }
        }

        private static IReadOnlyList<StageWave> BossNode(int computer)
        {
            TeacherComputer owner = TeacherComputers.All[computer];
            WaveSpawnKind[] adds = BossAdds[computer];
            BossKind kind = BossKinds[computer];
            int shortcuts = 10 + computer * 2;
            int guards = computer == 0 ? 2 : 3;
            int worms = 5 + computer;
            StageWave gate = Wave(Mal.bossdoor, StageLayouts.Steps,
                Phase(Of(WaveSpawnKind.Shortcut, shortcuts), Of(adds[0], 2), Of(WaveSpawnKind.SecurityGuard, guards), Of(WaveSpawnKind.FileWorm, worms)),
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
            return new WavePhase(Mal.backup, squads);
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
                case WaveSpawnKind.Shortcut:
                    return 0.1f;
                case WaveSpawnKind.FileWorm:
                    return 0.28f;
                case WaveSpawnKind.ErrorPopup:
                    return 0.65f;
                case WaveSpawnKind.SecurityGuard:
                    return 0.35f;
                case WaveSpawnKind.ClubSite:
                    return 2.2f;
                case WaveSpawnKind.SpamSwarm:
                    return 1.4f;
                case WaveSpawnKind.ScreenSaver:
                    return 1.6f;
                case WaveSpawnKind.ZipArchive:
                case WaveSpawnKind.RealtimeScan:
                case WaveSpawnKind.Firewall:
                    return 1.1f;
                case WaveSpawnKind.TaskKiller:
                case WaveSpawnKind.Vaccine:
                case WaveSpawnKind.Quarantine:
                    return 0.85f;
                default:
                    return 0.65f;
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

        private readonly struct MidBoss
        {
            public MidBoss(BossKind kind, string waveText, string titleFormat, int health, int tier)
            {
                Kind = kind;
                WaveText = waveText;
                TitleFormat = titleFormat;
                Health = health;
                Tier = tier;
            }

            public BossKind Kind { get; }
            public string WaveText { get; }
            public string TitleFormat { get; }
            public int Health { get; }
            public int Tier { get; }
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
