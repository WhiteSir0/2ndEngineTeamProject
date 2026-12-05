using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class DefragCards
    {
        private const float DebutTrigger = 0.5f;
        private const float ReturnTrigger = 0.62f;
        private const float SecondTrigger = 0.3f;
        private const float HealthChunk = 0.24f;
        private const float WindupSeconds = 0.85f;
        private const float SoundGap = 0.34f;
        private static readonly Color CollapseAccent = new Color32(0x00, 0xC0, 0xC0, 0xFF);
        private static readonly Color SectorAccent = new Color32(0xFF, 0x50, 0x50, 0xFF);

        public static IBossCard[] Create(Playfield field, IHittable owner, int tier)
        {
            if (tier == 0)
            {
                return new IBossCard[] { new ClusterCollapseCard(owner, DebutTrigger, tier) };
            }

            return new IBossCard[] { new ClusterCollapseCard(owner, ReturnTrigger, tier), new BadSectorCard(field, SecondTrigger) };
        }

        private sealed class ClusterCollapseCard : IBossCard
        {
            private const float Duration = 16f;
            private const float RainInterval = 0.6f;
            private const float RainSpacing = 46f;
            private const float RainSpeed = 80f;
            private const float RainSafeHalf = 28f;
            private const float RainSwing = 0.3f;
            private const float RainRate = 0.7f;
            private const float SweepInterval = 2.4f;
            private const float SweepWarn = 0.6f;
            private const float SweepSpacing = 30f;
            private const float SweepSpeed = 70f;
            private const float SweepSafeHalf = 26f;
            private const float SweepSwing = 0.3f;
            private const float SweepRate = 1.1f;
            private const float RingInterval = 1.2f;
            private const int RingCount = 16;
            private const int BeamRingCount = 10;
            private const float BeamRainInterval = 0.85f;
            private const float RingSpeed = 64f;
            private const float RingSpin = 11f;
            private const float BeamFirst = 1.4f;
            private const float BeamInterval = 3.6f;
            private const float BeamWidth = 10f;
            private const float BeamWarn = 0.5f;
            private const float BeamCharge = 0.65f;
            private const float BeamLockLead = 0.3f;
            private const float BeamSustain = 0.55f;
            private const float BeamFade = 0.2f;
            private const int BeamDamage = 10;
            private const float ForkSpread = 38f;
            private const int MaxBeams = 3;

            private readonly IHittable owner;
            private readonly int beamCount;
            private readonly int[] beams = { LaserField.InvalidHandle, LaserField.InvalidHandle, LaserField.InvalidHandle };
            private float rainTimer;
            private float sweepTimer;
            private float ringTimer;
            private float beamTimer;
            private float soundTimer;
            private float spin;
            private int beat;
            private int side;
            private bool warned;

            public ClusterCollapseCard(IHittable owner, float trigger, int tier)
            {
                this.owner = owner;
                beamCount = tier > 0 ? MaxBeams : 1;
                Spec = new BossCardSpec(BossCardTexts.DefragCollapseHeader, BossCardTexts.DefragCollapseCleared, BossCardTexts.DefragCollapseDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, CollapseAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                rainTimer = 0f;
                sweepTimer = 1.2f;
                ringTimer = 0.4f;
                beamTimer = BeamFirst;
                soundTimer = 0f;
                spin = 0f;
                beat = 0;
                side = 0;
                warned = false;
                for (int i = 0; i < MaxBeams; i++)
                {
                    beams[i] = LaserField.InvalidHandle;
                }
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                soundTimer -= deltaTime;
                bool beaming = TickBeams(field, origin, deltaTime);

                rainTimer -= deltaTime;
                if (rainTimer <= 0f)
                {
                    rainTimer = beaming ? BeamRainInterval : RainInterval;
                    float spacing = RainSpacing / danmaku.Density;
                    float offset = (beat % 2 == 0 ? 0.25f : 0.75f) * spacing;
                    float safeX = area.center.x + Mathf.Sin(elapsed * RainRate) * area.width * RainSwing;
                    DanmakuShot drop = DanmakuShot.Of(DanmakuStyle.Rice, beat % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.Cyan, new Vector2(0f, area.yMin + 2f), 90f, RainSpeed).Hurting(5);
                    ProgramPatterns.Rain(danmaku, in drop, area, spacing, offset, safeX, RainSafeHalf);
                    beat++;
                }

                sweepTimer -= deltaTime;
                float edgeX = side % 2 == 0 ? area.xMin + 2f : area.xMax - 2f;
                if (!warned && sweepTimer <= SweepWarn)
                {
                    warned = true;
                    float predicted = SafeY(area, elapsed + sweepTimer);
                    field.Rings.Burst(new Vector2(edgeX, predicted), SectorAccent, 64f, 10f, SweepWarn);
                    field.Play(UiSound.Warning);
                }

                if (sweepTimer <= 0f)
                {
                    sweepTimer = SweepInterval;
                    warned = false;
                    float angle = side % 2 == 0 ? 0f : 180f;
                    float spacing = SweepSpacing / danmaku.Density;
                    DanmakuShot block = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, new Vector2(edgeX, 0f), angle, SweepSpeed).Hurting(5);
                    ProgramPatterns.Sweep(danmaku, in block, area, spacing, spacing * 0.5f, SafeY(area, elapsed), SweepSafeHalf);
                    side++;
                }

                ringTimer -= deltaTime;
                if (ringTimer <= 0f)
                {
                    ringTimer = RingInterval;
                    spin = Mathf.Repeat(spin + RingSpin, 360f);
                    DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Green, origin, spin, RingSpeed).Hurting(5);
                    danmaku.Ring(in ring, danmaku.Scaled(beaming ? BeamRingCount : RingCount));
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }
            }

            private bool TickBeams(Playfield field, Vector2 origin, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                beamTimer -= deltaTime;
                if (beamTimer <= 0f)
                {
                    beamTimer = BeamInterval;
                    float aim = field.Danmaku.AngleTo(origin);
                    LaserShot center = LaserShot.Of(DanmakuTint.Cyan, origin, aim, BeamWidth)
                        .Hurting(BeamDamage)
                        .Aimed(BeamLockLead)
                        .Timed(BeamWarn, BeamCharge, BeamSustain, BeamFade)
                        .Marked()
                        .From(owner);
                    beams[0] = lasers.Charge(in center);
                    if (beamCount > 1)
                    {
                        LaserShot flank = center.Fixed().Colored(DanmakuTint.Blue);
                        beams[1] = lasers.Charge(flank.Toward(aim - ForkSpread));
                        beams[2] = lasers.Charge(flank.Toward(aim + ForkSpread));
                    }

                    field.Rings.Burst(origin, CollapseAccent, 46f, 6f, BeamWarn);
                    field.Play(UiSound.Warning);
                }

                bool firing = false;
                for (int i = 0; i < beamCount; i++)
                {
                    lasers.Move(beams[i], origin);
                    firing |= lasers.IsFiring(beams[i]);
                }

                return firing;
            }

            private static float SafeY(Rect area, float time)
            {
                return area.center.y + Mathf.Sin(time * SweepRate) * area.height * SweepSwing;
            }
        }

        private sealed class BadSectorCard : IBossCard
        {
            private const float Duration = 15f;
            private const float MarkInterval = 0.35f;
            private const float FuseSeconds = 0.7f;
            private const int BurstCount = 10;
            private const float BurstSpeed = 70f;
            private const int InnerCount = 5;
            private const float InnerSpeed = 45f;
            private const float Snap = 32f;
            private const float EdgeInset = 40f;
            private const float TopInset = 100f;
            private const float PlayerAvoid = 64f;
            private const int MarkAttempts = 4;
            private const float SpiralInterval = 0.12f;
            private const int SpiralArms = 2;
            private const float SpiralStep = 13f;
            private const float SpiralSpeed = 74f;
            private const float ScanMarkInterval = 0.55f;
            private const float ScanFirst = 1.8f;
            private const float ScanInterval = 5.2f;
            private const float ScanWidth = 10f;
            private const float ScanWarn = 0.6f;
            private const float ScanCharge = 0.7f;
            private const float ScanSustain = 2.5f;
            private const float ScanFade = 0.2f;
            private const int ScanDamage = 10;
            private const float ScanGapHalf = 42f;
            private const float ScanShiftMin = 68f;
            private const float ScanShiftMax = 148f;

            private readonly DelayedBursts bursts = new DelayedBursts();
            private readonly ScanLine scan;
            private float markTimer;
            private float spiralTimer;
            private float scanTimer;
            private float soundTimer;
            private float spiral;
            private int popped;
            private int scans;

            public BadSectorCard(Playfield field, float trigger)
            {
                scan = new ScanLine(field);
                Spec = new BossCardSpec(BossCardTexts.DefragBadSectorHeader, BossCardTexts.DefragBadSectorCleared, BossCardTexts.DefragBadSectorDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, SectorAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                bursts.Clear();
                scan.Cancel();
                markTimer = 0.2f;
                spiralTimer = 0f;
                scanTimer = ScanFirst;
                soundTimer = 0f;
                spiral = 0f;
                popped = 0;
                scans = 0;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;
                scan.Tick(deltaTime);
                scanTimer -= deltaTime;
                if (scanTimer <= 0f && !scan.IsBusy)
                {
                    scanTimer = ScanInterval;
                    LaunchScan(field, origin);
                }

                markTimer -= deltaTime;
                if (markTimer <= 0f)
                {
                    markTimer = scan.IsBusy ? ScanMarkInterval : MarkInterval;
                    Mark(field);
                }

                bursts.Advance(deltaTime);
                while (bursts.TryTakeReady(out Vector2 point))
                {
                    DanmakuShot shard = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Red, point, popped * 17f, BurstSpeed).Hurting(5);
                    DanmakuShot core = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, point, popped * 17f + 18f, InnerSpeed).Hurting(5);
                    danmaku.Ring(in shard, danmaku.Scaled(BurstCount));
                    danmaku.Ring(in core, danmaku.Scaled(InnerCount));
                    field.Sparks.Burst(point, Vector2.up, 6, 110f, Color.white, SectorAccent, 180f, 0.2f, 2);
                    popped++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Hit);
                    }
                }

                spiralTimer -= deltaTime;
                if (spiralTimer <= 0f)
                {
                    spiralTimer = SpiralInterval;
                    spiral = Mathf.Repeat(spiral + SpiralStep, 360f);
                    DanmakuShot arm = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Blue, origin, spiral, SpiralSpeed).Hurting(5);
                    danmaku.Ring(in arm, SpiralArms);
                }
            }

            private void Mark(Playfield field)
            {
                Rect area = field.World.Area;
                Vector2 player = field.Player.Body.Center;
                for (int attempt = 0; attempt < MarkAttempts; attempt++)
                {
                    float x = Mathf.Round(Random.Range(area.xMin + EdgeInset, area.xMax - EdgeInset) / Snap) * Snap;
                    float y = Mathf.Round(Random.Range(area.yMin + TopInset, area.yMax - EdgeInset) / Snap) * Snap;
                    Vector2 point = new Vector2(x, y);
                    if ((point - player).sqrMagnitude < PlayerAvoid * PlayerAvoid)
                    {
                        continue;
                    }

                    if (bursts.Add(point, FuseSeconds))
                    {
                        field.Rings.Burst(point, SectorAccent, 36f, 6f, FuseSeconds);
                    }

                    return;
                }
            }

            private void LaunchScan(Playfield field, Vector2 origin)
            {
                bool downward = scans % 2 == 0;
                scans++;
                Rect area = field.World.Area;
                float gapX = ProgramPatterns.PickScanGap(area, field.Player.Body.Center.x, ScanGapHalf, ScanShiftMin, ScanShiftMax);
                LaserShot template = LaserShot.Of(DanmakuTint.Red, origin, 0f, ScanWidth)
                    .Hurting(ScanDamage)
                    .Timed(ScanWarn, ScanCharge, ScanSustain, ScanFade);
                scan.Launch(in template, gapX, ScanGapHalf, downward);
                ProgramPatterns.ShowSafeGap(field, area, gapX, downward, ProgramBossTexts.SafeGapCallout);
                field.Rings.Burst(origin, SectorAccent, 52f, 8f, ScanWarn);
                field.Play(UiSound.DiskSeek);
            }
        }
    }
}
