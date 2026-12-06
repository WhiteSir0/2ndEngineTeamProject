using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Quarantine : BodyEnemy
    {
        private const float BodyWidth = 18f;
        private const float BodyHeight = 16f;
        private const int MaxHealth = 34;
        private const int QuarantineBounty = 3;
        private const float HoverSpeed = 56f;
        private const float MinRange = 120f;
        private const float MaxRange = 200f;
        private const float PreferredAbove = 72f;
        private const float CeilingMargin = 28f;
        private const float AltitudeDeadzone = 8f;
        private const float AltitudeSpan = 48f;
        private const float VerticalBiasSpeed = 38f;
        private const float HoverBobHeight = 3f;
        private const float ThrowCooldown = 3.6f;
        private const float InitialThrowDelay = 1.2f;
        private const float ThrowSeconds = 0.4f;
        private const int BubbleFanCount = 5;
        private const float BubbleSpread = 64f;
        private const float BubbleSpeed = 66f;
        private const float IdleFps = 5f;

        private QuarantineState state = QuarantineState.Hover;
        private float throwTimer;

        public Quarantine(Playfield field, Vector2 feet, float phase)
            : base(field, "Quarantine", new Vector2(BodyWidth, BodyHeight), feet, MaxHealth, -1)
        {
            throwTimer = InitialThrowDelay + Mathf.Repeat(phase, ThrowCooldown - InitialThrowDelay);
        }

        private enum QuarantineState
        {
            Hover,
            Throw
        }

        public override int Bounty => QuarantineBounty;

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, -HoverBobHeight - Mathf.Round(Mathf.Sin(Clock.Time * 3.5f)));

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case QuarantineState.Hover:
                    HoverAbovePlayer();
                    throwTimer -= deltaTime;
                    if (throwTimer <= 0f)
                    {
                        state = QuarantineState.Throw;
                        Enter();
                        Field.Play(UiSound.Notify);
                    }

                    break;
                case QuarantineState.Throw:
                    Stop();
                    FacePlayer();
                    if (StateTime >= ThrowSeconds)
                    {
                        LaunchCage();
                    }

                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == QuarantineState.Throw
                ? Clock.Once(sprites.QuarantineThrow, sprites.QuarantineThrow.Count / ThrowSeconds)
                : Clock.Loop(sprites.QuarantineIdle, IdleFps);
        }

        private void HoverAbovePlayer()
        {
            KeepRangeFromPlayer(MinRange, MaxRange, HoverSpeed);
            float preferredY = Mathf.Max(Field.World.Area.yMin + CeilingMargin, Player.Body.Center.y - PreferredAbove);
            float dy = preferredY - Body.Center.y;
            if (Mathf.Abs(dy) > AltitudeDeadzone)
            {
                float lift = Mathf.Clamp(dy / AltitudeSpan, -1f, 1f) * VerticalBiasSpeed;
                Body.Velocity = Vector2.ClampMagnitude(Body.Velocity + new Vector2(0f, lift), HoverSpeed);
            }
        }

        private void LaunchCage()
        {
            Vector2 from = Body.Center + new Vector2(Facing * 4f, -2f);
            Field.Spawn(new QuarantineCage(Field, from, Player.Body.Center));
            DanmakuField danmaku = Field.Danmaku;
            float aim = danmaku.AngleTo(from);
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Purple, from, aim, BubbleSpeed), danmaku.Scaled(BubbleFanCount), BubbleSpread);
            Field.Play(UiSound.Dash);
            throwTimer = ThrowCooldown;
            state = QuarantineState.Hover;
            Enter();
        }
    }
}
