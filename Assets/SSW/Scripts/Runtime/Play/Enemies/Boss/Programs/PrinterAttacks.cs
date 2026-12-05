using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class PrinterAttacks
    {
        private const int SheetDamage = 7;
        private static readonly Color Accent = new Color32(0xFF, 0xB0, 0x40, 0xFF);
        private static readonly Color JamColor = new Color32(0xFF, 0x50, 0x30, 0xFF);

        public static ProgramMove[] Create(Playfield field, IProgramHost host, PrinterQueue queue, int tier)
        {
            return new[]
            {
                new ProgramMove(new FeedAttack(field, queue, tier), ProgramBossTexts.PrinterFeedPattern, ProgramBossTexts.PrinterFeedStatus, ProgramRelocation.Drag),
                new ProgramMove(new PrintHeadBeamAttack(field, host, queue, tier), ProgramBossTexts.PrinterHeadBeamPattern, ProgramBossTexts.PrinterHeadBeamStatus, ProgramRelocation.Stay),
                new ProgramMove(new MarginAttack(field, queue, tier), ProgramBossTexts.PrinterMarginPattern, ProgramBossTexts.PrinterMarginStatus, ProgramRelocation.Drag),
                new ProgramMove(new HeadSweepAttack(field, queue, tier), ProgramBossTexts.PrinterSweepPattern, ProgramBossTexts.PrinterSweepStatus, ProgramRelocation.Drag),
                new ProgramMove(new DocumentScanAttack(field, host, queue, tier), ProgramBossTexts.PrinterScanPattern, ProgramBossTexts.PrinterScanStatus, ProgramRelocation.Stay),
                new ProgramMove(new FaxAttack(field, queue, tier), ProgramBossTexts.PrinterFaxPattern, ProgramBossTexts.PrinterFaxStatus, ProgramRelocation.Drag),
                new ProgramMove(new JamAttack(field, queue, tier), ProgramBossTexts.PrinterJamPattern, ProgramBossTexts.PrinterJamStatus, ProgramRelocation.Teleport)
            };
        }

        private static Vector2 Tray(Rect boss)
        {
            return new Vector2(boss.center.x, boss.yMax);
        }

        private sealed class FeedAttack : IBossAttack
        {
            private const float Interval = 0.65f;
            private const int Volleys = 8;
            private const int TierVolleys = 10;
            private const int SheetCount = 5;
            private const float SheetSpread = 70f;
            private const float SheetSpeed = 46f;
            private const float SheetAccel = 18f;
            private const float SheetLimit = 80f;
            private const float Wobble = 7f;
            private const int TonerCount = 18;
            private const float TonerSpeed = 70f;
            private const float TonerSpin = 10f;

            private readonly Playfield field;
            private readonly PrinterQueue queue;
            private readonly int volleys;
            private float timer;
            private int fired;

            public FeedAttack(Playfield field, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.queue = queue;
                volleys = tier > 0 ? TierVolleys : Volleys;
            }

            public string Message => ProgramBossTexts.PrinterFeedBanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                fired = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (fired >= volleys)
                {
                    return true;
                }

                timer = Interval;
                DanmakuField danmaku = field.Danmaku;
                float angle = 90f + (fired % 2 == 0 ? -Wobble : Wobble);
                DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, Tray(boss), angle, SheetSpeed)
                    .Accelerating(SheetAccel, SheetLimit)
                    .Hurting(SheetDamage);
                danmaku.Fan(in sheet, danmaku.Scaled(SheetCount), SheetSpread);
                DanmakuShot toner = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Blue, boss.center, fired * TonerSpin, TonerSpeed).Hurting(5);
                danmaku.Ring(in toner, danmaku.Scaled(TonerCount));
                queue.Print(1);
                field.Play(UiSound.KeyPress);
                fired++;
                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }
        }

        private sealed class HeadSweepAttack : IBossAttack
        {
            private const int Lines = 3;
            private const int TierLines = 4;
            private const float LineSeconds = 2f;
            private const float DotSpacing = 12f;
            private const float LineStep = 34f;
            private const float DotSpeed = 72f;
            private const float DotAccel = 12f;
            private const float DotLimit = 90f;
            private const float HeadGap = 12f;
            private const float MinTop = 80f;
            private const float MarkerInterval = 0.16f;
            private const float SheetInterval = 1f;
            private const int SheetCount = 2;
            private const float SheetSpread = 40f;
            private const float SheetSpeed = 50f;

            private readonly Playfield field;
            private readonly PrinterQueue queue;
            private readonly PrintHead head = new PrintHead(DotSpacing, LineStep);
            private readonly int lines;
            private float markerTimer;
            private float sheetTimer;
            private int printed;

            public HeadSweepAttack(Playfield field, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.queue = queue;
                lines = tier > 0 ? TierLines : Lines;
            }

            public string Message => ProgramBossTexts.PrinterSweepBanner;

            public void Begin(Rect boss)
            {
                Rect area = field.World.Area;
                float top = Mathf.Clamp(boss.yMax + HeadGap, area.yMin + MinTop, area.center.y);
                head.Begin(area, top, top + LineStep * (lines - 1), field.Player.Body.Center.x > area.center.x, LineSeconds);
                markerTimer = 0f;
                sheetTimer = 0.5f;
                printed = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                DanmakuShot dot = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.White, head.Position, 90f, DotSpeed)
                    .Accelerating(DotAccel, DotLimit)
                    .Hurting(5);
                head.Tick(deltaTime, area, danmaku, in dot);
                if (head.Lines != printed)
                {
                    printed = head.Lines;
                    queue.Print(1);
                    field.Play(UiSound.DiskSeek);
                    if (printed >= lines)
                    {
                        return true;
                    }
                }

                markerTimer -= deltaTime;
                if (markerTimer <= 0f)
                {
                    markerTimer = MarkerInterval;
                    field.Rings.Burst(head.Position, Accent, 6f, 20f, MarkerInterval);
                }

                sheetTimer -= deltaTime;
                if (sheetTimer <= 0f)
                {
                    sheetTimer = SheetInterval;
                    DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, Tray(boss), danmaku.AngleTo(Tray(boss)), SheetSpeed).Hurting(SheetDamage);
                    danmaku.Fan(in sheet, SheetCount, SheetSpread);
                }

                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }
        }

        private sealed class JamAttack : IBossAttack
        {
            private const float WarnSeconds = 1.1f;
            private const float WarnPulse = 0.36f;
            private const float BurstGap = 0.5f;
            private const float EndPause = 0.7f;
            private const int BigCount = 10;
            private const float BigSpeed = 52f;
            private const float BigCurve = 16f;
            private const int RiceCount = 30;
            private const float RiceSpeed = 98f;
            private const int OrbCount = 20;
            private const float OrbSpeed = 70f;
            private const int StarCount = 16;
            private const float StarSpeed = 84f;

            private readonly Playfield field;
            private readonly PrinterQueue queue;
            private readonly int finalStage;
            private float elapsed;
            private float pulseTimer;
            private int stage;

            public JamAttack(Playfield field, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.queue = queue;
                finalStage = tier > 0 ? 3 : 2;
            }

            public string Message => ProgramBossTexts.PrinterJamBanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                pulseTimer = 0f;
                stage = 0;
                queue.SetJammed(true);
                field.Shake(1.6f, WarnSeconds);
                field.Play(UiSound.Alarm);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                if (stage == 0)
                {
                    pulseTimer -= deltaTime;
                    if (pulseTimer <= 0f)
                    {
                        pulseTimer = WarnPulse;
                        field.Rings.Burst(boss.center, JamColor, 160f, 20f, WarnPulse);
                    }
                }

                if (stage < finalStage && elapsed >= WarnSeconds + BurstGap * stage)
                {
                    Burst(boss.center, stage);
                    stage++;
                }

                if (elapsed < WarnSeconds + BurstGap * (finalStage - 1) + EndPause)
                {
                    return false;
                }

                queue.SetJammed(false);
                return true;
            }

            public void Cancel()
            {
                queue.SetJammed(false);
            }

            public void Dispose()
            {
            }

            private void Burst(Vector2 center, int index)
            {
                DanmakuField danmaku = field.Danmaku;
                int rice = danmaku.Scaled(RiceCount);
                float offset = index % 2 == 0 ? 0f : 180f / rice;
                DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, center, offset, BigSpeed)
                    .Curving(index % 2 == 0 ? BigCurve : -BigCurve)
                    .Hurting(SheetDamage);
                DanmakuShot shred = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, center, offset, RiceSpeed).Hurting(5);
                DanmakuShot spark = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Yellow, center, offset + 9f, OrbSpeed).Hurting(5);
                danmaku.Ring(in sheet, danmaku.Scaled(BigCount));
                danmaku.Ring(in shred, rice);
                danmaku.Ring(in spark, danmaku.Scaled(OrbCount));
                if (index >= 2)
                {
                    DanmakuShot star = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Pink, center, offset + 4f, StarSpeed).Hurting(5);
                    danmaku.Ring(in star, danmaku.Scaled(StarCount));
                }

                field.Rings.Burst(center, JamColor, 16f, 160f, 0.4f);
                field.Sparks.Burst(center, Vector2.up, 14, 180f, Color.white, JamColor, 180f, 0.3f, 3);
                field.Shake(3.4f, 0.28f);
                field.Play(UiSound.Shockwave);
            }
        }

        private sealed class PrintHeadBeamAttack : IBossAttack
        {
            private const float PoseSeconds = 0.45f;
            private const float WindupGap = 0.14f;
            private const float EdgeInset = 12f;
            private const float Width = 16f;
            private const float TierWidth = 18f;
            private const float Warn = 0.5f;
            private const float Charge = 0.65f;
            private const float Sustain = 2.9f;
            private const float TierSustain = 3.2f;
            private const float Fade = 0.25f;
            private const int Damage = 11;
            private const float TierDrift = 56f;
            private const float MarkerInterval = 0.2f;
            private const float TonerInterval = 0.36f;
            private const float TonerSpeed = 62f;
            private const float TonerTrailAngle = 14f;
            private const int HintSparks = 6;
            private const float HintSpeed = 135f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly PrinterQueue queue;
            private readonly LaserWindup windup;
            private readonly bool shouldDrift;
            private readonly float width;
            private readonly float sustain;
            private readonly float passSeconds;
            private int beam = LaserField.InvalidHandle;
            private float elapsed;
            private float moveTime;
            private float markerTimer;
            private float tonerTimer;
            private int dropBeat;
            private bool fromLeft;
            private bool launched;
            private bool drifted;
            private bool turned;

            public PrintHeadBeamAttack(Playfield field, IProgramHost host, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.host = host;
                this.queue = queue;
                windup = new LaserWindup(field);
                shouldDrift = tier > 0;
                width = tier > 0 ? TierWidth : Width;
                sustain = tier > 0 ? TierSustain : Sustain;
                passSeconds = sustain * 0.5f;
            }

            public string Message => ProgramBossTexts.PrinterHeadBeamBanner;

            public void Begin(Rect boss)
            {
                beam = LaserField.InvalidHandle;
                elapsed = 0f;
                moveTime = 0f;
                markerTimer = 0f;
                tonerTimer = TonerInterval;
                dropBeat = 0;
                fromLeft = field.Player.Body.Center.x >= boss.center.x;
                launched = false;
                drifted = false;
                turned = false;
                windup.Reset();
                host.SetStatus(ProgramBossTexts.PrinterHeadBeamStatus);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                Vector2 head = HeadPoint(boss);
                if (!launched)
                {
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(head, Accent, 46f, WindupGap, deltaTime);
                    if (elapsed >= PoseSeconds)
                    {
                        Launch(head);
                    }

                    return false;
                }

                LaserField lasers = field.Lasers;
                if (!lasers.IsAlive(beam))
                {
                    beam = LaserField.InvalidHandle;
                    return true;
                }

                if (lasers.IsFiring(beam))
                {
                    if (shouldDrift && !drifted)
                    {
                        drifted = true;
                        Rect area = field.World.Area;
                        float shift = boss.center.x < area.center.x ? TierDrift : -TierDrift;
                        host.DragTo(boss.center + new Vector2(shift, 0f), sustain);
                    }

                    moveTime += deltaTime;
                    if (!turned && moveTime >= passSeconds)
                    {
                        turned = true;
                        queue.Print(1);
                        field.Rings.Burst(head, Color.white, 6f, 28f, 0.24f);
                        field.Play(UiSound.DiskSeek);
                    }

                    head = HeadPoint(boss);
                    EmitToner(deltaTime, head);
                }

                lasers.Move(beam, head);
                PulseMarker(deltaTime, head);
                return false;
            }

            public void Cancel()
            {
                launched = false;
                beam = LaserField.InvalidHandle;
                host.Beams.CancelAll();
            }

            public void Dispose()
            {
            }

            private void Launch(Vector2 head)
            {
                launched = true;
                LaserShot shot = LaserShot.Of(DanmakuTint.Orange, head, 90f, width)
                    .Hurting(Damage)
                    .Fixed()
                    .Timed(Warn, Charge, sustain, Fade)
                    .Marked()
                    .From(host.Owner);
                beam = host.Beams.Fire(in shot);
                Vector2 hintDir = new Vector2(fromLeft ? 1f : -1f, 0f);
                field.Sparks.Burst(head, hintDir, HintSparks, HintSpeed, Color.white, Accent, 20f, 0.34f, 2);
                windup.Pose(head, Accent, 58f);
                host.SetStatus(ProgramBossTexts.PrinterHeadBeamFireStatus);
                host.ShakeWindow(0.22f);
                host.FlashWindow(0.28f);
                queue.Print(1);
                field.Play(UiSound.Warning);
            }

            private Vector2 HeadPoint(Rect boss)
            {
                float progress = Mathf.PingPong(Mathf.Min(moveTime, sustain) / passSeconds, 1f);
                float left = boss.xMin + EdgeInset;
                float right = boss.xMax - EdgeInset;
                float x = fromLeft ? Mathf.Lerp(left, right, progress) : Mathf.Lerp(right, left, progress);
                return new Vector2(x, boss.yMax);
            }

            private void EmitToner(float deltaTime, Vector2 head)
            {
                tonerTimer -= deltaTime;
                if (tonerTimer > 0f)
                {
                    return;
                }

                tonerTimer = TonerInterval;
                bool movingRight = fromLeft ? !turned : turned;
                float angle = 90f + (movingRight ? TonerTrailAngle : -TonerTrailAngle);
                DanmakuTint tint = dropBeat % 2 == 0 ? DanmakuTint.Cyan : DanmakuTint.White;
                DanmakuShot dot = DanmakuShot.Of(DanmakuStyle.Rice, tint, head, angle, TonerSpeed).Hurting(5);
                field.Danmaku.Fire(in dot);
                dropBeat++;
            }

            private void PulseMarker(float deltaTime, Vector2 head)
            {
                markerTimer -= deltaTime;
                if (markerTimer > 0f)
                {
                    return;
                }

                markerTimer = MarkerInterval;
                field.Rings.Burst(head, Accent, 5f, 18f, MarkerInterval);
            }
        }

        private sealed class DocumentScanAttack : IBossAttack
        {
            private const int Pages = 2;
            private const int TierPages = 3;
            private const float PoseSeconds = 0.45f;
            private const float PagePause = 0.25f;
            private const float WindupGap = 0.14f;
            private const float Width = 18f;
            private const float TierWidth = 20f;
            private const float Warn = 0.5f;
            private const float TierWarn = 0.45f;
            private const float Charge = 0.6f;
            private const float TierCharge = 0.55f;
            private const float Sustain = 2.2f;
            private const float TierSustain = 2.05f;
            private const float Fade = 0.2f;
            private const int Damage = 11;
            private const float GapHalf = 38f;
            private const float TierGapHalf = 34f;
            private const float GapShiftMin = 72f;
            private const float GapShiftMax = 152f;
            private const float SheetInterval = 1.35f;
            private const int SheetCount = 3;
            private const float SheetSpread = 64f;
            private const float SheetSpeed = 42f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly PrinterQueue queue;
            private readonly ScanLine scan;
            private readonly LaserWindup windup;
            private readonly int pages;
            private readonly float width;
            private readonly float warn;
            private readonly float charge;
            private readonly float sustain;
            private readonly float gapHalf;
            private float timer;
            private float sheetTimer;
            private int done;
            private bool scanning;

            public DocumentScanAttack(Playfield field, IProgramHost host, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.host = host;
                this.queue = queue;
                scan = new ScanLine(field);
                windup = new LaserWindup(field);
                pages = tier > 0 ? TierPages : Pages;
                width = tier > 0 ? TierWidth : Width;
                warn = tier > 0 ? TierWarn : Warn;
                charge = tier > 0 ? TierCharge : Charge;
                sustain = tier > 0 ? TierSustain : Sustain;
                gapHalf = tier > 0 ? TierGapHalf : GapHalf;
            }

            public string Message => ProgramBossTexts.PrinterScanBanner;

            public void Begin(Rect boss)
            {
                scan.Cancel();
                windup.Reset();
                timer = PoseSeconds;
                sheetTimer = warn + charge;
                done = 0;
                scanning = false;
                host.SetStatus(ProgramBossTexts.PrinterScanStatus);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                scan.Tick(deltaTime);
                bool busy = scan.IsBusy;
                if (scanning && !busy)
                {
                    scanning = false;
                    if (done < pages)
                    {
                        host.SetStatus(ProgramBossTexts.PrinterScanStatus);
                    }
                }

                Vector2 tray = Tray(boss);
                if (done < pages && !busy)
                {
                    timer -= deltaTime;
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(tray, Accent, 58f, WindupGap, deltaTime);
                    if (timer <= 0f)
                    {
                        LaunchPage(tray);
                    }
                }

                if (busy)
                {
                    EmitSheets(deltaTime, tray);
                }

                return done >= pages && !scan.IsBusy;
            }

            public void Cancel()
            {
                scan.Cancel();
                scanning = false;
            }

            public void Dispose()
            {
            }

            private void LaunchPage(Vector2 tray)
            {
                done++;
                scanning = true;
                timer = PagePause;
                sheetTimer = warn + charge;
                Rect area = field.World.Area;
                float gapX = ProgramPatterns.PickScanGap(area, field.Player.Body.Center.x, gapHalf, GapShiftMin, GapShiftMax);
                LaserShot template = LaserShot.Of(DanmakuTint.Orange, tray, 0f, width)
                    .Hurting(Damage)
                    .Timed(warn, charge, sustain, Fade);
                scan.Launch(in template, gapX, gapHalf, true);
                ProgramPatterns.ShowSafeGap(field, area, gapX, true, ProgramBossTexts.SafeGapCallout);
                windup.Pose(tray, Accent, 76f);
                host.SetStatus(ProgramBossTexts.PrinterScanFireStatus);
                host.ShakeWindow(0.24f);
                host.FlashWindow(0.3f);
                queue.Print(1);
                field.Play(UiSound.KeyPress);
            }

            private void EmitSheets(float deltaTime, Vector2 tray)
            {
                sheetTimer -= deltaTime;
                if (sheetTimer > 0f)
                {
                    return;
                }

                sheetTimer = SheetInterval;
                DanmakuField danmaku = field.Danmaku;
                DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, tray, 90f, SheetSpeed).Hurting(SheetDamage);
                danmaku.Fan(in sheet, danmaku.Scaled(SheetCount), SheetSpread);
                field.Play(UiSound.Shoot);
            }
        }

        private sealed class FaxAttack : IBossAttack
        {
            private const float Interval = 0.8f;
            private const int Waves = 7;
            private const int TierWaves = 9;
            private const float Spacing = 15f;
            private const float Speed = 74f;
            private const float TierSpeed = 80f;
            private const float SafeHalf = 26f;
            private const float SafeSwing = 0.3f;
            private const float SafeRate = 1.1f;
            private const float EdgeInset = 2f;
            private const float MarkInset = 14f;
            private const float SheetInterval = 1.6f;
            private const float SheetSpeed = 48f;

            private readonly Playfield field;
            private readonly PrinterQueue queue;
            private readonly int waves;
            private readonly float speed;
            private float elapsed;
            private float timer;
            private float sheetTimer;
            private int fired;
            private bool fromRight;

            public FaxAttack(Playfield field, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.queue = queue;
                waves = tier > 0 ? TierWaves : Waves;
                speed = tier > 0 ? TierSpeed : Speed;
            }

            public string Message => ProgramBossTexts.PrinterFaxBanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                timer = 0f;
                sheetTimer = SheetInterval * 0.5f;
                fired = 0;
                fromRight = field.Player.Body.Center.x < field.World.Area.center.x;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                DanmakuField danmaku = field.Danmaku;
                sheetTimer -= deltaTime;
                if (sheetTimer <= 0f)
                {
                    sheetTimer = SheetInterval;
                    Vector2 tray = Tray(boss);
                    DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, tray, danmaku.AngleTo(tray), SheetSpeed).Hurting(SheetDamage);
                    danmaku.Fire(in sheet);
                }

                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (fired >= waves)
                {
                    return true;
                }

                timer = Interval;
                Rect area = field.World.Area;
                float spacing = Spacing / danmaku.Density;
                float safeY = area.center.y + Mathf.Sin(elapsed * SafeRate) * area.height * SafeSwing;
                float x = fromRight ? area.xMax - EdgeInset : area.xMin + EdgeInset;
                DanmakuShot line = DanmakuShot.Of(DanmakuStyle.Rice, fired % 2 == 0 ? DanmakuTint.White : DanmakuTint.Blue, new Vector2(x, area.yMin), fromRight ? 180f : 0f, speed).Hurting(5);
                ProgramPatterns.Sweep(danmaku, in line, area, spacing, spacing * 0.5f, safeY, SafeHalf);
                float markX = fromRight ? area.xMax - MarkInset : area.xMin + MarkInset;
                field.Rings.Burst(new Vector2(markX, safeY), Accent, 8f, 30f, 0.3f);
                queue.Print(1);
                field.Play(UiSound.KeyPress);
                fired++;
                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }
        }

        private sealed class MarginAttack : IBossAttack
        {
            private const float Interval = 0.7f;
            private const int Volleys = 6;
            private const int TierVolleys = 8;
            private const int FanCount = 15;
            private const float FanSpread = 150f;
            private const float MarginHalf = 13f;
            private const float FanSpeed = 66f;
            private const float TierFanSpeed = 72f;
            private const int TonerEvery = 2;
            private const int TonerCount = 3;
            private const float TonerSpread = 9f;
            private const float TonerSpeed = 36f;
            private const float TonerAccel = 90f;
            private const float TonerLimit = 150f;

            private readonly Playfield field;
            private readonly PrinterQueue queue;
            private readonly int volleys;
            private readonly float fanSpeed;
            private float timer;
            private int fired;

            public MarginAttack(Playfield field, PrinterQueue queue, int tier)
            {
                this.field = field;
                this.queue = queue;
                volleys = tier > 0 ? TierVolleys : Volleys;
                fanSpeed = tier > 0 ? TierFanSpeed : FanSpeed;
            }

            public string Message => ProgramBossTexts.PrinterMarginBanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                fired = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (fired >= volleys)
                {
                    return true;
                }

                timer = Interval;
                DanmakuField danmaku = field.Danmaku;
                Vector2 tray = Tray(boss);
                float aim = danmaku.AngleTo(tray);
                int count = Mathf.Max(2, danmaku.Scaled(FanCount));
                float step = FanSpread / (count - 1);
                float start = aim - FanSpread * 0.5f + (fired % 2 == 0 ? 0f : step * 0.5f);
                DanmakuShot line = DanmakuShot.Of(DanmakuStyle.Rice, fired % 2 == 0 ? DanmakuTint.White : DanmakuTint.Orange, tray, aim, fanSpeed).Hurting(5);
                for (int i = 0; i < count; i++)
                {
                    float angle = start + step * i;
                    if (Mathf.Abs(Mathf.DeltaAngle(angle, aim)) >= MarginHalf)
                    {
                        danmaku.Fire(line.Toward(angle));
                    }
                }

                if (fired % TonerEvery == TonerEvery - 1)
                {
                    DanmakuShot toner = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Blue, tray, aim, TonerSpeed)
                        .Accelerating(TonerAccel, TonerLimit)
                        .Hurting(5);
                    danmaku.Fan(in toner, TonerCount, TonerSpread);
                }

                field.Rings.Burst(tray, Accent, 6f, 24f, 0.2f);
                queue.Print(1);
                field.Play(UiSound.KeyPress);
                fired++;
                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }
        }
    }
}
