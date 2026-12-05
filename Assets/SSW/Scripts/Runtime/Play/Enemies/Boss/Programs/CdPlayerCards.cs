using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class CdPlayerCards
    {
        private const float DebutTrigger = 0.5f;
        private const float ReturnTrigger = 0.62f;
        private const float SecondTrigger = 0.28f;
        private const float HealthChunk = 0.24f;
        private const float WindupSeconds = 0.85f;
        private const float SoundGap = 0.34f;
        private static readonly Color RepeatAccent = new Color32(0xFF, 0x60, 0xC0, 0xFF);
        private static readonly Color UnderrunAccent = new Color32(0xFF, 0xE0, 0x40, 0xFF);

        public static IBossCard[] Create(IHittable owner, Vector2 discOffset, int tier)
        {
            if (tier == 0)
            {
                return new IBossCard[] { new InfiniteRepeatCard(owner, discOffset, DebutTrigger, tier) };
            }

            return new IBossCard[] { new InfiniteRepeatCard(owner, discOffset, ReturnTrigger, tier), new BufferUnderrunCard(owner, discOffset, SecondTrigger) };
        }

        private sealed class InfiniteRepeatCard : IBossCard
        {
            private const float Duration = 15f;
            private const float SpiralInterval = 0.11f;
            private const int SpiralArms = 5;
            private const int BeamSpiralArms = 3;
            private const float SpiralStep = 8f;
            private const float SpiralSpeed = 70f;
            private const float RepeatSeconds = 2f;
            private const float BubbleInterval = 1f;
            private const float BeamBubbleInterval = 1.45f;
            private const int BubbleCount = 14;
            private const float BubbleSpeed = 50f;
            private const float BubbleBrake = -10f;
            private const float BubbleFloor = 36f;
            private const int RewindCount = 7;
            private const float RewindSpeed = 105f;
            private const float RewindSpread = 50f;
            private const int MaxBeams = 3;
            private const int BaseBeams = 2;
            private const float BeamWidth = 10f;
            private const float TierBeamWidth = 12f;
            private const float BeamReach = 250f;
            private const float BeamSpin = 26f;
            private const float TierBeamSpin = 30f;
            private const float BeamWarn = 0.5f;
            private const float BeamCharge = 0.65f;
            private const float BeamSustain = 1.9f;
            private const float BeamFade = 0.2f;
            private const int BeamDamage = 10;

            private readonly IHittable owner;
            private readonly Vector2 discOffset;
            private readonly int beamCount;
            private readonly float beamWidth;
            private readonly float beamSpin;
            private readonly int[] beams = { LaserField.InvalidHandle, LaserField.InvalidHandle, LaserField.InvalidHandle };
            private float spiralTimer;
            private float bubbleTimer;
            private float soundTimer;
            private float angle;
            private int section;

            public InfiniteRepeatCard(IHittable owner, Vector2 discOffset, float trigger, int tier)
            {
                this.owner = owner;
                this.discOffset = discOffset;
                beamCount = tier > 0 ? MaxBeams : BaseBeams;
                beamWidth = tier > 0 ? TierBeamWidth : BeamWidth;
                beamSpin = tier > 0 ? TierBeamSpin : BeamSpin;
                Spec = new BossCardSpec(BossCardTexts.CdRepeatHeader, BossCardTexts.CdRepeatCleared, BossCardTexts.CdRepeatDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, RepeatAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                spiralTimer = 0f;
                bubbleTimer = 0.5f;
                soundTimer = 0f;
                angle = 90f;
                section = 0;
                for (int i = 0; i < MaxBeams; i++)
                {
                    beams[i] = LaserField.InvalidHandle;
                }
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Vector2 disc = origin + discOffset;
                soundTimer -= deltaTime;
                int current = Mathf.FloorToInt(elapsed / RepeatSeconds);
                if (current != section)
                {
                    section = current;
                    DanmakuShot rewind = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Yellow, origin, danmaku.AngleTo(origin), RewindSpeed);
                    danmaku.Fan(in rewind, danmaku.Scaled(RewindCount), RewindSpread);
                    field.Rings.Burst(origin, RepeatAccent, 90f, 14f, 0.35f);
                    field.Play(UiSound.Notify);
                    if (section % 2 == 1)
                    {
                        LaunchPickup(field, disc, section % 4 == 1 ? 1f : -1f);
                    }
                }

                bool beaming = FollowBeams(field.Lasers, disc);
                spiralTimer -= deltaTime;
                if (spiralTimer <= 0f)
                {
                    spiralTimer = SpiralInterval;
                    bool forward = section % 2 == 0;
                    angle = Mathf.Repeat(angle + (forward ? SpiralStep : -SpiralStep), 360f);
                    DanmakuShot arm = DanmakuShot.Of(DanmakuStyle.Note, forward ? DanmakuTint.Pink : DanmakuTint.White, origin, angle, SpiralSpeed).Hurting(5);
                    danmaku.Ring(in arm, danmaku.Scaled(beaming ? BeamSpiralArms : SpiralArms));
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                bubbleTimer -= deltaTime;
                if (bubbleTimer <= 0f)
                {
                    bubbleTimer = beaming ? BeamBubbleInterval : BubbleInterval;
                    DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, origin, angle * 0.5f, BubbleSpeed)
                        .Accelerating(BubbleBrake, BubbleFloor)
                        .Hurting(5);
                    danmaku.Ring(in bubble, danmaku.Scaled(BubbleCount));
                }
            }

            private void LaunchPickup(Playfield field, Vector2 disc, float turn)
            {
                float step = 360f / beamCount;
                float start = field.Danmaku.AngleTo(disc) + step * 0.5f;
                for (int i = 0; i < beamCount; i++)
                {
                    float beamAngle = start + i * step;
                    LaserShot shot = LaserShot.Of(DanmakuTint.Pink, disc, beamAngle, beamWidth)
                        .Reaching(BeamReach)
                        .Hurting(BeamDamage)
                        .Spinning(turn * beamSpin)
                        .Timed(BeamWarn, BeamCharge, BeamSustain, BeamFade)
                        .Marked()
                        .From(owner);
                    beams[i] = field.Lasers.Charge(in shot);
                    ProgramPatterns.HintSweep(field, disc, beamAngle, turn, RepeatAccent);
                }

                field.Rings.Burst(disc, RepeatAccent, 48f, 6f, BeamWarn);
                field.Play(UiSound.Warning);
            }

            private bool FollowBeams(LaserField lasers, Vector2 disc)
            {
                bool firing = false;
                for (int i = 0; i < beamCount; i++)
                {
                    lasers.Move(beams[i], disc);
                    firing |= lasers.IsFiring(beams[i]);
                }

                return firing;
            }
        }

        private sealed class BufferUnderrunCard : IBossCard
        {
            private const float Duration = 15f;
            private const float RingInterval = 0.5f;
            private const int RingCount = 18;
            private const int BeamRingCount = 12;
            private const float RingSpeed = 95f;
            private const float Brake = -150f;
            private const float RetargetAt = 1.3f;
            private const float RetargetSpeed = 72f;
            private const float SpiralInterval = 0.14f;
            private const int SpiralArms = 2;
            private const float SpiralStep = 17f;
            private const float SpiralSpeed = 55f;
            private const float BeamFirst = 1.6f;
            private const float BeamInterval = 4f;
            private const float OuterOffset = 68f;
            private const float InnerOffset = 24f;
            private const float BeamWidth = 10f;
            private const float BeamWarn = 0.55f;
            private const float BeamCharge = 0.65f;
            private const float BeamSustain = 1.2f;
            private const float BeamFade = 0.2f;
            private const int BeamDamage = 10;

            private readonly IHittable owner;
            private readonly Vector2 discOffset;
            private int leftBeam = LaserField.InvalidHandle;
            private int rightBeam = LaserField.InvalidHandle;
            private float ringTimer;
            private float spiralTimer;
            private float beamTimer;
            private float soundTimer;
            private float spiral;
            private int rings;

            public BufferUnderrunCard(IHittable owner, Vector2 discOffset, float trigger)
            {
                this.owner = owner;
                this.discOffset = discOffset;
                Spec = new BossCardSpec(BossCardTexts.CdUnderrunHeader, BossCardTexts.CdUnderrunCleared, BossCardTexts.CdUnderrunDeclaration, trigger, HealthChunk, Duration, WindupSeconds, false, UnderrunAccent);
            }

            public BossCardSpec Spec { get; }

            public Vector2 Anchor(Rect area)
            {
                return ProgramPatterns.CardAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                ringTimer = 0f;
                spiralTimer = 0.2f;
                beamTimer = BeamFirst;
                soundTimer = 0f;
                spiral = 0f;
                rings = 0;
                leftBeam = LaserField.InvalidHandle;
                rightBeam = LaserField.InvalidHandle;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Vector2 disc = origin + discOffset;
                soundTimer -= deltaTime;
                bool beaming = TickGate(field, disc, deltaTime);
                ringTimer -= deltaTime;
                if (ringTimer <= 0f)
                {
                    ringTimer = RingInterval;
                    int count = danmaku.Scaled(beaming ? BeamRingCount : RingCount);
                    float offset = rings % 2 == 0 ? 0f : 180f / count;
                    DanmakuShot stall = DanmakuShot.Of(DanmakuStyle.Pellet, rings % 2 == 0 ? DanmakuTint.White : DanmakuTint.Cyan, origin, offset, RingSpeed)
                        .Accelerating(Brake, 0f)
                        .Retargeting(RetargetAt, RetargetSpeed)
                        .Hurting(5);
                    danmaku.Ring(in stall, count);
                    rings++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                spiralTimer -= deltaTime;
                if (spiralTimer <= 0f)
                {
                    spiralTimer = SpiralInterval;
                    spiral = Mathf.Repeat(spiral - SpiralStep, 360f);
                    DanmakuShot note = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Purple, origin, spiral, SpiralSpeed).Hurting(5);
                    danmaku.Ring(in note, SpiralArms);
                }
            }

            private bool TickGate(Playfield field, Vector2 disc, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                beamTimer -= deltaTime;
                if (beamTimer <= 0f)
                {
                    beamTimer = BeamInterval;
                    float aim = field.Danmaku.AngleTo(disc);
                    LaserShot template = LaserShot.Of(DanmakuTint.Yellow, disc, aim, BeamWidth)
                        .Hurting(BeamDamage)
                        .Timed(BeamWarn, BeamCharge, BeamSustain, BeamFade)
                        .Marked()
                        .From(owner);
                    leftBeam = lasers.Charge(template.Toward(aim - OuterOffset).Sweeping(aim - InnerOffset));
                    rightBeam = lasers.Charge(template.Toward(aim + OuterOffset).Sweeping(aim + InnerOffset));
                    field.Rings.Burst(disc, UnderrunAccent, 46f, 6f, BeamWarn);
                    field.Play(UiSound.Warning);
                }

                lasers.Move(leftBeam, disc);
                lasers.Move(rightBeam, disc);
                return lasers.IsFiring(leftBeam) || lasers.IsFiring(rightBeam);
            }
        }
    }
}
