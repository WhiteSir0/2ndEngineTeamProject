using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SingerBalloon : BodyEnemy
    {
        private const int MaxHealth = 20;
        private const float DriftSpeed = 20f;
        private const float SafeDistance = 70f;
        private const float RestSeconds = 3f;
        private const float SingSeconds = 5f;
        private const float HasteScale = 1.2f;
        private const float HasteRefresh = 0.25f;
        private const float ScreamSeconds = 1f;
        private const float NoteInterval = 0.6f;

        private SingerState state = SingerState.Rest;
        private float noteTimer;

        public SingerBalloon(Playfield field, Vector2 feet, int facing)
            : base(field, "Singer", new Vector2(16f, 16f), feet, MaxHealth, facing)
        {
        }

        private enum SingerState
        {
            Rest,
            Sing
        }

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, state == SingerState.Sing ? -Mathf.Abs(Mathf.Round(Mathf.Sin(Clock.Time * 8f) * 2f)) : 0f);

        protected override void Think(float deltaTime)
        {
            KeepAway();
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
            Knock(hit, 80f, -120f);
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

        private void KeepAway()
        {
            float dx = ToPlayer.x;
            FacePlayer();
            if (Mathf.Abs(dx) >= SafeDistance || !Body.Grounded)
            {
                Stop();
                return;
            }

            Body.Velocity = new Vector2(-Mathf.Sign(dx) * DriftSpeed, Body.Velocity.y);
        }
    }
}
