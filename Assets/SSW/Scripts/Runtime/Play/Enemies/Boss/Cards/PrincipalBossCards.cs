using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class PrincipalBossCards
    {
        private const float PrincipalTopCenterY = 88f;
        private static readonly Color LectureAccent = new Color32(0x4C, 0xA8, 0xFF, 0xFF);
        private static readonly Color RuleAccent = new Color32(0xFF, 0x48, 0x48, 0xFF);
        private static readonly Color AssemblyAccent = new Color32(0xFF, 0xD8, 0x48, 0xFF);
        private static readonly Color ShutdownAccent = new Color32(0x55, 0xFF, 0xFF, 0xFF);
        private static readonly Color MorphGlow = new Color32(0xC8, 0x70, 0xFF, 0xFF);
        private static readonly Color SingerGlow = new Color32(0xFF, 0x6E, 0xC8, 0xFF);

        public static IBossCard[] Create()
        {
            return new IBossCard[]
            {
                new EndlessLectureCard(),
                new RuleRevisionCard(),
                new AllSchoolAssemblyCard(),
                new ForcedShutdownCard()
            };
        }

        private static Vector2 PrincipalAnchor(Rect area)
        {
            return new Vector2(area.center.x, area.yMin + PrincipalTopCenterY);
        }

        private sealed class EndlessLectureCard : IBossCard
        {
            private const float HelixInterval = 0.17f;
            private const float BigInterval = 0.85f;
            private const float AimInterval = 1.75f;
            private const float EmitterOffsetX = 52f;
            private const float SoundGap = 0.34f;
            private const float PointerInterval = 2.4f;
            private const float PointerFirst = 1.6f;
            private const float PointerWidth = 6f;
            private const float PointerWarn = 0.55f;
            private const float PointerCharge = 0.6f;
            private const float PointerSustain = 0.55f;
            private const float PointerLockLead = 0.28f;
            private const int CalmArms = 5;
            private const int PointerArms = 4;

            private int pointer = LaserField.InvalidHandle;
            private int pointerSide;
            private float pointerTimer;
            private float helixTimer;
            private float bigTimer;
            private float aimTimer;
            private float soundTimer;
            private float helixSpin;
            private int bigStep;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.PrincipalLectureHeader,
                BossCardTexts.PrincipalLectureCleared,
                BossCardTexts.PrincipalLectureDeclaration,
                0.75f,
                0.17f,
                16f,
                0.95f,
                false,
                LectureAccent);

            public Vector2 Anchor(Rect area)
            {
                return PrincipalAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                helixTimer = 0f;
                bigTimer = 0.4f;
                aimTimer = 1.2f;
                soundTimer = 0f;
                helixSpin = 90f;
                bigStep = 0;
                pointerTimer = PointerFirst;
                pointerSide = 0;
                pointer = LaserField.InvalidHandle;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;
                bool pointing = TickPointer(field, origin, deltaTime);

                helixTimer -= deltaTime;
                if (helixTimer <= 0f)
                {
                    helixTimer = HelixInterval;
                    helixSpin = Mathf.Repeat(helixSpin + 14f, 360f);
                    Vector2 left = new Vector2(origin.x - EmitterOffsetX, origin.y - 6f);
                    Vector2 right = new Vector2(origin.x + EmitterOffsetX, origin.y - 6f);
                    int arms = danmaku.Scaled(pointing ? PointerArms : CalmArms);
                    DanmakuShot leftShot = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Blue, left, helixSpin, 84f).Curving(12f);
                    DanmakuShot rightShot = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, right, 180f - helixSpin, 84f).Curving(-12f);
                    danmaku.Ring(in leftShot, arms);
                    danmaku.Ring(in rightShot, arms);
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                bigTimer -= deltaTime;
                if (bigTimer <= 0f)
                {
                    bigTimer = BigInterval;
                    DanmakuTint tint = bigStep % 2 == 0 ? DanmakuTint.Yellow : DanmakuTint.White;
                    int count = danmaku.Scaled(14);
                    float offset = bigStep % 2 == 0 ? 0f : 180f / count;
                    DanmakuShot orb = DanmakuShot.Of(DanmakuStyle.Big, tint, origin, offset, 56f).Hurting(7);
                    danmaku.Ring(in orb, count);
                    bigStep++;
                }

                aimTimer -= deltaTime;
                if (aimTimer <= 0f)
                {
                    aimTimer = AimInterval;
                    float aim = danmaku.AngleTo(origin);
                    DanmakuShot burst = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, origin, aim, 112f);
                    danmaku.Fan(in burst, danmaku.Scaled(7), 42f);
                    field.Play(UiSound.Notify);
                }
            }

            private bool TickPointer(Playfield field, Vector2 origin, float deltaTime)
            {
                pointerTimer -= deltaTime;
                if (pointerTimer <= 0f)
                {
                    pointerTimer = PointerInterval;
                    pointerSide = 1 - pointerSide;
                    Vector2 from = Emitter(origin);
                    LaserShot shot = LaserShot.Of(DanmakuTint.Red, from, 90f, PointerWidth)
                        .Aimed(PointerLockLead)
                        .Timed(PointerWarn, PointerCharge, PointerSustain, LaserShot.DefaultFade)
                        .Marked();
                    pointer = field.Lasers.Charge(in shot);
                    field.Rings.Burst(from, RuleAccent, 30f, 4f, PointerWarn);
                }

                field.Lasers.Move(pointer, Emitter(origin));
                return field.Lasers.IsFiring(pointer);
            }

            private Vector2 Emitter(Vector2 origin)
            {
                float side = pointerSide == 0 ? -EmitterOffsetX : EmitterOffsetX;
                return new Vector2(origin.x + side, origin.y - 6f);
            }
        }

        private sealed class RuleRevisionCard : IBossCard
        {
            private const float WheelInterval = 0.24f;
            private const float DecreeInterval = 0.38f;
            private const float SealInterval = 1.1f;
            private const float AccentInterval = 0.9f;
            private const float MeasurePeriod = 2.4f;
            private const float SafeHalfWidth = 34f;
            private const float SoundGap = 0.34f;

            private float wheelTimer;
            private float decreeTimer;
            private float sealTimer;
            private float accentTimer;
            private float soundTimer;
            private float wheelSpin;
            private int wheelStep;
            private int lastMeasure;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.PrincipalRuleReviseHeader,
                BossCardTexts.PrincipalRuleReviseCleared,
                BossCardTexts.PrincipalRuleReviseDeclaration,
                0.50f,
                0.15f,
                17f,
                0.95f,
                false,
                RuleAccent);

            public Vector2 Anchor(Rect area)
            {
                return PrincipalAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                wheelTimer = 0f;
                decreeTimer = 0.1f;
                sealTimer = 0.2f;
                accentTimer = 0.55f;
                soundTimer = 0f;
                wheelSpin = 0f;
                wheelStep = 0;
                lastMeasure = 0;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;

                int measure = Mathf.FloorToInt(elapsed / MeasurePeriod);
                bool verticalDecree = measure % 2 == 0;
                if (measure != lastMeasure)
                {
                    lastMeasure = measure;
                    field.Rings.Burst(origin, verticalDecree ? RuleAccent : LectureAccent, 10f, 78f, 0.28f);
                    field.Play(UiSound.Warning);
                }

                wheelTimer -= deltaTime;
                if (wheelTimer <= 0f)
                {
                    wheelTimer = WheelInterval;
                    wheelSpin = Mathf.Repeat(wheelSpin + (verticalDecree ? 11f : -11f), 360f);
                    DanmakuTint tint = wheelStep % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.Cyan;
                    DanmakuShot spoke = DanmakuShot.Of(DanmakuStyle.Rice, tint, origin, wheelSpin, 72f).Hurting(5);
                    danmaku.Ring(in spoke, danmaku.Scaled(10));
                    wheelStep++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                if (verticalDecree)
                {
                    decreeTimer -= deltaTime;
                    if (decreeTimer <= 0f)
                    {
                        decreeTimer = DecreeInterval;
                        Rect area = field.World.Area;
                        int columns = danmaku.Scaled(13);
                        float stepX = area.width / columns;
                        float sway = Mathf.Sin(elapsed * 1.15f) * (area.width * 0.14f);
                        float laneA = area.xMin + area.width * 0.30f + sway;
                        float laneB = area.xMin + area.width * 0.70f - sway;
                        for (int i = 0; i < columns; i++)
                        {
                            float x = area.xMin + (i + 0.5f) * stepX;
                            if (BossCardMath.InSafeLane(x, laneA, SafeHalfWidth) || BossCardMath.InSafeLane(x, laneB, SafeHalfWidth))
                            {
                                continue;
                            }

                            DanmakuShot arrow = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, new Vector2(x, area.yMin + 6f), 90f, 76f);
                            danmaku.Fire(in arrow);
                        }
                    }
                }
                else
                {
                    sealTimer -= deltaTime;
                    if (sealTimer <= 0f)
                    {
                        sealTimer = SealInterval;
                        int count = danmaku.Scaled(12);
                        float half = 180f / count;
                        DanmakuShot sealBig = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.Red, origin, wheelSpin, 48f).Hurting(7);
                        DanmakuShot sealArrow = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Yellow, origin, wheelSpin + half, 98f)
                            .Accelerating(-74f, 8f)
                            .Retargeting(1.05f, 84f);
                        danmaku.Ring(in sealBig, count);
                        danmaku.Ring(in sealArrow, count);
                        field.Play(UiSound.Shockwave);
                    }
                }

                accentTimer -= deltaTime;
                if (accentTimer <= 0f)
                {
                    accentTimer = AccentInterval;
                    DanmakuShot accent = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.White, origin, -wheelSpin, 62f).Hurting(5);
                    danmaku.Ring(in accent, danmaku.Scaled(12));
                }
            }
        }

        private sealed class AllSchoolAssemblyCard : IBossCard
        {
            private const float WingInterval = 0.36f;
            private const float FanInterval = 0.28f;
            private const float BigInterval = 1.2f;
            private const float PulseInterval = 1.25f;
            private const float SoundGap = 0.34f;

            private float wingTimer;
            private float fanTimer;
            private float bigTimer;
            private float pulseTimer;
            private float soundTimer;
            private float wingSpin;
            private int fanStep;
            private int bigStep;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.PrincipalAssemblyHeader,
                BossCardTexts.PrincipalAssemblyCleared,
                BossCardTexts.PrincipalAssemblyDeclaration,
                0.28f,
                0.14f,
                18f,
                0.95f,
                false,
                AssemblyAccent);

            public Vector2 Anchor(Rect area)
            {
                return PrincipalAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                wingTimer = 0f;
                fanTimer = 0.14f;
                bigTimer = 0.6f;
                pulseTimer = 0f;
                soundTimer = 0f;
                wingSpin = 0f;
                fanStep = 0;
                bigStep = 0;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                Rect area = field.World.Area;
                float wingY = area.yMin + Mathf.Max(68f, area.height * 0.24f);
                Vector2 morphSpot = new Vector2(area.xMin + area.width * 0.18f, wingY);
                Vector2 singerSpot = new Vector2(area.xMax - area.width * 0.18f, wingY);

                pulseTimer -= deltaTime;
                if (pulseTimer <= 0f)
                {
                    pulseTimer = PulseInterval;
                    field.Rings.Burst(morphSpot, MorphGlow, 8f, 44f, 0.34f);
                    field.Rings.Burst(singerSpot, SingerGlow, 8f, 44f, 0.34f);
                }

                soundTimer -= deltaTime;
                wingTimer -= deltaTime;
                if (wingTimer <= 0f)
                {
                    wingTimer = WingInterval;
                    wingSpin = Mathf.Repeat(wingSpin + 16f, 360f);
                    int wingCount = danmaku.Scaled(9);
                    DanmakuShot morphStar = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, morphSpot, wingSpin, 64f).Hurting(5);
                    DanmakuShot singerNote = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Pink, singerSpot, 180f - wingSpin, 62f)
                        .Curving(-11f)
                        .Hurting(5);
                    danmaku.Ring(in morphStar, wingCount);
                    danmaku.Ring(in singerNote, wingCount);
                }

                fanTimer -= deltaTime;
                if (fanTimer <= 0f)
                {
                    fanTimer = FanInterval;
                    float sweep = 90f + Mathf.Sin(elapsed * 1.45f) * 34f;
                    DanmakuTint tint = fanStep % 2 == 0 ? DanmakuTint.Orange : DanmakuTint.Red;
                    DanmakuShot bearArrow = DanmakuShot.Of(DanmakuStyle.Arrow, tint, origin, sweep, 88f);
                    danmaku.Fan(in bearArrow, danmaku.Scaled(7), 120f);
                    fanStep++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                bigTimer -= deltaTime;
                if (bigTimer <= 0f)
                {
                    bigTimer = BigInterval;
                    DanmakuTint tint = bigStep % 2 == 0 ? DanmakuTint.Cyan : DanmakuTint.White;
                    DanmakuShot big = DanmakuShot.Of(DanmakuStyle.Big, tint, origin, bigStep * 13f, 54f).Hurting(7);
                    danmaku.Ring(in big, danmaku.Scaled(14));
                    bigStep++;
                    field.Play(UiSound.Notify);
                }
            }
        }

        private sealed class ForcedShutdownCard : IBossCard
        {
            private const float ActTwoAt = 6f;
            private const float ActThreeAt = 12f;
            private const float SafeHalfWidth = 36f;
            private const float SoundGap = 0.32f;

            private float primaryTimer;
            private float secondaryTimer;
            private float bigTimer;
            private float snowTimer;
            private float aimTimer;
            private float soundTimer;
            private float spinA;
            private float spinB;
            private const int CrossArms = 4;
            private const float CrossWidth = 10f;
            private const float CrossReach = 220f;
            private const float CrossSpin = 18f;
            private const float CrossWarn = 0.9f;
            private const float CrossCharge = 0.9f;
            private const float CrossSustain = 3.6f;
            private const float CrossFade = 0.3f;
            private const float CrossFirstAt = 0.6f;

            private readonly int[] cross = { LaserField.InvalidHandle, LaserField.InvalidHandle, LaserField.InvalidHandle, LaserField.InvalidHandle };
            private bool crossCharged;
            private int act;
            private int beat;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.PrincipalShutdownHeader,
                BossCardTexts.PrincipalShutdownCleared,
                BossCardTexts.PrincipalShutdownDeclaration,
                0.10f,
                0f,
                18f,
                1.10f,
                true,
                ShutdownAccent);

            public Vector2 Anchor(Rect area)
            {
                return PrincipalAnchor(area);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                primaryTimer = 0f;
                secondaryTimer = 0.1f;
                bigTimer = 0.3f;
                snowTimer = 0.4f;
                aimTimer = 1.2f;
                soundTimer = 0f;
                spinA = 0f;
                spinB = 180f;
                act = 1;
                beat = 0;
                crossCharged = false;
                for (int i = 0; i < CrossArms; i++)
                {
                    cross[i] = LaserField.InvalidHandle;
                }
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;
                int nextAct = elapsed >= ActThreeAt ? 3 : elapsed >= ActTwoAt ? 2 : 1;
                if (nextAct != act)
                {
                    act = nextAct;
                    field.Rings.Burst(origin, act == 3 ? RuleAccent : ShutdownAccent, 12f, 130f, 0.42f);
                    field.Shake(3.2f, 0.25f);
                    field.Play(act == 3 ? UiSound.Alarm : UiSound.Warning);
                }

                if (act == 1)
                {
                    TickActOne(field, danmaku, origin, deltaTime);
                }
                else if (act == 2)
                {
                    TickActTwo(field, danmaku, origin, elapsed, deltaTime);
                }
                else
                {
                    TickActThree(field, danmaku, origin, elapsed, deltaTime);
                }
            }

            private void TickActOne(Playfield field, DanmakuField danmaku, Vector2 origin, float deltaTime)
            {
                primaryTimer -= deltaTime;
                if (primaryTimer <= 0f)
                {
                    primaryTimer = 0.20f;
                    spinA = Mathf.Repeat(spinA + 13f, 360f);
                    DanmakuShot arrow = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Cyan, origin, spinA, 84f).Curving(11f);
                    danmaku.Ring(in arrow, danmaku.Scaled(8));
                    PlayShot(field);
                }

                bigTimer -= deltaTime;
                if (bigTimer <= 0f)
                {
                    bigTimer = 0.42f;
                    spinB = Mathf.Repeat(spinB - 17f, 360f);
                    DanmakuTint tint = beat % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.White;
                    DanmakuShot big = DanmakuShot.Of(DanmakuStyle.Big, tint, origin, spinB, 58f).Hurting(7);
                    danmaku.Ring(in big, danmaku.Scaled(8));
                    beat++;
                }
            }

            private void TickActTwo(Playfield field, DanmakuField danmaku, Vector2 origin, float elapsed, float deltaTime)
            {
                primaryTimer -= deltaTime;
                if (primaryTimer <= 0f)
                {
                    primaryTimer = 0.20f;
                    spinA = Mathf.Repeat(spinA + 14f, 360f);
                    DanmakuShot cyan = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Cyan, origin, spinA, 84f).Curving(11f);
                    danmaku.Ring(in cyan, danmaku.Scaled(8));
                    PlayShot(field);
                }

                secondaryTimer -= deltaTime;
                if (secondaryTimer <= 0f)
                {
                    secondaryTimer = 0.22f;
                    spinB = Mathf.Repeat(spinB - 14f, 360f);
                    DanmakuTint tint = beat % 2 == 0 ? DanmakuTint.Red : DanmakuTint.Orange;
                    DanmakuShot counter = DanmakuShot.Of(DanmakuStyle.Arrow, tint, origin, spinB, 78f).Curving(-11f);
                    danmaku.Ring(in counter, danmaku.Scaled(8));
                    beat++;
                }

                bigTimer -= deltaTime;
                if (bigTimer <= 0f)
                {
                    bigTimer = 1.25f;
                    DanmakuShot big = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.Yellow, origin, spinA * 0.5f, 52f).Hurting(7);
                    danmaku.Ring(in big, danmaku.Scaled(12));
                }

                FireCeilingSnow(field.World.Area, danmaku, elapsed, deltaTime, 0.46f, DanmakuStyle.Star, DanmakuTint.White);
            }

            private void TickActThree(Playfield field, DanmakuField danmaku, Vector2 origin, float elapsed, float deltaTime)
            {
                bool crossing = TickCross(field, origin, elapsed);
                primaryTimer -= deltaTime;
                if (primaryTimer <= 0f)
                {
                    primaryTimer = crossing ? 0.22f : 0.16f;
                    float sway = Mathf.Sin(elapsed * 2.1f) * 20f;
                    spinA = Mathf.Repeat(spinA + sway, 360f);
                    bool even = beat % 2 == 0;
                    DanmakuTint tint = even ? DanmakuTint.White : DanmakuTint.Yellow;
                    DanmakuShot star = DanmakuShot.Of(DanmakuStyle.Arrow, tint, origin, even ? spinA : -spinA, 94f)
                        .Curving(even ? 11f : -11f);
                    danmaku.Ring(in star, danmaku.Scaled(8));
                    beat++;
                    PlayShot(field);
                }

                bigTimer -= deltaTime;
                if (bigTimer <= 0f)
                {
                    bigTimer = crossing ? 1.4f : 1f;
                    DanmakuTint tint = beat % 2 == 0 ? DanmakuTint.Red : DanmakuTint.Blue;
                    DanmakuShot big = DanmakuShot.Of(DanmakuStyle.Big, tint, origin, beat * 11f, 60f).Hurting(7);
                    danmaku.Ring(in big, danmaku.Scaled(14));
                }

                aimTimer -= deltaTime;
                if (aimTimer <= 0f)
                {
                    aimTimer = 1.35f;
                    float aim = danmaku.AngleTo(origin);
                    DanmakuShot thread = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, origin, aim, 104f);
                    danmaku.Fan(in thread, danmaku.Scaled(5), 34f);
                    field.Play(UiSound.Notify);
                }

                FireCeilingSnow(field.World.Area, danmaku, elapsed, deltaTime, 0.48f, DanmakuStyle.Pellet, DanmakuTint.Cyan);
            }

            private bool TickCross(Playfield field, Vector2 origin, float elapsed)
            {
                LaserField lasers = field.Lasers;
                if (!crossCharged && elapsed >= ActThreeAt + CrossFirstAt)
                {
                    crossCharged = true;
                    float start = field.Danmaku.AngleTo(origin) + 45f;
                    for (int i = 0; i < CrossArms; i++)
                    {
                        LaserShot arm = LaserShot.Of(DanmakuTint.Cyan, origin, start + i * 90f, CrossWidth)
                            .Reaching(CrossReach)
                            .Spinning(CrossSpin)
                            .Timed(CrossWarn, CrossCharge, CrossSustain, CrossFade)
                            .Marked();
                        cross[i] = lasers.Charge(in arm);
                    }

                    field.Rings.Burst(origin, ShutdownAccent, 96f, 8f, CrossWarn);
                }

                bool firing = false;
                for (int i = 0; i < CrossArms; i++)
                {
                    lasers.Move(cross[i], origin);
                    firing |= lasers.IsFiring(cross[i]);
                }

                return firing;
            }

            private void FireCeilingSnow(Rect area, DanmakuField danmaku, float elapsed, float deltaTime, float interval, DanmakuStyle style, DanmakuTint tint)
            {
                snowTimer -= deltaTime;
                if (snowTimer > 0f)
                {
                    return;
                }

                snowTimer = interval;
                int columns = danmaku.Scaled(8);
                float stepX = area.width / columns;
                float safeX = area.center.x + Mathf.Sin(elapsed * 0.85f) * (area.width * 0.3f);
                for (int i = 0; i < columns; i++)
                {
                    float x = area.xMin + (i + 0.5f) * stepX;
                    if (BossCardMath.InSafeLane(x, safeX, SafeHalfWidth))
                    {
                        continue;
                    }

                    DanmakuShot flake = DanmakuShot.Of(style, tint, new Vector2(x, area.yMin + 6f), 90f, 54f).Hurting(5);
                    danmaku.Fire(in flake);
                }
            }

            private void PlayShot(Playfield field)
            {
                if (soundTimer > 0f)
                {
                    return;
                }

                soundTimer = SoundGap;
                field.Play(UiSound.Shoot);
            }
        }
    }
}
