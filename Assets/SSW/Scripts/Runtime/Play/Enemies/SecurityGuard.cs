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
        private const float FastRiceSpeed = 108f;
        private const float SlowRiceSpeed = 80f;
        private const float RingOrbSpeed = 64f;
        private const float HoverHeight = 3f;
        private const int LaserCadence = 3;
        private const float LaserWidth = 7f;
        private const float LaserLength = 190f;
        private const float LaserLockLead = 0.22f;
        private const float LaserWarnSeconds = 0.32f;
        private const float LaserChargeSeconds = 0.48f;
        private const float LaserSustainSeconds = 0.45f;
        private const float LaserFadeSeconds = 0.16f;
        private const int LaserDamage = 10;

        private GuardState state = GuardState.Watch;
        private int laserHandle = LaserField.InvalidHandle;
        private float fireTimer;
        private int volleyIndex;

        public SecurityGuard(Playfield field, Vector2 feet, float phase)
            : base(field, "SecurityGuard", new Vector2(16f, 16f), feet, MaxHealth, -1)
        {
            fireTimer = FireCooldown * 0.4f + phase * 0.4f;
        }

        private enum GuardState
        {
            Watch,
            Telegraph,
            LaserCharge,
            LaserFire,
            Recover
        }

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, -HoverHeight - Mathf.Round(Mathf.Sin(Clock.Time * 3f)));

        private Vector2 Muzzle => Body.Center + new Vector2(Facing * 6f, -HoverHeight);

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case GuardState.Watch:
                    ThinkWatch(deltaTime);
                    break;
                case GuardState.Telegraph:
                    Stop();
                    FacePlayer();
                    if (StateTime >= TelegraphSeconds)
                    {
                        Fire();
                    }

                    break;
                case GuardState.LaserCharge:
                    ThinkLaserCharge();
                    break;
                case GuardState.LaserFire:
                    ThinkLaserFire();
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
            bool alert = state == GuardState.Telegraph || state == GuardState.LaserCharge || state == GuardState.LaserFire;
            return alert ? Clock.Loop(sprites.GuardAlert, 12f) : Clock.Loop(sprites.GuardIdle, 3f);
        }

        protected override void OnDefeated()
        {
            CancelLaser();
        }

        protected override void OnDispose()
        {
            CancelLaser();
        }

        private void ThinkWatch(float deltaTime)
        {
            KeepRangeFromPlayer(95f, 165f, OrbitSpeed);
            fireTimer -= deltaTime;
            if (fireTimer > 0f)
            {
                return;
            }

            if ((volleyIndex + 1) % LaserCadence == 0 && TryBeginLaser())
            {
                return;
            }

            state = GuardState.Telegraph;
            Enter();
        }

        private bool TryBeginLaser()
        {
            if (!EnemyLaserCap.TryClaim(Field, 1, EnemyLaserCap.SecondaryLimit, EnemyLaserCap.SecondaryStagger))
            {
                return false;
            }

            Stop();
            FacePlayer();
            Vector2 muzzle = Muzzle;
            LaserShot shot = LaserShot.Of(DanmakuTint.Yellow, muzzle, Field.Danmaku.AngleTo(muzzle), LaserWidth)
                .Reaching(LaserLength)
                .Aimed(LaserLockLead)
                .Timed(LaserWarnSeconds, LaserChargeSeconds, LaserSustainSeconds, LaserFadeSeconds)
                .Hurting(LaserDamage)
                .Marked();
            laserHandle = Field.Lasers.Charge(shot);
            if (laserHandle == LaserField.InvalidHandle)
            {
                return false;
            }

            volleyIndex++;
            state = GuardState.LaserCharge;
            Enter();
            return true;
        }

        private void ThinkLaserCharge()
        {
            Stop();
            if (!Field.Lasers.IsAlive(laserHandle))
            {
                state = GuardState.Recover;
                Enter();
                return;
            }

            Field.Lasers.Move(laserHandle, Muzzle);
            if (Field.Lasers.IsFiring(laserHandle))
            {
                state = GuardState.LaserFire;
                Enter();
                return;
            }

            if (StateTime < LaserWarnSeconds + LaserChargeSeconds - LaserLockLead)
            {
                FacePlayer();
                Field.Lasers.Move(laserHandle, Muzzle);
            }
        }

        private void ThinkLaserFire()
        {
            Stop();
            Field.Lasers.Move(laserHandle, Muzzle);
            if (!Field.Lasers.IsFiring(laserHandle))
            {
                state = GuardState.Recover;
                Enter();
            }
        }

        private void Fire()
        {
            Vector2 muzzle = Muzzle;
            DanmakuField danmaku = Field.Danmaku;
            float aim = danmaku.AngleTo(muzzle);
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Red, muzzle, aim, FastRiceSpeed), danmaku.Scaled(5), 44f);
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, muzzle, aim, SlowRiceSpeed), danmaku.Scaled(4), 36f);
            float ringOffset = volleyIndex++ % 2 == 0 ? 22.5f : 0f;
            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Yellow, muzzle, aim + ringOffset, RingOrbSpeed), danmaku.Scaled(8));

            Field.Play(UiSound.Shoot);
            state = GuardState.Recover;
            Enter();
        }

        private void CancelLaser()
        {
            Field.Lasers.Cancel(laserHandle);
            laserHandle = LaserField.InvalidHandle;
        }
    }
}
