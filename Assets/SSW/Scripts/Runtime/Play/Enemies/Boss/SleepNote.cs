using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SleepNote : IPlayActor, IParryable
    {
        private const float LifeSeconds = 5.5f;
        private const float HomingSeconds = 2.6f;
        private const float TurnDegreesPerSecond = 55f;
        private const float FramesPerSecond = 6f;
        private const int Scale = 2;
        private const float HaloDiameter = 32f;
        private static readonly Vector2 Size = new Vector2(10f, 10f);
        private static readonly Color Tint = new Color(1f, 0.55f, 0.85f, 1f);
        private static readonly Color HaloColor = new Color32(0xFF, 0x6E, 0xCC, 0xB3);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly FxView halo;
        private readonly float speed;
        private readonly float sleepSeconds;
        private Vector2 center;
        private Vector2 direction;
        private FrameClock clock;

        public SleepNote(Playfield field, Vector2 center, Vector2 direction, float speed, float sleepSeconds)
        {
            this.field = field;
            this.center = center;
            this.direction = direction.normalized;
            this.speed = speed;
            this.sleepSeconds = sleepSeconds;
            view = ActorView.Centered(field.ActorRoot, "SleepNote");
            view.SetScale(Scale);
            view.SetColor(Tint);
            halo = field.Fx.Create(PixelFxShape.Halo, "SleepNoteHalo");
            halo.SetSize(HaloDiameter);
            halo.SetColor(HaloColor);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public Vector2 Center => center;
        public Vector2 Velocity => direction * speed;
        public bool CanParry => !IsFinished;
        public bool IsEncore => true;
        public Rect Bounds => new Rect(center - Size * 0.5f, Size);

        public void Consume()
        {
            Pop();
        }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            VirusPlayer player = field.Player;
            if (clock.Time < HomingSeconds)
            {
                direction = BeamMath.Rotate(direction, player.Body.Center - center, TurnDegreesPerSecond * deltaTime);
            }

            center += direction * (speed * deltaTime);
            if (field.Infection.TryAbsorb(center, Velocity))
            {
                IsFinished = true;
                return;
            }

            Rect box = Bounds;
            player.TryGraze(box);
            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable && player.Sleep(sleepSeconds))
            {
                Pop();
                return;
            }

            if (clock.Time >= LifeSeconds || !field.World.Area.Contains(center))
            {
                Pop();
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            halo.Destroy();
            view.Destroy();
        }

        private void Pop()
        {
            field.Effects.Play(field.Sprites.FxPoof, center, 16f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(clock.Loop(field.Sprites.FxNote, FramesPerSecond));
            view.Place(center);
            halo.Place(center);
        }
    }
}
