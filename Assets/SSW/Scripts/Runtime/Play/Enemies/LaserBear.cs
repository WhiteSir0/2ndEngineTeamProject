using UnityEngine;

namespace SSW.Play
{
    public sealed class LaserBear : BodyEnemy
    {
        private const int MaxHealth = 42;
        private const float MoveSpeed = 38f;
        private const float MinRange = 110f;
        private const float MaxRange = 190f;
        private const float WarningSeconds = 0.38f;
        private const float ChargeSeconds = 0.62f;
        private const float LockLead = 0.22f;
        private const float SustainSeconds = 1.1f;
        private const float FadeSeconds = 0.2f;
        private const float SmokeSeconds = 1.3f;
        private const float Cooldown = 2.2f;
        private const float RetrySeconds = 0.45f;
        private const float TrackDegreesPerSecond = 52f;
        private const float BeamWidth = 10f;
        private const int BeamDamage = 11;
        private const int BurstRingCount = 8;
        private const float BurstStarSpeed = 62f;
        private const float MidFirePulseAt = 0.55f;
        private const float FlankPelletSpeed = 74f;

        private BearState state = BearState.Orbit;
        private int laserHandle = LaserField.InvalidHandle;
        private float cooldown = 0.7f;
        private float beamAngle;
        private bool midPulsed;

        public LaserBear(Playfield field, Vector2 feet, int facing)
            : base(field, "LaserBear", new Vector2(16f, 18f), feet, MaxHealth, facing)
        {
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
                    ThinkOrbit();
                    break;
                case BearState.Charge:
                    ThinkCharge();
                    break;
                case BearState.Fire:
                    ThinkFire(deltaTime);
                    break;
                case BearState.Smoke:
                    ThinkSmoke();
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
            CancelLaser();
        }

        protected override void OnDispose()
        {
            CancelLaser();
        }

        private void ThinkOrbit()
        {
            KeepRangeFromPlayer(MinRange, MaxRange, MoveSpeed);
            if (cooldown > 0f)
            {
                return;
            }

            if (!EnemyLaserCap.TryClaim(Field, 1, EnemyLaserCap.PrimaryLimit, EnemyLaserCap.PrimaryStagger))
            {
                cooldown = RetrySeconds;
                return;
            }

            BeginCharge();
        }

        private void BeginCharge()
        {
            Stop();
            FacePlayer();
            beamAngle = Field.Danmaku.AngleTo(Eyes);
            LaserShot shot = LaserShot.Of(DanmakuTint.Red, Eyes, beamAngle, BeamWidth)
                .Fixed()
                .Timed(WarningSeconds, ChargeSeconds, SustainSeconds, FadeSeconds)
                .Hurting(BeamDamage)
                .Marked()
                .From(this);
            laserHandle = Field.Lasers.Charge(shot);
            if (laserHandle == LaserField.InvalidHandle)
            {
                cooldown = RetrySeconds;
                return;
            }

            state = BearState.Charge;
            Enter();
        }

        private void ThinkCharge()
        {
            Stop();
            if (!Field.Lasers.IsAlive(laserHandle))
            {
                EnterSmoke();
                return;
            }

            if (Field.Lasers.IsFiring(laserHandle))
            {
                BeginFire();
                return;
            }

            if (StateTime < WarningSeconds + ChargeSeconds - LockLead)
            {
                FacePlayer();
                beamAngle = Field.Danmaku.AngleTo(Eyes);
            }

            Field.Lasers.Move(laserHandle, Eyes, beamAngle);
        }

        private void BeginFire()
        {
            Field.Lasers.Move(laserHandle, Eyes, beamAngle);
            midPulsed = false;
            DanmakuField danmaku = Field.Danmaku;
            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Yellow, Eyes, danmaku.AngleTo(Eyes), BurstStarSpeed), danmaku.Scaled(BurstRingCount));
            state = BearState.Fire;
            Enter();
        }

        private void ThinkFire(float deltaTime)
        {
            Stop();
            if (!Field.Lasers.IsFiring(laserHandle))
            {
                EnterSmoke();
                return;
            }

            beamAngle = Mathf.MoveTowardsAngle(beamAngle, Field.Danmaku.AngleTo(Eyes), TrackDegreesPerSecond * deltaTime);
            Field.Lasers.Move(laserHandle, Eyes, beamAngle);
            if (!midPulsed && StateTime >= MidFirePulseAt)
            {
                midPulsed = true;
                DanmakuField danmaku = Field.Danmaku;
                float aim = danmaku.AngleTo(Eyes);
                danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Orange, Eyes, aim, FlankPelletSpeed), danmaku.Scaled(4), 54f);
            }
        }

        private void ThinkSmoke()
        {
            Stop();
            if (StateTime >= SmokeSeconds)
            {
                cooldown = Cooldown;
                state = BearState.Orbit;
                Enter();
            }
        }

        private void EnterSmoke()
        {
            state = BearState.Smoke;
            Enter();
        }

        private void CancelLaser()
        {
            Field.Lasers.Cancel(laserHandle);
            laserHandle = LaserField.InvalidHandle;
        }
    }
}
