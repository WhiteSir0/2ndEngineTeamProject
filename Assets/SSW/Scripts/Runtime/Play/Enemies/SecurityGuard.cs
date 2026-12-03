using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SecurityGuard : BodyEnemy
    {
        private const int MaxHealth = 20;
        private const float FireCooldown = 2f;
        private const float TelegraphSeconds = 0.45f;
        private const float RecoverSeconds = 1f;
        private const float BulletSpeed = 135f;
        private const float HoverHeight = 3f;

        private GuardState state = GuardState.Watch;
        private float fireTimer;

        public SecurityGuard(Playfield field, Vector2 feet, float phase)
            : base(field, "SecurityGuard", new Vector2(16f, 16f), feet, MaxHealth, -1)
        {
            fireTimer = FireCooldown * 0.5f + phase;
        }

        private enum GuardState
        {
            Watch,
            Telegraph,
            Recover
        }

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, -HoverHeight - Mathf.Round(Mathf.Sin(Clock.Time * 3f)));

        protected override void Think(float deltaTime)
        {
            Stop();
            FacePlayer();
            switch (state)
            {
                case GuardState.Watch:
                    fireTimer -= deltaTime;
                    if (fireTimer <= 0f)
                    {
                        state = GuardState.Telegraph;
                        Enter();
                    }

                    break;
                case GuardState.Telegraph:
                    if (StateTime >= TelegraphSeconds)
                    {
                        Fire();
                    }

                    break;
                case GuardState.Recover:
                    if (StateTime >= RecoverSeconds)
                    {
                        state = GuardState.Watch;
                        fireTimer = FireCooldown;
                        Enter();
                    }

                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == GuardState.Telegraph ? Clock.Loop(sprites.GuardAlert, 12f) : Clock.Loop(sprites.GuardIdle, 3f);
        }

        private void Fire()
        {
            Vector2 muzzle = Body.Center + new Vector2(Facing * 6f, -HoverHeight);
            Vector2 aim = (Player.Body.Center - muzzle).normalized;
            Field.Spawn(new Bullet(Field, muzzle, aim * BulletSpeed, Body.Carrier));
            Field.Play(UiSound.Shoot);
            state = GuardState.Recover;
            Enter();
        }
    }
}
