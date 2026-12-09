using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class CodeEditorAttacks
    {
        private const float SoundGap = 0.33f;
        private static readonly Color Accent = new Color32(0x40, 0x80, 0xFF, 0xFF);
        private static readonly Color ErrorColor = new Color32(0xFF, 0x60, 0x60, 0xFF);

        public static ProgramMove[] Create(Playfield field, IProgramHost host, CodePane pane, Vector2 breakpointOffset, int tier)
        {
            return new[]
            {
                new ProgramMove(new LoopAttack(field, tier), Mal.csloop, Mal.loopstatus, ProgramRelocation.Drag),
                new ProgramMove(new SwitchAttack(field, host, breakpointOffset, tier), Mal.csswitch, Mal.switchready, ProgramRelocation.Stay),
                new ProgramMove(new BreakpointAttack(field, pane, breakpointOffset, tier), Mal.csbreak, Mal.bpstatus, ProgramRelocation.Drag),
                new ProgramMove(new VariableAttack(field, tier), Mal.csvar, Mal.varstatus, ProgramRelocation.Drag),
                new ProgramMove(new CompileErrorAttack(field, host, pane, breakpointOffset, tier), Mal.cserror, Mal.buildstart, ProgramRelocation.Stay),
                new ProgramMove(new ArrayAttack(field, breakpointOffset, tier), Mal.csarray, Mal.arraystatus, ProgramRelocation.Drag),
                new ProgramMove(new ContinueAttack(field, host, pane, tier), Mal.cscontinue, Mal.skipstatus, ProgramRelocation.Stay)
            };
        }

        private sealed class LoopAttack : IBossAttack
        {
            private const float Duration = 4.5f;
            private const float TierDuration = 5.5f;
            private const float Interval = 0.11f;
            private const int Arms = 3;
            private const float StepA = 9f;
            private const float StepB = -7f;
            private const float SpeedA = 72f;
            private const float SpeedB = 60f;
            private const float TierCurve = 14f;

            private readonly Playfield field;
            private readonly float duration;
            private readonly float curve;
            private float elapsed;
            private float timer;
            private float soundTimer;
            private float angleA;
            private float angleB;

            public LoopAttack(Playfield field, int tier)
            {
                this.field = field;
                duration = tier > 0 ? TierDuration : Duration;
                curve = tier > 0 ? TierCurve : 0f;
            }

            public string Message => Mal.loopbanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                timer = 0f;
                soundTimer = 0f;
                angleA = field.Danmaku.AngleTo(boss.center);
                angleB = angleA + 30f;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                if (elapsed >= duration)
                {
                    return true;
                }

                soundTimer -= deltaTime;
                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                timer = Interval;
                DanmakuField danmaku = field.Danmaku;
                int arms = danmaku.Scaled(Arms);
                angleA = Mathf.Repeat(angleA + StepA, 360f);
                angleB = Mathf.Repeat(angleB + StepB, 360f);
                DanmakuShot armA = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.White, boss.center, angleA, SpeedA).Hurting(5);
                DanmakuShot armB = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Blue, boss.center, angleB, SpeedB).Curving(curve).Hurting(5);
                danmaku.Ring(in armA, arms);
                danmaku.Ring(in armB, arms);
                if (soundTimer <= 0f)
                {
                    soundTimer = SoundGap;
                    field.Play(UiSound.Shoot);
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

        private sealed class VariableAttack : IBossAttack
        {
            private const float Interval = 0.5f;
            private const int Rings = 8;
            private const int TierRings = 10;
            private const int RingCount = 20;
            private const float RingSpeed = 62f;
            private const int ChordEvery = 3;
            private const int ChordCount = 10;
            private const float ChordSpeed = 50f;
            private const float ChordCurve = 25f;
            private const float ChordAccel = 30f;
            private const float ChordLimit = 80f;

            private readonly Playfield field;
            private readonly int rings;
            private float timer;
            private int fired;

            public VariableAttack(Playfield field, int tier)
            {
                this.field = field;
                rings = tier > 0 ? TierRings : Rings;
            }

            public string Message => Mal.varbanner;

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

                if (fired >= rings)
                {
                    return true;
                }

                timer = Interval;
                DanmakuField danmaku = field.Danmaku;
                int count = danmaku.Scaled(RingCount);
                float offset = fired % 2 == 0 ? 0f : 180f / count;
                DanmakuTint tint = fired % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.Orange;
                DanmakuShot token = DanmakuShot.Of(DanmakuStyle.Orb, tint, boss.center, offset + fired * 3f, RingSpeed).Hurting(5);
                danmaku.Ring(in token, count);
                if (fired % ChordEvery == ChordEvery - 1)
                {
                    float turn = fired % 2 == 0 ? ChordCurve : -ChordCurve;
                    DanmakuShot chord = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, boss.center, offset, ChordSpeed)
                        .Curving(turn)
                        .Accelerating(ChordAccel, ChordLimit)
                        .Hurting(5);
                    danmaku.Ring(in chord, danmaku.Scaled(ChordCount));
                    field.Rings.Burst(boss.center, Accent, 12f, 60f, 0.3f);
                }

                field.Play(UiSound.Shoot);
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

        private sealed class ContinueAttack : IBossAttack
        {
            private const int Skips = 4;
            private const int TierSkips = 5;
            private const float WarnSeconds = 0.45f;
            private const float HoldSeconds = 0.5f;
            private const float MinJump = 140f;
            private const int ArrivalCount = 24;
            private const float ArrivalSpeed = 75f;
            private const int AimCount = 5;
            private const float AimSpeed = 100f;
            private const float AimSpread = 40f;
            private const int GhostCount = 14;
            private const float GhostSpeed = 48f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly CodePane pane;
            private readonly int skips;
            private Vector2 departed;
            private float timer;
            private int skipped;
            private bool waiting;

            public ContinueAttack(Playfield field, IProgramHost host, CodePane pane, int tier)
            {
                this.field = field;
                this.host = host;
                this.pane = pane;
                skips = tier > 0 ? TierSkips : Skips;
            }

            public string Message => Mal.skipbanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                skipped = 0;
                waiting = false;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                if (waiting)
                {
                    if (host.IsMoving)
                    {
                        return false;
                    }

                    waiting = false;
                    Arrive(boss.center);
                    timer = HoldSeconds;
                    skipped++;
                    return false;
                }

                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (skipped >= skips)
                {
                    return true;
                }

                departed = boss.center;
                host.TeleportTo(host.PickSpot(MinJump), WarnSeconds);
                waiting = true;
                return false;
            }

            public void Cancel()
            {
                waiting = false;
            }

            public void Dispose()
            {
            }

            private void Arrive(Vector2 center)
            {
                DanmakuField danmaku = field.Danmaku;
                DanmakuShot burst = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, center, skipped * 7.5f, ArrivalSpeed).Hurting(5);
                danmaku.Ring(in burst, danmaku.Scaled(ArrivalCount));
                DanmakuShot arrow = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, center, danmaku.AngleTo(center), AimSpeed);
                danmaku.Fan(in arrow, danmaku.Scaled(AimCount), AimSpread);
                DanmakuShot echo = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Blue, departed, skipped * 13f, GhostSpeed).Hurting(5);
                danmaku.Ring(in echo, danmaku.Scaled(GhostCount));
                pane.Continue();
                field.Play(UiSound.Shockwave);
            }
        }

        private sealed class SwitchAttack : IBossAttack
        {
            private const float PoseSeconds = 0.45f;
            private const float WindupGap = 0.14f;
            private const int Arms = 3;
            private const int TierArms = 4;
            private const float Width = 12f;
            private const float TierWidth = 14f;
            private const float Reach = 270f;
            private const float SpinSpeed = 28f;
            private const float TierSpinSpeed = 34f;
            private const float Warn = 0.55f;
            private const float Charge = 0.7f;
            private const float Sustain = 2.8f;
            private const float TierSustain = 3.1f;
            private const float Fade = 0.25f;
            private const int Damage = 10;
            private const float TokenInterval = 0.85f;
            private const int TokenCount = 8;
            private const float TokenSpeed = 48f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly LaserWindup windup;
            private readonly Vector2 breakpointOffset;
            private readonly int arms;
            private readonly float width;
            private readonly float spinSpeed;
            private readonly float sustain;
            private float elapsed;
            private float tokenTimer;
            private float tokenAngle;
            private float turn;
            private bool launched;

            public SwitchAttack(Playfield field, IProgramHost host, Vector2 breakpointOffset, int tier)
            {
                this.field = field;
                this.host = host;
                this.breakpointOffset = breakpointOffset;
                windup = new LaserWindup(field);
                arms = tier > 0 ? TierArms : Arms;
                width = tier > 0 ? TierWidth : Width;
                spinSpeed = tier > 0 ? TierSpinSpeed : SpinSpeed;
                sustain = tier > 0 ? TierSustain : Sustain;
            }

            public string Message => Mal.switchbanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                tokenTimer = TokenInterval * 0.5f;
                tokenAngle = 0f;
                turn = Random.value < 0.5f ? 1f : -1f;
                launched = false;
                windup.Reset();
                host.SetStatus(Mal.switchready);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                Vector2 breakpoint = boss.position + breakpointOffset;
                if (!launched)
                {
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(breakpoint, Accent, 46f, WindupGap, deltaTime);
                    if (elapsed >= PoseSeconds)
                    {
                        Launch(boss, breakpoint);
                    }

                    return false;
                }

                if (host.Beams.IsFiring)
                {
                    EmitTokens(deltaTime, breakpoint);
                }

                return !host.Beams.IsBusy;
            }

            public void Cancel()
            {
                launched = false;
                host.Beams.CancelAll();
            }

            public void Dispose()
            {
            }

            private void Launch(Rect boss, Vector2 breakpoint)
            {
                launched = true;
                float step = 360f / arms;
                float start = field.Danmaku.AngleTo(breakpoint) + step * 0.5f;
                for (int i = 0; i < arms; i++)
                {
                    float angle = start + i * step;
                    LaserShot arm = LaserShot.Of(DanmakuTint.Blue, breakpoint, angle, width)
                        .Reaching(Reach)
                        .Hurting(Damage)
                        .Spinning(turn * spinSpeed)
                        .Timed(Warn, Charge, sustain, Fade)
                        .Marked()
                        .From(host.Owner);
                    host.Beams.Attach(in arm, boss.center);
                    ProgramPatterns.HintSweep(field, breakpoint, angle, turn, Accent);
                }

                windup.Pose(breakpoint, Accent, 64f);
                host.SetStatus(Mal.switchfire);
                host.ShakeWindow(0.24f);
                host.FlashWindow(0.3f);
                field.Play(UiSound.Warning);
            }

            private void EmitTokens(float deltaTime, Vector2 breakpoint)
            {
                tokenTimer -= deltaTime;
                if (tokenTimer > 0f)
                {
                    return;
                }

                tokenTimer = TokenInterval;
                tokenAngle = Mathf.Repeat(tokenAngle + 21f * turn, 360f);
                DanmakuField danmaku = field.Danmaku;
                DanmakuShot token = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, breakpoint, tokenAngle, TokenSpeed).Hurting(5);
                danmaku.Ring(in token, danmaku.Scaled(TokenCount));
                field.Play(UiSound.Shoot);
            }
        }

        private sealed class CompileErrorAttack : IBossAttack
        {
            private const int Passes = 2;
            private const int TierPasses = 3;
            private const float PoseSeconds = 0.4f;
            private const float PassPause = 0.25f;
            private const float WindupGap = 0.14f;
            private const float LeftAngle = 132f;
            private const float RightAngle = 48f;
            private const float Width = 16f;
            private const float TierWidth = 18f;
            private const float Warn = 0.45f;
            private const float Charge = 0.55f;
            private const float Sustain = 2.15f;
            private const float TierSustain = 1.95f;
            private const float Fade = 0.2f;
            private const int Damage = 10;
            private const float DriftShift = 24f;
            private const float TokenInterval = 0.95f;
            private const int TokenCount = 4;
            private const int TierTokenCount = 5;
            private const float TokenSpread = 70f;
            private const float TokenSpeed = 54f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly CodePane pane;
            private readonly LaserWindup windup;
            private readonly Vector2 breakpointOffset;
            private readonly int passes;
            private readonly float width;
            private readonly float sustain;
            private readonly int tokenCount;
            private float timer;
            private float tokenTimer;
            private int done;
            private bool fromLeft;
            private bool sweeping;
            private bool drifted;

            public CompileErrorAttack(Playfield field, IProgramHost host, CodePane pane, Vector2 breakpointOffset, int tier)
            {
                this.field = field;
                this.host = host;
                this.pane = pane;
                this.breakpointOffset = breakpointOffset;
                windup = new LaserWindup(field);
                passes = tier > 0 ? TierPasses : Passes;
                width = tier > 0 ? TierWidth : Width;
                sustain = tier > 0 ? TierSustain : Sustain;
                tokenCount = tier > 0 ? TierTokenCount : TokenCount;
            }

            public string Message => Mal.buildfail;

            public void Begin(Rect boss)
            {
                Vector2 breakpoint = boss.position + breakpointOffset;
                fromLeft = field.Player.Body.Center.x >= breakpoint.x;
                timer = PoseSeconds;
                tokenTimer = TokenInterval;
                done = 0;
                sweeping = false;
                drifted = false;
                windup.Reset();
                host.SetStatus(Mal.buildstart);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                Vector2 breakpoint = boss.position + breakpointOffset;
                bool busy = host.Beams.IsBusy;
                if (sweeping && !busy)
                {
                    sweeping = false;
                    drifted = false;
                    pane.SetError(false);
                    if (done < passes)
                    {
                        host.SetStatus(Mal.buildstart);
                    }
                }

                if (done < passes && !busy)
                {
                    timer -= deltaTime;
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(breakpoint, ErrorColor, 48f, WindupGap, deltaTime);
                    if (timer <= 0f)
                    {
                        LaunchPass(boss, breakpoint);
                    }
                }

                if (host.Beams.IsFiring)
                {
                    if (!drifted)
                    {
                        drifted = true;
                        float driftX = fromLeft ? DriftShift : -DriftShift;
                        host.DragTo(boss.center + new Vector2(driftX, 0f), sustain);
                    }

                    EmitTokens(deltaTime, breakpoint);
                }

                return done >= passes && !host.Beams.IsBusy;
            }

            public void Cancel()
            {
                sweeping = false;
                drifted = false;
                pane.SetError(false);
                host.Beams.CancelAll();
            }

            public void Dispose()
            {
            }

            private void LaunchPass(Rect boss, Vector2 breakpoint)
            {
                float start = fromLeft ? LeftAngle : RightAngle;
                float end = fromLeft ? RightAngle : LeftAngle;
                float turn = end > start ? 1f : -1f;
                fromLeft = !fromLeft;
                done++;
                sweeping = true;
                drifted = false;
                timer = PassPause;
                tokenTimer = TokenInterval * 0.6f;
                LaserShot beam = LaserShot.Of(DanmakuTint.Red, breakpoint, start, width)
                    .Hurting(Damage)
                    .Sweeping(end)
                    .Timed(Warn, Charge, sustain, Fade)
                    .Marked()
                    .From(host.Owner);
                host.Beams.Attach(in beam, boss.center);
                pane.SetError(true);
                ProgramPatterns.HintSweep(field, breakpoint, start, turn, ErrorColor);
                windup.Pose(breakpoint, ErrorColor, 60f);
                host.SetStatus(Mal.cs1002);
                host.ShakeWindow(0.2f);
                host.FlashWindow(0.26f);
                field.Play(UiSound.Warning);
            }

            private void EmitTokens(float deltaTime, Vector2 breakpoint)
            {
                tokenTimer -= deltaTime;
                if (tokenTimer > 0f)
                {
                    return;
                }

                tokenTimer = TokenInterval;
                DanmakuField danmaku = field.Danmaku;
                DanmakuShot arc = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, breakpoint, 90f, TokenSpeed).Hurting(5);
                danmaku.Fan(in arc, danmaku.Scaled(tokenCount), TokenSpread);
                field.Play(UiSound.Shoot);
            }
        }

        private sealed class BreakpointAttack : IBossAttack
        {
            private const float Interval = 1.35f;
            private const int Volleys = 3;
            private const int TierVolleys = 4;
            private const int RingCount = 16;
            private const int TierRingCount = 20;
            private const float LaunchSpeed = 120f;
            private const float StopSeconds = 0.6f;
            private const float ResumeAt = 1.05f;
            private const float ResumeStagger = 0.035f;
            private const float ResumeSpeed = 82f;
            private const float TierResumeSpeed = 90f;
            private const float FinalWait = 2.1f;

            private readonly Playfield field;
            private readonly CodePane pane;
            private readonly Vector2 breakpointOffset;
            private readonly int volleys;
            private readonly int ringCount;
            private readonly float resumeSpeed;
            private float timer;
            private int fired;

            public BreakpointAttack(Playfield field, CodePane pane, Vector2 breakpointOffset, int tier)
            {
                this.field = field;
                this.pane = pane;
                this.breakpointOffset = breakpointOffset;
                volleys = tier > 0 ? TierVolleys : Volleys;
                ringCount = tier > 0 ? TierRingCount : RingCount;
                resumeSpeed = tier > 0 ? TierResumeSpeed : ResumeSpeed;
            }

            public string Message => Mal.bpbanner;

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

                timer = fired == volleys - 1 ? FinalWait : Interval;
                Halt(boss.position + breakpointOffset);
                fired++;
                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }

            private void Halt(Vector2 breakpoint)
            {
                DanmakuField danmaku = field.Danmaku;
                int count = danmaku.Scaled(ringCount);
                float step = 360f / count;
                bool even = fired % 2 == 0;
                float turn = even ? step : -step;
                float start = danmaku.AngleTo(breakpoint) + (even ? 0f : step * 0.5f);
                DanmakuShot token = DanmakuShot.Of(DanmakuStyle.Orb, even ? DanmakuTint.Red : DanmakuTint.Yellow, breakpoint, start, LaunchSpeed)
                    .Accelerating(-LaunchSpeed / StopSeconds, 0f)
                    .Hurting(5);
                for (int i = 0; i < count; i++)
                {
                    danmaku.Fire(token.Toward(start + turn * i).Retargeting(ResumeAt + ResumeStagger * i, resumeSpeed));
                }

                field.Rings.Burst(breakpoint, Accent, 10f, 76f, 0.3f);
                pane.Break();
                field.Play(UiSound.DiskSeek);
            }
        }

        private sealed class ArrayAttack : IBossAttack
        {
            private const float BeatInterval = 0.6f;
            private const int Beats = 7;
            private const int TierBeats = 9;
            private const float Pitch = 54f;
            private const float FloorInset = 3f;
            private const float MarkLift = 6f;
            private const float MarkSize = 18f;
            private const int MinBar = 2;
            private const float BarPhase = 0.75f;
            private const float BeatPhase = 1.1f;
            private const float RiseSpeed = 62f;
            private const float TierRiseSpeed = 68f;
            private const float StackStep = 13f;
            private const int TokenEvery = 2;
            private const int TokenCount = 8;
            private const float TokenSpeed = 48f;
            private static readonly DanmakuTint[] Levels = { DanmakuTint.Green, DanmakuTint.Green, DanmakuTint.Yellow, DanmakuTint.Orange, DanmakuTint.Red };

            private readonly Playfield field;
            private readonly Vector2 breakpointOffset;
            private readonly int beats;
            private readonly float riseSpeed;
            private float timer;
            private int beat;

            public ArrayAttack(Playfield field, Vector2 breakpointOffset, int tier)
            {
                this.field = field;
                this.breakpointOffset = breakpointOffset;
                beats = tier > 0 ? TierBeats : Beats;
                riseSpeed = tier > 0 ? TierRiseSpeed : RiseSpeed;
            }

            public string Message => Mal.arraybanner;

            public void Begin(Rect boss)
            {
                timer = BeatInterval;
                beat = 0;
                Mark(beat);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (beat >= beats)
                {
                    return true;
                }

                timer = BeatInterval;
                Rect area = field.World.Area;
                DanmakuField danmaku = field.Danmaku;
                float pitch = Pitch / danmaku.Density;
                float floor = area.yMax - FloorInset;
                int column = 0;
                for (float x = area.xMin + Offset(beat, pitch); x < area.xMax; x += pitch)
                {
                    int height = MinBar + Mathf.RoundToInt((Levels.Length - MinBar) * Mathf.Abs(Mathf.Sin(beat * BeatPhase + column * BarPhase)));
                    for (int level = 0; level < height; level++)
                    {
                        DanmakuShot bar = DanmakuShot.Of(DanmakuStyle.Rice, Levels[level], new Vector2(x, floor), -90f, riseSpeed + level * StackStep).Hurting(5);
                        danmaku.Fire(in bar);
                    }

                    column++;
                }

                if (beat % TokenEvery == 0)
                {
                    Vector2 breakpoint = boss.position + breakpointOffset;
                    DanmakuShot token = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Blue, breakpoint, beat * 11f, TokenSpeed).Hurting(5);
                    danmaku.Ring(in token, danmaku.Scaled(TokenCount));
                }

                field.Play(UiSound.Shoot);
                beat++;
                if (beat < beats)
                {
                    Mark(beat);
                }

                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }

            private static float Offset(int index, float pitch)
            {
                return (index % 2 == 0 ? 0.25f : 0.75f) * pitch;
            }

            private void Mark(int index)
            {
                Rect area = field.World.Area;
                float pitch = Pitch / field.Danmaku.Density;
                float y = area.yMax - FloorInset - MarkLift;
                for (float x = area.xMin + Offset(index, pitch); x < area.xMax; x += pitch)
                {
                    field.Rings.Burst(new Vector2(x, y), Accent, MarkSize, 4f, BeatInterval * 0.9f);
                }
            }
        }
    }
}
