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
        private const float AimSeconds = 1.1f;
        private const float TrackSeconds = 0.75f;
        private const float FireSeconds = 0.3f;
        private const float RecoverSeconds = 1f;
        private const float TrackBlinkRate = 8f;
        private const float LockBlinkRate = 22f;
        private const float BeamThickness = 7f;
        private const int BeamDamage = 16;
        private const float ShakeAmplitude = 1.6f;
        private const float ShakeSeconds = 0.12f;
        private const float TextRise = 12f;
        private const string ShotText = "작업 끝내기!";
        private static readonly Color GuideColor = new Color(1f, 0.2f, 0.2f, 0.6f);
        private static readonly Color BeamColor = new Color(1f, 0.15f, 0.15f, 1f);
        private static readonly Color ShotTextColor = new Color32(0xFF, 0x50, 0x50, 0xFF);

        private readonly EnemyBeam beam;
        private TaskState state = TaskState.Watch;
        private Vector2 aim = Vector2.left;
        private float watchSeconds;
        private bool shotLanded;

        public TaskKiller(Playfield field, Vector2 feet, float phase)
            : base(field, "TaskKiller", new Vector2(16f, 16f), feet, MaxHealth, -1)
        {
            beam = new EnemyBeam(field, "TaskKillerBeam");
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
                    KeepRangeFromPlayer(MinRange, MaxRange, OrbitSpeed);
                    if (StateTime >= watchSeconds)
                    {
                        Switch(TaskState.Aim);
                        Field.Play(UiSound.Alarm);
                    }

                    break;
                case TaskState.Aim:
                    Stop();
                    TakeAim();
                    if (StateTime >= AimSeconds)
                    {
                        BeginFire();
                    }

                    break;
                case TaskState.Fire:
                    Stop();
                    FireBeam(deltaTime);
                    break;
                case TaskState.Recover:
                    KeepRangeFromPlayer(MinRange, MaxRange, OrbitSpeed * RecoverOrbitScale);
                    if (StateTime >= RecoverSeconds)
                    {
                        watchSeconds = WatchSeconds;
                        Switch(TaskState.Watch);
                    }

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
            beam.Hide();
        }

        protected override void OnDispose()
        {
            beam.Destroy();
        }

        private void TakeAim()
        {
            bool tracking = StateTime < TrackSeconds;
            if (tracking)
            {
                FacePlayer();
                aim = (Player.Body.Center - Muzzle).normalized;
            }

            float blinkRate = tracking ? TrackBlinkRate : LockBlinkRate;
            beam.Guide(Muzzle, aim, Mathf.FloorToInt(StateTime * blinkRate) % 2 == 0 ? GuideColor : Color.clear);
        }

        private void BeginFire()
        {
            shotLanded = false;
            Switch(TaskState.Fire);
            Field.Play(UiSound.Shockwave);
            Field.Shake(ShakeAmplitude, ShakeSeconds);
            Field.Numbers.Show(Muzzle + new Vector2(0f, -TextRise), ShotText, ShotTextColor);
        }

        private void FireBeam(float deltaTime)
        {
            bool touching = beam.Fire(Muzzle, aim, BeamThickness, BeamColor, deltaTime);
            if (touching && !shotLanded)
            {
                shotLanded = true;
                Player.TakeDamage(BeamDamage, Muzzle);
            }

            beam.ReflectInto(this, Muzzle, deltaTime);
            if (IsDefeated)
            {
                return;
            }

            if (StateTime >= FireSeconds)
            {
                beam.Hide();
                Switch(TaskState.Recover);
            }
        }

        private void Switch(TaskState next)
        {
            state = next;
            Enter();
        }
    }
}
