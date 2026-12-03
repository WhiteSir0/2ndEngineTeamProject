using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class LaserBear : BodyEnemy
    {
        private const int MaxHealth = 40;
        private const float WalkSpeed = 22f;
        private const float StopRange = 150f;
        private const float ChargeSeconds = 1f;
        private const float FireSeconds = 0.9f;
        private const float SmokeSeconds = 2f;
        private const float Cooldown = 3f;
        private const float TrackDegreesPerSecond = 55f;
        private const float BeamLength = 760f;
        private const float BeamThickness = 4f;
        private const int BeamDamage = 12;
        private static readonly Color AimColor = new Color(1f, 0.25f, 0.25f, 0.55f);
        private static readonly Color BeamColor = new Color(1f, 0.2f, 0.2f, 1f);
        private static readonly Color BeamCore = new Color(1f, 0.9f, 0.8f, 1f);

        private readonly BeamView beam;
        private readonly BeamView core;
        private BearState state = BearState.Walk;
        private Vector2 aim = Vector2.left;
        private float cooldown = 1f;

        public LaserBear(Playfield field, Vector2 feet, int facing)
            : base(field, "LaserBear", new Vector2(16f, 18f), feet, MaxHealth, facing)
        {
            beam = new BeamView(field.ActorRoot, "BearBeam");
            core = new BeamView(field.ActorRoot, "BearBeamCore");
        }

        private enum BearState
        {
            Walk,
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
                case BearState.Walk:
                    Walk();
                    break;
                case BearState.Charge:
                    Stop();
                    FacePlayer();
                    aim = (Player.Body.Center - Eyes).normalized;
                    beam.Show(Eyes, Eyes + aim * BeamLength, 1f, Mathf.FloorToInt(StateTime * 14f) % 2 == 0 ? AimColor : Color.clear);
                    if (StateTime >= ChargeSeconds)
                    {
                        state = BearState.Fire;
                        Enter();
                        Field.Play(UiSound.Shockwave);
                    }

                    break;
                case BearState.Fire:
                    Stop();
                    Fire(deltaTime);
                    break;
                case BearState.Smoke:
                    Stop();
                    if (StateTime >= SmokeSeconds)
                    {
                        cooldown = Cooldown;
                        state = BearState.Walk;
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
                    return Mathf.Abs(Body.Velocity.x) > 1f ? Clock.Loop(sprites.BearIdle, 5f) : sprites.BearIdle[0];
            }
        }

        protected override void OnDefeated()
        {
            HideBeams();
        }

        protected override void OnDispose()
        {
            beam.Destroy();
            core.Destroy();
        }

        private void Walk()
        {
            if (Mathf.Abs(ToPlayer.x) > StopRange)
            {
                WalkToward(Player.Body.Feet.x, WalkSpeed);
            }
            else
            {
                Stop();
                FacePlayer();
            }

            if (cooldown <= 0f && Body.Grounded)
            {
                state = BearState.Charge;
                Enter();
                Field.Play(UiSound.Alarm);
            }
        }

        private void Fire(float deltaTime)
        {
            aim = BeamMath.Rotate(aim, Player.Body.Center - Eyes, TrackDegreesPerSecond * deltaTime);
            Vector2 from = Eyes;
            Vector2 to = from + aim * Field.Infection.ClipBeam(from, aim, BeamLength, deltaTime);
            beam.Show(from, to, BeamThickness, BeamColor);
            core.Show(from, to, 2f, BeamCore);
            if (!Player.IsInvulnerable && BeamMath.SegmentHitsRect(from, to, Player.Hurtbox, BeamThickness * 0.5f))
            {
                Player.TakeDamage(BeamDamage, from);
            }

            if (StateTime >= FireSeconds)
            {
                HideBeams();
                state = BearState.Smoke;
                Enter();
            }
        }

        private void HideBeams()
        {
            beam.Hide();
            core.Hide();
        }
    }
}
