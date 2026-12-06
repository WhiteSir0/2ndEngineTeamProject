using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class EditorAttacks
    {
        private static readonly DanmakuTint[] Legend = { DanmakuTint.Red, DanmakuTint.Green, DanmakuTint.Blue, DanmakuTint.White, DanmakuTint.Orange };
        private static readonly Color Accent = new Color32(0xFF, 0x90, 0x20, 0xFF);
        private static readonly Color AimColor = new Color32(0x48, 0xF0, 0x80, 0xFF);

        public static ProgramMove[] Create(Playfield field, IProgramHost host, EditorScene scene, int tier)
        {
            return new[]
            {
                new ProgramMove(new InstantiateAttack(field, scene, tier), Mal.edspawn, Mal.spawnstatus, ProgramRelocation.Drag),
                new ProgramMove(new RaycastAttack(field, host, scene, tier), Mal.edray, Mal.rayready, ProgramRelocation.Stay),
                new ProgramMove(new DestroyAttack(field, scene, tier), Mal.eddestroy, Mal.destroystatus, ProgramRelocation.Drag),
                new ProgramMove(new GravityAttack(field, scene, tier), Mal.edgravity, Mal.gravitystatus, ProgramRelocation.Drag),
                new ProgramMove(new LookAtAttack(field, host, scene, tier), Mal.edlook, Mal.lookready, ProgramRelocation.Drag),
                new ProgramMove(new SnapAttack(field, scene, tier), Mal.edsnap, Mal.snapstatus, ProgramRelocation.Drag),
                new ProgramMove(new ShuffleAttack(field, scene, tier), Mal.edshuffle, Mal.shufflestatus, ProgramRelocation.Teleport)
            };
        }

        private static Vector2 Bottom(Rect boss)
        {
            return new Vector2(boss.center.x, boss.yMax);
        }

        private sealed class InstantiateAttack : IBossAttack
        {
            private const float Interval = 0.3f;
            private const float TierInterval = 0.26f;
            private const int Volleys = 10;
            private const int TierVolleys = 13;
            private const int WallCount = 15;
            private const int TierWallCount = 17;
            private const float Spacing = 11f;
            private const int GapSize = 3;
            private const float Speed = 72f;
            private const float TierSpeed = 80f;
            private const float TurnLimit = 14f;
            private const float Lead = 8f;
            private const int RingEvery = 3;
            private const int RingCount = 12;
            private const float RingSpeed = 55f;
            private const int SpawnedCubes = 4;

            private readonly Playfield field;
            private readonly EditorScene scene;
            private readonly float interval;
            private readonly int volleys;
            private readonly int wallCount;
            private readonly float speed;
            private float timer;
            private float aim;
            private int fired;
            private int gap;

            public InstantiateAttack(Playfield field, EditorScene scene, int tier)
            {
                this.field = field;
                this.scene = scene;
                interval = tier > 0 ? TierInterval : Interval;
                volleys = tier > 0 ? TierVolleys : Volleys;
                wallCount = tier > 0 ? TierWallCount : WallCount;
                speed = tier > 0 ? TierSpeed : Speed;
            }

            public string Message => Mal.spawnbanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                fired = 0;
                aim = field.Danmaku.AngleTo(Bottom(boss));
                gap = wallCount / 2 - 1;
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

                timer = interval;
                DanmakuField danmaku = field.Danmaku;
                Vector2 origin = Bottom(boss);
                aim += Mathf.Clamp(Mathf.DeltaAngle(aim, danmaku.AngleTo(origin)), -TurnLimit, TurnLimit);
                int count = danmaku.Scaled(wallCount);
                gap = Mathf.Clamp(gap + (Random.value < 0.5f ? -1 : 1), 1, count - GapSize - 1);
                float radians = aim * Mathf.Deg2Rad;
                Vector2 start = origin + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * Lead;
                DanmakuShot block = DanmakuShot.Of(DanmakuStyle.Orb, Legend[fired % Legend.Length], start, aim, speed).Hurting(5);
                ProgramPatterns.Wall(danmaku, in block, count, Spacing, gap, GapSize);
                if (fired % RingEvery == 0)
                {
                    DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, boss.center, fired * 9f, RingSpeed).Hurting(5);
                    danmaku.Ring(in ring, danmaku.Scaled(RingCount));
                }

                scene.Spawn(SpawnedCubes);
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

        private sealed class GravityAttack : IBossAttack
        {
            private const float BeatInterval = 0.42f;
            private const float Duration = 5f;
            private const float TierDuration = 6f;
            private const float Spacing = 38f;
            private const float Speed = 85f;
            private const float TierSpeed = 90f;
            private const float SafeHalfWidth = 30f;
            private const float SafeSwing = 0.32f;
            private const float SafeRate = 0.8f;
            private const float AimInterval = 1f;
            private const int AimCount = 3;
            private const float AimSpeed = 70f;
            private const float AimSpread = 24f;

            private readonly Playfield field;
            private readonly EditorScene scene;
            private readonly float duration;
            private readonly float speed;
            private readonly bool aims;
            private float elapsed;
            private float beatTimer;
            private float aimTimer;
            private int beat;

            public GravityAttack(Playfield field, EditorScene scene, int tier)
            {
                this.field = field;
                this.scene = scene;
                duration = tier > 0 ? TierDuration : Duration;
                speed = tier > 0 ? TierSpeed : Speed;
                aims = tier > 0;
            }

            public string Message => Mal.gravitybanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                beatTimer = 0f;
                aimTimer = 0.6f;
                beat = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                if (elapsed >= duration)
                {
                    return true;
                }

                DanmakuField danmaku = field.Danmaku;
                beatTimer -= deltaTime;
                if (beatTimer <= 0f)
                {
                    beatTimer = BeatInterval;
                    Rect area = field.World.Area;
                    float spacing = Spacing / danmaku.Density;
                    float offset = (beat % 2 == 0 ? 0.25f : 0.75f) * spacing;
                    float safeX = area.center.x + Mathf.Sin(elapsed * SafeRate) * area.width * SafeSwing;
                    DanmakuShot drop = DanmakuShot.Of(DanmakuStyle.Rice, beat % 2 == 0 ? DanmakuTint.White : DanmakuTint.Blue, new Vector2(0f, area.yMin + 2f), 90f, speed).Hurting(5);
                    ProgramPatterns.Rain(danmaku, in drop, area, spacing, offset, safeX, SafeHalfWidth);
                    field.Rings.Burst(new Vector2(safeX, area.yMin + 14f), Accent, 8f, 30f, 0.3f);
                    scene.Spawn(1);
                    beat++;
                }

                if (!aims)
                {
                    return false;
                }

                aimTimer -= deltaTime;
                if (aimTimer <= 0f)
                {
                    aimTimer = AimInterval;
                    Vector2 origin = Bottom(boss);
                    DanmakuShot orb = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, origin, danmaku.AngleTo(origin), AimSpeed).Hurting(5);
                    danmaku.Fan(in orb, danmaku.Scaled(AimCount), AimSpread);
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

        private sealed class ShuffleAttack : IBossAttack
        {
            private const float Interval = 1.1f;
            private const int Shuffles = 4;
            private const int TierShuffles = 5;
            private const int BlockBullets = 36;
            private const float GridSpacing = 12f;
            private const float BloomSpeed = 34f;
            private const float BloomPerPixel = 0.9f;
            private const float Brake = -95f;
            private const float RetargetBase = 0.95f;
            private const float RetargetStep = 0.024f;
            private const float RetargetSpeed = 78f;
            private const float SideOffset = 46f;
            private const float EdgeInset = 30f;
            private const int RingCount = 16;
            private const float RingSpeed = 60f;

            private readonly Playfield field;
            private readonly EditorScene scene;
            private readonly int shuffles;
            private float timer;
            private int done;

            public ShuffleAttack(Playfield field, EditorScene scene, int tier)
            {
                this.field = field;
                this.scene = scene;
                shuffles = tier > 0 ? TierShuffles : Shuffles;
            }

            public string Message => Mal.shufflebanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                done = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (done >= shuffles)
                {
                    return true;
                }

                timer = Interval;
                Rect area = field.World.Area;
                float x = done % 2 == 0 ? boss.xMin - SideOffset : boss.xMax + SideOffset;
                Vector2 center = new Vector2(Mathf.Clamp(x, area.xMin + EdgeInset, area.xMax - EdgeInset), boss.center.y + 10f);
                SpawnBlock(center);
                DanmakuField danmaku = field.Danmaku;
                DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Green, boss.center, done * 11f, RingSpeed).Hurting(5);
                danmaku.Ring(in ring, danmaku.Scaled(RingCount));
                scene.Scramble();
                field.Rings.Burst(center, Accent, 8f, 72f, 0.3f);
                field.Play(UiSound.DiskSeek);
                done++;
                return false;
            }

            public void Cancel()
            {
            }

            public void Dispose()
            {
            }

            private void SpawnBlock(Vector2 center)
            {
                DanmakuField danmaku = field.Danmaku;
                int size = Mathf.Max(2, Mathf.RoundToInt(Mathf.Sqrt(danmaku.Scaled(BlockBullets))));
                float half = (size - 1) * 0.5f;
                for (int row = 0; row < size; row++)
                {
                    for (int column = 0; column < size; column++)
                    {
                        Vector2 offset = new Vector2((column - half) * GridSpacing, (row - half) * GridSpacing);
                        float angle = offset.sqrMagnitude < 0.01f ? 90f : Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
                        float speed = BloomSpeed + offset.magnitude * BloomPerPixel;
                        float retarget = RetargetBase + (row * size + column) * RetargetStep;
                        DanmakuShot block = DanmakuShot.Of(DanmakuStyle.Orb, Legend[row % Legend.Length], center + offset, angle, speed)
                            .Accelerating(Brake, 0f)
                            .Retargeting(retarget, RetargetSpeed)
                            .Hurting(5);
                        danmaku.Fire(in block);
                    }
                }
            }
        }

        private sealed class RaycastAttack : IBossAttack
        {
            private const int Passes = 2;
            private const int TierPasses = 3;
            private const float PoseSeconds = 0.4f;
            private const float PassPause = 0.25f;
            private const float WindupGap = 0.14f;
            private const float Width = 14f;
            private const float TierWidth = 16f;
            private const float Warn = 0.5f;
            private const float TierWarn = 0.45f;
            private const float Charge = 0.6f;
            private const float TierCharge = 0.55f;
            private const float Sustain = 2.2f;
            private const float TierSustain = 2.05f;
            private const float Fade = 0.2f;
            private const int Damage = 10;
            private const float GapHalf = 38f;
            private const float TierGapHalf = 34f;
            private const float GapShiftMin = 70f;
            private const float GapShiftMax = 150f;
            private const float RingInterval = 1.15f;
            private const int RingCount = 8;
            private const float RingSpeed = 50f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly EditorScene scene;
            private readonly ScanLine scan;
            private readonly LaserWindup windup;
            private readonly int passes;
            private readonly float width;
            private readonly float warn;
            private readonly float charge;
            private readonly float sustain;
            private readonly float gapHalf;
            private float timer;
            private float ringTimer;
            private int done;
            private int ringBeat;
            private bool sweeping;

            public RaycastAttack(Playfield field, IProgramHost host, EditorScene scene, int tier)
            {
                this.field = field;
                this.host = host;
                this.scene = scene;
                scan = new ScanLine(field);
                windup = new LaserWindup(field);
                passes = tier > 0 ? TierPasses : Passes;
                width = tier > 0 ? TierWidth : Width;
                warn = tier > 0 ? TierWarn : Warn;
                charge = tier > 0 ? TierCharge : Charge;
                sustain = tier > 0 ? TierSustain : Sustain;
                gapHalf = tier > 0 ? TierGapHalf : GapHalf;
            }

            public string Message => Mal.raybanner;

            public void Begin(Rect boss)
            {
                scan.Cancel();
                windup.Reset();
                timer = PoseSeconds;
                ringTimer = warn + charge;
                done = 0;
                ringBeat = 0;
                sweeping = false;
                host.SetStatus(Mal.rayready);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                scan.Tick(deltaTime);
                bool busy = scan.IsBusy;
                if (sweeping && !busy)
                {
                    sweeping = false;
                    if (done < passes)
                    {
                        host.SetStatus(Mal.rayready);
                    }
                }

                if (done < passes && !busy)
                {
                    timer -= deltaTime;
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(boss.center, Accent, 56f, WindupGap, deltaTime);
                    if (timer <= 0f)
                    {
                        LaunchPass(boss.center);
                    }
                }

                if (busy)
                {
                    EmitPellets(deltaTime, boss.center);
                }

                return done >= passes && !scan.IsBusy;
            }

            public void Cancel()
            {
                scan.Cancel();
                sweeping = false;
            }

            public void Dispose()
            {
            }

            private void LaunchPass(Vector2 center)
            {
                bool downward = done % 2 == 0;
                done++;
                sweeping = true;
                timer = PassPause;
                ringTimer = warn + charge;
                Rect area = field.World.Area;
                float gapX = ProgramPatterns.PickScanGap(area, field.Player.Body.Center.x, gapHalf, GapShiftMin, GapShiftMax);
                LaserShot template = LaserShot.Of(DanmakuTint.Red, center, 0f, width)
                    .Hurting(Damage)
                    .Timed(warn, charge, sustain, Fade);
                scan.Launch(in template, gapX, gapHalf, downward);
                ProgramPatterns.ShowSafeGap(field, area, gapX, downward, Mal.safegap);
                windup.Pose(center, Accent, 72f);
                host.SetStatus(Mal.rayfire);
                host.ShakeWindow(0.22f);
                host.FlashWindow(0.28f);
                scene.Scramble();
                field.Play(UiSound.DiskSeek);
            }

            private void EmitPellets(float deltaTime, Vector2 center)
            {
                ringTimer -= deltaTime;
                if (ringTimer > 0f)
                {
                    return;
                }

                ringTimer = RingInterval;
                DanmakuField danmaku = field.Danmaku;
                DanmakuTint tint = ringBeat % 2 == 0 ? DanmakuTint.White : DanmakuTint.Green;
                DanmakuShot shot = DanmakuShot.Of(DanmakuStyle.Pellet, tint, center, ringBeat * 19f, RingSpeed).Hurting(5);
                danmaku.Ring(in shot, danmaku.Scaled(RingCount));
                ringBeat++;
                field.Play(UiSound.Shoot);
            }
        }

        private sealed class LookAtAttack : IBossAttack
        {
            private const int Volleys = 2;
            private const int TierVolleys = 3;
            private const float PoseSeconds = 0.4f;
            private const float VolleyGap = 1.5f;
            private const float TierVolleyGap = 1.38f;
            private const float WindupGap = 0.14f;
            private const float Width = 12f;
            private const float TierWidth = 14f;
            private const float Warn = 0.45f;
            private const float Charge = 0.65f;
            private const float LockLead = 0.3f;
            private const float Sustain = 0.55f;
            private const float Fade = 0.2f;
            private const int Damage = 10;
            private const int RingCount = 8;
            private const int TierRingCount = 10;
            private const float RingSpeed = 52f;
            private const int RemovedCubes = 3;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly EditorScene scene;
            private readonly LaserWindup windup;
            private readonly int volleys;
            private readonly float volleyGap;
            private readonly float width;
            private readonly int ringCount;
            private float elapsed;
            private float lockTimer;
            private int fired;
            private bool lockPending;

            public LookAtAttack(Playfield field, IProgramHost host, EditorScene scene, int tier)
            {
                this.field = field;
                this.host = host;
                this.scene = scene;
                windup = new LaserWindup(field);
                volleys = tier > 0 ? TierVolleys : Volleys;
                volleyGap = tier > 0 ? TierVolleyGap : VolleyGap;
                width = tier > 0 ? TierWidth : Width;
                ringCount = tier > 0 ? TierRingCount : RingCount;
            }

            public string Message => Mal.lookbanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                lockTimer = 0f;
                fired = 0;
                lockPending = false;
                windup.Reset();
                host.SetStatus(Mal.lookready);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                Vector2 muzzle = Bottom(boss);
                float nextAt = PoseSeconds + fired * volleyGap;
                if (fired < volleys && elapsed >= nextAt - PoseSeconds)
                {
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(muzzle, AimColor, 42f, WindupGap, deltaTime);
                    if (elapsed >= nextAt)
                    {
                        LaunchBeam(boss, muzzle);
                    }
                }

                if (lockPending)
                {
                    lockTimer -= deltaTime;
                    if (lockTimer <= 0f)
                    {
                        lockPending = false;
                        field.Rings.Burst(muzzle, AimColor, 34f, 6f, 0.22f);
                        host.SetStatus(Mal.lookfire);
                        field.Play(UiSound.BiosBeep);
                    }
                }

                return fired >= volleys && !host.Beams.IsBusy;
            }

            public void Cancel()
            {
                lockPending = false;
                host.Beams.CancelAll();
            }

            public void Dispose()
            {
            }

            private void LaunchBeam(Rect boss, Vector2 muzzle)
            {
                fired++;
                DanmakuField danmaku = field.Danmaku;
                float aim = danmaku.AngleTo(muzzle);
                LaserShot shot = LaserShot.Of(DanmakuTint.Green, muzzle, aim, width)
                    .Hurting(Damage)
                    .Aimed(LockLead)
                    .Timed(Warn, Charge, Sustain, Fade)
                    .Marked()
                    .From(host.Owner);
                host.Beams.Attach(in shot, boss.center);
                lockPending = true;
                lockTimer = Warn + Charge - LockLead;
                host.SetStatus(Mal.lookready);
                host.ShakeWindow(0.18f);
                host.FlashWindow(0.24f);
                windup.Pose(muzzle, AimColor, 50f);
                int count = danmaku.Scaled(ringCount);
                DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, muzzle, aim + 180f / count, RingSpeed).Hurting(5);
                danmaku.Ring(in ring, count);
                scene.Remove(RemovedCubes);
                field.Play(UiSound.Warning);
            }
        }

        private sealed class DestroyAttack : IBossAttack
        {
            private const float Interval = 0.85f;
            private const int Volleys = 4;
            private const int TierVolleys = 5;
            private const int Blocks = 3;
            private const int TierBlocks = 4;
            private const float Spread = 56f;
            private const float LaunchSpeed = 150f;
            private const float StopSeconds = 0.8f;
            private const float ShatterDelay = 1.15f;
            private const float StrayRetarget = 2.4f;
            private const float StraySpeed = 80f;
            private const float ShatterRadius = 9f;
            private const int BlockDamage = 7;
            private const int Fragments = 8;
            private const int TierFragments = 10;
            private const float FragmentSpeed = 44f;
            private const float FragmentAccel = 28f;
            private const float FragmentLimit = 96f;
            private const int RemovedCubes = 2;

            private readonly Playfield field;
            private readonly EditorScene scene;
            private readonly DelayedBursts bursts = new DelayedBursts();
            private readonly int volleys;
            private readonly int blocks;
            private readonly int fragments;
            private float timer;
            private int fired;
            private int pending;

            public DestroyAttack(Playfield field, EditorScene scene, int tier)
            {
                this.field = field;
                this.scene = scene;
                volleys = tier > 0 ? TierVolleys : Volleys;
                blocks = tier > 0 ? TierBlocks : Blocks;
                fragments = tier > 0 ? TierFragments : Fragments;
            }

            public string Message => Mal.destroybanner;

            public void Begin(Rect boss)
            {
                bursts.Clear();
                timer = 0f;
                fired = 0;
                pending = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                bursts.Advance(deltaTime);
                bool shattered = false;
                while (bursts.TryTakeReady(out Vector2 point))
                {
                    pending--;
                    shattered |= Shatter(point);
                }

                if (shattered)
                {
                    field.Play(UiSound.DiskSeek);
                }

                timer -= deltaTime;
                if (fired < volleys && timer <= 0f)
                {
                    timer = Interval;
                    Launch(Bottom(boss));
                }

                return fired >= volleys && pending == 0;
            }

            public void Cancel()
            {
                bursts.Clear();
                pending = 0;
            }

            public void Dispose()
            {
            }

            private void Launch(Vector2 origin)
            {
                DanmakuField danmaku = field.Danmaku;
                float aim = danmaku.AngleTo(origin);
                float step = Spread / (blocks - 1);
                float start = aim - Spread * 0.5f;
                float travel = LaunchSpeed * StopSeconds * 0.5f;
                for (int i = 0; i < blocks; i++)
                {
                    float angle = start + step * i;
                    DanmakuShot block = DanmakuShot.Of(DanmakuStyle.Big, Legend[(fired + i) % Legend.Length], origin, angle, LaunchSpeed)
                        .Accelerating(-LaunchSpeed / StopSeconds, 0f)
                        .Retargeting(StrayRetarget, StraySpeed)
                        .Hurting(BlockDamage);
                    danmaku.Fire(in block);
                    float radians = angle * Mathf.Deg2Rad;
                    if (bursts.Add(origin + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * travel, ShatterDelay))
                    {
                        pending++;
                    }
                }

                scene.Remove(RemovedCubes);
                field.Play(UiSound.Shoot);
                fired++;
            }

            private bool Shatter(Vector2 point)
            {
                DanmakuField danmaku = field.Danmaku;
                if (danmaku.Cancel(point, ShatterRadius) == 0)
                {
                    return false;
                }

                int count = danmaku.Scaled(fragments);
                DanmakuShot shard = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, point, Random.Range(0f, 360f / count), FragmentSpeed)
                    .Accelerating(FragmentAccel, FragmentLimit)
                    .Hurting(5);
                danmaku.Ring(in shard, count);
                field.Rings.Burst(point, Accent, 4f, 20f, 0.2f);
                return true;
            }
        }

        private sealed class SnapAttack : IBossAttack
        {
            private const float BeatInterval = 0.55f;
            private const int Beats = 9;
            private const int TierBeats = 11;
            private const float Slant = 26f;
            private const float Spacing = 42f;
            private const float Speed = 56f;
            private const float TierSpeed = 62f;
            private const int AimEvery = 3;
            private const int AimCount = 3;
            private const float AimSpread = 22f;
            private const float AimSpeed = 74f;

            private readonly Playfield field;
            private readonly EditorScene scene;
            private readonly int beats;
            private readonly float speed;
            private float timer;
            private int beat;

            public SnapAttack(Playfield field, EditorScene scene, int tier)
            {
                this.field = field;
                this.scene = scene;
                beats = tier > 0 ? TierBeats : Beats;
                speed = tier > 0 ? TierSpeed : Speed;
            }

            public string Message => Mal.snapbanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                beat = 0;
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
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                float angle = beat % 2 == 0 ? 90f - Slant : 90f + Slant;
                float spacing = Spacing / danmaku.Density;
                float offset = (beat / 2 % 2 == 0 ? 0.25f : 0.75f) * spacing;
                DanmakuShot cell = DanmakuShot.Of(DanmakuStyle.Orb, Legend[beat % Legend.Length], new Vector2(area.xMin, area.yMin + 2f), angle, speed).Hurting(5);
                for (float x = area.xMin + offset; x < area.xMax; x += spacing)
                {
                    danmaku.Fire(cell.At(new Vector2(x, cell.Position.y)));
                }

                if (beat % AimEvery == AimEvery - 1)
                {
                    Vector2 origin = Bottom(boss);
                    DanmakuShot arrow = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, origin, danmaku.AngleTo(origin), AimSpeed).Hurting(5);
                    danmaku.Fan(in arrow, danmaku.Scaled(AimCount), AimSpread);
                }

                if (beat % 2 == 0)
                {
                    scene.Scramble();
                }

                field.Play(UiSound.Shoot);
                beat++;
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
