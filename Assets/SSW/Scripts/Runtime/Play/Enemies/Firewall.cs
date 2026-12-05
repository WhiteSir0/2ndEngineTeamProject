using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Firewall : BodyEnemy
    {
        private const int MaxHealth = 52;
        private const int Reward = 4;
        private const float RestSeconds = 2.2f;
        private const float WarnSeconds = 0.5f;
        private const float BurstSeconds = 2.4f;
        private const float VolleyInterval = 0.16f;
        private const int ArmCount = 4;
        private const float SpinStepDegrees = 13f;
        private const float BulletSpeed = 95f;
        private const int BulletDamage = 7;
        private const float WarnRingFrom = 34f;
        private const float WarnRingTo = 8f;
        private static readonly Color WarnRingColor = new Color32(0xFF, 0x8A, 0x3D, 0xFF);

        private WallState state = WallState.Rest;
        private float restSeconds;
        private float spin;
        private float spinDirection = 1f;
        private float volleyTimer;

        public Firewall(Playfield field, Vector2 feet, float phase)
            : base(field, "Firewall", new Vector2(20f, 18f), feet, MaxHealth, -1, false)
        {
            float calmSeconds = RestSeconds - WarnSeconds;
            restSeconds = calmSeconds * 0.5f + Mathf.Repeat(phase, calmSeconds * 0.5f);
        }

        private enum WallState
        {
            Rest,
            Warn,
            Burst
        }

        public override int Bounty => Reward;

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case WallState.Rest:
                    FacePlayer();
                    if (StateTime >= restSeconds)
                    {
                        BeginWarn();
                    }

                    break;
                case WallState.Warn:
                    if (StateTime >= WarnSeconds)
                    {
                        volleyTimer = 0f;
                        Switch(WallState.Burst);
                        Field.Play(UiSound.Shoot);
                    }

                    break;
                case WallState.Burst:
                    Burst(deltaTime);
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == WallState.Rest ? Clock.Loop(sprites.WallIdle, 4f) : Clock.Loop(sprites.WallFire, 12f);
        }

        protected override void OnHurt(Hit hit)
        {
        }

        private void BeginWarn()
        {
            Switch(WallState.Warn);
            Field.Rings.Burst(Body.Center, WarnRingColor, WarnRingFrom, WarnRingTo, WarnSeconds);
            Field.Play(UiSound.Warning);
        }

        private void Burst(float deltaTime)
        {
            volleyTimer -= deltaTime;
            while (volleyTimer <= 0f)
            {
                FireVolley();
                volleyTimer += VolleyInterval;
            }

            if (StateTime >= BurstSeconds)
            {
                spinDirection = -spinDirection;
                restSeconds = RestSeconds - WarnSeconds;
                Switch(WallState.Rest);
            }
        }

        private void FireVolley()
        {
            for (int i = 0; i < ArmCount; i++)
            {
                float radians = (spin + 360f * i / ArmCount) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
                Field.Spawn(new Bullet(Field, Body.Center, direction * BulletSpeed, null, BulletDamage));
            }

            spin = Mathf.Repeat(spin + spinDirection * SpinStepDegrees, 360f);
        }

        private void Switch(WallState next)
        {
            state = next;
            Enter();
        }
    }
}
