using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class RiderThrower : BodyEnemy
    {
        private const int MaxHealth = 30;
        private const float MoveSpeed = 48f;
        private const float MinRange = 85f;
        private const float MaxRange = 175f;
        private const float WindupSeconds = 0.4f;
        private const float RestSeconds = 1.2f;
        private const float ThrowCooldown = 2.4f;
        private const float ThrowSpeed = 165f;
        private const int FanCount = 3;
        private const float FanSpread = 32f;
        private const float FanSpeed = 88f;

        private RiderState state = RiderState.Orbit;
        private float cooldown = 0.8f;

        public RiderThrower(Playfield field, Vector2 feet, int facing)
            : base(field, "Rider", new Vector2(14f, 18f), feet, MaxHealth, facing)
        {
        }

        private enum RiderState
        {
            Orbit,
            Windup,
            Rest
        }

        protected override void Think(float deltaTime)
        {
            cooldown -= deltaTime;
            switch (state)
            {
                case RiderState.Orbit:
                    KeepRangeFromPlayer(MinRange, MaxRange, MoveSpeed);
                    if (cooldown <= 0f && ToPlayer.magnitude <= MaxRange + 40f)
                    {
                        state = RiderState.Windup;
                        Enter();
                    }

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
                        state = RiderState.Orbit;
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
                    return Body.Velocity.sqrMagnitude > 4f ? Clock.Loop(sprites.RiderWalk, 8f) : sprites.RiderWalk[0];
            }
        }

        private void Throw()
        {
            Vector2 from = Body.Center + new Vector2(Facing * 4f, -4f);
            Vector2 aim = (Player.Body.Center - from).normalized;
            Field.Spawn(new LobbedCode(Field, from, aim * ThrowSpeed));
            DanmakuField danmaku = Field.Danmaku;
            float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Blue, from, angle, FanSpeed), danmaku.Scaled(FanCount), FanSpread);
            Field.Play(UiSound.Dash);
            cooldown = ThrowCooldown;
            state = RiderState.Rest;
            Enter();
        }
    }
}
