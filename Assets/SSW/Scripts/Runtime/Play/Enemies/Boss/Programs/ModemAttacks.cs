using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class ModemAttacks
    {
        private const float SoundGap = 0.33f;
        private static readonly Color DropColor = new Color32(0xFF, 0x40, 0x40, 0xFF);
        private static readonly Color LinkColor = new Color32(0x40, 0xFF, 0x80, 0xFF);
        private static readonly Color PacketColor = new Color32(0xFF, 0xE8, 0x50, 0xFF);

        public static ProgramMove[] Create(Playfield field, IProgramHost host, ModemPanel panel, int tier)
        {
            return new[]
            {
                new ProgramMove(new NoiseAttack(field, tier), ProgramBossTexts.ModemNoisePattern, ProgramBossTexts.ModemNoiseStatus, ProgramRelocation.Drag),
                new ProgramMove(new DialLinkAttack(field, host, tier), ProgramBossTexts.ModemDialPattern, ProgramBossTexts.ModemDialStatus, ProgramRelocation.Stay),
                new ProgramMove(new CarrierAttack(field, tier), ProgramBossTexts.ModemCarrierPattern, ProgramBossTexts.ModemCarrierStatus, ProgramRelocation.Drag),
                new ProgramMove(new PacketAttack(field, tier), ProgramBossTexts.ModemPacketPattern, ProgramBossTexts.ModemPacketStatus, ProgramRelocation.Teleport),
                new ProgramMove(new PacketFanAttack(field, host, tier), ProgramBossTexts.ModemFanPattern, ProgramBossTexts.ModemFanStatus, ProgramRelocation.Drag),
                new ProgramMove(new RouterAttack(field, tier), ProgramBossTexts.ModemRouterPattern, ProgramBossTexts.ModemRouterStatus, ProgramRelocation.Teleport),
                new ProgramMove(new DisconnectAttack(field, panel, tier), ProgramBossTexts.ModemDropPattern, ProgramBossTexts.ModemDropStatus, ProgramRelocation.Drag)
            };
        }

        private static Vector2 Port(Rect boss)
        {
            return new Vector2(boss.center.x, boss.yMax);
        }

        private sealed class NoiseAttack : IBossAttack
        {
            private const float Interval = 0.55f;
            private const int Pulses = 9;
            private const int TierPulses = 11;
            private const int BubbleCount = 12;
            private const float BubbleSpeed = 52f;
            private const float BubbleCurve = 12f;
            private const float PulseSpin = 15f;
            private const int PelletEvery = 2;
            private const int PelletCount = 24;
            private const float PelletSpeed = 82f;

            private readonly Playfield field;
            private readonly int pulses;
            private float timer;
            private int fired;

            public NoiseAttack(Playfield field, int tier)
            {
                this.field = field;
                pulses = tier > 0 ? TierPulses : Pulses;
            }

            public string Message => ProgramBossTexts.ModemNoiseBanner;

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

                if (fired >= pulses)
                {
                    return true;
                }

                timer = Interval;
                DanmakuField danmaku = field.Danmaku;
                bool even = fired % 2 == 0;
                DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, even ? DanmakuTint.Cyan : DanmakuTint.Green, boss.center, fired * PulseSpin, BubbleSpeed)
                    .Curving(even ? BubbleCurve : -BubbleCurve)
                    .Hurting(5);
                danmaku.Ring(in bubble, danmaku.Scaled(BubbleCount));
                if (fired % PelletEvery == 0)
                {
                    int count = danmaku.Scaled(PelletCount);
                    DanmakuShot hiss = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, boss.center, fired * PulseSpin + 180f / count, PelletSpeed).Hurting(5);
                    danmaku.Ring(in hiss, count);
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

        private sealed class PacketAttack : IBossAttack
        {
            private const float Interval = 0.45f;
            private const int Bursts = 7;
            private const int TierBursts = 9;
            private const int Lines = 5;
            private const float Spread = 64f;
            private const int PacketLength = 5;
            private const float BaseSpeed = 70f;
            private const float SpeedStep = 10f;

            private readonly Playfield field;
            private readonly int bursts;
            private float timer;
            private float soundTimer;
            private int fired;

            public PacketAttack(Playfield field, int tier)
            {
                this.field = field;
                bursts = tier > 0 ? TierBursts : Bursts;
            }

            public string Message => ProgramBossTexts.ModemPacketBanner;

            public void Begin(Rect boss)
            {
                timer = 0f;
                soundTimer = 0f;
                fired = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                soundTimer -= deltaTime;
                timer -= deltaTime;
                if (timer > 0f)
                {
                    return false;
                }

                if (fired >= bursts)
                {
                    return true;
                }

                timer = Interval;
                DanmakuField danmaku = field.Danmaku;
                Vector2 origin = new Vector2(boss.center.x, boss.yMax);
                int lines = danmaku.Scaled(Lines);
                float step = Spread / Mathf.Max(1, lines - 1);
                float aim = danmaku.AngleTo(origin) + (fired % 2 == 0 ? 0f : step * 0.5f);
                for (int i = 0; i < PacketLength; i++)
                {
                    DanmakuTint tint = i == PacketLength - 1 ? DanmakuTint.Yellow : DanmakuTint.Green;
                    DanmakuShot packet = DanmakuShot.Of(DanmakuStyle.Pellet, tint, origin, aim, BaseSpeed + i * SpeedStep).Hurting(5);
                    danmaku.Fan(in packet, lines, Spread);
                }

                if (soundTimer <= 0f)
                {
                    soundTimer = SoundGap;
                    field.Play(UiSound.KeyPress);
                }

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

        private sealed class DisconnectAttack : IBossAttack
        {
            private const float WarnSeconds = 1f;
            private const float WarnPulse = 0.33f;
            private const float BurstGap = 0.55f;
            private const float EndPause = 0.8f;
            private const int BigCount = 10;
            private const float BigSpeed = 46f;
            private const int OrbCount = 24;
            private const float OrbSpeed = 76f;
            private const int PelletCount = 36;
            private const float PelletSpeed = 108f;
            private const float ReconnectAfter = 1.2f;
            private const float ReconnectSpeed = 70f;

            private readonly Playfield field;
            private readonly ModemPanel panel;
            private readonly int finalStage;
            private float elapsed;
            private float pulseTimer;
            private int stage;

            public DisconnectAttack(Playfield field, ModemPanel panel, int tier)
            {
                this.field = field;
                this.panel = panel;
                finalStage = tier > 0 ? 3 : 2;
            }

            public string Message => ProgramBossTexts.ModemDropBanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                pulseTimer = 0f;
                stage = 0;
                panel.SetDropped(true);
                field.Play(UiSound.Static);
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
                        field.Rings.Burst(boss.center, DropColor, 150f, 16f, WarnPulse);
                    }
                }

                float next = WarnSeconds + BurstGap * stage;
                if (stage < finalStage && elapsed >= next)
                {
                    Burst(boss.center, stage);
                    stage++;
                }

                if (elapsed < WarnSeconds + BurstGap * (finalStage - 1) + EndPause)
                {
                    return false;
                }

                panel.SetDropped(false);
                return true;
            }

            public void Cancel()
            {
                panel.SetDropped(false);
            }

            public void Dispose()
            {
            }

            private void Burst(Vector2 center, int index)
            {
                DanmakuField danmaku = field.Danmaku;
                int orbs = danmaku.Scaled(OrbCount);
                float offset = index % 2 == 0 ? 0f : 180f / orbs;
                DanmakuShot sheet = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, center, offset, BigSpeed).Hurting(7);
                DanmakuShot orb = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, center, offset + 7.5f, OrbSpeed).Hurting(5);
                DanmakuShot pellet = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, center, offset, PelletSpeed).Hurting(5);
                if (index >= 2)
                {
                    orb = orb.Colored(DanmakuTint.Green).Retargeting(ReconnectAfter, ReconnectSpeed);
                }

                danmaku.Ring(in sheet, danmaku.Scaled(BigCount));
                danmaku.Ring(in orb, orbs);
                danmaku.Ring(in pellet, danmaku.Scaled(PelletCount));
                field.Rings.Burst(center, DropColor, 16f, 150f, 0.4f);
                field.Shake(3.2f, 0.25f);
                field.Play(UiSound.Shockwave);
            }
        }

        private sealed class DialLinkAttack : IBossAttack
        {
            private const int Volleys = 2;
            private const int TierVolleys = 3;
            private const float PoseSeconds = 0.45f;
            private const float VolleyGap = 1.6f;
            private const float TierVolleyGap = 1.45f;
            private const float WindupGap = 0.14f;
            private const float Width = 16f;
            private const float TierWidth = 18f;
            private const float Warn = 0.45f;
            private const float Charge = 0.7f;
            private const float LockLead = 0.28f;
            private const float Sustain = 0.65f;
            private const float Fade = 0.2f;
            private const int Damage = 11;
            private const int BubbleCount = 8;
            private const float BubbleSpeed = 44f;
            private const float BubbleCurve = 10f;
            private const float CalloutLift = 16f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly LaserWindup windup;
            private readonly int volleys;
            private readonly float volleyGap;
            private readonly float width;
            private float elapsed;
            private float lockTimer;
            private int fired;
            private bool lockPending;

            public DialLinkAttack(Playfield field, IProgramHost host, int tier)
            {
                this.field = field;
                this.host = host;
                windup = new LaserWindup(field);
                volleys = tier > 0 ? TierVolleys : Volleys;
                volleyGap = tier > 0 ? TierVolleyGap : VolleyGap;
                width = tier > 0 ? TierWidth : Width;
            }

            public string Message => ProgramBossTexts.ModemDialBanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                lockTimer = 0f;
                fired = 0;
                lockPending = false;
                windup.Reset();
                host.SetStatus(ProgramBossTexts.ModemDialStatus);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                Vector2 port = Port(boss);
                float nextAt = PoseSeconds + fired * volleyGap;
                if (fired < volleys && elapsed >= nextAt - PoseSeconds)
                {
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(port, LinkColor, 46f, WindupGap, deltaTime);
                    if (elapsed >= nextAt)
                    {
                        LaunchBeam(boss, port);
                    }
                }

                if (lockPending)
                {
                    lockTimer -= deltaTime;
                    if (lockTimer <= 0f)
                    {
                        lockPending = false;
                        Vector2 target = field.Player.Body.Center;
                        field.Rings.Burst(target, LinkColor, 38f, 6f, 0.24f);
                        field.Numbers.Show(target + new Vector2(0f, -CalloutLift), ProgramBossTexts.LockCallout, LinkColor);
                        host.SetStatus(ProgramBossTexts.ModemDialFireStatus);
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

            private void LaunchBeam(Rect boss, Vector2 port)
            {
                fired++;
                DanmakuField danmaku = field.Danmaku;
                float aim = danmaku.AngleTo(port);
                LaserShot shot = LaserShot.Of(DanmakuTint.Green, port, aim, width)
                    .Hurting(Damage)
                    .Aimed(LockLead)
                    .Timed(Warn, Charge, Sustain, Fade)
                    .Marked()
                    .From(host.Owner);
                host.Beams.Attach(in shot, boss.center);
                lockPending = true;
                lockTimer = Warn + Charge - LockLead;
                windup.Pose(port, LinkColor, 58f);
                host.SetStatus(ProgramBossTexts.ModemDialStatus);
                host.ShakeWindow(0.2f);
                host.FlashWindow(0.26f);
                float curve = fired % 2 == 0 ? BubbleCurve : -BubbleCurve;
                DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, port, aim + 22.5f, BubbleSpeed)
                    .Curving(curve)
                    .Hurting(5);
                danmaku.Ring(in bubble, danmaku.Scaled(BubbleCount));
                field.Play(UiSound.Warning);
            }
        }

        private sealed class PacketFanAttack : IBossAttack
        {
            private const int Waves = 2;
            private const int BeamsPerWave = 3;
            private const int TierBeamsPerWave = 5;
            private const float AngleStep = 28f;
            private const float TierAngleStep = 24f;
            private const float Stagger = 0.24f;
            private const float TierStagger = 0.2f;
            private const float PoseSeconds = 0.4f;
            private const float WavePause = 0.35f;
            private const float WindupGap = 0.14f;
            private const float Width = 10f;
            private const float Warn = 0.45f;
            private const float Charge = 0.6f;
            private const float Sustain = 0.5f;
            private const float Fade = 0.18f;
            private const int Damage = 10;
            private const int PelletCount = 3;
            private const float PelletSpread = 44f;
            private const float PelletSpeed = 72f;

            private readonly Playfield field;
            private readonly IProgramHost host;
            private readonly LaserWindup windup;
            private readonly int beamsPerWave;
            private readonly float angleStep;
            private readonly float stagger;
            private float timer;
            private float staggerTimer;
            private float waveAim;
            private int wave;
            private int queued;
            private bool sending;

            public PacketFanAttack(Playfield field, IProgramHost host, int tier)
            {
                this.field = field;
                this.host = host;
                windup = new LaserWindup(field);
                beamsPerWave = tier > 0 ? TierBeamsPerWave : BeamsPerWave;
                angleStep = tier > 0 ? TierAngleStep : AngleStep;
                stagger = tier > 0 ? TierStagger : Stagger;
            }

            public string Message => ProgramBossTexts.ModemFanBanner;

            public void Begin(Rect boss)
            {
                timer = PoseSeconds;
                staggerTimer = 0f;
                waveAim = 90f;
                wave = 0;
                queued = 0;
                sending = false;
                windup.Reset();
                host.SetStatus(ProgramBossTexts.ModemFanStatus);
                host.ShakeWindow(PoseSeconds);
                host.FlashWindow(PoseSeconds);
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                Vector2 port = Port(boss);
                if (sending)
                {
                    staggerTimer -= deltaTime;
                    if (staggerTimer <= 0f)
                    {
                        FireSlot(boss, port);
                    }

                    return false;
                }

                bool busy = host.Beams.IsBusy;
                if (wave < Waves && !busy)
                {
                    host.SetStatus(ProgramBossTexts.ModemFanStatus);
                    host.ShakeWindow(0.08f);
                    host.FlashWindow(0.12f);
                    windup.Gather(port, PacketColor, 44f, WindupGap, deltaTime);
                    timer -= deltaTime;
                    if (timer <= 0f)
                    {
                        BeginWave(boss, port);
                    }
                }

                return wave >= Waves && !busy;
            }

            public void Cancel()
            {
                sending = false;
                host.Beams.CancelAll();
            }

            public void Dispose()
            {
            }

            private void BeginWave(Rect boss, Vector2 port)
            {
                DanmakuField danmaku = field.Danmaku;
                waveAim = danmaku.AngleTo(port);
                queued = 0;
                sending = true;
                staggerTimer = 0f;
                windup.Pose(port, PacketColor, 54f);
                host.SetStatus(ProgramBossTexts.ModemFanFireStatus);
                host.ShakeWindow(0.18f);
                host.FlashWindow(0.24f);
                DanmakuShot pellet = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, port, waveAim + angleStep * 0.5f, PelletSpeed).Hurting(5);
                danmaku.Fan(in pellet, danmaku.Scaled(PelletCount), PelletSpread);
                FireSlot(boss, port);
            }

            private void FireSlot(Rect boss, Vector2 port)
            {
                int index = wave % 2 == 0 ? queued : beamsPerWave - 1 - queued;
                float half = (beamsPerWave - 1) * 0.5f;
                float angle = waveAim + (index - half) * angleStep;
                bool last = queued == beamsPerWave - 1;
                LaserShot shot = LaserShot.Of(last ? DanmakuTint.Yellow : DanmakuTint.Green, port, angle, Width)
                    .Hurting(Damage)
                    .Fixed()
                    .Timed(Warn, Charge, Sustain, Fade)
                    .Marked()
                    .From(host.Owner);
                host.Beams.Attach(in shot, boss.center);
                field.Play(UiSound.KeyPress);
                queued++;
                if (queued >= beamsPerWave)
                {
                    sending = false;
                    wave++;
                    timer = WavePause;
                    return;
                }

                staggerTimer = stagger;
            }
        }

        private sealed class CarrierAttack : IBossAttack
        {
            private const float Duration = 4.6f;
            private const float TierDuration = 5.6f;
            private const float EmitInterval = 0.08f;
            private const int BurstLength = 5;
            private const int BurstGap = 2;
            private const float Amplitude = 36f;
            private const float Frequency = 2.6f;
            private const float TrackRate = 30f;
            private const float StreamSpeed = 92f;
            private const float TierStreamSpeed = 100f;
            private const float RingInterval = 1f;
            private const int RingCount = 12;
            private const int TierRingCount = 14;
            private const float RingSpeed = 44f;
            private const float RingSpin = 17f;

            private readonly Playfield field;
            private readonly float duration;
            private readonly float streamSpeed;
            private readonly int ringCount;
            private float elapsed;
            private float emitTimer;
            private float ringTimer;
            private float soundTimer;
            private float aim;
            private int pulse;
            private int rings;

            public CarrierAttack(Playfield field, int tier)
            {
                this.field = field;
                duration = tier > 0 ? TierDuration : Duration;
                streamSpeed = tier > 0 ? TierStreamSpeed : StreamSpeed;
                ringCount = tier > 0 ? TierRingCount : RingCount;
            }

            public string Message => ProgramBossTexts.ModemCarrierBanner;

            public void Begin(Rect boss)
            {
                elapsed = 0f;
                emitTimer = 0f;
                ringTimer = RingInterval * 0.5f;
                soundTimer = 0f;
                pulse = 0;
                rings = 0;
                aim = field.Danmaku.AngleTo(Port(boss));
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                elapsed += deltaTime;
                if (elapsed >= duration)
                {
                    return true;
                }

                DanmakuField danmaku = field.Danmaku;
                Vector2 port = Port(boss);
                float track = TrackRate * deltaTime;
                aim += Mathf.Clamp(Mathf.DeltaAngle(aim, danmaku.AngleTo(port)), -track, track);
                emitTimer -= deltaTime;
                if (emitTimer <= 0f)
                {
                    emitTimer = EmitInterval;
                    if (pulse % (BurstLength + BurstGap) < BurstLength)
                    {
                        float swing = Mathf.Sin(elapsed * Frequency) * Amplitude;
                        DanmakuShot wave = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Green, port, aim + swing, streamSpeed).Hurting(5);
                        danmaku.Fire(in wave);
                        danmaku.Fire(wave.Toward(aim - swing).Colored(DanmakuTint.Yellow));
                    }

                    pulse++;
                }

                ringTimer -= deltaTime;
                if (ringTimer <= 0f)
                {
                    ringTimer = RingInterval;
                    DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, boss.center, rings * RingSpin, RingSpeed).Hurting(5);
                    danmaku.Ring(in bubble, danmaku.Scaled(ringCount));
                    rings++;
                }

                soundTimer -= deltaTime;
                if (soundTimer <= 0f)
                {
                    soundTimer = SoundGap;
                    field.Play(UiSound.KeyPress);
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

        private sealed class RouterAttack : IBossAttack
        {
            private const int Waves = 3;
            private const int TierWaves = 4;
            private const int Nodes = 3;
            private const int TierNodes = 4;
            private const float WaveGap = 1.45f;
            private const float WarnSeconds = 0.75f;
            private const float MinRadius = 92f;
            private const float MaxRadius = 136f;
            private const float MinClearance = 64f;
            private const float EdgeInset = 24f;
            private const int Arms = 4;
            private const int Packets = 3;
            private const float PacketSpeed = 62f;
            private const float PacketStep = 18f;
            private const int HissCount = 8;
            private const float HissSpeed = 46f;
            private const int AimCount = 5;
            private const float AimSpread = 48f;
            private const float AimSpeed = 78f;

            private readonly Playfield field;
            private readonly DelayedBursts bursts = new DelayedBursts();
            private readonly int waves;
            private readonly int nodes;
            private float timer;
            private int planted;
            private int detonated;
            private int pending;

            public RouterAttack(Playfield field, int tier)
            {
                this.field = field;
                waves = tier > 0 ? TierWaves : Waves;
                nodes = tier > 0 ? TierNodes : Nodes;
            }

            public string Message => ProgramBossTexts.ModemRouterBanner;

            public void Begin(Rect boss)
            {
                bursts.Clear();
                timer = 0f;
                planted = 0;
                detonated = 0;
                pending = 0;
            }

            public bool Tick(float deltaTime, Rect boss)
            {
                bursts.Advance(deltaTime);
                bool detonatedNow = false;
                while (bursts.TryTakeReady(out Vector2 node))
                {
                    pending--;
                    Detonate(node);
                    detonatedNow = true;
                }

                if (detonatedNow)
                {
                    field.Play(UiSound.Shockwave);
                }

                timer -= deltaTime;
                if (planted < waves && timer <= 0f)
                {
                    timer = WaveGap;
                    Plant(Port(boss));
                    planted++;
                }

                return planted >= waves && pending == 0;
            }

            public void Cancel()
            {
                bursts.Clear();
                pending = 0;
            }

            public void Dispose()
            {
            }

            private void Plant(Vector2 port)
            {
                Rect area = field.World.Area;
                Vector2 player = field.Player.Body.Center;
                float start = Random.Range(0f, 360f);
                for (int i = 0; i < nodes; i++)
                {
                    float radians = (start + 360f * i / nodes) * Mathf.Deg2Rad;
                    Vector2 offset = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * Random.Range(MinRadius, MaxRadius);
                    Vector2 node = Inside(area, player + offset);
                    if ((node - player).sqrMagnitude < MinClearance * MinClearance)
                    {
                        node = Inside(area, player - offset);
                    }

                    if (bursts.Add(node, WarnSeconds))
                    {
                        pending++;
                        field.Rings.Burst(node, LinkColor, 34f, 4f, WarnSeconds);
                    }
                }

                DanmakuField danmaku = field.Danmaku;
                DanmakuShot packet = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, port, danmaku.AngleTo(port), AimSpeed).Hurting(5);
                danmaku.Fan(in packet, danmaku.Scaled(AimCount), AimSpread);
                field.Play(UiSound.Warning);
            }

            private void Detonate(Vector2 node)
            {
                DanmakuField danmaku = field.Danmaku;
                float tilt = detonated / nodes % 2 == 0 ? 0f : 45f;
                DanmakuShot packet = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Green, node, tilt, PacketSpeed).Hurting(5);
                for (int arm = 0; arm < Arms; arm++)
                {
                    float angle = tilt + arm * 360f / Arms;
                    for (int i = 0; i < Packets; i++)
                    {
                        danmaku.Fire(packet.Toward(angle).Moving(PacketSpeed + i * PacketStep));
                    }
                }

                DanmakuShot hiss = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, node, tilt + 22.5f, HissSpeed).Hurting(5);
                danmaku.Ring(in hiss, danmaku.Scaled(HissCount));
                field.Rings.Burst(node, LinkColor, 4f, 28f, 0.25f);
                detonated++;
            }

            private static Vector2 Inside(Rect area, Vector2 point)
            {
                return new Vector2(Mathf.Clamp(point.x, area.xMin + EdgeInset, area.xMax - EdgeInset), Mathf.Clamp(point.y, area.yMin + EdgeInset, area.yMax - EdgeInset));
            }
        }
    }
}
