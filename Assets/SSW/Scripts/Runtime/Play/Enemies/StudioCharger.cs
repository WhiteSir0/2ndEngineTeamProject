using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class StudioCharger : BodyEnemy
    {
        private const int MaxHealth = 32;
        private const float ChaseSpeed = 58f;
        private const float TriggerRange = 135f;
        private const float WindupSeconds = 0.34f;
        private const float DashSpeed = 270f;
        private const float DashSeconds = 0.34f;
        private const float RestSeconds = 0.9f;
        private const float DashCooldown = 1.9f;
        private const int DashDamage = 10;
        private const int SpillCount = 3;
        private const int EndFanCount = 6;
        private const float EndFanSpread = 92f;
        private const float EndArrowSpeed = 76f;

        private StudioState state = StudioState.Chase;
        private Vector2 dashDir = Vector2.right;
        private float cooldown = 0.6f;
        private int spilled;
        private bool landed;

        public StudioCharger(Playfield field, Vector2 feet, int facing)
            : base(field, "Studio", new Vector2(16f, 16f), feet, MaxHealth, facing)
        {
        }

        private enum StudioState
        {
            Chase,
            Windup,
            Dash,
            Rest
        }

        protected override void Think(float deltaTime)
        {
            cooldown -= deltaTime;
            switch (state)
            {
                case StudioState.Chase:
                    MoveTowardPlayer(ChaseSpeed);
                    if (cooldown <= 0f && ToPlayer.magnitude <= TriggerRange)
                    {
                        dashDir = ToPlayer.sqrMagnitude > 0.01f ? ToPlayer.normalized : new Vector2(Facing, 0f);
                        state = StudioState.Windup;
                        Enter();
                    }

                    break;
                case StudioState.Windup:
                    Stop();
                    FacePlayer();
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
                    Body.Velocity = Vector2.MoveTowards(Body.Velocity, Vector2.zero, 850f * deltaTime);
                    if (StateTime >= RestSeconds)
                    {
                        cooldown = DashCooldown - RestSeconds;
                        state = StudioState.Chase;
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
                    return sprites.StudioDash[0];
                case StudioState.Dash:
                    return Clock.Loop(sprites.StudioDash, 14f);
                case StudioState.Rest:
                    return sprites.StudioWalk[0];
                default:
                    return Clock.Loop(sprites.StudioWalk, 9f);
            }
        }

        protected override void OnHurt(Hit hit)
        {
            if (state == StudioState.Dash)
            {
                return;
            }

            Knock2D(hit, 85f);
        }

        private void Dash()
        {
            Body.Velocity = dashDir * DashSpeed;
            if (spilled < SpillCount && StateTime >= DashSeconds * (spilled + 0.5f) / SpillCount)
            {
                spilled++;
                Field.Spawn(new CodeSpill(Field, Body.Center));
            }

            Player.TryGraze(Body.Bounds);
            if (!landed && !Player.IsInvulnerable && Body.Bounds.Overlaps(Player.Hurtbox))
            {
                landed = true;
                Player.TakeDamage(DashDamage, Body.Center);
            }

            if (StateTime >= DashSeconds || Body.HitWall)
            {
                DanmakuField danmaku = Field.Danmaku;
                float angle = Mathf.Atan2(dashDir.y, dashDir.x) * Mathf.Rad2Deg;
                danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Purple, Body.Center, angle, EndArrowSpeed), danmaku.Scaled(EndFanCount), EndFanSpread);
                state = StudioState.Rest;
                Enter();
            }
        }
    }
}
