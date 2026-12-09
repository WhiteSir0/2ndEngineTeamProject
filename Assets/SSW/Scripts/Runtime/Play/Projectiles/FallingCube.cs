using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FallingCube : IPlayActor, IParryable
    {
        private const float Gravity = 420f;
        private const float BounceKeep = 0.65f;
        private const int MaxBounces = 2;
        private const float LifeSeconds = 5f;
        private const int Damage = 10;
        private const float HaloDiameter = 38f;
        private static readonly Vector2 Size = new Vector2(14f, 14f);
        private static readonly Color HaloColor = new Color32(0xFF, 0x50, 0x2A, 0xB3);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly FxView halo;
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
            halo = field.Fx.Create(PixelFxShape.Halo, "FallingCubeHalo");
            halo.SetSize(HaloDiameter);
            halo.SetColor(HaloColor);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public Vector2 Center => center;
        public Vector2 Velocity => velocity;
        public bool CanParry => !IsFinished;
        public bool IsEncore => false;
        public Rect Bounds => new Rect(center - Size * 0.5f, Size);

        public void Consume()
        {
            Burst();
        }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            velocity.y += Gravity * deltaTime;
            center += velocity * deltaTime;
            if (field.Infection.TryAbsorb(center, velocity))
            {
                IsFinished = true;
                return;
            }

            Rect box = Bounds;
            VirusPlayer player = field.Player;
            player.TryGraze(box);
            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(Damage, center);
                Burst();
                return;
            }

            if (velocity.y > 0f && box.yMax >= field.World.FloorY)
            {
                bounces++;
                if (bounces > MaxBounces)
                {
                    Burst();
                    return;
                }

                center.y = field.World.FloorY - Size.y * 0.5f;
                velocity.y = -velocity.y * BounceKeep;
                field.Effects.Play(field.Sprites.FxDust, new Vector2(center.x, field.World.FloorY - 4f), 16f);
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
            halo.Destroy();
            view.Destroy();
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
            halo.Place(center);
        }
    }
}
