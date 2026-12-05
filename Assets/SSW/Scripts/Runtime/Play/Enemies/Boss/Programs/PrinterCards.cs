using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class PrinterCards
    {
        private const float DebutTrigger = 0.5f;
        private const float ReturnTrigger = 0.64f;
        private const float SecondTrigger = 0.3f;
        private const float HealthChunk = 0.24f;
        private const float WindupSeconds = 0.85f;
        private const float SoundGap = 0.34f;
        private const int SheetDamage = 7;
        private static readonly Color SpoolerAccent = new Color32(0xFF, 0xB0, 0x40, 0xFF);
        private static readonly Color JamAccent = new Color32(0xFF, 0x50, 0x30, 0xFF);

        public static IBossCard[] Create(Playfield field, IHittable owner, float bottomOffset, int tier)
        {
            if (tier == 0)
            {
                return new IBossCard[] { new SpoolerOverloadCard(field, owner, bottomOffset, DebutTrigger, tier) };
            }

            return new IBossCard[] { new SpoolerOverloadCard(field, owner, bottomOffset, ReturnTrigger, tier), new JamChainCard(owner, bottomOffset, SecondTrigger) };
        }

        private sealed class SpoolerOverloadCard : IBossCard
        {
            private const float Duration = 16f;
            private const float DotSpacing = 13f;
            private const float LineStep = 30f;
            private const float LineSeconds = 2.4f;
            private const int HeadLines = 3;
            private const float UpperTop = 100f;
            private const float LowerOffset = 10f;
            private const float DotSpeed = 66f;
            private const float MarkerInterval = 0.18f;
            private const float SheetInterval = 1.3f;
            private const int SheetCount = 5;
            private const int BeamSheetCount = 3;
            private const float SheetSpread = 80f;
            private const float SheetSpeed = 45f;
            private const float SheetAccel = 20f;
            private const float SheetLimit = 85f;
            private const float TonerInterval = 1.1f;
            private const int TonerCount = 16;
            private const int BeamTonerCount = 10;
            private const float TonerSpeed = 70f;
            private const float ScanFirst = 1.6f;
            private const float TierScanFirst = 1.2f;
            private const float ScanInterval = 5.8f;
            private const float TierScanInterval = 5.2f;
            private const float ScanWidth = 12f;
            private const float TierScanWidth = 14f;
            private const float ScanGapHalf = 42f;
            private const float TierScanGapHalf = 36f;
            private const float ScanWarn = 0.55f;
            private const float ScanCharge = 0.65f;
            private const float ScanSustain = 2.3f;
            private const float ScanFade = 0.2f;
            private const int LaserDamage = 10;
            private const float ScanShiftMin = 68f;
            private const float ScanShiftMax = 148f;
            private const float AimDelayAfterScan = 2.7f;
            private const float AimWidth = 10f;
            private const float AimWarn = 0.5f;
            private const float AimCharge = 0.65f;
            private const float AimLockLead = 0.28f;
            private const float AimSustain = 0.55f;
            private const float AimFade = 0.2f;

            private readonly IHittable owner;
            private readonly float bottomOffset;
            private readonly bool firesAim;
            private readonly float scanFirst;
            private readonly float scanInterval;
            private readonly float scanWidth;
            private readonly float scanGapHalf;
            private readonly ScanLine scan;
            private readonly PrintHead upper = new PrintHead(DotSpacing, LineStep);
            private readonly PrintHead lower = new PrintHead(DotSpacing, LineStep);
            private int aimBeam = LaserField.InvalidHandle;
            private float markerTimer;
            private float sheetTimer;
            private float tonerTimer;
            private float scanTimer;
            private float aimTimer;
            private float soundTimer;
            private int volley;
            private bool aimPending;

            public SpoolerOverloadCard(Playfield field, IHittable owner, float bottomOffset, float trigger, int tier)
            {
                this.owner = owner;
                this.bottomOffset = bottomOffset;
                scan = new ScanLine(field);
                firesAim = tier > 0;
                scanFirst = tier > 0 ? TierScanFirst : ScanFirst;
                scanInterval = tier > 0 ? TierScanInterval : ScanInterval;
                scanWidth = tier > 0 ? TierScanWidth : ScanWidth;
                scanGapHalf = tier > 0 ? TierScanGapHalf : ScanGapHalf;
                Spec = new BossCardSpec(BossCardTexts.PrinterSpoolerHeader, BossCardTexts.PrinterSpoolerCleared, BossCardTexts.PrinterSpoolerDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, SpoolerAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                Rect area = field.World.Area;
                float upperTop = area.yMin + UpperTop;
                float lowerTop = Mathf.Max(upperTop + LineStep * HeadLines, area.center.y + LowerOffset);
                upper.Begin(area, upperTop, upperTop + LineStep * (HeadLines - 1), true, LineSeconds);
                lower.Begin(area, lowerTop, lowerTop + LineStep * (HeadLines - 1), false, LineSeconds);
                scan.Cancel();
                aimBeam = LaserField.InvalidHandle;
                markerTimer = 0f;
                sheetTimer = 0.6f;
                tonerTimer = 0.3f;
                scanTimer = scanFirst;
                aimTimer = 0f;
                soundTimer = 0f;
                volley = 0;
                aimPending = false;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                Vector2 tray = new Vector2(origin.x, origin.y + bottomOffset);
                soundTimer -= deltaTime;
                bool beaming = TickLasers(field, area, tray, deltaTime);
                DanmakuShot upperDot = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Cyan, upper.Position, 90f, DotSpeed).Hurting(5);
                DanmakuShot lowerDot = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.White, lower.Position, 90f, DotSpeed).Hurting(5);
                upper.Tick(deltaTime, area, danmaku, in upperDot);
                lower.Tick(deltaTime, area, danmaku, in lowerDot);

                markerTimer -= deltaTime;
                if (markerTimer <= 0f)
                {
                    markerTimer = MarkerInterval;
                    field.Rings.Burst(upper.Position, SpoolerAccent, 6f, 20f, MarkerInterval);
                    field.Rings.Burst(lower.Position, SpoolerAccent, 6f, 20f, MarkerInterval);
                }

                sheetTimer -= deltaTime;
                if (sheetTimer <= 0f)
                {
                    sheetTimer = SheetInterval;
                    float angle = 90f + (volley % 2 == 0 ? -8f : 8f);
                    DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, origin, angle, SheetSpeed)
                        .Accelerating(SheetAccel, SheetLimit)
                        .Hurting(SheetDamage);
                    danmaku.Fan(in sheet, danmaku.Scaled(beaming ? BeamSheetCount : SheetCount), SheetSpread);
                    volley++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.KeyPress);
                    }
                }

                tonerTimer -= deltaTime;
                if (tonerTimer <= 0f)
                {
                    tonerTimer = TonerInterval;
                    DanmakuShot toner = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Blue, origin, elapsed * 37f, TonerSpeed).Hurting(5);
                    danmaku.Ring(in toner, danmaku.Scaled(beaming ? BeamTonerCount : TonerCount));
                }
            }

            private bool TickLasers(Playfield field, Rect area, Vector2 tray, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                scan.Tick(deltaTime);
                scanTimer -= deltaTime;
                if (scanTimer <= 0f && !scan.IsBusy)
                {
                    scanTimer = scanInterval;
                    float gapX = ProgramPatterns.PickScanGap(area, field.Player.Body.Center.x, scanGapHalf, ScanShiftMin, ScanShiftMax);
                    LaserShot template = LaserShot.Of(DanmakuTint.Orange, tray, 0f, scanWidth)
                        .Hurting(LaserDamage)
                        .Timed(ScanWarn, ScanCharge, ScanSustain, ScanFade);
                    scan.Launch(in template, gapX, scanGapHalf, true);
                    ProgramPatterns.ShowSafeGap(field, area, gapX, true, ProgramBossTexts.SafeGapCallout);
                    field.Rings.Burst(tray, SpoolerAccent, 52f, 8f, ScanWarn);
                    field.Play(UiSound.Warning);
                    if (firesAim)
                    {
                        aimPending = true;
                        aimTimer = AimDelayAfterScan;
                    }
                }

                if (aimPending)
                {
                    aimTimer -= deltaTime;
                    if (aimTimer <= 0f)
                    {
                        aimPending = false;
                        float aim = field.Danmaku.AngleTo(tray);
                        LaserShot calibration = LaserShot.Of(DanmakuTint.Yellow, tray, aim, AimWidth)
                            .Hurting(LaserDamage)
                            .Aimed(AimLockLead)
                            .Timed(AimWarn, AimCharge, AimSustain, AimFade)
                            .Marked()
                            .From(owner);
                        aimBeam = lasers.Charge(in calibration);
                        field.Rings.Burst(tray, SpoolerAccent, 38f, 6f, AimWarn);
                        field.Play(UiSound.BiosBeep);
                    }
                }

                lasers.Move(aimBeam, tray);
                return scan.IsBusy || lasers.IsFiring(aimBeam);
            }
        }

        private sealed class JamChainCard : IBossCard
        {
            private const float Duration = 16f;
            private const float MarkInterval = 0.55f;
            private const float FuseSeconds = 0.75f;
            private const int ShredCount = 14;
            private const int BeamShredCount = 9;
            private const float ShredSpeed = 72f;
            private const int ScrapCount = 4;
            private const float ScrapSpeed = 44f;
            private const float EdgeInset = 40f;
            private const float TopInset = 100f;
            private const float PlayerAvoid = 70f;
            private const int MarkAttempts = 4;
            private const float RainInterval = 1.1f;
            private const float RainSpacing = 72f;
            private const float RainSpeed = 48f;
            private const float RainSafeHalf = 40f;
            private const float RainSwing = 0.32f;
            private const float RainRate = 0.6f;
            private const float SweepFirst = 1.8f;
            private const float SweepInterval = 4.2f;
            private const float SweepLeft = 132f;
            private const float SweepRight = 48f;
            private const float SweepWidth = 12f;
            private const float SweepWarn = 0.55f;
            private const float SweepCharge = 0.65f;
            private const float SweepSustain = 1.8f;
            private const float SweepFade = 0.2f;
            private const int SweepDamage = 10;

            private readonly IHittable owner;
            private readonly float bottomOffset;
            private readonly DelayedBursts bursts = new DelayedBursts();
            private int sweepBeam = LaserField.InvalidHandle;
            private float markTimer;
            private float rainTimer;
            private float sweepTimer;
            private float soundTimer;
            private int popped;
            private int beat;
            private bool fromLeft;

            public JamChainCard(IHittable owner, float bottomOffset, float trigger)
            {
                this.owner = owner;
                this.bottomOffset = bottomOffset;
                Spec = new BossCardSpec(BossCardTexts.PrinterJamChainHeader, BossCardTexts.PrinterJamChainCleared, BossCardTexts.PrinterJamChainDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, JamAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                bursts.Clear();
                sweepBeam = LaserField.InvalidHandle;
                markTimer = 0.2f;
                rainTimer = 0.5f;
                sweepTimer = SweepFirst;
                soundTimer = 0f;
                popped = 0;
                beat = 0;
                fromLeft = field.Player.Body.Center.x >= origin.x;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                Vector2 tray = new Vector2(origin.x, origin.y + bottomOffset);
                soundTimer -= deltaTime;
                bool beaming = TickSweep(field, tray, deltaTime);
                markTimer -= deltaTime;
                if (markTimer <= 0f)
                {
                    markTimer = MarkInterval;
                    Mark(field, area);
                }

                bursts.Advance(deltaTime);
                while (bursts.TryTakeReady(out Vector2 point))
                {
                    DanmakuShot shred = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, point, popped * 23f, ShredSpeed).Hurting(5);
                    DanmakuShot scrap = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, point, popped * 23f + 45f, ScrapSpeed).Hurting(SheetDamage);
                    danmaku.Ring(in shred, danmaku.Scaled(beaming ? BeamShredCount : ShredCount));
                    danmaku.Ring(in scrap, ScrapCount);
                    field.Sparks.Burst(point, Vector2.up, 8, 130f, Color.white, JamAccent, 180f, 0.22f, 2);
                    popped++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Hit);
                    }
                }

                rainTimer -= deltaTime;
                if (rainTimer <= 0f)
                {
                    rainTimer = RainInterval;
                    float spacing = RainSpacing / danmaku.Density;
                    float offset = (beat % 2 == 0 ? 0.3f : 0.8f) * spacing;
                    float safeX = area.center.x + Mathf.Sin(elapsed * RainRate) * area.width * RainSwing;
                    DanmakuShot page = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, new Vector2(0f, area.yMin + 2f), 90f, RainSpeed).Hurting(SheetDamage);
                    ProgramPatterns.Rain(danmaku, in page, area, spacing, offset, safeX, RainSafeHalf);
                    beat++;
                }
            }

            private bool TickSweep(Playfield field, Vector2 tray, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                sweepTimer -= deltaTime;
                if (sweepTimer <= 0f)
                {
                    sweepTimer = SweepInterval;
                    float start = fromLeft ? SweepLeft : SweepRight;
                    float end = fromLeft ? SweepRight : SweepLeft;
                    float turn = end > start ? 1f : -1f;
                    fromLeft = !fromLeft;
                    LaserShot shot = LaserShot.Of(DanmakuTint.Orange, tray, start, SweepWidth)
                        .Hurting(SweepDamage)
                        .Sweeping(end)
                        .Timed(SweepWarn, SweepCharge, SweepSustain, SweepFade)
                        .Marked()
                        .From(owner);
                    sweepBeam = lasers.Charge(in shot);
                    ProgramPatterns.HintSweep(field, tray, start, turn, JamAccent);
                    field.Rings.Burst(tray, JamAccent, 46f, 6f, SweepWarn);
                    field.Play(UiSound.Warning);
                }

                lasers.Move(sweepBeam, tray);
                return lasers.IsFiring(sweepBeam);
            }

            private void Mark(Playfield field, Rect area)
            {
                Vector2 player = field.Player.Body.Center;
                for (int attempt = 0; attempt < MarkAttempts; attempt++)
                {
                    Vector2 point = new Vector2(Random.Range(area.xMin + EdgeInset, area.xMax - EdgeInset), Random.Range(area.yMin + TopInset, area.yMax - EdgeInset));
                    if ((point - player).sqrMagnitude < PlayerAvoid * PlayerAvoid)
                    {
                        continue;
                    }

                    if (bursts.Add(point, FuseSeconds))
                    {
                        field.Rings.Burst(point, JamAccent, 40f, 6f, FuseSeconds);
                    }

                    return;
                }
            }
        }
    }
}
