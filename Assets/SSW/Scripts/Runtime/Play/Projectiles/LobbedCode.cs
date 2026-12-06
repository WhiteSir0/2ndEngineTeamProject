using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class LobbedCode : IPlayActor, IParryable
    {
        public const float Gravity = 520f;
        private const float LifeSeconds = 3.2f;
        private const int Damage = 6;
        private const float SlowScale = 0.65f;
        private const float SlowSeconds = 1.8f;
        private const float HaloDiameter = 26f;
        private static readonly Vector2 Size = new Vector2(9f, 9f);
        private static readonly Color HaloColor = new Color32(0xFF, 0x48, 0x60, 0xB3);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly FxView halo;
        private Vector2 center;
        private Vector2 velocity;
        private FrameClock clock;

        public LobbedCode(Playfield field, Vector2 center, Vector2 velocity)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            view = ActorView.Centered(field.ActorRoot, "LobbedCode");
            halo = field.Fx.Create(PixelFxShape.Halo, "LobbedCodeHalo");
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
                player.Slow(SlowScale, SlowSeconds);
                Burst();
                return;
            }

            if (!field.World.Area.Contains(center) || clock.Time >= LifeSeconds)
            {
                Burst();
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
            field.Effects.Play(field.Sprites.FxHit, center, 24f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(clock.Loop(field.Sprites.FxCode, 10f));
            view.Place(center);
            halo.Place(center);
        }
    }
}
