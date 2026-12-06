using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class MorphBossCards
    {
        private static readonly Color MorphAccent = new Color32(0xC8, 0x70, 0xFF, 0xFF);
        private static readonly Color CloneAccent = new Color32(0x60, 0xE8, 0xFF, 0xFF);

        public static IBossCard[] Create()
        {
            return new IBossCard[]
            {
                new ShapeShiftErrorCard(),
                new CloneInfiniteLoopCard()
            };
        }

        private sealed class ShapeShiftErrorCard : IBossCard
        {
            private const float PolygonInterval = 0.27f;
            private const float BubbleInterval = 1.35f;
            private const float AimInterval = 1.55f;
            private const float MorphPeriod = 3.2f;
            private const float SoundGap = 0.34f;
            private const float AnchorFraction = 0.34f;
            private const float MinTop = 108f;

            private float polygonTimer;
            private float bubbleTimer;
            private float aimTimer;
            private float soundTimer;
            private float rotation;
            private int step;
            private int lastSides;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.MorphShapeShiftHeader,
                BossCardTexts.MorphShapeShiftCleared,
                BossCardTexts.MorphShapeShiftDeclaration,
                0.70f,
                0.22f,
                14f,
                0.85f,
                false,
                MorphAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                polygonTimer = 0f;
                bubbleTimer = 0.55f;
                aimTimer = 1.1f;
                soundTimer = 0f;
                rotation = -90f;
                step = 0;
                lastSides = 3;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                int sides = 3 + Mathf.FloorToInt(elapsed / MorphPeriod) % 4;
                if (sides != lastSides)
                {
                    lastSides = sides;
                    field.Rings.Burst(origin, MorphAccent, 10f, 74f, 0.3f);
                    field.Play(UiSound.Notify);
                }

                soundTimer -= deltaTime;
                polygonTimer -= deltaTime;
                if (polygonTimer <= 0f)
                {
                    polygonTimer = PolygonInterval;
                    int count = danmaku.Scaled(18);
                    float angleStep = 360f / count;
                    DanmakuTint tint = step % 2 == 0 ? DanmakuTint.Purple : DanmakuTint.Pink;
                    float spinDir = sides % 2 == 0 ? 1f : -1f;
                    rotation = Mathf.Repeat(rotation + spinDir * 11f, 360f);
                    for (int i = 0; i < count; i++)
                    {
                        float local = i * angleStep;
                        float speed = 96f * BossCardMath.PolygonSpeedScale(local, sides);
                        DanmakuShot shot = DanmakuShot.Of(DanmakuStyle.Star, tint, origin, rotation + local, speed).Hurting(5);
                        danmaku.Fire(in shot);
                    }

                    step++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                bubbleTimer -= deltaTime;
                if (bubbleTimer <= 0f)
                {
                    bubbleTimer = BubbleInterval;
                    float curve = step % 2 == 0 ? 10f : -10f;
                    DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, origin, rotation * 0.5f, 56f)
                        .Accelerating(-14f, 36f)
                        .Curving(curve);
                    danmaku.Ring(in bubble, danmaku.Scaled(12));
                }

                aimTimer -= deltaTime;
                if (aimTimer <= 0f)
                {
                    aimTimer = AimInterval;
                    float aim = danmaku.AngleTo(origin);
                    DanmakuShot orb = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, origin, aim, 90f);
                    danmaku.Fan(in orb, danmaku.Scaled(5), 56f);
                }
            }
        }

        private sealed class CloneInfiniteLoopCard : IBossCard
        {
            private const float MirrorInterval = 0.22f;
            private const float CenterInterval = 0.28f;
            private const float RetargetInterval = 1.65f;
            private const float PulseInterval = 1.15f;
            private const float SoundGap = 0.34f;
            private const float AnchorFraction = 0.34f;
            private const float MinTop = 108f;
            private const float BeamInterval = 3.2f;
            private const float BeamFirst = 1.4f;
            private const float BeamWidth = 10f;
            private const float BeamWarn = 0.6f;
            private const float BeamCharge = 0.7f;
            private const float BeamSustain = 0.6f;
            private const float BeamLockLead = 0.3f;
            private const int CalmArms = 6;
            private const int BeamArms = 4;

            private int leftBeam = LaserField.InvalidHandle;
            private int rightBeam = LaserField.InvalidHandle;
            private float leftBeamTimer;
            private float rightBeamTimer;
            private float mirrorTimer;
            private float centerTimer;
            private float retargetTimer;
            private float pulseTimer;
            private float soundTimer;
            private float mirrorSpin;
            private float centerSpin;
            private int centerStep;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.MorphCloneLoopHeader,
                BossCardTexts.MorphCloneLoopCleared,
                BossCardTexts.MorphCloneLoopDeclaration,
                0.34f,
                0.22f,
                16f,
                0.85f,
                false,
                CloneAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                mirrorTimer = 0f;
                centerTimer = 0.14f;
                retargetTimer = 1.1f;
                pulseTimer = 0f;
                soundTimer = 0f;
                mirrorSpin = 0f;
                centerSpin = 90f;
                centerStep = 0;
                leftBeamTimer = BeamFirst;
                rightBeamTimer = BeamFirst + BeamInterval * 0.5f;
                leftBeam = LaserField.InvalidHandle;
                rightBeam = LaserField.InvalidHandle;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                float span = Mathf.Min(125f, area.width * 0.24f);
                float bob = Mathf.Sin(elapsed * 1.4f) * 18f;
                float mirrorY = Mathf.Clamp(origin.y + bob, area.yMin + 76f, area.center.y - 4f);
                Vector2 left = new Vector2(Mathf.Max(area.xMin + 28f, origin.x - span), mirrorY);
                Vector2 right = new Vector2(Mathf.Min(area.xMax - 28f, origin.x + span), mirrorY);

                pulseTimer -= deltaTime;
                if (pulseTimer <= 0f)
                {
                    pulseTimer = PulseInterval;
                    field.Rings.Burst(left, CloneAccent, 8f, 38f, 0.32f);
                    field.Rings.Burst(right, MorphAccent, 8f, 38f, 0.32f);
                }

                LaserField lasers = field.Lasers;
                leftBeamTimer -= deltaTime;
                if (leftBeamTimer <= 0f)
                {
                    leftBeamTimer = BeamInterval;
                    leftBeam = ChargeCloneBeam(field, left, DanmakuTint.Cyan, CloneAccent);
                }

                rightBeamTimer -= deltaTime;
                if (rightBeamTimer <= 0f)
                {
                    rightBeamTimer = BeamInterval;
                    rightBeam = ChargeCloneBeam(field, right, DanmakuTint.Pink, MorphAccent);
                }

                lasers.Move(leftBeam, left);
                lasers.Move(rightBeam, right);
                bool beaming = lasers.IsFiring(leftBeam) || lasers.IsFiring(rightBeam);

                soundTimer -= deltaTime;
                mirrorTimer -= deltaTime;
                if (mirrorTimer <= 0f)
                {
                    mirrorTimer = MirrorInterval;
                    mirrorSpin = Mathf.Repeat(mirrorSpin + 15f, 360f);
                    int arms = danmaku.Scaled(beaming ? BeamArms : CalmArms);
                    DanmakuShot leftShot = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Cyan, left, mirrorSpin, 72f)
                        .Curving(10f)
                        .Hurting(5);
                    DanmakuShot rightShot = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Pink, right, 180f - mirrorSpin, 72f)
                        .Curving(-10f)
                        .Hurting(5);
                    danmaku.Ring(in leftShot, arms);
                    danmaku.Ring(in rightShot, arms);
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                centerTimer -= deltaTime;
                if (centerTimer <= 0f)
                {
                    centerTimer = CenterInterval;
                    centerSpin = Mathf.Repeat(centerSpin - 19f, 360f);
                    DanmakuTint tint = centerStep % 2 == 0 ? DanmakuTint.White : DanmakuTint.Purple;
                    DanmakuShot pellet = DanmakuShot.Of(DanmakuStyle.Pellet, tint, origin, centerSpin, 60f).Hurting(5);
                    danmaku.Ring(in pellet, danmaku.Scaled(5));
                    centerStep++;
                }

                retargetTimer -= deltaTime;
                if (retargetTimer <= 0f)
                {
                    retargetTimer = RetargetInterval;
                    DanmakuShot burst = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Purple, origin, centerSpin, 88f)
                        .Accelerating(-62f, 12f)
                        .Retargeting(1.25f, 68f);
                    danmaku.Ring(in burst, danmaku.Scaled(12));
                    field.Play(UiSound.Notify);
                }
            }

            private static int ChargeCloneBeam(Playfield field, Vector2 clone, DanmakuTint tint, Color accent)
            {
                LaserShot shot = LaserShot.Of(tint, clone, 90f, BeamWidth)
                    .Aimed(BeamLockLead)
                    .Timed(BeamWarn, BeamCharge, BeamSustain, LaserShot.DefaultFade);
                field.Rings.Burst(clone, accent, 46f, 6f, BeamWarn);
                field.Play(UiSound.Warning);
                return field.Lasers.Charge(in shot);
            }
        }
    }
}
