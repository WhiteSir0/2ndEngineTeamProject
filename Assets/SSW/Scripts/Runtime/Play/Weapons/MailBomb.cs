using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public sealed class MailBomb : IPlayActor
    {
        private const float Speed = 170f;
        private const float TurnDegreesPerSecond = 360f;
        private const float LifeSeconds = 2.2f;
        private const float SplashRadius = 26f;
        private const float HitSize = 10f;
        private const float SeekRange = 360f;
        private const float FramesPerSecond = 8f;
        private const float Knockback = 90f;
        private const float SplashKnockback = 60f;
        private const float Overload = 3f;
        private const float SplashOverload = 1.5f;
        private const float BlastFramesPerSecond = 22f;
        private const float BlastRingFrom = 6f;
        private const float BlastRingSeconds = 0.24f;
        private static readonly Color BlastColor = new Color32(0xFF, 0xD8, 0x50, 0xFF);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly int directDamage;
        private readonly int splashDamage;
        private IHittable target;
        private Vector2 center;
        private Vector2 velocity;
        private FrameClock clock;

        public MailBomb(Playfield field, Vector2 center, Vector2 direction, IHittable target, int directDamage, int splashDamage)
        {
            this.field = field;
            this.center = center;
            this.target = target;
            this.directDamage = directDamage;
            this.splashDamage = splashDamage;
            velocity = direction * Speed;
            view = ActorView.Centered(field.ActorRoot, "MailBomb");
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            Steer(deltaTime);
            center += velocity * deltaTime;
            IHittable struck = FindContact();
            if (struck != null)
            {
                Explode(struck);
                return;
            }

            if (clock.Time >= LifeSeconds || !field.World.Area.Contains(center))
            {
                IsFinished = true;
                field.Effects.Play(field.Sprites.FxPoof, center, BlastFramesPerSecond);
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
            if (target == null || !target.CanBeHit)
            {
                target = WeaponTargets.Nearest(field.Targets, center, SeekRange);
            }

            if (target == null)
            {
                return;
            }

            velocity = BeamMath.Rotate(velocity / Speed, target.Hurtbox.center - center, TurnDegreesPerSecond * deltaTime) * Speed;
        }

        private IHittable FindContact()
        {
            Rect box = new Rect(center.x - HitSize * 0.5f, center.y - HitSize * 0.5f, HitSize, HitSize);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable candidate = targets[i];
                if (candidate.CanBeHit && box.Overlaps(candidate.Hurtbox))
                {
                    return candidate;
                }
            }

            return null;
        }

        private void Explode(IHittable struck)
        {
            IsFinished = true;
            struck.TakeHit(new Hit(directDamage, center, velocity.normalized * Knockback, Overload));
            float reach = SplashRadius * SplashRadius;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable other = targets[i];
                Vector2 offset = other.Hurtbox.center - center;
                if (other == struck || !other.CanBeHit || offset.sqrMagnitude > reach)
                {
                    continue;
                }

                other.TakeHit(new Hit(splashDamage, center, offset.normalized * SplashKnockback, SplashOverload));
            }

            field.Effects.Play(field.Sprites.FxPoof, center, BlastFramesPerSecond);
            field.Rings.Burst(center, BlastColor, BlastRingFrom, SplashRadius * 2f, BlastRingSeconds);
        }

        private void Refresh()
        {
            view.Show(clock.Loop(field.Sprites.FxMail, FramesPerSecond));
            view.Place(center);
            view.Face(velocity.x < 0f ? -1 : 1);
        }
    }
}
