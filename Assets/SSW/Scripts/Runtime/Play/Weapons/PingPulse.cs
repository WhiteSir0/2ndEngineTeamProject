using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class PingPulse : IAutoWeapon
    {
        private const float Interval = 3.2f;
        private const float BaseRadius = 70f;
        private const float RadiusPerLevel = 12f;
        private const float BasePower = 0.6f;
        private const float PowerPerLevel = 0.15f;
        private const float Push = 140f;
        private const float Overload = 3f;
        private const float RingFrom = 8f;
        private const float RingSeconds = 0.34f;
        private const float EchoSeconds = 0.2f;
        private static readonly Color RingColor = new Color32(0x48, 0xFF, 0x8C, 0xFF);

        private readonly Playfield field;
        private WeaponTimer timer;
        private int level;
        private float radius;

        public PingPulse(Playfield field, UpgradeCard card)
        {
            this.field = field;
            Card = card;
        }

        public UpgradeCard Card { get; }
        public float CooldownRatio => timer.Ratio;

        public static float RadiusAt(int level)
        {
            return BaseRadius + RadiusPerLevel * level;
        }

        public void Configure(int level, float cooldownScale)
        {
            this.level = level;
            radius = RadiusAt(level);
            timer.SetInterval(Interval * cooldownScale);
        }

        public void Tick(float deltaTime, bool armed)
        {
            timer.Tick(deltaTime);
            if (!armed || !timer.IsReady)
            {
                return;
            }

            Vector2 center = field.Player.Body.Center;
            if (WeaponTargets.Nearest(field.Targets, center, radius) == null)
            {
                return;
            }

            timer.Restart();
            Pulse(center);
        }

        public void Reset()
        {
            timer.Clear();
        }

        public void Dispose()
        {
        }

        private void Pulse(Vector2 center)
        {
            field.Rings.Burst(center, RingColor, RingFrom, radius * 2f, RingSeconds);
            field.Rings.Burst(center, Color.white, RingFrom, radius, EchoSeconds);
            field.Play(UiSound.Select);
            int damage = field.Player.Stats.Scaled(BasePower + PowerPerLevel * level);
            float reach = radius * radius;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                Vector2 offset = target.Hurtbox.center - center;
                if (!target.CanBeHit || offset.sqrMagnitude > reach)
                {
                    continue;
                }

                Vector2 outward = offset.sqrMagnitude > 0.01f ? offset.normalized : Vector2.right;
                target.TakeHit(new Hit(damage, center, outward * Push, Overload));
            }
        }
    }
}
