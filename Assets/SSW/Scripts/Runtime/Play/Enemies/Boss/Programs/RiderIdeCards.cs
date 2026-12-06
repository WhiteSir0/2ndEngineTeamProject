using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class RiderIdeCards
    {
        private const float DebutTrigger = 0.5f;
        private const float ReturnTrigger = 0.62f;
        private const float SecondTrigger = 0.28f;
        private const float HealthChunk = 0.24f;
        private const float WindupSeconds = 0.85f;
        private const float SoundGap = 0.34f;
        private static readonly Color CoroutineAccent = new Color32(0xFF, 0xD8, 0x40, 0xFF);
        private static readonly Color ThreadAccent = new Color32(0x50, 0x90, 0xFF, 0xFF);

        public static IBossCard[] Create(IHittable owner, int tier)
        {
            if (tier == 0)
            {
                return new IBossCard[] { new CoroutineCard(owner, DebutTrigger, tier) };
            }

            return new IBossCard[] { new CoroutineCard(owner, ReturnTrigger, tier), new MainThreadCard(owner, SecondTrigger) };
        }

        private sealed class CoroutineCard : IBossCard
        {
            private const float Duration = 15f;
            private const float EmitInterval = 0.06f;
            private const int EmitCount = 2;
            private const float EmitTurn = 70f;
            private const float EmitWobble = 40f;
            private const float EmitWobbleRate = 0.9f;
            private const float EmitSpeed = 95f;
            private const float GarbageInterval = 0.85f;
            private const int GarbageCount = 14;
            private const int BeamGarbageCount = 9;
            private const float GarbageSpeed = 46f;
            private const float GarbageCurve = 14f;
            private const float CallInterval = 1.5f;
            private const float BeamCallInterval = 2.1f;
            private const int CallLines = 3;
            private const float CallSpread = 30f;
            private const int CallLength = 5;
            private const float CallSpeed = 70f;
            private const float CallStep = 10f;
            private const int MaxBeams = 3;
            private const float BeamFirst = 1.4f;
            private const float BeamInterval = 3.8f;
            private const float FanStep = 30f;
            private const float FanStagger = 0.22f;
            private const float BeamWidth = 10f;
            private const float BeamWarn = 0.5f;
            private const float TierBeamWarn = 0.48f;
            private const float BeamCharge = 0.65f;
            private const float TierBeamCharge = 0.62f;
            private const float BeamLockLead = 0.28f;
            private const float BeamSustain = 0.55f;
            private const float BeamFade = 0.18f;
            private const int BeamDamage = 10;

            private readonly IHittable owner;
            private readonly int beamCount;
            private readonly int[] beams = { LaserField.InvalidHandle, LaserField.InvalidHandle, LaserField.InvalidHandle };
            private float emitTimer;
            private float garbageTimer;
            private float callTimer;
            private float beamTimer;
            private float staggerTimer;
            private float soundTimer;
            private float emitAngle;
            private float fanAim;
            private int pulses;
            private int fanWave;
            private int fanQueued;

            public CoroutineCard(IHittable owner, float trigger, int tier)
            {
                this.owner = owner;
                beamCount = tier > 0 ? MaxBeams : 1;
                Spec = new BossCardSpec(BossCardTexts.RiderCoroutineHeader, BossCardTexts.RiderCoroutineCleared, BossCardTexts.RiderCoroutineDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, CoroutineAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                emitTimer = 0f;
                garbageTimer = 0.4f;
                callTimer = 1f;
                beamTimer = BeamFirst;
                staggerTimer = 0f;
                soundTimer = 0f;
                emitAngle = field.Danmaku.AngleTo(origin) + 90f;
                fanAim = 90f;
                pulses = 0;
                fanWave = 0;
                fanQueued = 0;
                for (int i = 0; i < MaxBeams; i++)
                {
                    beams[i] = LaserField.InvalidHandle;
                }
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;
                bool beaming = TickBeams(field, origin, deltaTime);
                emitAngle = Mathf.Repeat(emitAngle + (EmitTurn + Mathf.Sin(elapsed * EmitWobbleRate) * EmitWobble) * deltaTime, 360f);
                emitTimer -= deltaTime;
                if (emitTimer <= 0f)
                {
                    emitTimer = EmitInterval;
                    DanmakuShot stream = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, origin, emitAngle, EmitSpeed).Hurting(5);
                    danmaku.Ring(in stream, danmaku.Scaled(EmitCount));
                }

                garbageTimer -= deltaTime;
                if (garbageTimer <= 0f)
                {
                    garbageTimer = GarbageInterval;
                    bool even = pulses % 2 == 0;
                    DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.White, origin, pulses * 13f, GarbageSpeed)
                        .Curving(even ? GarbageCurve : -GarbageCurve)
                        .Hurting(5);
                    danmaku.Ring(in bubble, danmaku.Scaled(beaming ? BeamGarbageCount : GarbageCount));
                    pulses++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                callTimer -= deltaTime;
                if (callTimer <= 0f)
                {
                    callTimer = beaming ? BeamCallInterval : CallInterval;
                    float aim = danmaku.AngleTo(origin);
                    for (int i = 0; i < CallLength; i++)
                    {
                        DanmakuShot call = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, origin, aim, CallSpeed + i * CallStep).Hurting(5);
                        danmaku.Fan(in call, CallLines, CallSpread);
                    }

                    field.Play(UiSound.KeyPress);
                }
            }

            private bool TickBeams(Playfield field, Vector2 origin, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                if (fanQueued > 0)
                {
                    staggerTimer -= deltaTime;
                    if (staggerTimer <= 0f)
                    {
                        FireFanSlot(field, origin);
                    }
                }
                else
                {
                    beamTimer -= deltaTime;
                    if (beamTimer <= 0f)
                    {
                        beamTimer = BeamInterval;
                        StartBeamWave(field, origin);
                    }
                }

                bool firing = false;
                for (int i = 0; i < beamCount; i++)
                {
                    lasers.Move(beams[i], origin);
                    firing |= lasers.IsFiring(beams[i]);
                }

                return firing;
            }

            private void StartBeamWave(Playfield field, Vector2 origin)
            {
                float aim = field.Danmaku.AngleTo(origin);
                field.Rings.Burst(origin, CoroutineAccent, 46f, 6f, BeamWarn);
                if (beamCount == 1)
                {
                    LaserShot shot = LaserShot.Of(DanmakuTint.Yellow, origin, aim, BeamWidth)
                        .Hurting(BeamDamage)
                        .Aimed(BeamLockLead)
                        .Timed(BeamWarn, BeamCharge, BeamSustain, BeamFade)
                        .Marked()
                        .From(owner);
                    beams[0] = field.Lasers.Charge(in shot);
                    field.Play(UiSound.Warning);
                    return;
                }

                fanAim = aim;
                fanQueued = beamCount;
                FireFanSlot(field, origin);
            }

            private void FireFanSlot(Playfield field, Vector2 origin)
            {
                int slot = beamCount - fanQueued;
                int order = fanWave % 2 == 0 ? slot : beamCount - 1 - slot;
                float angle = fanAim + (order - 1) * FanStep;
                bool last = slot == beamCount - 1;
                LaserShot shot = LaserShot.Of(last ? DanmakuTint.Orange : DanmakuTint.Yellow, origin, angle, BeamWidth)
                    .Hurting(BeamDamage)
                    .Fixed()
                    .Timed(TierBeamWarn, TierBeamCharge, BeamSustain, BeamFade)
                    .Marked()
                    .From(owner);
                beams[slot] = field.Lasers.Charge(in shot);
                field.Play(UiSound.KeyPress);
                fanQueued--;
                if (fanQueued == 0)
                {
                    fanWave++;
                    return;
                }

                staggerTimer = FanStagger;
            }
        }

        private sealed class MainThreadCard : IBossCard
        {
            private const float Duration = 15f;
            private const float RingInterval = 0.42f;
            private const int RingCount = 26;
            private const float RingSpeed = 64f;
            private const float GapTurn = 18f;
            private const float GapHalfWidth = 26f;
            private const float StreamInterval = 0.08f;
            private const float StreamSpeed = 88f;
            private const float BeamFirst = 1.6f;
            private const float BeamInterval = 4f;
            private const float BeamWidth = 12f;
            private const float BeamWarn = 0.55f;
            private const float BeamCharge = 0.65f;
            private const float BeamSustain = 1.6f;
            private const float BeamFade = 0.2f;
            private const int BeamDamage = 10;

            private readonly IHittable owner;
            private int beam = LaserField.InvalidHandle;
            private float ringTimer;
            private float streamTimer;
            private float beamTimer;
            private float soundTimer;
            private float gap;
            private int rings;

            public MainThreadCard(IHittable owner, float trigger)
            {
                this.owner = owner;
                Spec = new BossCardSpec(BossCardTexts.RiderThreadHeader, BossCardTexts.RiderThreadCleared, BossCardTexts.RiderThreadDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, ThreadAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                ringTimer = 0f;
                streamTimer = 0.3f;
                beamTimer = BeamFirst;
                soundTimer = 0f;
                gap = field.Danmaku.AngleTo(origin);
                rings = 0;
                beam = LaserField.InvalidHandle;
                field.Rings.Burst(origin, ThreadAccent, 12f, 90f, 0.4f);
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;
                gap = Mathf.Repeat(gap + GapTurn * deltaTime, 360f);
                bool beaming = TickOppositeBeam(field, origin, deltaTime);
                ringTimer -= deltaTime;
                if (ringTimer <= 0f)
                {
                    ringTimer = RingInterval;
                    int count = danmaku.Scaled(RingCount);
                    float offset = rings % 2 == 0 ? 0f : 180f / count;
                    DanmakuShot orb = DanmakuShot.Of(DanmakuStyle.Orb, rings % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.White, origin, gap + offset, RingSpeed).Hurting(5);
                    ProgramPatterns.RingWithGap(danmaku, in orb, count, gap, GapHalfWidth);
                    rings++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                streamTimer -= deltaTime;
                if (!beaming && streamTimer <= 0f)
                {
                    streamTimer = StreamInterval;
                    DanmakuShot stream = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, origin, gap + 180f, StreamSpeed).Hurting(5);
                    danmaku.Fire(in stream);
                }
            }

            private bool TickOppositeBeam(Playfield field, Vector2 origin, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                float opposite = gap + 180f;
                beamTimer -= deltaTime;
                if (beamTimer <= 0f)
                {
                    beamTimer = BeamInterval;
                    LaserShot shot = LaserShot.Of(DanmakuTint.Yellow, origin, opposite, BeamWidth)
                        .Hurting(BeamDamage)
                        .Fixed()
                        .Timed(BeamWarn, BeamCharge, BeamSustain, BeamFade)
                        .Marked()
                        .From(owner);
                    beam = lasers.Charge(in shot);
                    field.Rings.Burst(origin, ThreadAccent, 46f, 6f, BeamWarn);
                    field.Play(UiSound.Warning);
                }

                lasers.Move(beam, origin, opposite);
                return lasers.IsFiring(beam);
            }
        }
    }
}
