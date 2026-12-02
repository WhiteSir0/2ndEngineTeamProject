using UnityEngine;

namespace SSW.Play
{
    public sealed class LobbedCode : IPlayActor
    {
        public const float Gravity = 520f;
        private const float LifeSeconds = 5f;
        private const int Damage = 6;
        private const float SlowScale = 0.6f;
        private const float SlowSeconds = 2.5f;
        private static readonly Vector2 Size = new Vector2(8f, 8f);

        private readonly Playfield field;
        private readonly ActorView view;
        private Vector2 center;
        private Vector2 velocity;
        private FrameClock clock;

        public LobbedCode(Playfield field, Vector2 center, Vector2 velocity)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            view = ActorView.Centered(field.ActorRoot, "LobbedCode");
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            float previousY = center.y;
            velocity.y += Gravity * deltaTime;
            center += velocity * deltaTime;
            Rect box = new Rect(center - Size * 0.5f, Size);
            VirusPlayer player = field.Player;
            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(Damage, center);
                player.Slow(SlowScale, SlowSeconds);
                Burst();
                return;
            }

            if (Landed(previousY) || center.y >= field.World.FloorY || clock.Time >= LifeSeconds)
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

        private bool Landed(float previousY)
        {
            if (velocity.y <= 0f)
            {
                return false;
            }

            foreach (Surface surface in field.World.Surfaces)
            {
                if (previousY <= surface.Top && center.y >= surface.Top && center.x >= surface.Left && center.x <= surface.Right)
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
            view.Show(clock.Loop(field.Sprites.FxCode, 8f));
            view.Place(center);
        }
    }
}
