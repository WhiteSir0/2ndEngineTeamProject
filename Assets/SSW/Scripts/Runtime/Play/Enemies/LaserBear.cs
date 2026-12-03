using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class LaserBear : BodyEnemy
    {
        private const int MaxHealth = 42;
        private const float MoveSpeed = 38f;
        private const float MinRange = 110f;
        private const float MaxRange = 190f;
        private const float ChargeSeconds = 0.85f;
        private const float FireSeconds = 1.1f;
        private const float SmokeSeconds = 1.3f;
        private const float Cooldown = 2.2f;
        private const float TrackDegreesPerSecond = 62f;
        private const float BeamThickness = 4f;
        private const int BeamDamage = 11;
        private const float ReflectDamageTick = 0.16f;

        private readonly TrackingLaser laser;
        private BearState state = BearState.Orbit;
        private float cooldown = 0.7f;
        private float reflectTimer;

        public LaserBear(Playfield field, Vector2 feet, int facing)
            : base(field, "LaserBear", new Vector2(16f, 18f), feet, MaxHealth, facing)
        {
            laser = new TrackingLaser(field, "BearBeam");
        }

        private enum BearState
        {
            Orbit,
            Charge,
            Fire,
            Smoke
        }

        private Vector2 Eyes => Body.Center + new Vector2(Facing * 3f, -4f);

        protected override void Think(float deltaTime)
        {
            cooldown -= deltaTime;
            switch (state)
            {
                case BearState.Orbit:
                    KeepRangeFromPlayer(MinRange, MaxRange, MoveSpeed);
                    if (cooldown <= 0f)
                    {
                        state = BearState.Charge;
                        Enter();
                        Field.Play(UiSound.Alarm);
                    }

                    break;
                case BearState.Charge:
                    Stop();
                    FacePlayer();
                    laser.Telegraph(Eyes, StateTime);
                    if (StateTime >= ChargeSeconds)
                    {
                        reflectTimer = 0f;
                        state = BearState.Fire;
                        Enter();
                        Field.Play(UiSound.Shockwave);
                    }

                    break;
                case BearState.Fire:
                    Stop();
                    bool reflected = laser.Fire(Eyes, TrackDegreesPerSecond, BeamThickness, BeamDamage, deltaTime);
                    if (reflected)
                    {
                        reflectTimer -= deltaTime;
                        if (reflectTimer <= 0f)
                        {
                            reflectTimer = ReflectDamageTick;
                            TakeHit(new Hit(Field.Player.Stats.Scaled(1.1f), Eyes, Vector2.zero, 0f, true));
                            if (IsDefeated)
                            {
                                return;
                            }
                        }
                    }

                    if (StateTime >= FireSeconds)
                    {
                        laser.Hide();
                        state = BearState.Smoke;
                        Enter();
                    }

                    break;
                case BearState.Smoke:
                    Stop();
                    if (StateTime >= SmokeSeconds)
                    {
                        cooldown = Cooldown;
                        state = BearState.Orbit;
                        Enter();
                    }

                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            switch (state)
            {
                case BearState.Charge:
                case BearState.Fire:
                    return Clock.Loop(sprites.BearCharge, 10f);
                case BearState.Smoke:
                    return Clock.Loop(sprites.BearSmoke, 5f);
                default:
                    return Body.Velocity.sqrMagnitude > 4f ? Clock.Loop(sprites.BearIdle, 5f) : sprites.BearIdle[0];
            }
        }

        protected override void OnDefeated()
        {
            laser.Hide();
        }

        protected override void OnDispose()
        {
            laser.Destroy();
        }
    }
}
