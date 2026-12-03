using UnityEngine;

namespace SSW.Play
{
    public sealed class CodeSpill : IPlayActor
    {
        private const float LifeSeconds = 5.5f;
        private const float BlinkSeconds = 1.5f;
        private const int Damage = 5;

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(14f, 8f))
        {
            FreeFlight = true,
            GravityScale = 0f
        };
        private readonly ActorView view;
        private FrameClock clock;

        public CodeSpill(Playfield field, Vector2 center)
        {
            this.field = field;
            body.PlaceCenter(center);
            view = ActorView.Centered(field.ActorRoot, "CodeSpill");
            field.Track(body);
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            VirusPlayer player = field.Player;
            player.TryGraze(body.Bounds);
            if (body.Bounds.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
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
            view.Place(body.Center);
        }
    }
}
