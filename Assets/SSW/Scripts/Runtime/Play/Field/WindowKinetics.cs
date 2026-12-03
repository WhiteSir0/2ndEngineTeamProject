using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowKinetics
    {
        private const float SlamCooldown = 0.55f;
        private const float SlamStunSeconds = 0.75f;
        private const float SlamPower = 1.6f;
        private const float SlamOverload = 22f;
        private const float PushSpeed = 240f;
        private const string SlamText = "창 강타!";
        private const string ShieldText = "방화벽!";
        private static readonly Color SlamColor = new Color32(0xFF, 0xD8, 0x48, 0xFF);
        private static readonly Color ShieldColor = new Color32(0x50, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;

        public WindowKinetics(Playfield field)
        {
            this.field = field;
        }

        public void Tick()
        {
            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            for (int i = 0; i < platforms.Count; i++)
            {
                WindowPlatform platform = platforms[i];
                if (!platform.IsActiveShield)
                {
                    continue;
                }

                Rect box = platform.WorldRect;
                DeflectBullets(box);
                if (platform.IsSlamming && platform.SlamCooldown <= 0f)
                {
                    SlamEnemies(platform, box);
                }
            }
        }

        private void DeflectBullets(Rect box)
        {
            IReadOnlyList<IPlayActor> actors = field.Actors;
            bool deflected = false;
            for (int i = 0; i < actors.Count; i++)
            {
                if (!(actors[i] is IParryable bullet) || !bullet.CanParry || !box.Overlaps(bullet.Bounds))
                {
                    continue;
                }

                Vector2 point = bullet.Center;
                Vector2 velocity = bullet.Velocity;
                bullet.Consume();
                field.ReflectShot(point, velocity, 2.2f, 18f, ShieldColor, field.Player.Stats.SystemOverloadTier > 0);
                field.Combo.Add(2);
                deflected = true;
            }

            if (deflected)
            {
                field.Play(UiSound.Install);
                field.HitStop(0.035f);
                field.Numbers.Show(new Vector2(box.center.x, box.yMin), ShieldText, ShieldColor);
            }
        }

        private void SlamEnemies(WindowPlatform platform, Rect box)
        {
            Vector2 velocity = platform.KineticVelocity;
            Vector2 dir = velocity.sqrMagnitude > 0.01f ? velocity.normalized : Vector2.right;
            float speedScale = Mathf.Clamp(velocity.magnitude / 260f, 0.85f, 1.75f);
            float systemBonus = 1f + field.Player.Stats.SystemOverloadTier * 0.25f;
            int damage = field.Player.Stats.Scaled(SlamPower * speedScale * systemBonus);
            IReadOnlyList<IHittable> targets = field.Targets;
            bool struck = false;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || !box.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                target.TakeHit(new Hit(damage, box.center, dir * PushSpeed, SlamOverload, true));
                field.Effects.Play(field.Sprites.FxHit, target.Hurtbox.center, 24f);
                if (target is IPlayActor actor && actor is IHoldable && !(actor is IStunImmune))
                {
                    field.StunActor(actor, SlamStunSeconds);
                }

                struck = true;
            }

            if (!struck)
            {
                return;
            }

            platform.SlamCooldown = SlamCooldown;
            platform.GlideVelocity *= 0.6f;
            platform.Window.Shake();
            field.Combo.Add(3);
            field.HitStop(0.055f);
            field.Shake(3f, 0.16f);
            field.Play(UiSound.Shockwave);
            field.Numbers.Show(new Vector2(box.center.x, box.yMin), SlamText, SlamColor);
        }
    }
}
