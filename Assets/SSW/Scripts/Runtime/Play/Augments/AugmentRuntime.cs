using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class AugmentRuntime : IDisposable
    {
        private const float ShockwaveRadius = 72f;
        private const float ShockwavePush = 230f;
        private const float FreezeRadius = 96f;
        private const int DoomShots = 3;
        private const float DoomInterval = 0.2f;
        private const float DoomSpeed = 260f;
        private const float DoomPower = 0.6f;
        private const float ShockwavePower = 0.5f;
        private const float EchoPower = 0.5f;
        private const float LaserPower = 1.5f;
        private const float OverclockBonus = 0.3f;
        private const float CheerScale = 1.2f;
        private const float EchoDelay = 0.3f;
        private const float EchoWidth = 30f;
        private const float EchoHeight = 24f;
        private const float LaserSeconds = 0.22f;
        private const float LaserHalfHeight = 5f;
        private static readonly Color LaserColor = new Color(0.3f, 0.85f, 1f, 1f);
        private static readonly Color LaserCore = new Color(1f, 1f, 1f, 1f);

        private readonly Playfield field;
        private readonly List<AugmentInfo> installed = new List<AugmentInfo>(8);
        private readonly ActorView aura;
        private readonly BeamView laser;
        private readonly BeamView laserCore;
        private FrameClock auraClock;
        private float overclockTime;
        private float cloneTime;
        private float echoTimer = -1f;
        private Vector2 echoPoint;
        private int echoFacing;
        private int doomLeft;
        private float doomTimer;
        private float laserTime;

        public AugmentRuntime(Playfield field)
        {
            this.field = field;
            aura = ActorView.Centered(field.ActorRoot, "OverclockAura");
            aura.SetVisible(false);
            laser = new BeamView(field.ActorRoot, "PlayerLaser");
            laserCore = new BeamView(field.ActorRoot, "PlayerLaserCore");
            field.Player.Struck += OnStruck;
        }

        public event Action<AugmentInfo> Activated;

        public AugmentCooldowns Cooldowns { get; } = new AugmentCooldowns();
        public IReadOnlyList<AugmentInfo> Installed => installed;
        public bool IsOverclocked => overclockTime > 0f;
        public bool IsCloneArmed => cloneTime > 0f;

        public void Install(AugmentInfo info)
        {
            if (!installed.Contains(info))
            {
                installed.Add(info);
            }
        }

        public bool IsInstalled(AugmentInfo info)
        {
            return installed.Contains(info);
        }

        public bool TryActivate(AugmentInfo info)
        {
            if (!Cooldowns.IsReady(info.Kind) || field.Player.Health.IsDead || field.Player.IsAsleep)
            {
                return false;
            }

            if (!field.Cheats.NoCooldowns)
            {
                Cooldowns.Start(info);
            }

            switch (info.Kind)
            {
                case AugmentKind.Shockwave:
                    Shockwave();
                    break;
                case AugmentKind.Overclock:
                    Overclock(info.Duration);
                    break;
                case AugmentKind.Freeze:
                    Freeze(info.Duration);
                    break;
                case AugmentKind.Doom:
                    doomLeft = DoomShots;
                    doomTimer = 0f;
                    break;
                case AugmentKind.Incubator:
                    field.Spawn(new Hatchling(field, field.Player.Body.Feet));
                    field.Play(UiSound.Drop);
                    break;
                case AugmentKind.Clone:
                    cloneTime = info.Duration;
                    field.Play(UiSound.PowerUp);
                    break;
                case AugmentKind.Cheer:
                    field.Player.Haste(CheerScale, info.Duration);
                    field.Effects.Play(field.Sprites.FxNote, field.Player.Body.Center + new Vector2(0f, -16f), 6f);
                    field.Play(UiSound.PowerUp);
                    break;
                case AugmentKind.Laser:
                    FireLaser();
                    break;
            }

            Activated?.Invoke(info);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (field.Cheats.NoCooldowns)
            {
                Cooldowns.Reset();
            }
            else
            {
                Cooldowns.Tick(deltaTime);
            }

            cloneTime -= deltaTime;
            TickDoom(deltaTime);
            TickEcho(deltaTime);
            TickLaser(deltaTime);
            if (overclockTime <= 0f)
            {
                return;
            }

            overclockTime -= deltaTime;
            auraClock.Advance(deltaTime);
            aura.Show(auraClock.Loop(field.Sprites.FxOverclock, 14f));
            aura.Place(field.Player.Body.Center + new Vector2(0f, -4f));
            if (overclockTime <= 0f)
            {
                field.Player.Stats.AttackSpeedBonus = 0f;
                aura.SetVisible(false);
            }
        }

        public void Reset()
        {
            Cooldowns.Reset();
            cloneTime = 0f;
            echoTimer = -1f;
            doomLeft = 0;
            laserTime = 0f;
            laser.Hide();
            laserCore.Hide();
            if (overclockTime > 0f)
            {
                overclockTime = 0f;
                field.Player.Stats.AttackSpeedBonus = 0f;
                aura.SetVisible(false);
            }
        }

        public void Dispose()
        {
            field.Player.Struck -= OnStruck;
            aura.Destroy();
            laser.Destroy();
            laserCore.Destroy();
        }

        private void Shockwave()
        {
            Vector2 center = field.Player.Body.Center;
            field.Effects.Play(field.Sprites.FxShockwave, center, 16f);
            field.Play(UiSound.Shockwave);
            field.HitStop(0.08f);
            field.Shake(3f, 0.25f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                Vector2 offset = target.Hurtbox.center - center;
                if (!target.CanBeHit || offset.magnitude > ShockwaveRadius)
                {
                    continue;
                }

                Vector2 push = new Vector2(Mathf.Sign(offset.x == 0f ? 1f : offset.x) * ShockwavePush, -140f);
                target.TakeHit(new Hit(field.Player.Stats.Scaled(ShockwavePower), center, push));
            }
        }

        private void Overclock(float duration)
        {
            overclockTime = duration;
            field.Player.Stats.AttackSpeedBonus = OverclockBonus;
            auraClock.Reset();
            aura.SetVisible(true);
            field.Play(UiSound.PowerUp);
        }

        private void Freeze(float duration)
        {
            Vector2 center = field.Player.Body.Center;
            field.Effects.Play(field.Sprites.FxFreeze, center, 14f);
            field.StunEnemies(center, FreezeRadius, duration);
            field.Play(UiSound.Static);
        }

        private void TickDoom(float deltaTime)
        {
            if (doomLeft <= 0)
            {
                return;
            }

            doomTimer -= deltaTime;
            if (doomTimer > 0f)
            {
                return;
            }

            doomTimer = DoomInterval;
            doomLeft--;
            Vector2 from = field.Player.Body.Center;
            Vector2 direction = new Vector2(field.Player.Facing, 0f);
            if (TryFindNearest(from, out Vector2 target))
            {
                direction = (target - from).normalized;
            }

            field.Spawn(new PlayerShot(field, from, direction * DoomSpeed, field.Player.Stats.Scaled(DoomPower)));
            field.Play(UiSound.Shoot);
        }

        private bool TryFindNearest(Vector2 from, out Vector2 point)
        {
            point = default;
            float best = float.MaxValue;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                float distance = (target.Hurtbox.center - from).sqrMagnitude;
                if (target.CanBeHit && distance < best)
                {
                    best = distance;
                    point = target.Hurtbox.center;
                }
            }

            return best < float.MaxValue;
        }

        private void OnStruck(Vector2 contact, int facing)
        {
            if (cloneTime <= 0f)
            {
                return;
            }

            cloneTime = 0f;
            echoTimer = EchoDelay;
            echoPoint = contact;
            echoFacing = facing;
        }

        private void TickEcho(float deltaTime)
        {
            if (echoTimer < 0f)
            {
                return;
            }

            echoTimer -= deltaTime;
            if (echoTimer >= 0f)
            {
                return;
            }

            field.Effects.Play(field.Sprites.FxSlash, echoPoint, 22f, echoFacing);
            field.Play(UiSound.Slash);
            Rect box = new Rect(echoPoint.x - EchoWidth * 0.5f, echoPoint.y - EchoHeight * 0.5f, EchoWidth, EchoHeight);
            int damage = field.Player.Stats.Scaled(EchoPower);
            Vector2 origin = echoPoint - new Vector2(echoFacing * 8f, 0f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (target.CanBeHit && box.Overlaps(target.Hurtbox))
                {
                    target.TakeHit(new Hit(damage, origin, new Vector2(echoFacing * 120f, -70f)));
                    field.Effects.Play(field.Sprites.FxHit, target.Hurtbox.center, 20f);
                }
            }
        }

        private void FireLaser()
        {
            VirusPlayer player = field.Player;
            Vector2 from = player.Body.Center + new Vector2(player.Facing * 6f, -2f);
            Rect area = field.World.Area;
            Vector2 to = new Vector2(player.Facing > 0 ? area.xMax : area.xMin, from.y);
            laser.Show(from, to, LaserHalfHeight * 2f, LaserColor);
            laserCore.Show(from, to, 2f, LaserCore);
            laserTime = LaserSeconds;
            field.Play(UiSound.Shockwave);
            field.HitStop(0.05f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (target.CanBeHit && BeamMath.SegmentHitsRect(from, to, target.Hurtbox, LaserHalfHeight))
                {
                    target.TakeHit(new Hit(player.Stats.Scaled(LaserPower), from, new Vector2(player.Facing * 140f, -60f)));
                    field.Effects.Play(field.Sprites.FxHit, target.Hurtbox.center, 20f);
                }
            }
        }

        private void TickLaser(float deltaTime)
        {
            if (laserTime <= 0f)
            {
                return;
            }

            laserTime -= deltaTime;
            if (laserTime <= 0f)
            {
                laser.Hide();
                laserCore.Hide();
            }
        }
    }
}
