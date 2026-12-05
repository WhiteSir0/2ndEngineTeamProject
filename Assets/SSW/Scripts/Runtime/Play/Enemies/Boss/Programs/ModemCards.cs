using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class ModemCards
    {
        private const float DebutTrigger = 0.5f;
        private const float ReturnTrigger = 0.62f;
        private const float SecondTrigger = 0.28f;
        private const float HealthChunk = 0.24f;
        private const float WindupSeconds = 0.85f;
        private const float SoundGap = 0.34f;
        private static readonly Color RunawayAccent = new Color32(0x40, 0xFF, 0x80, 0xFF);
        private static readonly Color OverloadAccent = new Color32(0x50, 0x90, 0xFF, 0xFF);

        public static IBossCard[] Create(IHittable owner, int tier)
        {
            if (tier == 0)
            {
                return new IBossCard[] { new HandshakeRunawayCard(owner, DebutTrigger, tier) };
            }

            return new IBossCard[] { new HandshakeRunawayCard(owner, ReturnTrigger, tier), new LineOverloadCard(owner, SecondTrigger) };
        }

        private sealed class HandshakeRunawayCard : IBossCard
        {
            private const float Duration = 15f;
            private const float CarrierInterval = 0.06f;
            private const int CarrierStreams = 2;
            private const float CarrierTurn = 70f;
            private const float CarrierWobble = 40f;
            private const float CarrierWobbleRate = 0.9f;
            private const float CarrierSpeed = 95f;
            private const float NoiseInterval = 0.85f;
            private const int NoiseCount = 14;
            private const int BeamNoiseCount = 9;
            private const float NoiseSpeed = 46f;
            private const float NoiseCurve = 14f;
            private const float PacketInterval = 1.5f;
            private const float BeamPacketInterval = 2.1f;
            private const int PacketLines = 3;
            private const float PacketSpread = 30f;
            private const int PacketLength = 5;
            private const float PacketSpeed = 70f;
            private const float PacketStep = 10f;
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
            private float carrierTimer;
            private float noiseTimer;
            private float packetTimer;
            private float beamTimer;
            private float staggerTimer;
            private float soundTimer;
            private float carrier;
            private float fanAim;
            private int pulses;
            private int fanWave;
            private int fanQueued;

            public HandshakeRunawayCard(IHittable owner, float trigger, int tier)
            {
                this.owner = owner;
                beamCount = tier > 0 ? MaxBeams : 1;
                Spec = new BossCardSpec(BossCardTexts.ModemRunawayHeader, BossCardTexts.ModemRunawayCleared, BossCardTexts.ModemRunawayDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, RunawayAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                carrierTimer = 0f;
                noiseTimer = 0.4f;
                packetTimer = 1f;
                beamTimer = BeamFirst;
                staggerTimer = 0f;
                soundTimer = 0f;
                carrier = field.Danmaku.AngleTo(origin) + 90f;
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
                carrier = Mathf.Repeat(carrier + (CarrierTurn + Mathf.Sin(elapsed * CarrierWobbleRate) * CarrierWobble) * deltaTime, 360f);
                carrierTimer -= deltaTime;
                if (carrierTimer <= 0f)
                {
                    carrierTimer = CarrierInterval;
                    DanmakuShot stream = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Green, origin, carrier, CarrierSpeed).Hurting(5);
                    danmaku.Ring(in stream, danmaku.Scaled(CarrierStreams));
                }

                noiseTimer -= deltaTime;
                if (noiseTimer <= 0f)
                {
                    noiseTimer = NoiseInterval;
                    bool even = pulses % 2 == 0;
                    DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, origin, pulses * 13f, NoiseSpeed)
                        .Curving(even ? NoiseCurve : -NoiseCurve)
                        .Hurting(5);
                    danmaku.Ring(in bubble, danmaku.Scaled(beaming ? BeamNoiseCount : NoiseCount));
                    pulses++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                packetTimer -= deltaTime;
                if (packetTimer <= 0f)
                {
                    packetTimer = beaming ? BeamPacketInterval : PacketInterval;
                    float aim = danmaku.AngleTo(origin);
                    for (int i = 0; i < PacketLength; i++)
                    {
                        DanmakuShot packet = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, origin, aim, PacketSpeed + i * PacketStep).Hurting(5);
                        danmaku.Fan(in packet, PacketLines, PacketSpread);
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
                field.Rings.Burst(origin, RunawayAccent, 46f, 6f, BeamWarn);
                if (beamCount == 1)
                {
                    LaserShot shot = LaserShot.Of(DanmakuTint.Green, origin, aim, BeamWidth)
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
                LaserShot shot = LaserShot.Of(last ? DanmakuTint.Yellow : DanmakuTint.Green, origin, angle, BeamWidth)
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

        private sealed class LineOverloadCard : IBossCard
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

            public LineOverloadCard(IHittable owner, float trigger)
            {
                this.owner = owner;
                Spec = new BossCardSpec(BossCardTexts.ModemOverloadHeader, BossCardTexts.ModemOverloadCleared, BossCardTexts.ModemOverloadDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, OverloadAccent);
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
                field.Rings.Burst(origin, OverloadAccent, 12f, 90f, 0.4f);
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
                    DanmakuShot orb = DanmakuShot.Of(DanmakuStyle.Orb, rings % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.Cyan, origin, gap + offset, RingSpeed).Hurting(5);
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
                    field.Rings.Burst(origin, OverloadAccent, 46f, 6f, BeamWarn);
                    field.Play(UiSound.Warning);
                }

                lasers.Move(beam, origin, opposite);
                return lasers.IsFiring(beam);
            }
        }
    }
}
