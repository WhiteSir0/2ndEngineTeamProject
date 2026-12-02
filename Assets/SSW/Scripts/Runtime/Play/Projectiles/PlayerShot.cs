using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public sealed class PlayerShot : IPlayActor
    {
        private const float LifeSeconds = 1.6f;
        private static readonly Vector2 Size = new Vector2(6f, 6f);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly Vector2 velocity;
        private readonly int damage;
        private Vector2 center;
        private FrameClock clock;

        public PlayerShot(Playfield field, Vector2 center, Vector2 velocity, int damage)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            this.damage = damage;
            view = ActorView.Centered(field.ActorRoot, "PlayerShot");
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            center += velocity * deltaTime;
            Rect box = new Rect(center - Size * 0.5f, Size);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || !box.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                target.TakeHit(new Hit(damage, center - velocity.normalized * 8f, velocity.normalized * 90f));
                Burst();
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

        private void Burst()
        {
            field.Effects.Play(field.Sprites.FxHit, center, 24f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(clock.Loop(field.Sprites.FxShot, 12f));
            view.Place(center);
        }
    }
}
