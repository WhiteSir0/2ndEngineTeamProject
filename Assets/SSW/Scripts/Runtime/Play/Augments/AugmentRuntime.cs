using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class AugmentRuntime : IDisposable
    {
        private const float ShockwaveRadius = 96f;
        private const float ShockwavePush = 250f;
        private const float FreezeRadius = 150f;
        private const int DoomShots = 5;
        private const float DoomInterval = 0.09f;
        private const float DoomSpeed = 320f;
        private const float DoomPower = 0.75f;
        private const float ShockwavePower = 0.85f;
        private const float LaserPower = 2.2f;
        private const float OverclockBonus = 0.75f;
        private const float CheerScale = 1.35f;
        private const float LaserSeconds = 0.26f;
        private const float LaserHalfHeight = 7f;
        private const float LaserLength = 820f;
        private static readonly Color LaserColor = new Color(0.3f, 0.88f, 1f, 1f);
        private static readonly Color LaserCore = new Color(1f, 1f, 1f, 1f);
        private static readonly Color DoomColor = new Color32(0xFF, 0x90, 0x40, 0xFF);
        private static readonly Color WaveReflectColor = new Color32(0x60, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly List<AugmentInfo> installed = new List<AugmentInfo>(8);
        private readonly ActorView aura;
        private readonly BeamView laser;
        private readonly BeamView laserCore;
        private FrameClock auraClock;
        private float overclockTime;
        private float cloneTime;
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
                    Vector2 feet = field.Player.Body.Feet;
                    field.Spawn(new Hatchling(field, feet + new Vector2(-10f, 0f)));
                    field.Spawn(new Hatchling(field, feet + new Vector2(10f, 0f)));
                    field.Play(UiSound.Drop);
                    break;
                case AugmentKind.Clone:
                    cloneTime = info.Duration;
                    field.Player.CloneStreamActive = true;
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

            if (cloneTime > 0f)
            {
                cloneTime -= deltaTime;
                if (cloneTime <= 0f)
                {
                    field.Player.CloneStreamActive = false;
                }
            }

            TickDoom(deltaTime);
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
            field.Player.CloneStreamActive = false;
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
            aura.Destroy();
            laser.Destroy();
            laserCore.Destroy();
        }

        private void Shockwave()
        {
            Vector2 center = field.Player.Body.Center;
            field.Effects.Play(field.Sprites.FxShockwave, center, 16f);
            field.Play(UiSound.Shockwave);
            field.HitStop(0.07f);
            field.Shake(3.2f, 0.22f);

            IReadOnlyList<IPlayActor> actors = field.Actors;
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i] is IParryable bullet && bullet.CanParry && (bullet.Center - center).magnitude <= ShockwaveRadius)
                {
                    Vector2 point = bullet.Center;
                    Vector2 vel = bullet.Velocity;
                    bullet.Consume();
                    field.ReflectShot(point, vel, 1.5f, 12f, WaveReflectColor, false);
                }
            }

            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                Vector2 offset = target.Hurtbox.center - center;
                if (!target.CanBeHit || offset.magnitude > ShockwaveRadius)
                {
                    continue;
                }

                Vector2 push = (offset.sqrMagnitude > 0.01f ? offset.normalized : Vector2.right) * ShockwavePush;
                target.TakeHit(new Hit(field.Player.Stats.Scaled(ShockwavePower), center, push, 18f, true));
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
            IReadOnlyList<IPlayActor> actors = field.Actors;
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i] is IParryable bullet && bullet.CanParry && (bullet.Center - center).magnitude <= FreezeRadius)
                {
                    bullet.Consume();
                }
            }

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
            Vector2 direction = field.Player.AimDirection;
            float spread = (doomLeft - DoomShots * 0.5f) * 6f;
            direction = Quaternion.Euler(0f, 0f, spread) * direction;
            PlayerShotSpec spec = new PlayerShotSpec
            {
                Damage = field.Player.Stats.Scaled(DoomPower),
                Homing = 220f,
                Scale = 1.25f,
                Overload = 6f,
                Tint = DoomColor
            };
            field.Spawn(new PlayerShot(field, from, direction * DoomSpeed, spec));
            field.Play(UiSound.Shoot);
        }

        private void FireLaser()
        {
            VirusPlayer player = field.Player;
            Vector2 dir = player.AimDirection;
            Vector2 from = player.Body.Center + dir * 6f;
            Vector2 to = from + dir * LaserLength;
            laser.Show(from, to, LaserHalfHeight * 2f, LaserColor);
            laserCore.Show(from, to, 3f, LaserCore);
            laserTime = LaserSeconds;
            field.Play(UiSound.Shockwave);
            field.HitStop(0.06f);
            field.Shake(2.8f, 0.18f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (target.CanBeHit && BeamMath.SegmentHitsRect(from, to, target.Hurtbox, LaserHalfHeight))
                {
                    target.TakeHit(new Hit(player.Stats.Scaled(LaserPower), from, dir * 180f, 25f, true));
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
