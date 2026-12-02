using UnityEngine;

namespace SSW.Play
{
    public sealed class FallingCube : IPlayActor
    {
        private const float Gravity = 620f;
        private const float BounceKeep = 0.55f;
        private const int MaxBounces = 2;
        private const float LifeSeconds = 6f;
        private const int Damage = 10;
        private static readonly Vector2 Size = new Vector2(14f, 14f);

        private readonly Playfield field;
        private readonly ActorView view;
        private Vector2 center;
        private Vector2 velocity;
        private FrameClock clock;
        private int bounces;

        public FallingCube(Playfield field, Vector2 center, Vector2 velocity)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            view = ActorView.Centered(field.ActorRoot, "FallingCube");
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            float previousBottom = center.y + Size.y * 0.5f;
            velocity.y += Gravity * deltaTime;
            center += velocity * deltaTime;
            Rect box = new Rect(center - Size * 0.5f, Size);
            VirusPlayer player = field.Player;
            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(Damage, center);
                Burst();
                return;
            }

            if (velocity.y > 0f && TryFindGround(previousBottom, box.yMax, out float ground))
            {
                bounces++;
                if (bounces > MaxBounces)
                {
                    Burst();
                    return;
                }

                center.y = ground - Size.y * 0.5f;
                velocity.y = -velocity.y * BounceKeep;
                field.Effects.Play(field.Sprites.FxDust, new Vector2(center.x, ground - 4f), 16f);
            }

            Rect area = field.World.Area;
            if (clock.Time >= LifeSeconds || center.x < area.xMin - Size.x || center.x > area.xMax + Size.x)
            {
                IsFinished = true;
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            view.Destroy();
        }

        private bool TryFindGround(float fromBottom, float toBottom, out float ground)
        {
            ground = field.World.FloorY;
            bool found = toBottom >= ground;
            foreach (Surface surface in field.World.Surfaces)
            {
                if (fromBottom <= surface.Top && toBottom >= surface.Top && center.x >= surface.Left && center.x <= surface.Right && surface.Top <= ground)
                {
                    ground = surface.Top;
                    found = true;
                }
            }

            return found;
        }

        private void Burst()
        {
            field.Effects.Play(field.Sprites.FxPoof, center, 18f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(clock.Loop(field.Sprites.CubeIdle, 8f));
            view.Place(center);
        }
    }
}
