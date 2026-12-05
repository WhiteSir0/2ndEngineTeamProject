using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class BearBossCards
    {
        private static readonly Color CrimsonAccent = new Color32(0xFF, 0x4C, 0x38, 0xFF);
        private static readonly Color HoneyAccent = new Color32(0xFF, 0xC8, 0x30, 0xFF);
        private static readonly Color AmberAccent = new Color32(0xFF, 0x80, 0x20, 0xFF);

        public static IBossCard[] Create()
        {
            return new IBossCard[]
            {
                new BeamRegistryCorruptCard(),
                new HoneyMemoryLeakCard(),
                new OverheatKernelPanicCard()
            };
        }

        private sealed class BeamRegistryCorruptCard : IBossCard
        {
            private const float SpokeInterval = 0.14f;
            private const float ShardInterval = 0.25f;
            private const float LanceInterval = 2f;
            private const float SweepCycle = 4.08f;
            private const float PauseSeconds = 0.28f;
            private const float SoundGap = 0.34f;
            private const float AnchorFraction = 0.34f;
            private const float MinTop = 112f;
            private const int ForkBeams = 3;
            private const float ForkSpread = 32f;
            private const float ForkWidth = 10f;
            private const float ForkWarn = 0.55f;
            private const float ForkCharge = 0.65f;
            private const float ForkSustain = 0.6f;
            private const float ForkLockLead = 0.3f;
            private const int CalmArms = 6;
            private const int ForkArms = 4;

            private readonly int[] fork = { LaserField.InvalidHandle, LaserField.InvalidHandle, LaserField.InvalidHandle };
            private float spokeTimer;
            private float shardTimer;
            private float lanceTimer;
            private float soundTimer;
            private float spokeAngle;
            private float shardAngle;
            private int spokeStep;
            private int lastPhase;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.BearRegistryHeader,
                BossCardTexts.BearRegistryCleared,
                BossCardTexts.BearRegistryDeclaration,
                0.75f,
                0.18f,
                16f,
                0.90f,
                false,
                CrimsonAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                spokeTimer = 0f;
                shardTimer = 0.12f;
                lanceTimer = 1.4f;
                soundTimer = 0f;
                spokeAngle = 0f;
                shardAngle = 30f;
                spokeStep = 0;
                lastPhase = -1;
                for (int i = 0; i < ForkBeams; i++)
                {
                    fork[i] = LaserField.InvalidHandle;
                }
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;

                int phase = Mathf.FloorToInt(elapsed / SweepCycle);
                float inPhase = elapsed - phase * SweepCycle;
                float dir = phase % 2 == 0 ? 1f : -1f;
                if (phase != lastPhase)
                {
                    lastPhase = phase;
                    field.Rings.Burst(origin, CrimsonAccent, 10f, 68f, 0.26f);
                    field.Play(UiSound.Warning);
                    ChargeFork(field, origin);
                }

                bool forking = FollowFork(field.Lasers, origin);
                spokeTimer -= deltaTime;
                if (spokeTimer <= 0f && inPhase >= PauseSeconds)
                {
                    spokeTimer = SpokeInterval;
                    spokeAngle = Mathf.Repeat(spokeAngle + dir * 4.4f, 360f);
                    DanmakuTint tint = spokeStep % 2 == 0 ? DanmakuTint.Red : DanmakuTint.Orange;
                    DanmakuShot spoke = DanmakuShot.Of(DanmakuStyle.Arrow, tint, origin, spokeAngle, 108f);
                    danmaku.Ring(in spoke, danmaku.Scaled(forking ? ForkArms : CalmArms));
                    spokeStep++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                shardTimer -= deltaTime;
                if (shardTimer <= 0f)
                {
                    shardTimer = ShardInterval;
                    shardAngle = Mathf.Repeat(shardAngle - dir * 13f, 360f);
                    DanmakuShot shard = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, origin, shardAngle, 64f)
                        .Curving(-dir * 10f)
                        .Hurting(5);
                    danmaku.Ring(in shard, danmaku.Scaled(10));
                }

                lanceTimer -= deltaTime;
                if (lanceTimer <= 0f)
                {
                    lanceTimer = LanceInterval;
                    float aim = danmaku.AngleTo(origin);
                    DanmakuShot lance = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, origin, aim, 116f);
                    danmaku.Fan(in lance, danmaku.Scaled(5), 38f);
                    field.Play(UiSound.Notify);
                }
            }

            private void ChargeFork(Playfield field, Vector2 origin)
            {
                float aim = field.Danmaku.AngleTo(origin);
                LaserShot center = LaserShot.Of(DanmakuTint.Red, origin, aim, ForkWidth)
                    .Aimed(ForkLockLead)
                    .Timed(ForkWarn, ForkCharge, ForkSustain, LaserShot.DefaultFade);
                LaserShot side = center.Fixed().Colored(DanmakuTint.Orange);
                fork[0] = field.Lasers.Charge(in center);
                fork[1] = field.Lasers.Charge(side.Toward(aim - ForkSpread));
                fork[2] = field.Lasers.Charge(side.Toward(aim + ForkSpread));
            }

            private bool FollowFork(LaserField lasers, Vector2 origin)
            {
                bool firing = false;
                for (int i = 0; i < ForkBeams; i++)
                {
                    lasers.Move(fork[i], origin);
                    firing |= lasers.IsFiring(fork[i]);
                }

                return firing;
            }
        }

        private sealed class HoneyMemoryLeakCard : IBossCard
        {
            private const float DripInterval = 0.34f;
            private const float SpiralInterval = 0.31f;
            private const float SpillInterval = 1.8f;
            private const float SafeHalfWidth = 35f;
            private const float SoundGap = 0.36f;
            private const float AnchorFraction = 0.35f;
            private const float MinTop = 112f;

            private float dripTimer;
            private float spiralTimer;
            private float spillTimer;
            private float soundTimer;
            private float spiralAngle;
            private int dripBeat;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.BearHoneyLeakHeader,
                BossCardTexts.BearHoneyLeakCleared,
                BossCardTexts.BearHoneyLeakDeclaration,
                0.46f,
                0.18f,
                17f,
                0.90f,
                false,
                HoneyAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                dripTimer = 0f;
                spiralTimer = 0.1f;
                spillTimer = 1.2f;
                soundTimer = 0f;
                spiralAngle = 0f;
                dripBeat = 0;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;

                dripTimer -= deltaTime;
                if (dripTimer <= 0f)
                {
                    dripTimer = DripInterval;
                    Rect area = field.World.Area;
                    int columns = danmaku.Scaled(12);
                    float stepX = area.width / columns;
                    float offset = (dripBeat % 2 == 0 ? 0.3f : 0.7f) * stepX;
                    float safeX = area.center.x + Mathf.Sin(elapsed * 0.72f) * (area.width * 0.34f);
                    bool bigDrop = dripBeat % 3 == 0;
                    DanmakuStyle style = bigDrop ? DanmakuStyle.Bubble : DanmakuStyle.Orb;
                    DanmakuTint tint = dripBeat % 2 == 0 ? DanmakuTint.Yellow : DanmakuTint.Orange;
                    for (int i = 0; i < columns; i++)
                    {
                        float x = area.xMin + offset + i * stepX;
                        if (BossCardMath.InSafeLane(x, safeX, SafeHalfWidth))
                        {
                            continue;
                        }

                        float slant = 90f + Mathf.Sin(i * 0.9f + elapsed) * 6f;
                        DanmakuShot drop = DanmakuShot.Of(style, tint, new Vector2(x, area.yMin + 4f), slant, 28f)
                            .Accelerating(38f, 110f)
                            .Hurting(5);
                        danmaku.Fire(in drop);
                    }

                    dripBeat++;
                }

                spiralTimer -= deltaTime;
                if (spiralTimer <= 0f)
                {
                    spiralTimer = SpiralInterval;
                    spiralAngle = Mathf.Repeat(spiralAngle + 14f, 360f);
                    int arms = danmaku.Scaled(6);
                    DanmakuShot cw = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, origin, spiralAngle, 86f)
                        .Accelerating(-24f, 56f)
                        .Hurting(5);
                    DanmakuShot ccw = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, origin, -spiralAngle, 78f)
                        .Accelerating(-22f, 52f)
                        .Hurting(5);
                    danmaku.Ring(in cw, arms);
                    danmaku.Ring(in ccw, arms);
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                spillTimer -= deltaTime;
                if (spillTimer <= 0f)
                {
                    spillTimer = SpillInterval;
                    DanmakuShot spill = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, origin, spiralAngle * 0.5f, 76f)
                        .Accelerating(-50f, 14f)
                        .Retargeting(1.25f, 78f);
                    danmaku.Ring(in spill, danmaku.Scaled(14));
                    field.Play(UiSound.Notify);
                }
            }
        }

        private sealed class OverheatKernelPanicCard : IBossCard
        {
            private const float LatticeInterval = 0.17f;
            private const float SpearInterval = 1.35f;
            private const float VentInterval = 2.4f;
            private const float SoundGap = 0.34f;
            private const float AnchorFraction = 0.34f;
            private const float MinTop = 112f;
            private const float VentBeamWidth = 14f;
            private const float VentBeamWarn = 0.65f;
            private const float VentBeamCharge = 0.6f;
            private const float VentBeamSustain = 0.5f;
            private const float VentBeamOffset = 120f;
            private const float VentBeamEdge = 16f;

            private float latticeTimer;
            private float spearTimer;
            private float ventTimer;
            private float soundTimer;
            private float latticeAngle;
            private int latticeStep;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.BearKernelPanicHeader,
                BossCardTexts.BearKernelPanicCleared,
                BossCardTexts.BearKernelPanicDeclaration,
                0.20f,
                0.14f,
                17f,
                0.90f,
                false,
                AmberAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                latticeTimer = 0f;
                spearTimer = 0.75f;
                ventTimer = 1.6f;
                soundTimer = 0f;
                latticeAngle = 0f;
                latticeStep = 0;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;

                latticeTimer -= deltaTime;
                if (latticeTimer <= 0f)
                {
                    latticeTimer = LatticeInterval;
                    bool even = latticeStep % 2 == 0;
                    latticeAngle = Mathf.Repeat(latticeAngle + 7.5f, 360f);
                    DanmakuShot needle = DanmakuShot.Of(DanmakuStyle.Rice, even ? DanmakuTint.Red : DanmakuTint.Orange, origin, even ? latticeAngle : latticeAngle + 15f, 82f)
                        .Curving(even ? 10f : -10f)
                        .Hurting(5);
                    danmaku.Ring(in needle, danmaku.Scaled(12));
                    latticeStep++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                spearTimer -= deltaTime;
                if (spearTimer <= 0f)
                {
                    spearTimer = SpearInterval;
                    float aim = danmaku.AngleTo(origin);
                    int fanCount = danmaku.Scaled(7);
                    DanmakuShot front = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, origin, aim, 114f);
                    DanmakuShot mid = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Yellow, origin, aim, 92f);
                    DanmakuShot back = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, origin, aim, 70f);
                    danmaku.Fan(in front, fanCount, 58f);
                    danmaku.Fan(in mid, fanCount, 58f);
                    danmaku.Fan(in back, fanCount, 58f);
                    field.Play(UiSound.Warning);
                }

                ventTimer -= deltaTime;
                if (ventTimer <= 0f)
                {
                    ventTimer = VentInterval;
                    DanmakuShot vent = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, origin, latticeAngle, 52f).Hurting(5);
                    danmaku.Ring(in vent, danmaku.Scaled(10));
                    FireVentBeams(field);
                }
            }

            private void FireVentBeams(Playfield field)
            {
                Rect area = field.World.Area;
                float playerX = field.Player.Body.Center.x;
                float side = latticeStep % 2 == 0 ? 1f : -1f;
                float far = playerX + side * VentBeamOffset;
                if (far < area.xMin + VentBeamEdge || far > area.xMax - VentBeamEdge)
                {
                    far = playerX - side * VentBeamOffset;
                }

                LaserShot vent = LaserShot.Of(DanmakuTint.Orange, new Vector2(playerX, area.yMax), 270f, VentBeamWidth)
                    .Fixed()
                    .Timed(VentBeamWarn, VentBeamCharge, VentBeamSustain, LaserShot.DefaultFade);
                field.Lasers.Charge(in vent);
                field.Lasers.Charge(vent.At(new Vector2(far, area.yMax)));
                field.Rings.Burst(new Vector2(playerX, area.yMax - 8f), AmberAccent, 40f, 6f, VentBeamWarn);
            }
        }
    }
}
