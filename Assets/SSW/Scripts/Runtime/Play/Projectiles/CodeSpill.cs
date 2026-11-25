using UnityEngine;

namespace SSW.Play
{
    public sealed class CodeSpill : IPlayActor, IHoldable
    {
        private const float LifeSeconds = 10f;
        private const float BlinkSeconds = 2f;
        private const int Damage = 4;

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(12f, 4f));
        private readonly ActorView view;
        private FrameClock clock;

        public CodeSpill(Playfield field, Vector2 feet)
        {
            this.field = field;
            body.PlaceFeet(feet);
            view = ActorView.Feet(field.ActorRoot, "CodeSpill");
            field.Track(body);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public object Carrier => body.Carrier;

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            field.World.Step(body, deltaTime);
            VirusPlayer player = field.Player;
            if (body.Grounded && player.Body.Grounded && body.Bounds.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(Damage, body.Center);
            }

            if (clock.Time >= LifeSeconds)
            {
                IsFinished = true;
                return;
            }

            Refresh();
        }

        public void Hold()
        {
            Refresh();
        }

        public void Dispose()
        {
            field.Untrack(body);
            view.Destroy();
        }

        private void Refresh()
        {
            float left = LifeSeconds - clock.Time;
            bool hidden = left < BlinkSeconds && Mathf.FloorToInt(left * 8f) % 2 == 0;
            view.SetColor(hidden ? new Color(1f, 1f, 1f, 0.35f) : Color.white);
            view.Show(clock.Loop(field.Sprites.FxSpill, 4f));
            view.Place(body.Feet);
        }
    }
}
