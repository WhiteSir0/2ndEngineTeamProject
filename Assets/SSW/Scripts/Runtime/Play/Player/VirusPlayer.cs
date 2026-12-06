using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public sealed class VirusPlayer : IDisposable
    {
        private const float BlinkInterval = 0.08f;
        private const float HitStopSeconds = 0.05f;
        private const float GhostInterval = 0.05f;
        private const float EchoDelay = 0.11f;
        private const float DashBombRadius = 56f;
        private const float ShieldBaseCooldown = 12f;
        private const float SnoreInterval = 0.5f;
        private const float SpitSeconds = 0.11f;
        private const float SpitRecoil = 2f;
        private const float SpitReach = 10f;
        private const int SpitFrame = 2;
        private const float DangerRadius = 56f;
        private const float DangerHold = 0.4f;
        private const string SnoreText = "Z";
        private const int PassiveGrazesPerOvercharge = 5;
        private const int DanmakuGrazesPerOvercharge = 14;
        private const float DanmakuGrazeDashRefund = 0.05f;
        private const float GrazeFxGap = 0.07f;
        private static readonly Color SlowColor = new Color(0.6f, 0.75f, 1f, 1f);
        private static readonly Color SleepColor = new Color(0.82f, 0.7f, 1f, 1f);
        private static readonly Color OverchargeColor = new Color32(0x70, 0xF8, 0xFF, 0xFF);
        private static readonly Color FeverColor = new Color32(0xFF, 0xE8, 0x78, 0xFF);
        private static readonly Color ShieldTint = new Color32(0xC8, 0xFF, 0xE0, 0xFF);
        private static readonly Color GhostColor = new Color(0.35f, 0.92f, 1f, 0.65f);
        private static readonly Color HurtNumberColor = new Color(1f, 0.35f, 0.35f, 1f);
        private static readonly Color GrazeColor = new Color32(0x60, 0xFF, 0xD0, 0xFF);
        private static readonly Color ParryColor = new Color32(0xFF, 0xE4, 0x55, 0xFF);
        private static readonly Color PingColor = new Color32(0x98, 0xB8, 0xFF, 0xFF);
        private static readonly Color CoreRimColor = new Color32(0x18, 0xE8, 0xFF, 0xD0);
        private static readonly Color CoreDotColor = new Color32(0xFF, 0xFF, 0xFF, 0xF0);
        private static readonly Color SpitColor = new Color32(0xFF, 0xD3, 0xEA, 0xFF);

        private readonly Playfield field;
        private readonly PlayerInput input;
        private readonly ActorView view;
        private readonly RectTransform coreRoot;
        private readonly Image coreRim;
        private readonly Image coreDot;
        private readonly AimReticle reticle;
        private readonly HashSet<IHittable> struck = new HashSet<IHittable>();
        private FrameClock clock;
        private Vector2 dashDir = Vector2.right;
        private Vector2 aimDir = Vector2.right;
        private Vector2 aimPoint;
        private float dashTime;
        private float dashCooldown;
        private float ghostTimer;
        private float grazeGrace;
        private float grazeCooldown;
        private float grazeFlash;
        private int grazeStreak;
        private int passiveGrazes;
        private float overchargeTime;
        private int overchargeShots;
        private float fireCooldown;
        private int shotCounter;
        private float echoTimer = -1f;
        private Vector2 echoDir;
        private float slashTime;
        private float slashCooldown;
        private float parryCooldown;
        private Vector2 slashDir = Vector2.right;
        private float invulnerable;
        private float hurtStun;
        private float floorTimer;
        private float hasteScale = 1f;
        private float hasteTime;
        private float slowScale = 1f;
        private float slowTime;
        private float sleepTime;
        private float snoreTimer;
        private float shieldTimer;
        private bool shieldReady;
        private bool cloneStream;
        private float stretchTime;
        private float spitTime;
        private Vector2 spitDir = Vector2.right;
        private float dangerTime;
        private float grazeFxCooldown;
        private int danmakuGrazes;
        private Vector2 targetStretch = Vector2.one;

        public VirusPlayer(Playfield field, PlayerInput input, Vector2 feet, PlayerStats stats = null)
        {
            this.field = field;
            this.input = input;
            Stats = stats ?? new PlayerStats();
            Body = new PlatformBody(new Vector2(PlayerTuning.BodyWidth, PlayerTuning.BodyHeight))
            {
                FreeFlight = true,
                GravityScale = 0f
            };
            Body.PlaceFeet(feet);
            Health = new Health(Stats.MaxHealth);
            view = ActorView.Centered(field.ActorRoot, "Player");
            coreRoot = PixelNode.Create("HitboxCore", field.ActorRoot);
            PixelNode.Place(coreRoot, 0, 0, 6, 6);
            coreRim = PixelNode.AddImage(coreRoot, null, CoreRimColor);
            coreDot = PixelNode.CreateImage("Dot", coreRoot, new RectInt(1, 1, 4, 4), null, CoreDotColor);
            reticle = new AimReticle(field.ActorRoot);
            field.Track(Body);
            aimPoint = Body.Center + new Vector2(40f, 0f);
            UpdateView(0f);
        }

        public event Action Jumped;
        public event Action Dashed;
        public event Action Attacked;
        public event Action JustDodged;
        public event Action Parried;
        public event Action<Vector2, int> Struck;

        public PlatformBody Body { get; }
        public Health Health { get; }
        public int Facing { get; private set; } = 1;
        public bool ControlsEnabled { get; set; } = true;
        public PlayerStats Stats { get; }
        public float DistanceWalked { get; private set; }
        public Vector2 AimDirection => aimDir;
        public Vector2 AimPoint => aimPoint;
        public bool IsInvulnerable => invulnerable > 0f || dashTime > 0f;
        public bool IsDashing => dashTime > 0f;
        public bool IsAttacking => slashTime > 0f;
        public bool IsOvercharged => overchargeShots > 0 && overchargeTime > 0f;
        public bool HasShield => shieldReady;
        public bool CloneStreamActive { get => cloneStream; set => cloneStream = value; }
        public float DashCooldownRemaining => Mathf.Max(0f, dashCooldown);
        public float ParryCooldownRemaining => Mathf.Max(0f, parryCooldown);
        public Rect Hurtbox => Body.Bounds;
        public bool IsHasted => hasteTime > 0f;
        public bool IsSlowed => slowTime > 0f;
        public bool IsAsleep => sleepTime > 0f;
        public bool IsFocused { get; private set; }
        public bool ShowsHitbox => IsFocused && !Health.IsDead;

        private float SpeedScale => (1f + Stats.MoveSpeedBonus) * (hasteTime > 0f ? hasteScale : 1f) * (slowTime > 0f ? slowScale : 1f) * (IsFocused ? PlayerTuning.FocusSpeedScale : 1f) * field.Cheats.MoveScale;

        private Rect GrazeBox
        {
            get
            {
                Rect box = Body.Bounds;
                float m = PlayerTuning.GrazeMargin;
                return new Rect(box.x - m, box.y - m, box.width + m * 2f, box.height + m * 2f);
            }
        }

        public void Tick(float deltaTime)
        {
            if (Health.IsDead)
            {
                reticle.Update(aimPoint, false, false);
                UpdateView(deltaTime);
                return;
            }

            input.Sample();
            IsFocused = input.FocusHeld && ControlsEnabled;
            UpdateAim();
            field.Selector.Tick(input, deltaTime, ControlsEnabled, TrySlash);
            ReadActions();
            TickTimers(deltaTime);
            TickEchoShot(deltaTime);
            TickShield(deltaTime);

            if (dashTime > 0f)
            {
                Dash(deltaTime);
            }
            else
            {
                MoveFree(deltaTime);
            }

            Vector2 previous = Body.Position;
            field.World.Step(Body, deltaTime);
            DistanceWalked += Vector2.Distance(Body.Position, previous);

            StrikeSlashTargets();
            TakeFloorDamage(deltaTime);
            reticle.Update(aimPoint, ControlsEnabled && !field.Selector.IsSelecting, IsOvercharged);
            UpdateView(deltaTime);
        }

        public bool TryGraze(Rect hazard)
        {
            if (Health.IsDead || grazeCooldown > 0f || (dashTime <= 0f && grazeGrace <= 0f))
            {
                return false;
            }

            if (!GrazeBox.Overlaps(hazard))
            {
                return false;
            }

            TriggerJustDodge();
            return true;
        }

        public void SenseHazard(Vector2 point)
        {
            if ((point - Body.Center).sqrMagnitude <= DangerRadius * DangerRadius)
            {
                dangerTime = DangerHold;
            }
        }

        public bool TryPassiveGraze(Rect hazard, Vector2 source)
        {
            if (Health.IsDead || dashTime > 0f || !GrazeBox.Overlaps(hazard))
            {
                return false;
            }

            GrazeSpark(source);
            field.Combo.Add(1);
            ReduceDashCooldown(0.12f);
            passiveGrazes++;
            if (passiveGrazes >= PassiveGrazesPerOvercharge)
            {
                passiveGrazes = 0;
                Overcharge();
            }
            else
            {
                field.Play(UiSound.Hover);
            }

            return true;
        }

        public void GrazeDanmaku(Vector2 source)
        {
            ReduceDashCooldown(DanmakuGrazeDashRefund);
            danmakuGrazes++;
            if (danmakuGrazes >= DanmakuGrazesPerOvercharge)
            {
                danmakuGrazes = 0;
                field.Combo.Add(1);
                Overcharge();
                return;
            }

            if (grazeFxCooldown > 0f)
            {
                return;
            }

            grazeFxCooldown = GrazeFxGap;
            GrazeSpark(source);
            field.Play(UiSound.Hover);
        }

        private void GrazeSpark(Vector2 source)
        {
            Vector2 sparkPos = Vector2.Lerp(Body.Center, source, 0.45f);
            Vector2 away = Body.Center - source;
            field.Sparks.Burst(sparkPos, away, 4, 115f, Color.white, GrazeColor, 55f, 0.16f, 2);
            grazeFlash = 0.22f;
        }

        private void Overcharge()
        {
            overchargeShots = Mathf.Max(overchargeShots, 3);
            overchargeTime = PlayerTuning.OverchargeSeconds;
            field.Play(UiSound.PowerUp);
            field.Numbers.Show(Body.Center + new Vector2(0f, -14f), Mal.overcharge, OverchargeColor);
            field.Sparks.Burst(Body.Center, Vector2.right, 10, 150f, Color.white, OverchargeColor, 180f, 0.24f, 2);
        }

        public bool TryGrazeSegment(Vector2 from, Vector2 to, float radius)
        {
            if (Health.IsDead || grazeCooldown > 0f || (dashTime <= 0f && grazeGrace <= 0f))
            {
                return false;
            }

            if (!BeamMath.SegmentHitsRect(from, to, GrazeBox, radius))
            {
                return false;
            }

            TriggerJustDodge();
            return true;
        }

        public void ReduceDashCooldown(float seconds)
        {
            dashCooldown = Mathf.Max(0f, dashCooldown - seconds);
        }

        public void TakeDamage(int amount, Vector2 from)
        {
            if (IsInvulnerable || Health.IsDead || field.Cheats.Invincible)
            {
                return;
            }

            if (shieldReady)
            {
                shieldReady = false;
                shieldTimer = ShieldBaseCooldown / Mathf.Max(1, Stats.AutoShieldTier);
                invulnerable = PlayerTuning.InvulnerableTime * 0.7f;
                field.Effects.Play(field.Sprites.FxShockwave, Body.Center, 18f);
                field.Play(UiSound.Install);
                field.Numbers.Show(Body.Center + new Vector2(0f, -10f), Mal.rofile, ShieldTint);
                return;
            }

            int dealt = Health.Damage(Stats.Reduce(field.Threat.Damage(amount)));
            field.Combo.Reset();
            field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), dealt, HurtNumberColor);
            field.Shake(2.6f, 0.2f);
            invulnerable = PlayerTuning.InvulnerableTime;
            hurtStun = PlayerTuning.HurtStunTime;
            sleepTime = 0f;
            slashTime = 0f;
            Vector2 away = Body.Center - from;
            Vector2 knockDir = away.sqrMagnitude > 0.01f ? away.normalized : new Vector2(-Facing, 0f);
            Body.Velocity = knockDir * PlayerTuning.HurtKnockbackX;
            TriggerStretch(0.72f, 1.3f);
            field.Play(UiSound.Hurt);
            field.HitStop(HitStopSeconds);
        }

        public void Haste(float scale, float seconds)
        {
            hasteScale = scale;
            hasteTime = seconds;
        }

        public void Slow(float scale, float seconds)
        {
            slowScale = scale;
            slowTime = seconds;
        }

        public bool Sleep(float seconds)
        {
            if (IsAsleep || Health.IsDead || field.Cheats.Invincible)
            {
                return false;
            }

            sleepTime = seconds;
            snoreTimer = 0f;
            slashTime = 0f;
            field.Play(UiSound.Static);
            return true;
        }

        public void Respawn(Vector2 feet)
        {
            hasteTime = 0f;
            slowTime = 0f;
            sleepTime = 0f;
            overchargeTime = 0f;
            overchargeShots = 0;
            grazeCooldown = 0f;
            grazeGrace = 0f;
            Body.Detach();
            Body.PlaceFeet(feet);
            Body.Velocity = Vector2.zero;
            Body.FreeFlight = true;
            Body.GravityScale = 0f;
            dashTime = 0f;
            dashCooldown = 0f;
            slashTime = 0f;
            slashCooldown = 0f;
            parryCooldown = 0f;
            fireCooldown = 0f;
            hurtStun = 0f;
            invulnerable = PlayerTuning.InvulnerableTime;
            shieldReady = Stats.AutoShieldTier > 0;
            shieldTimer = 0f;
            UpdateView(0f);
        }

        public void Dispose()
        {
            field.Untrack(Body);
            reticle.Destroy();
            Object.Destroy(coreRoot.gameObject);
            view.Destroy();
        }

        public void TrySlash()
        {
            if (!ControlsEnabled || hurtStun > 0f || IsAsleep || slashCooldown > 0f)
            {
                return;
            }

            BeginSlash();
        }

        private void UpdateAim()
        {
            aimPoint = field.PointerToField(input.PointerScreen);
            Vector2 toMouse = aimPoint - Body.Center;
            if (toMouse.sqrMagnitude > 4f)
            {
                aimDir = toMouse.normalized;
            }
        }

        private void ReadActions()
        {
            if (!ControlsEnabled || hurtStun > 0f || IsAsleep)
            {
                return;
            }

            if (input.DashPressed && dashTime <= 0f && dashCooldown <= 0f)
            {
                BeginDash();
            }

            if (input.SlashPressed && slashCooldown <= 0f)
            {
                BeginSlash();
            }

            if (input.FireHeld && fireCooldown <= 0f && !field.Selector.IsSelecting)
            {
                FireVolley();
            }
        }

        private void TickTimers(float deltaTime)
        {
            dashCooldown = Mathf.Max(0f, dashCooldown - deltaTime);
            fireCooldown = Mathf.Max(0f, fireCooldown - deltaTime);
            slashCooldown = Mathf.Max(0f, slashCooldown - deltaTime);
            if (parryCooldown > 0f)
            {
                parryCooldown -= deltaTime;
                if (parryCooldown <= 0f)
                {
                    field.Numbers.Show(Body.Center + new Vector2(0f, -14f), Mal.parryready, ParryColor);
                }
            }

            invulnerable = Mathf.Max(0f, invulnerable - deltaTime);
            hurtStun = Mathf.Max(0f, hurtStun - deltaTime);
            hasteTime = Mathf.Max(0f, hasteTime - deltaTime);
            slowTime = Mathf.Max(0f, slowTime - deltaTime);
            grazeGrace = Mathf.Max(0f, grazeGrace - deltaTime);
            grazeCooldown = Mathf.Max(0f, grazeCooldown - deltaTime);
            grazeFlash = Mathf.Max(0f, grazeFlash - deltaTime);
            dangerTime = Mathf.Max(0f, dangerTime - deltaTime);
            grazeFxCooldown -= deltaTime;
            if (overchargeTime > 0f)
            {
                overchargeTime -= deltaTime;
                if (overchargeTime <= 0f)
                {
                    overchargeShots = 0;
                }
            }

            if (stretchTime > 0f)
            {
                stretchTime = Mathf.Max(0f, stretchTime - deltaTime);
            }

            spitTime = Mathf.Max(0f, spitTime - deltaTime);

            Snore(deltaTime);
            if (slashTime > 0f)
            {
                slashTime -= deltaTime;
                if (slashTime <= 0f)
                {
                    struck.Clear();
                }
            }
        }

        private void TickShield(float deltaTime)
        {
            if (Stats.AutoShieldTier <= 0)
            {
                shieldReady = false;
                return;
            }

            if (shieldReady)
            {
                return;
            }

            shieldTimer -= deltaTime;
            if (shieldTimer <= 0f)
            {
                shieldReady = true;
                field.Play(UiSound.PowerUp);
            }
        }

        private void TickEchoShot(float deltaTime)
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

            SpawnShot(echoDir, false, 0.75f, new Color32(0xA0, 0xFF, 0xB8, 0xFF));
            Spit(echoDir, PingColor);
        }

        private void Snore(float deltaTime)
        {
            if (!IsAsleep)
            {
                return;
            }

            sleepTime -= deltaTime;
            snoreTimer -= deltaTime;
            if (snoreTimer > 0f)
            {
                return;
            }

            snoreTimer = SnoreInterval;
            field.Numbers.Show(new Vector2(Body.Center.x + Facing * 4f, Body.Top - 2f), SnoreText, SleepColor);
        }

        private void MoveFree(float deltaTime)
        {
            Vector2 move = ControlsEnabled && hurtStun <= 0f && !IsAsleep ? input.Move : Vector2.zero;
            Vector2 desired = move * (PlayerTuning.MoveSpeed * SpeedScale);
            float accel = move.sqrMagnitude > 0.01f ? PlayerTuning.GroundAcceleration : PlayerTuning.AirAcceleration;
            Body.Velocity = Vector2.MoveTowards(Body.Velocity, desired, accel * deltaTime);

            if (input.FireHeld || slashTime > 0f)
            {
                if (Mathf.Abs(aimDir.x) > 0.05f)
                {
                    Facing = aimDir.x >= 0f ? 1 : -1;
                }
            }
            else if (Mathf.Abs(move.x) > 0.05f)
            {
                Facing = move.x > 0f ? 1 : -1;
            }
        }

        private void BeginDash()
        {
            Vector2 move = input.Move;
            dashDir = move.sqrMagnitude > 0.01f ? move.normalized : aimDir;
            if (Mathf.Abs(dashDir.x) > 0.05f)
            {
                Facing = dashDir.x >= 0f ? 1 : -1;
            }

            dashTime = PlayerTuning.DashDuration;
            ghostTimer = 0f;
            grazeGrace = PlayerTuning.GrazeGrace;
            TriggerStretch(1.32f, 0.76f);
            field.Play(UiSound.Dash);
            field.Effects.Play(field.Sprites.FxDust, Body.Feet, 16f, Facing);
            if (Stats.DashBombTier > 0)
            {
                SpawnDashBomb();
            }

            Dashed?.Invoke();
            Jumped?.Invoke();
        }

        private void Dash(float deltaTime)
        {
            dashTime -= deltaTime;
            Body.Velocity = dashDir * PlayerTuning.DashSpeed;
            ghostTimer -= deltaTime;
            if (ghostTimer <= 0f)
            {
                ghostTimer = GhostInterval;
                Sprite sprite = view.Current ?? field.Sprites.PlayerDash[0];
                field.Spawn(new Afterimage(field, sprite, Body.Center, Facing, IsOvercharged ? OverchargeColor : GhostColor));
            }

            if (dashTime > 0f)
            {
                return;
            }

            float hasteDash = hasteTime > 0f ? 0.6f : 1f;
            dashCooldown = PlayerTuning.DashCooldown * Stats.DashCooldownScale * hasteDash;
            grazeGrace = PlayerTuning.GrazeGrace;
            Body.Velocity *= 0.45f;
            TriggerStretch(0.85f, 1.18f);
        }

        private void SpawnDashBomb()
        {
            Vector2 center = Body.Center;
            int damage = Stats.Scaled(1.1f * Stats.DashBombTier);
            field.Effects.Play(field.Sprites.FxShockwave, center, 22f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || (target.Hurtbox.center - center).magnitude > DashBombRadius)
                {
                    continue;
                }

                target.TakeHit(new Hit(damage, center, (target.Hurtbox.center - center).normalized * 120f, 10f));
            }
        }

        private void TriggerJustDodge()
        {
            grazeCooldown = PlayerTuning.GrazeCooldown;
            dashCooldown = 0f;
            overchargeShots = 3;
            overchargeTime = PlayerTuning.OverchargeSeconds;
            grazeStreak++;
            if (grazeStreak >= 5)
            {
                grazeStreak = 0;
                Health.Heal(2);
            }

            field.Combo.Add(3);
            field.HitStop(0.045f);
            field.Shake(1.8f, 0.09f);
            field.Play(UiSound.PowerUp);
            field.Effects.Play(field.Sprites.FxShockwave, Body.Center, 26f);
            field.Sparks.Burst(Body.Center, -dashDir, 12, 185f, Color.white, GrazeColor, 180f, 0.25f, 2);
            field.Numbers.Show(Body.Center + new Vector2(0f, -14f), Mal.graze, GrazeColor);
            grazeFlash = 0.35f;
            JustDodged?.Invoke();
        }

        private void FireVolley()
        {
            bool overcharged = IsOvercharged;
            if (overcharged)
            {
                overchargeShots--;
                if (overchargeShots <= 0)
                {
                    overchargeTime = 0f;
                }
            }

            float comboScale = 1f + field.Combo.FireRateBonus + (overcharged ? 0.25f : 0f);
            fireCooldown = Stats.FireInterval / comboScale;
            shotCounter++;
            if (Mathf.Abs(aimDir.x) > 0.05f)
            {
                Facing = aimDir.x >= 0f ? 1 : -1;
            }

            int total = 1 + Stats.BonusShots + (cloneStream ? 1 : 0);
            float step = total > 1 ? 11f : 0f;
            float start = -(total - 1) * 0.5f * step;
            Color shotTint = overcharged ? OverchargeColor : field.Combo.Count >= 12 ? FeverColor : Color.white;
            for (int i = 0; i < total; i++)
            {
                Vector2 dir = Quaternion.Euler(0f, 0f, start + i * step) * aimDir;
                SpawnShot(dir, overcharged, 1f, shotTint);
            }

            Spit(aimDir, overcharged ? OverchargeColor : FeverColor);
            TriggerStretch(0.9f, 1.1f);
            field.Kick(-aimDir * (overcharged ? 1.5f : 0.85f));

            if (Stats.PingShotTier > 0 && shotCounter % 4 == 0)
            {
                PlayerShotSpec ping = new PlayerShotSpec
                {
                    Damage = Stats.Scaled(1.35f + Stats.PingShotTier * 0.35f),
                    Homing = 150f,
                    Chain = 1 + Stats.PingShotTier,
                    Scale = 1.4f,
                    Overload = 10f,
                    IsCounter = true,
                    Tint = PingColor
                };
                field.Spawn(new PlayerShot(field, Body.Center + aimDir * 8f, aimDir * (PlayerTuning.ShotSpeed * 1.15f), ping));
            }

            if (Stats.EchoChance > 0f && UnityEngine.Random.value < Stats.EchoChance)
            {
                echoTimer = EchoDelay;
                echoDir = aimDir;
            }

            field.Play(UiSound.Shoot);
            Attacked?.Invoke();
        }

        private void Spit(Vector2 direction, Color accent)
        {
            spitTime = SpitSeconds;
            spitDir = direction;
            field.Sparks.Burst(Body.Center + direction * SpitReach, direction, 4, 135f, SpitColor, accent, 28f, 0.12f, 2);
            field.Rings.Burst(Body.Center + direction * SpitReach, SpitColor, 3f, 14f, 0.12f);
        }

        private void SpawnShot(Vector2 dir, bool overcharged, float damageMultiplier, Color tint)
        {
            float baseScale = (overcharged ? 1.8f : 0.72f) * damageMultiplier;
            int damage = field.Cheats.OneHitKill ? PlayCheats.OneHitDamage : Stats.Scaled(baseScale);
            PlayerShotSpec spec = new PlayerShotSpec
            {
                Damage = damage,
                Pierce = Stats.PierceCount + (overcharged ? 1 : 0),
                Homing = Stats.HomingStrength + (overcharged ? 45f : 0f),
                Chain = Stats.ChainCount,
                SplashRadius = Stats.SplashRadius,
                Scale = Stats.ShotScale * (overcharged ? 1.3f : 1f),
                Overload = overcharged ? 14f : 2.5f,
                IsCounter = overcharged,
                Tint = tint
            };
            Vector2 muzzle = Body.Center + dir * 8f;
            field.Spawn(new PlayerShot(field, muzzle, dir * (PlayerTuning.ShotSpeed * (overcharged ? 1.15f : 1f)), spec));
        }

        private void BeginSlash()
        {
            slashDir = aimDir;
            if (Mathf.Abs(slashDir.x) > 0.05f)
            {
                Facing = slashDir.x >= 0f ? 1 : -1;
            }

            slashTime = PlayerTuning.SlashSeconds;
            slashCooldown = PlayerTuning.SlashCooldown;
            struck.Clear();
            TriggerStretch(1.22f, 0.86f);
            field.Play(UiSound.Slash);
            Vector2 dir = slashDir;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            field.Effects.Follow(field.Sprites.FxSlash, () => Body.Center + dir * 16f, 22f, 1, angle);
            ParryProjectiles();
            Attacked?.Invoke();
        }

        private void ParryProjectiles()
        {
            if (parryCooldown > 0f)
            {
                return;
            }

            float radius = PlayerTuning.AttackReach * Stats.SlashRadiusScale;
            Vector2 origin = Body.Center + slashDir * (radius * 0.45f);
            IReadOnlyList<IPlayActor> actors = field.Actors;
            bool parried = false;
            for (int i = 0; i < actors.Count; i++)
            {
                if (!(actors[i] is IParryable bullet) || !bullet.CanParry)
                {
                    continue;
                }

                if ((bullet.Center - origin).magnitude > radius * 0.85f && (bullet.Center - Body.Center).magnitude > radius * 0.75f)
                {
                    continue;
                }

                Vector2 point = bullet.Center;
                Vector2 velocity = bullet.Velocity;
                bool encore = bullet.IsEncore;
                bullet.Consume();
                float scale = encore ? 3.2f : 2.5f;
                float overload = encore ? 45f : 24f;
                field.ReflectShot(point, velocity, scale, overload, ParryColor, Stats.SystemOverloadTier > 0);
                parried = true;
            }

            if (field.Danmaku.Parry(origin, Body.Center, radius, 2.5f, 10f, ParryColor, Stats.SystemOverloadTier > 0) > 0)
            {
                parried = true;
            }

            if (!parried)
            {
                return;
            }

            parryCooldown = PlayerTuning.ParryCooldown;
            slashCooldown = 0.14f;
            field.Combo.Add(3);
            field.HitStop(0.06f);
            field.Shake(2.6f, 0.12f);
            field.Kick(-slashDir * 2.5f);
            field.Sparks.Burst(Body.Center + slashDir * 14f, slashDir, 12, 200f, Color.white, ParryColor, 90f, 0.24f, 2);
            field.Play(UiSound.Install);
            field.Numbers.Show(Body.Center + new Vector2(0f, -14f), Mal.parry, ParryColor);
            Parried?.Invoke();
        }

        private void StrikeSlashTargets()
        {
            if (slashTime <= 0f)
            {
                return;
            }

            float radius = PlayerTuning.AttackReach * Stats.SlashRadiusScale;
            Vector2 center = Body.Center + slashDir * (radius * 0.45f);
            Rect hitbox = new Rect(center.x - radius * 0.55f, center.y - radius * 0.55f, radius * 1.1f, radius * 1.1f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || struck.Contains(target) || !hitbox.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                struck.Add(target);
                Vector2 contact = target.Hurtbox.center;
                int damage = field.Cheats.OneHitKill ? PlayCheats.OneHitDamage : Stats.Scaled(1.65f);
                target.TakeHit(new Hit(damage, Body.Center, slashDir * 190f, 14f, true));
                field.Combo.Add(2);
                field.Effects.Play(field.Sprites.FxHit, contact, 22f);
                field.Play(UiSound.Hit);
                field.HitStop(HitStopSeconds);
                field.Shake(1.8f, 0.08f);
                Struck?.Invoke(contact, Facing);
            }
        }

        private void TakeFloorDamage(float deltaTime)
        {
            if (field.FloorDamagePerSecond <= 0f || !Body.OnFloor || field.Cheats.Invincible)
            {
                floorTimer = 0f;
                return;
            }

            floorTimer += deltaTime;
            if (floorTimer < PlayerTuning.FloorDamageInterval)
            {
                return;
            }

            floorTimer -= PlayerTuning.FloorDamageInterval;
            Health.Damage(Mathf.Max(1, Mathf.RoundToInt(field.FloorDamagePerSecond * PlayerTuning.FloorDamageInterval * Stats.DamageTakenScale)));
            field.Play(UiSound.Hurt);
        }

        private void TriggerStretch(float x, float y)
        {
            targetStretch = new Vector2(x, y);
            stretchTime = 0.1f;
        }

        private void UpdateView(float deltaTime)
        {
            clock.Advance(deltaTime);
            view.Show(CurrentFrame());
            view.Face(Facing);
            view.Place(Body.Center - spitDir * (SpitRecoil * spitTime / SpitSeconds));
            view.SetRotation(dashTime > 0f ? 0f : Mathf.Clamp(Body.Velocity.x * 0.06f, -11f, 11f));
            if (stretchTime > 0f)
            {
                float t = stretchTime / 0.1f;
                view.SetStretch(Mathf.Lerp(1f, targetStretch.x, t), Mathf.Lerp(1f, targetStretch.y, t));
            }
            else
            {
                view.SetStretch(1f, 1f);
            }

            bool blinkOff = invulnerable > 0f && dashTime <= 0f && Mathf.FloorToInt(invulnerable / BlinkInterval) % 2 == 1;
            Color tone = IsAsleep ? SleepColor : slowTime > 0f ? SlowColor : IsOvercharged ? OverchargeColor : shieldReady ? ShieldTint : Color.white;
            view.SetColor(blinkOff ? new Color(tone.r, tone.g, tone.b, 0.45f) : tone);

            bool hot = IsOvercharged || grazeFlash > 0f || dashTime > 0f;
            bool showCore = !Health.IsDead && (hot || dangerTime > 0f || IsFocused);
            if (coreRoot.gameObject.activeSelf != showCore)
            {
                coreRoot.gameObject.SetActive(showCore);
            }

            if (showCore)
            {
                Vector2 center = Body.Center;
                PixelNode.Move(coreRoot, new Vector2Int(Mathf.RoundToInt(center.x - 3f), Mathf.RoundToInt(center.y - 3f)));
                coreRim.color = hot ? GrazeColor : CoreRimColor;
                coreDot.color = hot ? Color.white : CoreDotColor;
            }
        }

        private Sprite CurrentFrame()
        {
            PlaySprites sprites = field.Sprites;
            if (Health.IsDead || hurtStun > 0f)
            {
                return clock.Loop(sprites.PlayerHurt, 10f);
            }

            if (IsAsleep)
            {
                return sprites.PlayerIdle[0];
            }

            if (dashTime > 0f)
            {
                return FrameClock.AtProgress(sprites.PlayerDash, 1f - dashTime / PlayerTuning.DashDuration);
            }

            if (slashTime > 0f)
            {
                return FrameClock.AtProgress(sprites.PlayerAttack, 1f - slashTime / PlayerTuning.SlashSeconds);
            }

            if (spitTime > 0f)
            {
                return sprites.PlayerAttack[SpitFrame];
            }

            return Body.Velocity.sqrMagnitude > 64f ? clock.Loop(sprites.PlayerRun, 14f) : clock.Loop(sprites.PlayerIdle, 6f);
        }
    }
}
