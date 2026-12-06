using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class LaserField
    {
        public const int InvalidHandle = -1;
        private const int Capacity = 32;
        private const int SlotBits = 5;
        private const int SlotMask = Capacity - 1;
        private const int MaxSerial = int.MaxValue >> SlotBits;
        private const int SeedPrime = 7919;
        private const float EdgeMargin = 16f;
        private const float MaxReach = 4096f;
        private const float AxisEpsilon = 0.0001f;
        private const float MinFadeSeconds = 0.05f;
        private const float GrazeRadius = 10f;
        private const float GrazeGap = 0.15f;
        private const float DangerRadius = 56f;
        private const float MinExpand = 0.06f;
        private const float MaxExpand = 0.1f;
        private const float ExpandWidthSpan = 32f;
        private const float ExpandFrom = 0.35f;
        private const float Overshoot = 1.2f;
        private const float OvershootAt = 0.6f;
        private const float FlashWidthScale = 0.4f;
        private const int MinFlashWidth = 3;
        private const float FadeShrink = 0.6f;
        private const float WobbleHz = 20f;
        private const int WobbleStep = 2;
        private const int WobbleChoices = 3;
        private const int WobbleMinWidth = 8;
        private const float SpinRampSeconds = 0.3f;
        private const float SparkGap = 0.07f;
        private const int BlockSparks = 3;
        private const float BlockSparkSpeed = 150f;
        private const float BlockSparkSpread = 75f;
        private const float BlockSparkSeconds = 0.18f;
        private const float ShakeBase = 1.6f;
        private const float ShakePerPixel = 0.06f;
        private const float ShakeSeconds = 0.12f;
        private const float ShakeSecondsPerPixel = 0.004f;
        private const int HitStopWidth = 20;
        private const float HitStopSeconds = 0.03f;
        private const float KickPerPixel = 0.1f;
        private const float MaxKick = 3f;
        private const int MuzzleSparksBase = 8;
        private const int MuzzleSparksMax = 18;
        private const float MuzzleSparkSpeed = 230f;
        private const float MuzzleSparkSpread = 40f;
        private const float MuzzleSparkSeconds = 0.26f;
        private const int EndSparks = 8;
        private const float EndSparkSpeed = 180f;
        private const float EndSparkSpread = 70f;
        private const float EndSparkSeconds = 0.24f;
        private const float RingGrowth = 2f;
        private const float RingReach = 18f;
        private const float RingSeconds = 0.3f;
        private const float CoreRingStart = 4f;
        private const float CoreRingReach = 10f;
        private const float CoreRingSeconds = 0.16f;
        private const int AlarmWidth = 16;
        private const float ReflectTickSeconds = 0.16f;
        private const float ReflectDamageScale = 1.1f;
        private const float ReflectSparkFramesPerSecond = 24f;

        private readonly Playfield field;
        private readonly LaserGraphic graphic;
        private readonly LaserPainter painter;
        private readonly LaserState[] lasers = new LaserState[Capacity];
        private int serial;
        private float clock;
        private float nextReserve;
        private bool alarmCue;
        private bool chargeCue;
        private bool fireCue;

        public LaserField(Playfield field, RectTransform parent)
        {
            this.field = field;
            painter = new LaserPainter(field.Sprites);
            RectTransform rect = PixelNode.Create("Lasers", parent);
            PixelNode.Stretch(rect, 0, 0, 0, 0);
            rect.pivot = new Vector2(0f, 1f);
            graphic = rect.gameObject.AddComponent<LaserGraphic>();
            graphic.Bind(this, painter.Texture);
        }

        public int Count { get; private set; }

        public int Charge(in LaserShot shot)
        {
            int slot = FreeSlot();
            if (slot < 0)
            {
                return InvalidHandle;
            }

            serial = serial >= MaxSerial ? 1 : serial + 1;
            int width = Mathf.Max(1, Mathf.RoundToInt(shot.Width));
            lasers[slot] = new LaserState
            {
                Serial = serial,
                Seed = serial * SeedPrime,
                Active = true,
                Phase = LaserPhase.Warning,
                Origin = shot.Origin,
                Direction = Heading(shot.Angle),
                BaseAngle = shot.Angle,
                Length = shot.Length,
                Width = width,
                Tint = shot.Tint,
                Damage = shot.Damage,
                Motion = shot.Motion,
                Sweep = shot.Motion == LaserMotion.Sweep ? shot.EndAngle - shot.Angle : 0f,
                Spin = shot.Spin,
                LockLead = shot.LockLead,
                WarningSeconds = shot.WarningSeconds,
                ChargeSeconds = shot.ChargeSeconds,
                ExpandSeconds = Mathf.Lerp(MinExpand, MaxExpand, width / ExpandWidthSpan),
                SustainSeconds = shot.SustainSeconds,
                FadeSeconds = Mathf.Max(MinFadeSeconds, shot.FadeSeconds),
                DangerPip = shot.DangerPip,
                Owner = shot.Owner
            };
            Count++;
            alarmCue |= width >= AlarmWidth;
            return slot | serial << SlotBits;
        }

        public bool TryReserve(int needed, int limit, float stagger)
        {
            if (Count + needed > limit || clock < nextReserve)
            {
                return false;
            }

            nextReserve = clock + stagger;
            return true;
        }

        public bool IsAlive(int handle)
        {
            return TryFind(handle, out _);
        }

        public bool IsFiring(int handle)
        {
            return TryFind(handle, out int slot) && lasers[slot].IsLethal;
        }

        public bool IsBlocked(int handle)
        {
            return TryFind(handle, out int slot) && lasers[slot].IsLethal && lasers[slot].Blocked;
        }

        public void Move(int handle, Vector2 origin)
        {
            if (TryFind(handle, out int slot))
            {
                lasers[slot].Origin = origin;
            }
        }

        public void Move(int handle, Vector2 origin, float angle)
        {
            if (TryFind(handle, out int slot))
            {
                lasers[slot].Origin = origin;
                lasers[slot].BaseAngle = angle;
            }
        }

        public void Cancel(int handle)
        {
            if (TryFind(handle, out int slot) && lasers[slot].Phase != LaserPhase.Fade)
            {
                Abort(ref lasers[slot]);
            }
        }

        public int CancelAll()
        {
            int cancelled = 0;
            for (int i = 0; i < Capacity; i++)
            {
                if (lasers[i].Active && lasers[i].Phase != LaserPhase.Fade)
                {
                    Abort(ref lasers[i]);
                    cancelled++;
                }
            }

            return cancelled;
        }

        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
            {
                lasers[i] = default;
            }

            Count = 0;
            alarmCue = false;
            chargeCue = false;
            fireCue = false;
            graphic.SetVerticesDirty();
        }

        public void Tick(float deltaTime)
        {
            clock += deltaTime;
            VirusPlayer player = field.Player;
            Vector2 core = player.Body.Center;
            Rect area = field.World.Area;
            bool vulnerable = !player.IsInvulnerable && !player.Health.IsDead && !field.Cheats.Invincible;
            Strike strike = default;
            for (int i = 0; i < Capacity; i++)
            {
                ref LaserState laser = ref lasers[i];
                if (!laser.Active)
                {
                    continue;
                }

                Advance(ref laser, deltaTime);
                if (!laser.Active)
                {
                    continue;
                }

                Steer(ref laser, deltaTime, core);
                Trace(ref laser, deltaTime, area);
                Shape(ref laser);
                if (laser.Igniting)
                {
                    Ignite(ref laser);
                }

                if (laser.Phase == LaserPhase.Charge || laser.IsLethal)
                {
                    Threaten(ref laser, player, core, vulnerable, ref strike);
                }

                if (laser.IsLethal && laser.Blocked)
                {
                    Spray(ref laser);
                }

                if (laser.IsLethal && laser.Mirrored && laser.Owner != null)
                {
                    Reflect(ref laser, deltaTime);
                }
            }

            PlayCues();
            if (strike.Hit)
            {
                player.TakeDamage(strike.Damage, strike.Point);
            }

            graphic.SetVerticesDirty();
        }

        public void Populate(VertexHelper vh)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (lasers[i].Active)
                {
                    painter.PaintBody(vh, lasers[i]);
                }
            }

            for (int i = 0; i < Capacity; i++)
            {
                if (lasers[i].Active)
                {
                    painter.PaintGlow(vh, lasers[i]);
                }
            }
        }

        private int FreeSlot()
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (!lasers[i].Active)
                {
                    return i;
                }
            }

            return InvalidHandle;
        }

        private bool TryFind(int handle, out int slot)
        {
            slot = handle & SlotMask;
            return lasers[slot].Active && lasers[slot].Serial == handle >> SlotBits;
        }

        private void Advance(ref LaserState laser, float deltaTime)
        {
            laser.Age += deltaTime;
            laser.PhaseTime += deltaTime;
            laser.GrazeCooldown -= deltaTime;
            laser.SparkCooldown -= deltaTime;
            float duration = laser.Duration;
            while (laser.PhaseTime >= duration)
            {
                laser.PhaseTime -= duration;
                if (laser.Phase == LaserPhase.Fade)
                {
                    laser = default;
                    Count--;
                    return;
                }

                Enter(ref laser, laser.Phase + 1);
                duration = laser.Duration;
            }
        }

        private void Enter(ref LaserState laser, LaserPhase phase)
        {
            if (phase == LaserPhase.Fade)
            {
                BeginFade(ref laser);
                return;
            }

            laser.Phase = phase;
            if (phase == LaserPhase.Charge)
            {
                chargeCue = true;
            }
            else if (phase == LaserPhase.Fire)
            {
                laser.Fired = true;
                laser.Igniting = true;
            }
        }

        private static void BeginFade(ref LaserState laser)
        {
            laser.FadeFrom = laser.DrawWidth;
            laser.Phase = LaserPhase.Fade;
        }

        private static void Abort(ref LaserState laser)
        {
            BeginFade(ref laser);
            laser.PhaseTime = 0f;
        }

        private static void Steer(ref LaserState laser, float deltaTime, Vector2 core)
        {
            switch (laser.Motion)
            {
                case LaserMotion.Aimed:
                    Track(ref laser, core);
                    break;
                case LaserMotion.Sweep:
                    if (laser.Phase == LaserPhase.Sustain)
                    {
                        laser.Offset = laser.Sweep * Mathf.SmoothStep(0f, 1f, laser.Progress);
                    }

                    break;
                case LaserMotion.Spin:
                    if (laser.Phase >= LaserPhase.Fire)
                    {
                        laser.SpinSpeed = Mathf.MoveTowards(laser.SpinSpeed, laser.Spin, Mathf.Abs(laser.Spin) * deltaTime / SpinRampSeconds);
                        laser.Offset += laser.SpinSpeed * deltaTime;
                    }

                    break;
            }

            laser.Direction = Heading(laser.BaseAngle + laser.Offset);
        }

        private static void Track(ref LaserState laser, Vector2 core)
        {
            if (laser.Locked)
            {
                return;
            }

            bool due = laser.Phase > LaserPhase.Charge || (laser.Phase == LaserPhase.Charge && laser.ChargeSeconds - laser.PhaseTime <= laser.LockLead);
            if (due)
            {
                laser.Locked = true;
                laser.LockedAt = laser.Age;
                return;
            }

            Vector2 delta = core - laser.Origin;
            laser.BaseAngle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        }

        private void Trace(ref LaserState laser, float deltaTime, Rect area)
        {
            float screen = EdgeDistance(laser.Origin, laser.Direction, area);
            float limit = laser.Length > 0f ? laser.Length : screen + EdgeMargin;
            laser.Blocked = field.Infection.TryBlockBeam(laser.Origin, laser.Direction, limit, laser.IsLethal ? deltaTime : 0f, out float reach, out _, out bool mirrored);
            laser.Mirrored = mirrored;
            laser.Reach = reach;
            laser.Visible = Mathf.Min(reach, screen);
            laser.EndVisible = reach <= screen;
        }

        private static void Shape(ref LaserState laser)
        {
            laser.BodyWidth = BodyWidth(laser);
            laser.DrawWidth = laser.Phase == LaserPhase.Sustain ? Mathf.Max(1, laser.BodyWidth + Wobble(laser)) : laser.BodyWidth;
        }

        private static int BodyWidth(in LaserState laser)
        {
            switch (laser.Phase)
            {
                case LaserPhase.Fire:
                    return laser.IsFlashing ? Mathf.Max(MinFlashWidth, Mathf.RoundToInt(laser.Width * FlashWidthScale)) : ExpandedWidth(laser);
                case LaserPhase.Sustain:
                    return laser.Width;
                case LaserPhase.Fade:
                    return laser.Fired ? Mathf.Max(1, Mathf.RoundToInt(Mathf.Lerp(laser.FadeFrom, 1f, laser.Progress / FadeShrink))) : 0;
                default:
                    return 0;
            }
        }

        private static int ExpandedWidth(in LaserState laser)
        {
            float t = (laser.PhaseTime - LaserState.FlashSeconds) / laser.ExpandSeconds;
            float scale = t < OvershootAt
                ? Mathf.Lerp(ExpandFrom, Overshoot, t / OvershootAt)
                : Mathf.Lerp(Overshoot, 1f, (t - OvershootAt) / (1f - OvershootAt));
            return Mathf.Max(1, Mathf.RoundToInt(laser.Width * scale));
        }

        private static int Wobble(in LaserState laser)
        {
            if (laser.Width < WobbleMinWidth)
            {
                return 0;
            }

            int choice = LaserNoise.Pick(laser.Seed, LaserNoise.Step(laser.Age, WobbleHz), WobbleChoices);
            return (choice - 1) * WobbleStep;
        }

        private void Ignite(ref LaserState laser)
        {
            laser.Igniting = false;
            fireCue = true;
            int width = laser.Width;
            Vector2 muzzle = laser.Origin;
            Color light = LaserTints.Light(laser.Tint);
            field.Shake(ShakeBase + width * ShakePerPixel, ShakeSeconds + width * ShakeSecondsPerPixel);
            if (width >= HitStopWidth)
            {
                field.HitStop(HitStopSeconds);
            }

            field.Kick(laser.Direction * Mathf.Min(MaxKick, width * KickPerPixel));
            field.Rings.Burst(muzzle, light, width * 0.5f, width * RingGrowth + RingReach, RingSeconds);
            field.Rings.Burst(muzzle, Color.white, CoreRingStart, width + CoreRingReach, CoreRingSeconds);
            int muzzleSparks = Mathf.Min(MuzzleSparksMax, MuzzleSparksBase + width / 3);
            field.Sparks.Burst(muzzle, laser.Direction, muzzleSparks, MuzzleSparkSpeed, Color.white, light, MuzzleSparkSpread, MuzzleSparkSeconds, 2);
            if (laser.EndVisible)
            {
                field.Sparks.Burst(laser.End, -laser.Direction, EndSparks, EndSparkSpeed, Color.white, light, EndSparkSpread, EndSparkSeconds, 2);
            }
        }

        private void Threaten(ref LaserState laser, VirusPlayer player, Vector2 core, bool vulnerable, ref Strike strike)
        {
            Vector2 from = laser.Origin;
            Vector2 closest = from + laser.Direction * Mathf.Clamp(Vector2.Dot(core - from, laser.Direction), 0f, laser.Reach);
            float distance = (core - closest).magnitude;
            if (distance < DangerRadius)
            {
                player.SenseHazard(closest);
            }

            if (!laser.IsLethal)
            {
                return;
            }

            float radius = LaserBands.HitHalfWidth(laser.BodyWidth) + PlayerTuning.BulletHitRadius;
            if (distance >= radius + GrazeRadius)
            {
                return;
            }

            if (player.IsDashing)
            {
                player.TryGrazeSegment(from, laser.End, radius);
                return;
            }

            if (distance < radius)
            {
                if (vulnerable && !strike.Hit)
                {
                    strike = new Strike(closest, laser.Damage);
                }

                return;
            }

            if (laser.GrazeCooldown <= 0f)
            {
                laser.GrazeCooldown = GrazeGap;
                player.GrazeDanmaku(closest);
            }
        }

        private void Reflect(ref LaserState laser, float deltaTime)
        {
            laser.ReflectCooldown -= deltaTime;
            if (laser.ReflectCooldown > 0f || !laser.Owner.CanBeHit)
            {
                return;
            }

            laser.ReflectCooldown = ReflectTickSeconds;
            laser.Owner.TakeHit(new Hit(field.Player.Stats.Scaled(ReflectDamageScale), laser.Origin, Vector2.zero, 0f, true));
            field.Effects.Play(field.Sprites.FxHit, laser.Origin, ReflectSparkFramesPerSecond);
        }

        private void Spray(ref LaserState laser)
        {
            if (laser.SparkCooldown > 0f)
            {
                return;
            }

            laser.SparkCooldown = SparkGap;
            field.Sparks.Burst(laser.End, -laser.Direction, BlockSparks, BlockSparkSpeed, Color.white, LaserTints.Light(laser.Tint), BlockSparkSpread, BlockSparkSeconds, 2);
        }

        private void PlayCues()
        {
            if (alarmCue)
            {
                field.Play(UiSound.Alarm);
            }

            if (chargeCue)
            {
                field.Play(UiSound.Spawn);
            }

            if (fireCue)
            {
                field.Play(UiSound.Shockwave);
            }

            alarmCue = false;
            chargeCue = false;
            fireCue = false;
        }

        private static float EdgeDistance(Vector2 origin, Vector2 direction, Rect area)
        {
            float reach = Mathf.Min(Exit(origin.x, direction.x, area.xMin, area.xMax), Exit(origin.y, direction.y, area.yMin, area.yMax));
            return Mathf.Max(0f, reach);
        }

        private static float Exit(float origin, float step, float min, float max)
        {
            if (step > AxisEpsilon)
            {
                return (max - origin) / step;
            }

            if (step < -AxisEpsilon)
            {
                return (min - origin) / step;
            }

            return MaxReach;
        }

        private static Vector2 Heading(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        private readonly struct Strike
        {
            public Strike(Vector2 point, int damage)
            {
                Hit = true;
                Point = point;
                Damage = damage;
            }

            public bool Hit { get; }
            public Vector2 Point { get; }
            public int Damage { get; }
        }
    }
}
