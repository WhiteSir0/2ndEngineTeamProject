using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class HealthPickup : IPlayActor
    {
        public const int HealAmount = 15;
        public const float LifeSeconds = 10f;
        private const float BlinkSeconds = 3f;
        private const float BlinkRate = 8f;
        private const float PopSpeed = 140f;
        private const float BobSpeed = 5f;
        private const float BobHeight = 2f;
        private const float HaloDiameter = 30f;
        private const float HaloPulse = 3.2f;
        private static readonly Vector2 Size = new Vector2(11f, 10f);
        private static readonly Color HealColor = new Color32(0x7C, 0xFF, 0x6B, 0xFF);

        private readonly Playfield field;
        private readonly PlatformBody body;
        private readonly ActorView view;
        private readonly FxView halo;
        private float age;

        public HealthPickup(Playfield field, Vector2 center)
        {
            this.field = field;
            body = new PlatformBody(Size)
            {
                Position = center - Size * 0.5f,
                Velocity = new Vector2(0f, -PopSpeed)
            };
            view = ActorView.Centered(field.ActorRoot, "HealthPickup");
            view.Show(field.Sprites.HudHeart);
            halo = field.Fx.Create(PixelFxShape.Halo, "HealGlow");
            halo.SetSize(HaloDiameter);
            field.Track(body);
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            field.World.Step(body, deltaTime);
            if (TryCollect())
            {
                return;
            }

            if (age >= LifeSeconds)
            {
                field.Effects.Play(field.Sprites.FxPoof, body.Center, 12f);
                IsFinished = true;
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            field.Untrack(body);
            view.Destroy();
            halo.Destroy();
        }

        private bool TryCollect()
        {
            VirusPlayer player = field.Player;
            Health health = player.Health;
            if (health.IsDead || health.Current >= health.Max || !body.Bounds.Overlaps(player.Hurtbox))
            {
                return false;
            }

            int restored = health.Heal(HealAmount);
            field.Numbers.Show(body.Center, "+" + restored, HealColor);
            field.Play(UiSound.PowerUp);
            IsFinished = true;
            return true;
        }

        private void Refresh()
        {
            float bob = body.Grounded ? Mathf.Round((Mathf.Sin(age * BobSpeed) - 1f) * BobHeight * 0.5f) : 0f;
            view.Place(body.Center + new Vector2(0f, bob));
            bool blinking = age >= LifeSeconds - BlinkSeconds;
            bool visible = !blinking || Mathf.FloorToInt(age * BlinkRate) % 2 == 0;
            view.SetVisible(visible);
            halo.Place(body.Center + new Vector2(0f, bob));
            halo.SetColor(new Color(HealColor.r, HealColor.g, HealColor.b, visible ? 0.45f + 0.2f * Mathf.Sin(age * HaloPulse) : 0f));
        }
    }
}
