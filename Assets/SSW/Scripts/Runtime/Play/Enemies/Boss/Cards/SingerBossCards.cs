using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal static class SingerBossCards
    {
        private static readonly Color PinkAccent = new Color32(0xFF, 0x6E, 0xC8, 0xFF);
        private static readonly Color GoldAccent = new Color32(0xFF, 0xE4, 0x58, 0xFF);
        private static readonly Color CyanAccent = new Color32(0x70, 0xF0, 0xFF, 0xFF);
        private static readonly DanmakuTint[] StaffTints = { DanmakuTint.Pink, DanmakuTint.Yellow, DanmakuTint.Purple };

        public static IBossCard[] Create()
        {
            return new IBossCard[]
            {
                new LullabyOverflowCard(),
                new NoteStackCollapseCard(),
                new HowlingFeedbackCard()
            };
        }

        private sealed class LullabyOverflowCard : IBossCard
        {
            private const float FlowerInterval = 0.25f;
            private const float RainInterval = 0.44f;
            private const float ChimeInterval = 1.45f;
            private const float SafeHalfWidth = 32f;
            private const float SoundGap = 0.36f;
            private const float AnchorFraction = 0.35f;
            private const float MinTop = 108f;
            private const float LullabyBeamInterval = 3.6f;
            private const float LullabyBeamFirst = 2f;
            private const float LullabyBeamWidth = 8f;
            private const float LullabyBeamWarn = 0.6f;
            private const float LullabyBeamCharge = 0.6f;
            private const float LullabyBeamSustain = 0.7f;
            private const float LullabyBeamLockLead = 0.3f;

            private int lullabyBeam = LaserField.InvalidHandle;
            private float lullabyBeamTimer;
            private float flowerTimer;
            private float rainTimer;
            private float chimeTimer;
            private float soundTimer;
            private float spin;
            private int rainBeat;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.SingerLullabyHeader,
                BossCardTexts.SingerLullabyCleared,
                BossCardTexts.SingerLullabyDeclaration,
                0.75f,
                0.18f,
                15f,
                0.85f,
                false,
                PinkAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                flowerTimer = 0f;
                rainTimer = 0.3f;
                chimeTimer = 0.9f;
                soundTimer = 0f;
                spin = 0f;
                rainBeat = 0;
                lullabyBeamTimer = LullabyBeamFirst;
                lullabyBeam = LaserField.InvalidHandle;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;

                lullabyBeamTimer -= deltaTime;
                if (lullabyBeamTimer <= 0f)
                {
                    lullabyBeamTimer = LullabyBeamInterval;
                    LaserShot beam = LaserShot.Of(DanmakuTint.Pink, origin, 90f, LullabyBeamWidth)
                        .Aimed(LullabyBeamLockLead)
                        .Timed(LullabyBeamWarn, LullabyBeamCharge, LullabyBeamSustain, LaserShot.DefaultFade);
                    lullabyBeam = field.Lasers.Charge(in beam);
                    field.Rings.Burst(origin, PinkAccent, 44f, 6f, LullabyBeamWarn);
                }

                field.Lasers.Move(lullabyBeam, origin);
                bool beaming = field.Lasers.IsFiring(lullabyBeam);
                flowerTimer -= deltaTime;
                if (flowerTimer <= 0f)
                {
                    flowerTimer = beaming ? FlowerInterval * 1.6f : FlowerInterval;
                    spin = Mathf.Repeat(spin + 13f, 360f);
                    DanmakuShot cw = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Pink, origin, spin, 72f)
                        .Curving(11f)
                        .Hurting(5);
                    DanmakuShot ccw = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Cyan, origin, -spin, 66f)
                        .Curving(-11f)
                        .Hurting(5);
                    danmaku.Ring(in cw, danmaku.Scaled(6));
                    danmaku.Ring(in ccw, danmaku.Scaled(5));
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                rainTimer -= deltaTime;
                if (rainTimer <= 0f)
                {
                    rainTimer = RainInterval;
                    Rect area = field.World.Area;
                    int columns = danmaku.Scaled(8);
                    float stepX = area.width / columns;
                    float offset = (rainBeat % 2 == 0 ? 0.25f : 0.75f) * stepX;
                    float safeX = area.center.x + Mathf.Sin(elapsed * 0.75f) * (area.width * 0.32f);
                    DanmakuTint tint = rainBeat % 2 == 0 ? DanmakuTint.White : DanmakuTint.Purple;
                    for (int i = 0; i < columns; i++)
                    {
                        float x = area.xMin + offset + i * stepX;
                        if (BossCardMath.InSafeLane(x, safeX, SafeHalfWidth))
                        {
                            continue;
                        }

                        float angle = 90f + Mathf.Sin(elapsed + i) * 7f;
                        DanmakuShot bubble = DanmakuShot.Of(DanmakuStyle.Bubble, tint, new Vector2(x, area.yMin + 6f), angle, 48f).Hurting(5);
                        danmaku.Fire(in bubble);
                    }

                    rainBeat++;
                }

                chimeTimer -= deltaTime;
                if (chimeTimer <= 0f)
                {
                    chimeTimer = ChimeInterval;
                    DanmakuShot chime = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Yellow, origin, spin * 0.5f, 84f)
                        .Accelerating(-36f, 46f);
                    danmaku.Ring(in chime, danmaku.Scaled(16));
                    field.Play(UiSound.Notify);
                }
            }
        }

        private sealed class NoteStackCollapseCard : IBossCard
        {
            private const float StaffInterval = 0.28f;
            private const float SwirlInterval = 0.24f;
            private const float ChordInterval = 1.35f;
            private const float SafeHalfWidth = 32f;
            private const float SoundGap = 0.34f;
            private const float AnchorFraction = 0.34f;
            private const float MinTop = 108f;

            private float staffTimer;
            private float swirlTimer;
            private float chordTimer;
            private float soundTimer;
            private float swirlAngle;
            private int measure;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.SingerStackHeader,
                BossCardTexts.SingerStackCleared,
                BossCardTexts.SingerStackDeclaration,
                0.46f,
                0.18f,
                16f,
                0.85f,
                false,
                GoldAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                staffTimer = 0f;
                swirlTimer = 0.12f;
                chordTimer = 0.85f;
                soundTimer = 0f;
                swirlAngle = 0f;
                measure = 0;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;

                staffTimer -= deltaTime;
                if (staffTimer <= 0f)
                {
                    staffTimer = StaffInterval;
                    Rect area = field.World.Area;
                    int columns = danmaku.Scaled(14);
                    float stepX = area.width / columns;
                    float shift = Mathf.Sin(elapsed * 0.9f) * (area.width * 0.14f);
                    float laneLeft = area.xMin + area.width * 0.28f + shift;
                    float laneRight = area.xMin + area.width * 0.72f - shift;
                    DanmakuTint tint = StaffTints[measure % StaffTints.Length];
                    float speed = 64f + (measure % 3) * 6f;
                    for (int i = 0; i < columns; i++)
                    {
                        float x = area.xMin + (i + 0.5f) * stepX;
                        if (BossCardMath.InSafeLane(x, laneLeft, SafeHalfWidth) || BossCardMath.InSafeLane(x, laneRight, SafeHalfWidth))
                        {
                            continue;
                        }

                        DanmakuShot note = DanmakuShot.Of(DanmakuStyle.Note, tint, new Vector2(x, area.yMin + 6f), 90f, speed).Hurting(5);
                        danmaku.Fire(in note);
                    }

                    measure++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                swirlTimer -= deltaTime;
                if (swirlTimer <= 0f)
                {
                    swirlTimer = SwirlInterval;
                    swirlAngle = Mathf.Repeat(swirlAngle + 17f, 360f);
                    DanmakuShot swirl = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Cyan, origin, swirlAngle, 74f).Hurting(5);
                    danmaku.Ring(in swirl, danmaku.Scaled(5));
                }

                chordTimer -= deltaTime;
                if (chordTimer <= 0f)
                {
                    chordTimer = ChordInterval;
                    int outerCount = danmaku.Scaled(12);
                    float halfStep = 180f / outerCount;
                    DanmakuShot outer = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.White, origin, swirlAngle, 92f);
                    DanmakuShot middle = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Pink, origin, swirlAngle + halfStep, 70f);
                    DanmakuShot inner = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Yellow, origin, swirlAngle, 76f)
                        .Accelerating(-60f, 10f)
                        .Retargeting(1.15f, 70f);
                    danmaku.Ring(in outer, outerCount);
                    danmaku.Ring(in middle, outerCount);
                    danmaku.Ring(in inner, danmaku.Scaled(10));
                    field.Play(UiSound.Notify);
                }
            }
        }

        private sealed class HowlingFeedbackCard : IBossCard
        {
            private const float WaveInterval = 0.26f;
            private const float EchoInterval = 0.22f;
            private const float PopInterval = 1.5f;
            private const float FlipPeriod = 4f;
            private const float NotchHalfDegrees = 21f;
            private const float SoundGap = 0.34f;
            private const float AnchorFraction = 0.36f;
            private const float MinTop = 108f;
            private const float WallFirst = 0.8f;
            private const float WallWidth = 14f;
            private const float WallWarn = 0.7f;
            private const float WallCharge = 0.7f;
            private const float WallSustain = 1.8f;
            private const float WallFade = 0.25f;
            private const float WallTurn = 60f;
            private const int CalmSlots = 20;
            private const int WallSlots = 16;

            private int wallA = LaserField.InvalidHandle;
            private int wallB = LaserField.InvalidHandle;
            private float wallTimer;
            private float wallAngle;
            private float waveTimer;
            private float echoTimer;
            private float popTimer;
            private float soundTimer;
            private float notchAngle;
            private float echoAngle;
            private int waveStep;

            public BossCardSpec Spec { get; } = new BossCardSpec(
                BossCardTexts.SingerFeedbackHeader,
                BossCardTexts.SingerFeedbackCleared,
                BossCardTexts.SingerFeedbackDeclaration,
                0.20f,
                0.14f,
                16f,
                0.85f,
                false,
                CyanAccent);

            public Vector2 Anchor(Rect area)
            {
                return BossCardMath.UpperCenter(area, AnchorFraction, MinTop);
            }

            public void Begin(Playfield field, Vector2 origin)
            {
                waveTimer = 0f;
                echoTimer = 0.1f;
                popTimer = 1.1f;
                soundTimer = 0f;
                notchAngle = 90f;
                echoAngle = 0f;
                waveStep = 0;
                wallTimer = WallFirst;
                wallAngle = notchAngle + 90f;
                wallA = LaserField.InvalidHandle;
                wallB = LaserField.InvalidHandle;
            }

            public void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime)
            {
                DanmakuField danmaku = field.Danmaku;
                soundTimer -= deltaTime;
                float flip = Mathf.FloorToInt(elapsed / FlipPeriod) % 2 == 0 ? 1f : -1f;
                bool walls = TickWalls(field, origin, deltaTime);

                waveTimer -= deltaTime;
                if (waveTimer <= 0f)
                {
                    waveTimer = WaveInterval;
                    notchAngle = Mathf.Repeat(notchAngle + flip * 12f, 360f);
                    int slots = danmaku.Scaled(walls ? WallSlots : CalmSlots);
                    float stepDeg = 360f / slots;
                    bool highPitch = waveStep % 2 == 0;
                    DanmakuStyle style = highPitch ? DanmakuStyle.Note : DanmakuStyle.Bubble;
                    DanmakuTint tint = highPitch ? DanmakuTint.Pink : DanmakuTint.Yellow;
                    float speed = highPitch ? 88f : 56f;
                    for (int i = 0; i < slots; i++)
                    {
                        float angle = i * stepDeg;
                        if (Mathf.Abs(Mathf.DeltaAngle(angle, notchAngle)) < NotchHalfDegrees ||
                            Mathf.Abs(Mathf.DeltaAngle(angle, notchAngle + 180f)) < NotchHalfDegrees)
                        {
                            continue;
                        }

                        DanmakuShot wave = DanmakuShot.Of(style, tint, origin, angle, speed).Hurting(5);
                        danmaku.Fire(in wave);
                    }

                    waveStep++;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = SoundGap;
                        field.Play(UiSound.Shoot);
                    }
                }

                echoTimer -= deltaTime;
                if (echoTimer <= 0f)
                {
                    echoTimer = EchoInterval;
                    echoAngle = Mathf.Repeat(echoAngle - flip * 15f, 360f);
                    DanmakuShot echo = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Cyan, origin, echoAngle, 70f)
                        .Curving(flip * 10f)
                        .Hurting(5);
                    danmaku.Ring(in echo, danmaku.Scaled(5));
                }

                popTimer -= deltaTime;
                if (popTimer <= 0f)
                {
                    popTimer = PopInterval;
                    float aim = danmaku.AngleTo(origin);
                    DanmakuShot pop = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.White, origin, aim, 102f);
                    danmaku.Fan(in pop, danmaku.Scaled(walls ? 5 : 7), 54f);
                    field.Play(UiSound.Notify);
                }
            }

            private bool TickWalls(Playfield field, Vector2 origin, float deltaTime)
            {
                LaserField lasers = field.Lasers;
                wallAngle = Mathf.MoveTowardsAngle(wallAngle, notchAngle + 90f, WallTurn * deltaTime);
                wallTimer -= deltaTime;
                if (wallTimer <= 0f)
                {
                    wallTimer = FlipPeriod;
                    wallAngle = notchAngle + 90f;
                    LaserShot wall = LaserShot.Of(DanmakuTint.Cyan, origin, wallAngle, WallWidth)
                        .Fixed()
                        .Timed(WallWarn, WallCharge, WallSustain, WallFade);
                    wallA = lasers.Charge(in wall);
                    wallB = lasers.Charge(wall.Toward(wallAngle + 180f));
                    field.Rings.Burst(origin, CyanAccent, 60f, 6f, WallWarn);
                    field.Play(UiSound.Warning);
                }

                lasers.Move(wallA, origin, wallAngle);
                lasers.Move(wallB, origin, wallAngle + 180f);
                return lasers.IsFiring(wallA) || lasers.IsFiring(wallB);
            }
        }
    }
}
