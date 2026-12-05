using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class QuarantineCage : IPlayActor
    {
        private const float Gravity = 260f;
        private const float FlightSeconds = 1f;
        private const float ZoneSeconds = 2.5f;
        private const float BlinkSeconds = 0.6f;
        private const float ZoneExtent = 24f;
        private const float SlowScale = 0.45f;
        private const float SlowSeconds = 1.2f;
        private const int ZoneDamage = 6;
        private const float DamageInterval = 0.8f;
        private const float WarningStartDiameter = 42f;
        private const float WarningFillDiameter = 22f;
        private const float ZoneHaloDiameter = 34f;
        private const float FlyFps = 10f;
        private const float ZoneFps = 5f;
        private const float SpinSpeed = 240f;
        private const string TrapText = "격리!";
        private static readonly Vector2 FlightSize = new Vector2(12f, 12f);
        private static readonly Vector2 ZoneSize = new Vector2(ZoneExtent, ZoneExtent);
        private static readonly Color WarningRingColor = new Color32(0xFF, 0xB8, 0x38, 0xE6);
        private static readonly Color WarningRingPulse = new Color32(0xFF, 0x52, 0x48, 0xFF);
        private static readonly Color WarningFillColor = new Color32(0xFF, 0x92, 0x38, 0x48);
        private static readonly Color ZoneRingColor = new Color32(0xFF, 0xB8, 0x38, 0xC8);
        private static readonly Color ZoneRingBlink = new Color32(0xFF, 0xB8, 0x38, 0x40);
        private static readonly Color ZoneHaloColor = new Color32(0xFF, 0x98, 0x30, 0x70);
        private static readonly Color ZoneHaloBlink = new Color32(0xFF, 0x98, 0x30, 0x24);
        private static readonly Color ZoneSpriteBlink = new Color(1f, 1f, 1f, 0.4f);
        private static readonly Color TrapTextColor = new Color32(0xFF, 0xC8, 0x50, 0xFF);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly FxView warningRing;
        private readonly FxView warningFill;
        private readonly Vector2 target;
        private Vector2 center;
        private Vector2 velocity;
        private FrameClock clock;
        private float flightTime;
        private float zoneTime;
        private float damageCooldown;
        private bool deployed;
        private bool showedTrapText;

        public QuarantineCage(Playfield field, Vector2 from, Vector2 target)
        {
            this.field = field;
            this.target = ClampToArea(target);
            center = from;
            float dx = this.target.x - from.x;
            float dy = this.target.y - from.y;
            velocity = new Vector2(dx / FlightSeconds, (dy - 0.5f * Gravity * FlightSeconds * FlightSeconds) / FlightSeconds);
            view = ActorView.Centered(field.ActorRoot, "QuarantineCage");
            warningRing = field.Fx.Create(PixelFxShape.Ring, "QuarantineWarnRing");
            warningFill = field.Fx.Create(PixelFxShape.Halo, "QuarantineWarnFill");
            warningRing.Place(this.target);
            warningFill.Place(this.target);
            warningFill.SetSize(WarningFillDiameter);
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            if (!deployed)
            {
                TickFlight(deltaTime);
                return;
            }

            TickZone(deltaTime);
        }

        public void Dispose()
        {
            warningRing.Destroy();
            warningFill.Destroy();
            view.Destroy();
        }

        private void TickFlight(float deltaTime)
        {
            flightTime += deltaTime;
            velocity.y += Gravity * deltaTime;
            center += velocity * deltaTime;

            VirusPlayer player = field.Player;
            player.SenseHazard(center);
            Rect flightBox = new Rect(center - FlightSize * 0.5f, FlightSize);
            player.TryGraze(flightBox);
            if (flightBox.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                Deploy(ClampToArea(center));
                ApplyZoneToPlayer();
                Refresh();
                return;
            }

            if ((velocity.y >= 0f && center.y >= target.y) || flightTime >= FlightSeconds)
            {
                Deploy(ClampToArea(new Vector2(center.x, target.y)));
                ApplyZoneToPlayer();
                Refresh();
                return;
            }

            Refresh();
        }

        private void TickZone(float deltaTime)
        {
            zoneTime += deltaTime;
            damageCooldown = Mathf.Max(0f, damageCooldown - deltaTime);
            ApplyZoneToPlayer();
            if (zoneTime >= ZoneSeconds)
            {
                IsFinished = true;
                return;
            }

            Refresh();
        }

        private void Deploy(Vector2 landing)
        {
            deployed = true;
            center = landing;
            velocity = Vector2.zero;
            view.SetRotation(0f);
            warningRing.Place(center);
            warningRing.SetSize(ZoneExtent);
            warningFill.Place(center);
            warningFill.SetSize(ZoneHaloDiameter);
            field.Rings.Burst(center, ZoneRingColor, 10f, 36f, 0.22f);
            field.Play(UiSound.Drop);
        }

        private void ApplyZoneToPlayer()
        {
            Rect zoneBox = new Rect(center - ZoneSize * 0.5f, ZoneSize);
            VirusPlayer player = field.Player;
            player.TryGraze(zoneBox);
            if (!zoneBox.Overlaps(player.Hurtbox) || player.IsInvulnerable)
            {
                return;
            }

            player.Slow(SlowScale, SlowSeconds);
            if (!showedTrapText)
            {
                showedTrapText = true;
                field.Numbers.Show(new Vector2(player.Body.Center.x, player.Body.Top - 8f), TrapText, TrapTextColor);
            }

            if (damageCooldown <= 0f)
            {
                damageCooldown = DamageInterval;
                player.TakeDamage(ZoneDamage, center);
            }
        }

        private void Refresh()
        {
            if (!deployed)
            {
                float progress = Mathf.Clamp01(flightTime / FlightSeconds);
                bool pulse = Mathf.FloorToInt(flightTime * 12f) % 2 == 0;
                warningRing.SetSize(Mathf.Lerp(WarningStartDiameter, ZoneExtent, progress));
                warningRing.SetColor(pulse ? WarningRingColor : WarningRingPulse);
                warningFill.SetColor(WarningFillColor);
                view.Show(clock.Loop(field.Sprites.FxCage, FlyFps));
                view.SetRotation(flightTime * SpinSpeed);
                view.Place(center);
                return;
            }

            float remaining = ZoneSeconds - zoneTime;
            bool blink = remaining < BlinkSeconds && Mathf.FloorToInt(remaining * 10f) % 2 == 0;
            view.Show(clock.Loop(field.Sprites.FxCage, ZoneFps));
            view.Place(center);
            view.SetColor(blink ? ZoneSpriteBlink : Color.white);
            warningRing.SetColor(blink ? ZoneRingBlink : ZoneRingColor);
            warningFill.SetColor(blink ? ZoneHaloBlink : ZoneHaloColor);
        }

        private Vector2 ClampToArea(Vector2 point)
        {
            Rect area = field.World.Area;
            float margin = ZoneExtent * 0.5f;
            return new Vector2(
                Mathf.Clamp(point.x, area.xMin + margin, area.xMax - margin),
                Mathf.Clamp(point.y, area.yMin + margin, area.yMax - margin));
        }
    }
}
