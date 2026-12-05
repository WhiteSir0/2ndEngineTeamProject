using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class CodeSpill : IPlayActor
    {
        private const float LifeSeconds = 5.5f;
        private const float BlinkSeconds = 1.5f;
        private const int Damage = 5;
        private const float HaloWidth = 38f;
        private const float HaloHeight = 24f;
        private static readonly Color HaloColor = new Color32(0xFF, 0x60, 0x30, 0xB3);
        private static readonly Color HaloBlinkColor = new Color32(0xFF, 0x60, 0x30, 0x40);

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(14f, 8f))
        {
            FreeFlight = true,
            GravityScale = 0f
        };
        private readonly ActorView view;
        private readonly FxView halo;
        private FrameClock clock;

        public CodeSpill(Playfield field, Vector2 center)
        {
            this.field = field;
            body.PlaceCenter(center);
            view = ActorView.Centered(field.ActorRoot, "CodeSpill");
            halo = field.Fx.Create(PixelFxShape.Halo, "CodeSpillHalo");
            halo.SetSize(HaloWidth, HaloHeight);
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
            halo.Destroy();
            view.Destroy();
        }

        private void Refresh()
        {
            float left = LifeSeconds - clock.Time;
            bool hidden = left < BlinkSeconds && Mathf.FloorToInt(left * 8f) % 2 == 0;
            view.SetColor(hidden ? new Color(1f, 1f, 1f, 0.35f) : Color.white);
            view.Show(clock.Loop(field.Sprites.FxSpill, 4f));
            view.Place(body.Center);
            halo.SetColor(hidden ? HaloBlinkColor : HaloColor);
            halo.Place(body.Center);
        }
    }
}
