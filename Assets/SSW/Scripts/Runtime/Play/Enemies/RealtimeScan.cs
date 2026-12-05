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
        private const float WarmSeconds = 0.9f;
        private const float SweepSeconds = 3.2f;
        private const float CoolSeconds = 1.5f;
        private const float StartOffsetDegrees = 60f;
        private const float WarmDegreesPerSecond = 18f;
        private const float SweepDegreesPerSecond = 70f;
        private const float BeamThickness = 5f;
        private const int TickDamage = 8;
        private const float DamageTickSeconds = 0.35f;
        private static readonly Color GuideColor = new Color(1f, 0.6f, 0.2f, 0.35f);
        private static readonly Color BeamColor = new Color(1f, 0.45f, 0.1f, 1f);

        private readonly EnemyBeam beam;
        private ScanState state = ScanState.Idle;
        private float idleSeconds;
        private float startAngle;
        private float sweepAngle;
        private float turn = 1f;
        private float damageTimer;

        public RealtimeScan(Playfield field, Vector2 feet, float phase)
            : base(field, "RealtimeScan", new Vector2(18f, 18f), feet, MaxHealth, -1)
        {
            beam = new EnemyBeam(field, "ScanBeam");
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
                    FacePlayer();
                    if (StateTime >= idleSeconds)
                    {
                        BeginWarm();
                    }

                    break;
                case ScanState.Warm:
                    float warmAngle = startAngle - turn * WarmDegreesPerSecond * (WarmSeconds - StateTime);
                    beam.Guide(Muzzle, Direction(warmAngle), GuideColor);
                    if (StateTime >= WarmSeconds)
                    {
                        BeginSweep();
                    }

                    break;
                case ScanState.Sweep:
                    SweepBeam(deltaTime);
                    break;
                case ScanState.Cool:
                    if (StateTime >= CoolSeconds)
                    {
                        idleSeconds = IdleSeconds;
                        Switch(ScanState.Idle);
                    }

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
            beam.Hide();
        }

        protected override void OnDispose()
        {
            beam.Destroy();
        }

        private static Vector2 Direction(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        private void BeginWarm()
        {
            Vector2 toPlayer = Player.Body.Center - Muzzle;
            turn = Random.value < 0.5f ? 1f : -1f;
            startAngle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg - turn * StartOffsetDegrees;
            Switch(ScanState.Warm);
            Field.Play(UiSound.Warning);
        }

        private void BeginSweep()
        {
            sweepAngle = startAngle;
            damageTimer = 0f;
            Switch(ScanState.Sweep);
            Field.Play(UiSound.Shockwave);
        }

        private void SweepBeam(float deltaTime)
        {
            sweepAngle += turn * SweepDegreesPerSecond * deltaTime;
            Vector2 direction = Direction(sweepAngle);
            Facing = direction.x >= 0f ? 1 : -1;
            bool touching = beam.Fire(Muzzle, direction, BeamThickness, BeamColor, deltaTime);
            damageTimer -= deltaTime;
            if (touching && damageTimer <= 0f)
            {
                damageTimer = DamageTickSeconds;
                Player.TakeDamage(TickDamage, Muzzle);
            }

            beam.ReflectInto(this, Muzzle, deltaTime);
            if (IsDefeated)
            {
                return;
            }

            if (StateTime >= SweepSeconds)
            {
                beam.Hide();
                Switch(ScanState.Cool);
            }
        }

        private void Switch(ScanState next)
        {
            state = next;
            Enter();
        }
    }
}
