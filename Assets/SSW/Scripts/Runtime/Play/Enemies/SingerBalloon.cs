using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SingerBalloon : BodyEnemy
    {
        private const int MaxHealth = 24;
        private const float DriftSpeed = 44f;
        private const float MinRange = 100f;
        private const float MaxRange = 175f;
        private const float RestSeconds = 1.8f;
        private const float SingSeconds = 3.6f;
        private const float HasteScale = 1.25f;
        private const float HasteRefresh = 0.25f;
        private const float ScreamSeconds = 1f;
        private const float NoteInterval = 0.28f;
        private const float NoteSpeed = 74f;
        private const float NoteMaxSpeed = 102f;
        private const float NoteAcceleration = 10f;
        private const float NoteCurve = 14f;
        private const float SpiralStep = 21f;
        private const int NoteArms = 4;
        private const int DeathRing = 8;
        private const float DeathNoteSpeed = 68f;

        private SingerState state = SingerState.Rest;
        private float noteTimer;
        private float spiralAngle;
        private int pulseIndex;

        public SingerBalloon(Playfield field, Vector2 feet, int facing)
            : base(field, "Singer", new Vector2(16f, 16f), feet, MaxHealth, facing)
        {
        }

        private enum SingerState
        {
            Rest,
            Sing
        }

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, state == SingerState.Sing ? -Mathf.Abs(Mathf.Round(Mathf.Sin(Clock.Time * 8f) * 3f)) : 0f);

        protected override void Think(float deltaTime)
        {
            KeepRangeFromPlayer(MinRange, MaxRange, DriftSpeed);
            switch (state)
            {
                case SingerState.Rest:
                    if (StateTime >= RestSeconds)
                    {
                        state = SingerState.Sing;
                        noteTimer = 0f;
                        Enter();
                        Field.Play(UiSound.Notify);
                    }

                    break;
                case SingerState.Sing:
                    Field.HasteEnemies(HasteScale, HasteRefresh);
                    noteTimer -= deltaTime;
                    if (noteTimer <= 0f)
                    {
                        noteTimer = NoteInterval;
                        spiralAngle = Mathf.Repeat(spiralAngle + SpiralStep, 360f);
                        bool odd = pulseIndex % 2 == 1;
                        DanmakuTint tint = odd ? DanmakuTint.Purple : DanmakuTint.Pink;
                        float curve = odd ? -NoteCurve : NoteCurve;
                        DanmakuField danmaku = Field.Danmaku;
                        danmaku.Ring(
                            DanmakuShot.Of(DanmakuStyle.Note, tint, Body.Center, spiralAngle, NoteSpeed)
                                .Curving(curve)
                                .Accelerating(NoteAcceleration, NoteMaxSpeed),
                            danmaku.Scaled(NoteArms));
                        if (pulseIndex % 3 == 0)
                        {
                            Field.Effects.Play(Field.Sprites.FxNote, Body.Center + new Vector2(Facing * 8f, -14f), 6f);
                        }

                        pulseIndex++;
                    }

                    if (StateTime >= SingSeconds)
                    {
                        state = SingerState.Rest;
                        Enter();
                    }

                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == SingerState.Sing ? Clock.Loop(sprites.SingerSing, 6f) : Clock.Loop(sprites.SingerIdle, 3f);
        }

        protected override void OnHurt(Hit hit)
        {
            Knock2D(hit, 75f);
            if (state == SingerState.Sing)
            {
                state = SingerState.Rest;
                Enter();
            }
        }

        protected override void OnDefeated()
        {
            DanmakuField danmaku = Field.Danmaku;
            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Pink, Body.Center, spiralAngle, DeathNoteSpeed), danmaku.Scaled(DeathRing));
            Field.HasteEnemies(HasteScale, ScreamSeconds);
            Field.Play(UiSound.Alarm);
        }
    }
}
