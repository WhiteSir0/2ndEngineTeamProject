using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowKinetics
    {
        private const float SlamCooldown = 0.8f;
        private const float SlamStunSeconds = 0.35f;
        private const float SlamPower = 0.9f;
        private const float SlamOverload = 12f;
        private const float SlamStrain = 0.25f;
        private const float SlamBrake = 0.35f;
        private const float PushSpeed = 200f;
        private const float BlockStrain = 0.1f;
        private const float DanmakuStrain = 0.012f;
        private const float BeamStrainPerSecond = 0.2f;
        private const string SlamText = "창 강타!";
        private const string ShieldText = "방화벽!";
        private const string HungText = "응답 없음";
        private static readonly Color SlamColor = new Color32(0xFF, 0xD8, 0x48, 0xFF);
        private static readonly Color ShieldColor = new Color32(0x50, 0xF0, 0xFF, 0xFF);
        private static readonly Color HungColor = new Color32(0xDF, 0xDF, 0xDF, 0xFF);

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
                if (platform.TakeHangNotice())
                {
                    ShowHang(platform);
                }

                if (!platform.IsActiveShield)
                {
                    continue;
                }

                Rect box = platform.WorldRect;
                BlockBullets(platform, box);
                if (platform.IsSlamming && platform.SlamCooldown <= 0f)
                {
                    SlamEnemies(platform, box);
                }
            }
        }

        public void Absorb(WindowPlatform platform, Vector2 point)
        {
            Block(platform, point);
            AnnounceBlock(platform);
        }

        public void AbsorbDanmaku(WindowPlatform platform, Vector2 point, bool showFx)
        {
            platform.AddStrain(DanmakuStrain);
            if (showFx)
            {
                field.Rings.Burst(point, ShieldColor, 3f, 12f, 0.14f);
            }
        }

        public void HoldBeam(WindowPlatform platform, float deltaTime)
        {
            platform.AddStrain(BeamStrainPerSecond * deltaTime);
        }

        private void BlockBullets(WindowPlatform platform, Rect box)
        {
            IReadOnlyList<IPlayActor> actors = field.Actors;
            bool blocked = false;
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i] is IParryable bullet && bullet.CanParry && box.Overlaps(bullet.Bounds))
                {
                    Vector2 point = bullet.Center;
                    bullet.Consume();
                    Block(platform, point);
                    blocked = true;
                }
            }

            if (blocked)
            {
                AnnounceBlock(platform);
            }
        }

        private void Block(WindowPlatform platform, Vector2 point)
        {
            platform.AddStrain(BlockStrain);
            field.Rings.Burst(point, ShieldColor, 3f, 12f, 0.14f);
        }

        private void AnnounceBlock(WindowPlatform platform)
        {
            RectInt bounds = platform.Window.Bounds;
            field.Play(UiSound.Install);
            field.Numbers.Show(new Vector2(bounds.center.x, bounds.yMin), ShieldText, ShieldColor);
        }

        private void SlamEnemies(WindowPlatform platform, Rect box)
        {
            Vector2 velocity = platform.GlideVelocity;
            Vector2 dir = velocity.normalized;
            float speedScale = Mathf.Clamp(velocity.magnitude / 300f, 0.8f, 1.3f);
            int damage = field.Player.Stats.Scaled(SlamPower * speedScale);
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
            platform.GlideVelocity *= SlamBrake;
            platform.Window.Shake();
            field.Combo.Add(2);
            field.HitStop(0.05f);
            field.Shake(3.2f, 0.16f);
            field.Kick(dir * 3.5f);
            field.Sparks.Burst(box.center, dir, 12, 210f, Color.white, SlamColor, 140f, 0.26f, 3);
            field.Play(UiSound.Shockwave);
            field.Numbers.Show(new Vector2(box.center.x, box.yMin), SlamText, SlamColor);
            platform.AddStrain(SlamStrain);
        }

        private void ShowHang(WindowPlatform platform)
        {
            RectInt bounds = platform.Window.Bounds;
            field.Play(UiSound.Error);
            field.Numbers.Show(new Vector2(bounds.center.x, bounds.yMin), HungText, HungColor);
            field.Sparks.Burst(bounds.center, Vector2.up, 8, 120f, Color.white, HungColor, 180f, 0.22f, 2);
        }
    }
}
