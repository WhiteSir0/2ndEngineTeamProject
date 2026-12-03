using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public enum SchoolRule
    {
        NoJumping,
        NoAttacking,
        KeepMoving,
        NoDragging
    }

    internal sealed class RuleWatch : IDisposable
    {
        private const float StillLimit = 0.8f;
        private const float StillSpeed = 20f;

        private readonly Playfield field;
        private readonly VirusPlayer player;
        private SchoolRule rule;
        private bool active;
        private bool broken;
        private float still;
        private float lastX;

        public RuleWatch(Playfield field)
        {
            this.field = field;
            player = field.Player;
            player.Jumped += OnJumped;
            player.Attacked += OnAttacked;
        }

        public static string Describe(SchoolRule rule)
        {
            switch (rule)
            {
                case SchoolRule.NoJumping:
                    return "점프 금지";
                case SchoolRule.NoAttacking:
                    return "공격 금지";
                case SchoolRule.KeepMoving:
                    return "멈추지 말 것";
                default:
                    return "창 이동 금지";
            }
        }

        public void Begin(SchoolRule value)
        {
            rule = value;
            active = true;
            broken = false;
            still = 0f;
            lastX = player.Body.Feet.x;
        }

        public void End()
        {
            active = false;
            broken = false;
        }

        public bool Tick(float deltaTime)
        {
            if (!active)
            {
                return false;
            }

            switch (rule)
            {
                case SchoolRule.KeepMoving:
                    TrackStillness(deltaTime);
                    break;
                case SchoolRule.NoDragging:
                    broken |= AnyWindowDragged();
                    break;
            }

            bool violated = broken;
            broken = false;
            return violated;
        }

        public void Dispose()
        {
            player.Jumped -= OnJumped;
            player.Attacked -= OnAttacked;
        }

        private void TrackStillness(float deltaTime)
        {
            PlatformBody body = player.Body;
            float x = body.Feet.x;
            bool moving = !body.Grounded || Mathf.Abs(x - lastX) > StillSpeed * deltaTime;
            lastX = x;
            still = moving ? 0f : still + deltaTime;
            if (still < StillLimit)
            {
                return;
            }

            still = 0f;
            broken = true;
        }

        private bool AnyWindowDragged()
        {
            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            for (int i = 0; i < platforms.Count; i++)
            {
                if (platforms[i].IsSolid && platforms[i].Window.IsDragging)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnJumped()
        {
            broken |= active && rule == SchoolRule.NoJumping;
        }

        private void OnAttacked()
        {
            broken |= active && rule == SchoolRule.NoAttacking;
        }
    }
}
