using UnityEngine;

namespace SSW.Play
{
    public sealed class Bullet : IPlayActor
    {
        private const float LifeSeconds = 4f;
        private const int Damage = 8;
        private static readonly Vector2 Size = new Vector2(4f, 4f);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly Vector2 velocity;
        private Vector2 center;
        private FrameClock clock;

        public Bullet(Playfield field, Vector2 center, Vector2 velocity)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            view = ActorView.Centered(field.ActorRoot, "Bullet");
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            Vector2 previous = center;
            center += velocity * deltaTime;
            Rect box = new Rect(center - Size * 0.5f, Size);
            VirusPlayer player = field.Player;
            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(Damage, center);
                Burst();
                return;
            }

            if (CrossedSurface(previous.y, center.y) || center.y >= field.World.FloorY || clock.Time >= LifeSeconds)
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

        private bool CrossedSurface(float fromY, float toY)
        {
            foreach (Surface surface in field.World.Surfaces)
            {
                if (surface.Owner is ErrorPopup)
                {
                    continue;
                }

                if (fromY <= surface.Top && toY >= surface.Top && center.x >= surface.Left && center.x <= surface.Right)
                {
                    return true;
                }
            }

            return false;
        }

        private void Burst()
        {
            field.Effects.Play(field.Sprites.FxHit, center, 24f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(clock.Loop(field.Sprites.FxBullet, 10f));
            view.Place(center);
        }
    }
}
