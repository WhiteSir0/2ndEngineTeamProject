using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class StudioCharger : BodyEnemy
    {
        private const int MaxHealth = 30;
        private const float WalkSpeed = 40f;
        private const float TriggerRange = 90f;
        private const float WindupSeconds = 0.35f;
        private const float DashSpeed = 230f;
        private const float DashSeconds = 0.3f;
        private const float RestSeconds = 2f;
        private const float DashCooldown = 3f;
        private const int DashDamage = 10;
        private const int SpillCount = 2;
        private const float LeapCooldown = 1.6f;
        private const float LeapTimeout = 2.5f;
        private const float MaxLeapRise = 240f;
        private const float MaxLeapRun = 90f;
        private const float LeapClearance = 14f;

        private StudioState state = StudioState.Walk;
        private float cooldown = 0.8f;
        private float leapCooldown;
        private int spilled;
        private bool landed;

        public StudioCharger(Playfield field, Vector2 feet, int facing)
            : base(field, "Studio", new Vector2(16f, 16f), feet, MaxHealth, facing)
        {
        }

        private enum StudioState
        {
            Walk,
            Windup,
            Dash,
            Rest,
            Leap
        }

        protected override void Think(float deltaTime)
        {
            cooldown -= deltaTime;
            leapCooldown -= deltaTime;
            switch (state)
            {
                case StudioState.Walk:
                    WalkToward(Player.Body.Feet.x, WalkSpeed);
                    if (cooldown <= 0f && Body.Grounded && Mathf.Abs(ToPlayer.x) <= TriggerRange && MeleeReach.SharesLevel(Body.Bounds, Player.Hurtbox))
                    {
                        state = StudioState.Windup;
                        Enter();
                    }
                    else if (leapCooldown <= 0f && TryLeapToPlayer())
                    {
                        state = StudioState.Leap;
                        Enter();
                    }

                    break;
                case StudioState.Leap:
                    if ((Body.Grounded && StateTime > 0.05f) || StateTime >= LeapTimeout)
                    {
                        leapCooldown = LeapCooldown;
                        state = StudioState.Walk;
                        Enter();
                    }

                    break;
                case StudioState.Windup:
                    Stop();
                    if (StateTime >= WindupSeconds)
                    {
                        spilled = 0;
                        landed = false;
                        state = StudioState.Dash;
                        Enter();
                        Field.Play(UiSound.Dash);
                    }

                    break;
                case StudioState.Dash:
                    Dash();
                    break;
                case StudioState.Rest:
                    Body.Velocity = new Vector2(Mathf.MoveTowards(Body.Velocity.x, 0f, 900f * deltaTime), Body.Velocity.y);
                    if (StateTime >= RestSeconds)
                    {
                        cooldown = DashCooldown - RestSeconds;
                        state = StudioState.Walk;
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
                case StudioState.Windup:
                case StudioState.Leap:
                    return sprites.StudioDash[0];
                case StudioState.Dash:
                    return Clock.Loop(sprites.StudioDash, 14f);
                case StudioState.Rest:
                    return sprites.StudioWalk[0];
                default:
                    return Clock.Loop(sprites.StudioWalk, 9f);
            }
        }

        private bool TryLeapToPlayer()
        {
            if (!Body.Grounded || !Player.Body.Grounded || !MeleeReach.IsAbove(Body.Bounds, Player.Hurtbox))
            {
                return false;
            }

            if (!LeapPlanner.TryPickLanding(Field.World.Surfaces, Body.Feet, Player.Body.Feet, MaxLeapRise, MaxLeapRun, out Vector2 landing))
            {
                return false;
            }

            Vector2 velocity = LeapPlanner.LaunchVelocity(Body.Feet, landing, PlatformWorld.Gravity, LeapClearance);
            Field.Effects.Play(Field.Sprites.FxDust, Body.Feet + new Vector2(0f, -4f), 16f);
            Body.Detach();
            Body.Velocity = velocity;
            Facing = velocity.x >= 0f ? 1 : -1;
            return true;
        }

        protected override void OnHurt(Hit hit)
        {
            if (state == StudioState.Dash)
            {
                return;
            }

            Knock(hit, 100f, -110f);
            if (state == StudioState.Leap)
            {
                state = StudioState.Walk;
                Enter();
            }
        }

        private void Dash()
        {
            Body.Velocity = new Vector2(Facing * DashSpeed, Body.Velocity.y);
            if (Body.Grounded && spilled < SpillCount && StateTime >= DashSeconds * (spilled + 0.5f) / SpillCount)
            {
                spilled++;
                Field.Spawn(new CodeSpill(Field, Body.Feet - new Vector2(Facing * 6f, 0f)));
            }

            if (!landed && Body.Bounds.Overlaps(Player.Hurtbox))
            {
                landed = true;
                Player.TakeDamage(DashDamage, Body.Center);
            }

            if (StateTime >= DashSeconds || Body.HitWall)
            {
                state = StudioState.Rest;
                Enter();
            }
        }
    }
}
