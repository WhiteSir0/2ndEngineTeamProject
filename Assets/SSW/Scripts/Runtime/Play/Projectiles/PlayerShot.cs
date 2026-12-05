using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public struct PlayerShotSpec
    {
        public int Damage;
        public int Pierce;
        public float Homing;
        public int Chain;
        public float SplashRadius;
        public float Scale;
        public float Overload;
        public bool IsCounter;
        public Color Tint;

        public static PlayerShotSpec Basic(int damage)
        {
            return new PlayerShotSpec
            {
                Damage = damage,
                Scale = 1f,
                Tint = Color.white
            };
        }
    }

    public sealed class PlayerShot : IPlayActor
    {
        private const float LifeSeconds = 2f;
        private const float ChainRadius = 88f;
        private const float BaseSize = 7f;
        private const float BoltWidth = 16f;
        private const float BoltHeight = 6f;
        private const float HitRingFrom = 4f;
        private const float HitRingTo = 18f;
        private const float CounterRingTo = 26f;
        private const float HitRingSeconds = 0.15f;
        private static readonly Color DefaultColor = new Color32(0xFF, 0xD8, 0x6A, 0xFF);
        private static readonly Color ChainColor = new Color32(0x70, 0xD8, 0xFF, 0xFF);
        private static readonly Color SplashColor = new Color32(0xFF, 0xA8, 0x40, 0xFF);
        private static readonly Color ImpactColor = new Color32(0xFF, 0xEE, 0x80, 0xFF);

        private readonly Playfield field;
        private readonly FxView view;
        private readonly Color color;
        private readonly PlayerShotSpec spec;
        private readonly HashSet<IHittable> hitSet = new HashSet<IHittable>();
        private Vector2 center;
        private Vector2 velocity;
        private int pierceLeft;
        private FrameClock clock;

        public PlayerShot(Playfield field, Vector2 center, Vector2 velocity, int damage)
            : this(field, center, velocity, PlayerShotSpec.Basic(damage))
        {
        }

        public PlayerShot(Playfield field, Vector2 center, Vector2 velocity, PlayerShotSpec spec)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            this.spec = spec;
            pierceLeft = spec.Pierce;
            color = ResolveColor(spec);
            view = field.Fx.Create(PixelFxShape.Bolt, "PlayerShot");
            float visualScale = Mathf.Clamp(spec.Scale, 0.8f, 2.2f);
            view.SetSize(BoltWidth * visualScale, BoltHeight * visualScale);
            view.SetColor(color);
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            if (spec.Homing > 0f)
            {
                Steer(deltaTime);
            }

            center += velocity * deltaTime;
            float size = BaseSize * Mathf.Max(0.8f, spec.Scale);
            Rect box = new Rect(center - new Vector2(size * 0.5f, size * 0.5f), new Vector2(size, size));
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || hitSet.Contains(target) || !box.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                hitSet.Add(target);
                Vector2 dir = velocity.sqrMagnitude > 0.001f ? velocity.normalized : Vector2.right;
                target.TakeHit(new Hit(spec.Damage, center - dir * 6f, dir * 110f, spec.Overload, spec.IsCounter));
                field.Combo.Add(1);
                field.Shake(spec.IsCounter ? 2f : 0.85f, 0.06f);
                field.Kick(dir * (spec.IsCounter ? 2.2f : 1.1f));
                field.Effects.Play(field.Sprites.FxHit, center, 24f);
                field.Sparks.Burst(center, dir, spec.IsCounter ? 6 : 4, 155f, Color.white, spec.IsCounter ? ChainColor : ImpactColor, 55f, 0.16f, 2);
                field.Rings.Burst(center, color, HitRingFrom, spec.IsCounter ? CounterRingTo : HitRingTo, HitRingSeconds);
                if (spec.Chain > 0)
                {
                    ChainFrom(target);
                }

                if (spec.SplashRadius > 0f)
                {
                    Splash(target);
                }

                if (pierceLeft > 0)
                {
                    pierceLeft--;
                    continue;
                }

                IsFinished = true;
                return;
            }

            if (clock.Time >= LifeSeconds || !field.World.Area.Contains(center))
            {
                Burst();
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            view.Destroy();
        }

        private void Steer(float deltaTime)
        {
            IHittable target = NearestTarget();
            if (target == null)
            {
                return;
            }

            float speed = velocity.magnitude;
            if (speed <= 0.01f)
            {
                return;
            }

            Vector2 dir = BeamMath.Rotate(velocity / speed, target.Hurtbox.center - center, spec.Homing * deltaTime);
            velocity = dir * speed;
        }

        private IHittable NearestTarget()
        {
            IHittable best = null;
            float bestDist = float.MaxValue;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!(target is IEnemy) || !target.CanBeHit || hitSet.Contains(target) || (target is IBoss boss && boss.IsGuarded))
                {
                    continue;
                }

                float dist = (target.Hurtbox.center - center).sqrMagnitude;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = target;
                }
            }

            return best;
        }

        private void ChainFrom(IHittable origin)
        {
            Vector2 from = origin.Hurtbox.center;
            int remaining = spec.Chain;
            int chainDamage = Mathf.Max(1, Mathf.RoundToInt(spec.Damage * 0.65f));
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count && remaining > 0; i++)
            {
                IHittable next = targets[i];
                if (next == origin || !(next is IEnemy) || !next.CanBeHit || hitSet.Contains(next))
                {
                    continue;
                }

                Vector2 to = next.Hurtbox.center;
                if ((to - from).sqrMagnitude > ChainRadius * ChainRadius)
                {
                    continue;
                }

                hitSet.Add(next);
                next.TakeHit(new Hit(chainDamage, from, (to - from).normalized * 70f, spec.Overload * 0.5f));
                field.Spawn(new ChainArc(field, from, to, ChainColor));
                field.Effects.Play(field.Sprites.FxHit, to, 24f);
                from = to;
                remaining--;
            }
        }

        private void Splash(IHittable origin)
        {
            int splashDamage = Mathf.Max(1, Mathf.RoundToInt(spec.Damage * 0.55f));
            float radiusSq = spec.SplashRadius * spec.SplashRadius;
            field.Effects.Play(field.Sprites.FxPoof, center, 22f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable other = targets[i];
                if (other == origin || !other.CanBeHit)
                {
                    continue;
                }

                Vector2 offset = other.Hurtbox.center - center;
                if (offset.sqrMagnitude > radiusSq)
                {
                    continue;
                }

                other.TakeHit(new Hit(splashDamage, center, offset.normalized * 80f, spec.Overload * 0.4f));
                field.Numbers.Show(other.Hurtbox.center, splashDamage, SplashColor);
            }
        }

        private void Burst()
        {
            field.Effects.Play(field.Sprites.FxHit, center, 24f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Place(center);
            if (velocity.sqrMagnitude > 0.01f)
            {
                view.Point(velocity);
            }
        }

        private static Color ResolveColor(PlayerShotSpec spec)
        {
            if (spec.Tint.a > 0f && (spec.Tint.r < 0.99f || spec.Tint.g < 0.99f || spec.Tint.b < 0.99f))
            {
                return spec.Tint;
            }

            return spec.IsCounter ? ChainColor : DefaultColor;
        }
    }
}
