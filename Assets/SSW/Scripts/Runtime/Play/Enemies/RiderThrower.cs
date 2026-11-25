using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class RiderThrower : BodyEnemy
    {
        private const int MaxHealth = 30;
        private const float WalkSpeed = 30f;
        private const float SightRange = 190f;
        private const float KeepDistance = 70f;
        private const float WindupSeconds = 0.45f;
        private const float RestSeconds = 3f;
        private const float ThrowCooldown = 5f;
        private const float ThrowClearance = 34f;

        private RiderState state = RiderState.Walk;
        private float cooldown = 1.2f;

        public RiderThrower(Playfield field, Vector2 feet, int facing)
            : base(field, "Rider", new Vector2(14f, 18f), feet, MaxHealth, facing)
        {
        }

        private enum RiderState
        {
            Walk,
            Windup,
            Rest
        }

        protected override void Think(float deltaTime)
        {
            cooldown -= deltaTime;
            switch (state)
            {
                case RiderState.Walk:
                    Walk();
                    break;
                case RiderState.Windup:
                    Stop();
                    FacePlayer();
                    if (StateTime >= WindupSeconds)
                    {
                        Throw();
                    }

                    break;
                case RiderState.Rest:
                    Stop();
                    if (StateTime >= RestSeconds)
                    {
                        state = RiderState.Walk;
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
                case RiderState.Windup:
                    return Clock.Once(sprites.RiderThrow, sprites.RiderThrow.Count / WindupSeconds);
                case RiderState.Rest:
                    return sprites.RiderWalk[0];
                default:
                    return Mathf.Abs(Body.Velocity.x) > 1f ? Clock.Loop(sprites.RiderWalk, 8f) : sprites.RiderWalk[0];
            }
        }

        protected override void OnHurt(Hit hit)
        {
            Knock(hit, 90f, -100f);
        }

        private void Walk()
        {
            float distance = Mathf.Abs(ToPlayer.x);
            if (distance > KeepDistance)
            {
                WalkToward(Player.Body.Feet.x, WalkSpeed);
            }
            else
            {
                Stop();
                FacePlayer();
            }

            if (cooldown <= 0f && Body.Grounded && distance <= SightRange)
            {
                state = RiderState.Windup;
                Enter();
            }
        }

        private void Throw()
        {
            Vector2 from = Body.Center + new Vector2(Facing * 4f, -8f);
            Vector2 velocity = LeapPlanner.LaunchVelocity(from, Player.Body.Center, LobbedCode.Gravity, ThrowClearance);
            Field.Spawn(new LobbedCode(Field, from, velocity));
            Field.Play(UiSound.Dash);
            cooldown = ThrowCooldown;
            state = RiderState.Rest;
            Enter();
        }
    }
}
