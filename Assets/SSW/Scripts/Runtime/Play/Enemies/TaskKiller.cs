using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class TaskKiller : BodyEnemy
    {
        private const int MaxHealth = 30;
        private const int Reward = 3;
        private const float MinRange = 150f;
        private const float MaxRange = 240f;
        private const float OrbitSpeed = 48f;
        private const float RecoverOrbitScale = 0.6f;
        private const float HoverHeight = 3f;
        private const float BobSpeed = 3f;
        private const float WatchSeconds = 3.4f;
        private const float RetrySeconds = 0.45f;
        private const float WarningSeconds = 0.65f;
        private const float ChargeSeconds = 0.55f;
        private const float LockLead = 0.28f;
        private const float SustainSeconds = 0.24f;
        private const float FadeSeconds = 0.14f;
        private const float RecoverSeconds = 1f;
        private const float BeamWidth = 6f;
        private const int BeamDamage = 16;
        private const int ArrowFanCount = 5;
        private const float ArrowSpread = 34f;
        private const float ArrowSpeed = 115f;
        private const int ArrowDamage = 7;
        private const int FollowRiceCount = 3;
        private const float FollowSpread = 22f;
        private const float FollowSpeed = 78f;
        private const float TextRise = 12f;
        private const string ShotText = "작업 끝내기!";
        private static readonly Color ShotTextColor = new Color32(0xFF, 0x50, 0x50, 0xFF);

        private TaskState state = TaskState.Watch;
        private int laserHandle = LaserField.InvalidHandle;
        private float watchSeconds;
        private float aimAngle = 180f;

        public TaskKiller(Playfield field, Vector2 feet, float phase)
            : base(field, "TaskKiller", new Vector2(16f, 16f), feet, MaxHealth, -1)
        {
            watchSeconds = WatchSeconds * 0.5f + Mathf.Repeat(phase, WatchSeconds * 0.5f);
        }

        private enum TaskState
        {
            Watch,
            Aim,
            Fire,
            Recover
        }

        public override int Bounty => Reward;

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, -HoverHeight - Mathf.Round(Mathf.Sin(Clock.Time * BobSpeed)));

        private Vector2 Muzzle => Body.Center + new Vector2(0f, -HoverHeight);

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case TaskState.Watch:
                    ThinkWatch();
                    break;
                case TaskState.Aim:
                    ThinkAim();
                    break;
                case TaskState.Fire:
                    ThinkFire();
                    break;
                case TaskState.Recover:
                    ThinkRecover();
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == TaskState.Aim || state == TaskState.Fire ? Clock.Loop(sprites.TaskAim, 12f) : Clock.Loop(sprites.TaskIdle, 4f);
        }

        protected override void OnDefeated()
        {
            CancelLaser();
        }

        protected override void OnDispose()
        {
            CancelLaser();
        }

        private void ThinkWatch()
        {
            KeepRangeFromPlayer(MinRange, MaxRange, OrbitSpeed);
            if (StateTime < watchSeconds)
            {
                return;
            }

            if (!EnemyLaserCap.TryClaim(Field, 1, EnemyLaserCap.PrimaryLimit, EnemyLaserCap.PrimaryStagger))
            {
                watchSeconds = StateTime + RetrySeconds;
                return;
            }

            BeginAim();
        }

        private void BeginAim()
        {
            Stop();
            FacePlayer();
            aimAngle = Field.Danmaku.AngleTo(Muzzle);
            LaserShot shot = LaserShot.Of(DanmakuTint.Red, Muzzle, aimAngle, BeamWidth)
                .Aimed(LockLead)
                .Timed(WarningSeconds, ChargeSeconds, SustainSeconds, FadeSeconds)
                .Hurting(BeamDamage)
                .Marked()
                .From(this);
            laserHandle = Field.Lasers.Charge(shot);
            if (laserHandle == LaserField.InvalidHandle)
            {
                watchSeconds = StateTime + RetrySeconds;
                return;
            }

            Switch(TaskState.Aim);
            Field.Play(UiSound.Warning);
        }

        private void ThinkAim()
        {
            Stop();
            if (!Field.Lasers.IsAlive(laserHandle))
            {
                Switch(TaskState.Recover);
                return;
            }

            Field.Lasers.Move(laserHandle, Muzzle);
            if (Field.Lasers.IsFiring(laserHandle))
            {
                BeginFire();
                return;
            }

            if (StateTime < WarningSeconds + ChargeSeconds - LockLead)
            {
                FacePlayer();
                aimAngle = Field.Danmaku.AngleTo(Muzzle);
            }
        }

        private void BeginFire()
        {
            Switch(TaskState.Fire);
            DanmakuField danmaku = Field.Danmaku;
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, Muzzle, aimAngle, ArrowSpeed).Hurting(ArrowDamage), danmaku.Scaled(ArrowFanCount), ArrowSpread);
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, Muzzle, aimAngle, FollowSpeed), danmaku.Scaled(FollowRiceCount), FollowSpread);
            Field.Numbers.Show(Muzzle + new Vector2(0f, -TextRise), ShotText, ShotTextColor);
        }

        private void ThinkFire()
        {
            Stop();
            Field.Lasers.Move(laserHandle, Muzzle);
            if (!Field.Lasers.IsFiring(laserHandle))
            {
                Switch(TaskState.Recover);
            }
        }

        private void ThinkRecover()
        {
            KeepRangeFromPlayer(MinRange, MaxRange, OrbitSpeed * RecoverOrbitScale);
            if (StateTime >= RecoverSeconds)
            {
                watchSeconds = WatchSeconds;
                Switch(TaskState.Watch);
            }
        }

        private void Switch(TaskState next)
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
