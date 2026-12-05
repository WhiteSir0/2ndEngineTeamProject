using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SecurityGuard : BodyEnemy
    {
        private const int MaxHealth = 24;
        private const float OrbitSpeed = 52f;
        private const float FireCooldown = 1.55f;
        private const float TelegraphSeconds = 0.35f;
        private const float RecoverSeconds = 0.65f;
        private const float BulletSpeed = 165f;
        private const float HoverHeight = 3f;

        private GuardState state = GuardState.Watch;
        private float fireTimer;

        public SecurityGuard(Playfield field, Vector2 feet, float phase)
            : base(field, "SecurityGuard", new Vector2(16f, 16f), feet, MaxHealth, -1)
        {
            fireTimer = FireCooldown * 0.4f + phase * 0.4f;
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
            switch (state)
            {
                case GuardState.Watch:
                    KeepRangeFromPlayer(95f, 165f, OrbitSpeed);
                    fireTimer -= deltaTime;
                    if (fireTimer <= 0f)
                    {
                        state = GuardState.Telegraph;
                        Enter();
                    }

                    break;
                case GuardState.Telegraph:
                    Stop();
                    FacePlayer();
                    if (StateTime >= TelegraphSeconds)
                    {
                        Fire();
                    }

                    break;
                case GuardState.Recover:
                    KeepRangeFromPlayer(95f, 165f, OrbitSpeed * 0.6f);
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
            for (int i = -2; i <= 2; i++)
            {
                Vector2 dir = Quaternion.Euler(0f, 0f, i * 11f) * aim;
                Field.Spawn(new Bullet(Field, muzzle, dir * BulletSpeed));
            }

            Field.Play(UiSound.Shoot);
            state = GuardState.Recover;
            Enter();
        }
    }
}
