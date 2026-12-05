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
        private const float NoteInterval = 0.72f;
        private const float NoteSpeed = 104f;
        private const int NoteRing = 6;

        private SingerState state = SingerState.Rest;
        private float noteTimer;
        private float spiralAngle;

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
                        spiralAngle += 22f;
                        for (int i = 0; i < NoteRing; i++)
                        {
                            float angle = (spiralAngle + 360f * i / NoteRing) * Mathf.Deg2Rad;
                            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                            Field.Spawn(new Bullet(Field, Body.Center, dir * NoteSpeed, null, 6, Field.Sprites.FxNote));
                        }

                        Field.Effects.Play(Field.Sprites.FxNote, Body.Center + new Vector2(Facing * 8f, -14f), 6f);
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
            Field.HasteEnemies(HasteScale, ScreamSeconds);
            Field.Play(UiSound.Alarm);
        }
    }
}
