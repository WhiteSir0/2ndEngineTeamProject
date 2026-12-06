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
        private const float StillLimit = 0.75f;
        private const float StillSpeed = 28f;

        private readonly Playfield field;
        private readonly VirusPlayer player;
        private SchoolRule rule;
        private bool active;
        private bool broken;
        private float still;
        private Vector2 lastPos;

        public RuleWatch(Playfield field)
        {
            this.field = field;
            player = field.Player;
            player.Jumped += OnDashed;
            player.Attacked += OnAttacked;
        }

        public static string Describe(SchoolRule rule)
        {
            switch (rule)
            {
                case SchoolRule.NoJumping:
                    return Mal.nodash;
                case SchoolRule.NoAttacking:
                    return Mal.noshoot;
                case SchoolRule.KeepMoving:
                    return Mal.nostop;
                default:
                    return Mal.nowindow;
            }
        }

        public void Begin(SchoolRule value)
        {
            rule = value;
            active = true;
            broken = false;
            still = 0f;
            lastPos = player.Body.Center;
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
            player.Jumped -= OnDashed;
            player.Attacked -= OnAttacked;
        }

        private void TrackStillness(float deltaTime)
        {
            Vector2 pos = player.Body.Center;
            bool moving = Vector2.Distance(pos, lastPos) > StillSpeed * deltaTime;
            lastPos = pos;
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

        private void OnDashed()
        {
            broken |= active && rule == SchoolRule.NoJumping;
        }

        private void OnAttacked()
        {
            broken |= active && rule == SchoolRule.NoAttacking;
        }
    }
}
