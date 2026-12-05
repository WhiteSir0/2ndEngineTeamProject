using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class RealtimeScan : BodyEnemy
    {
        private const int MaxHealth = 44;
        private const int Reward = 4;
        private const float HoverHeight = 4f;
        private const float BobSpeed = 2.5f;
        private const float IdleSeconds = 2.6f;
        private const float RetrySeconds = 0.5f;
        private const float WarningSeconds = 0.42f;
        private const float ChargeSeconds = 0.58f;
        private const float SustainSeconds = 2.8f;
        private const float FadeSeconds = 0.22f;
        private const float CoolSeconds = 1.5f;
        private const float StartOffsetDegrees = 60f;
        private const float SweepDegreesPerSecond = 68f;
        private const float SpinRampSeconds = 0.3f;
        private const float BeamWidth = 8f;
        private const int BeamDamage = 10;
        private const float ShedInterval = 0.42f;
        private const float ShedRiceSpeed = 58f;
        private const float ShedBackSpeed = 66f;
        private const int EndRingCount = 8;
        private const float EndRingSpeed = 64f;

        private ScanState state = ScanState.Idle;
        private int laserHandle = LaserField.InvalidHandle;
        private float idleSeconds;
        private float startAngle;
        private float sweepAngle;
        private float spinSpeed;
        private float turn = 1f;
        private float shedTimer;

        public RealtimeScan(Playfield field, Vector2 feet, float phase)
            : base(field, "RealtimeScan", new Vector2(18f, 18f), feet, MaxHealth, -1)
        {
            idleSeconds = IdleSeconds * 0.5f + Mathf.Repeat(phase, IdleSeconds * 0.5f);
        }

        private enum ScanState
        {
            Idle,
            Warm,
            Sweep,
            Cool
        }

        public override int Bounty => Reward;

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, -HoverHeight - Mathf.Round(Mathf.Sin(Clock.Time * BobSpeed)));

        private Vector2 Muzzle => Body.Center + new Vector2(0f, -HoverHeight);

        protected override void Think(float deltaTime)
        {
            Stop();
            switch (state)
            {
                case ScanState.Idle:
                    ThinkIdle();
                    break;
                case ScanState.Warm:
                    ThinkWarm();
                    break;
                case ScanState.Sweep:
                    ThinkSweep(deltaTime);
                    break;
                case ScanState.Cool:
                    ThinkCool();
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == ScanState.Warm || state == ScanState.Sweep ? Clock.Loop(sprites.ScanFire, 10f) : Clock.Loop(sprites.ScanIdle, 4f);
        }

        protected override void OnDefeated()
        {
            CancelLaser();
        }

        protected override void OnDispose()
        {
            CancelLaser();
        }

        private void ThinkIdle()
        {
            FacePlayer();
            if (StateTime < idleSeconds)
            {
                return;
            }

            if (!EnemyLaserCap.TryClaim(Field, 1, EnemyLaserCap.PrimaryLimit, EnemyLaserCap.PrimaryStagger))
            {
                idleSeconds = StateTime + RetrySeconds;
                return;
            }

            BeginWarm();
        }

        private void BeginWarm()
        {
            turn = Random.value < 0.5f ? 1f : -1f;
            startAngle = Field.Danmaku.AngleTo(Muzzle) - turn * StartOffsetDegrees;
            LaserShot shot = LaserShot.Of(DanmakuTint.Orange, Muzzle, startAngle, BeamWidth)
                .Spinning(turn * SweepDegreesPerSecond)
                .Timed(WarningSeconds, ChargeSeconds, SustainSeconds, FadeSeconds)
                .Hurting(BeamDamage)
                .Marked()
                .From(this);
            laserHandle = Field.Lasers.Charge(shot);
            if (laserHandle == LaserField.InvalidHandle)
            {
                idleSeconds = StateTime + RetrySeconds;
                return;
            }

            Switch(ScanState.Warm);
            Field.Play(UiSound.Warning);
        }

        private void ThinkWarm()
        {
            if (!Field.Lasers.IsAlive(laserHandle))
            {
                Switch(ScanState.Cool);
                return;
            }

            Field.Lasers.Move(laserHandle, Muzzle);
            if (Field.Lasers.IsFiring(laserHandle))
            {
                BeginSweep();
            }
        }

        private void BeginSweep()
        {
            sweepAngle = startAngle;
            spinSpeed = 0f;
            shedTimer = ShedInterval * 0.5f;
            Switch(ScanState.Sweep);
        }

        private void ThinkSweep(float deltaTime)
        {
            Field.Lasers.Move(laserHandle, Muzzle);
            if (!Field.Lasers.IsFiring(laserHandle))
            {
                DanmakuField endDanmaku = Field.Danmaku;
                endDanmaku.Ring(DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Orange, Muzzle, sweepAngle, EndRingSpeed), endDanmaku.Scaled(EndRingCount));
                Switch(ScanState.Cool);
                return;
            }

            float targetSpin = turn * SweepDegreesPerSecond;
            spinSpeed = Mathf.MoveTowards(spinSpeed, targetSpin, SweepDegreesPerSecond * deltaTime / SpinRampSeconds);
            sweepAngle += spinSpeed * deltaTime;
            Facing = Mathf.Cos(sweepAngle * Mathf.Deg2Rad) >= 0f ? 1 : -1;
            shedTimer -= deltaTime;
            if (shedTimer <= 0f)
            {
                shedTimer += ShedInterval;
                DanmakuField danmaku = Field.Danmaku;
                danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, Muzzle, sweepAngle + 90f, ShedRiceSpeed), danmaku.Scaled(2));
                danmaku.Fire(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, Muzzle, sweepAngle + 180f, ShedBackSpeed));
            }
        }

        private void ThinkCool()
        {
            if (StateTime >= CoolSeconds)
            {
                idleSeconds = IdleSeconds;
                Switch(ScanState.Idle);
            }
        }

        private void Switch(ScanState next)
        {
            state = next;
            Enter();
        }

        private void CancelLaser()
        {
            Field.Lasers.Cancel(laserHandle);
            laserHandle = LaserField.InvalidHandle;
        }
    }
}
