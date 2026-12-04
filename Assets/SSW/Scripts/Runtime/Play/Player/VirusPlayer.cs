using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class VirusPlayer : IDisposable
    {
        private const float BlinkInterval = 0.08f;
        private const float HitStopSeconds = 0.05f;
        private const float SlashOffsetX = 14f;
        private const float AttackTop = 4f;
        private const float HardLandingSpeed = 220f;
        private const float AttackBufferTime = 0.25f;
        private const float SnoreInterval = 0.5f;
        private const string SnoreText = "Z";
        private static readonly Color SlowColor = new Color(0.6f, 0.75f, 1f, 1f);
        private static readonly Color SleepColor = new Color(0.82f, 0.7f, 1f, 1f);
        private static readonly Color HurtNumberColor = new Color(1f, 0.35f, 0.35f, 1f);

        private readonly Playfield field;
        private readonly PlayerInput input;
        private readonly ActorView view;
        private readonly HashSet<IHittable> struck = new HashSet<IHittable>();
        private FrameClock clock;
        private float coyote;
        private float jumpBuffer;
        private float dashTime;
        private float dashCooldown;
        private float attackTime;
        private float swingSeconds;
        private float attackCooldown;
        private float attackBuffer;
        private float invulnerable;
        private float hurtStun;
        private float floorTimer;
        private float lastFallSpeed;
        private bool jumpCut;
        private float hasteScale = 1f;
        private float hasteTime;
        private float slowScale = 1f;
        private float slowTime;
        private float sleepTime;
        private float snoreTimer;

        public VirusPlayer(Playfield field, PlayerInput input, Vector2 feet, PlayerStats stats = null)
        {
            this.field = field;
            this.input = input;
            Stats = stats ?? new PlayerStats();
            swingSeconds = Stats.SwingSeconds;
            Body = new PlatformBody(new Vector2(PlayerTuning.BodyWidth, PlayerTuning.BodyHeight));
            Body.PlaceFeet(feet);
            Health = new Health(Stats.MaxHealth);
            view = ActorView.Feet(field.ActorRoot, "Player");
            field.Track(Body);
            UpdateView(0f);
        }

        public event Action Jumped;
        public event Action Dashed;
        public event Action Attacked;
        public event Action<Vector2, int> Struck;

        public PlatformBody Body { get; }
        public Health Health { get; }
        public int Facing { get; private set; } = 1;
        public bool ControlsEnabled { get; set; } = true;
        public PlayerStats Stats { get; }
        public float DistanceWalked { get; private set; }
        public bool IsInvulnerable => invulnerable > 0f || dashTime > 0f;
        public bool IsAttacking => attackTime > 0f;
        public float DashCooldownRemaining => Mathf.Max(0f, dashCooldown);
        public Rect Hurtbox => Body.Bounds;
        public bool IsHasted => hasteTime > 0f;
        public bool IsSlowed => slowTime > 0f;
        public bool IsAsleep => sleepTime > 0f;
        private float SpeedScale => (hasteTime > 0f ? hasteScale : 1f) * (slowTime > 0f ? slowScale : 1f) * field.Cheats.MoveScale;

        public void Tick(float deltaTime)
        {
            if (Health.IsDead)
            {
                UpdateView(deltaTime);
                return;
            }

            input.Sample();
            ReadActions();
            TickTimers(deltaTime);
            if (dashTime > 0f)
            {
                Dash(deltaTime);
            }
            else
            {
                Run(deltaTime);
                TryJump();
            }

            float previousX = Body.Position.x;
            lastFallSpeed = Body.Velocity.y;
            field.World.Step(Body, deltaTime);
            if (Body.Grounded)
            {
                DistanceWalked += Mathf.Abs(Body.Position.x - previousX);
            }

            if (Body.JustLanded && lastFallSpeed > HardLandingSpeed)
            {
                field.Play(UiSound.Land);
                field.Effects.Play(field.Sprites.FxDust, Body.Feet + new Vector2(0f, -4f), 14f);
            }

            StrikeTargets();
            TakeFloorDamage(deltaTime);
            UpdateView(deltaTime);
        }

        public void TakeDamage(int amount, Vector2 from)
        {
            if (IsInvulnerable || Health.IsDead || field.Cheats.Invincible)
            {
                return;
            }

            int dealt = Health.Damage(Stats.Reduce(field.Threat.Damage(amount)));
            field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), dealt, HurtNumberColor);
            field.Shake(2f, 0.2f);
            invulnerable = PlayerTuning.InvulnerableTime;
            hurtStun = PlayerTuning.HurtStunTime;
            sleepTime = 0f;
            attackTime = 0f;
            jumpCut = true;
            float away = Body.Center.x >= from.x ? 1f : -1f;
            Body.Detach();
            Body.Velocity = new Vector2(away * PlayerTuning.HurtKnockbackX, PlayerTuning.HurtKnockbackY);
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
            attackTime = 0f;
            attackBuffer = 0f;
            jumpBuffer = 0f;
            field.Play(UiSound.Static);
            return true;
        }

        public void Respawn(Vector2 feet)
        {
            hasteTime = 0f;
            slowTime = 0f;
            sleepTime = 0f;
            Body.Detach();
            Body.PlaceFeet(feet);
            Body.Velocity = Vector2.zero;
            Body.GravityScale = 1f;
            Health.Restore();
            dashTime = 0f;
            attackTime = 0f;
            attackCooldown = 0f;
            attackBuffer = 0f;
            hurtStun = 0f;
            invulnerable = PlayerTuning.InvulnerableTime;
            UpdateView(0f);
        }

        public void Dispose()
        {
            field.Untrack(Body);
            view.Destroy();
        }

        private void ReadActions()
        {
            if (!ControlsEnabled || hurtStun > 0f || IsAsleep)
            {
                return;
            }

            if (input.JumpPressed)
            {
                jumpBuffer = PlayerTuning.JumpBufferTime;
            }

            if (input.DropPressed && dashTime <= 0f && Body.DropThrough())
            {
                coyote = 0f;
            }

            if (input.DashPressed && dashTime <= 0f && dashCooldown <= 0f)
            {
                BeginDash();
            }

            if (input.AttackPressed)
            {
                attackBuffer = AttackBufferTime;
            }

            if (attackBuffer > 0f && attackCooldown <= 0f)
            {
                attackBuffer = 0f;
                BeginAttack();
            }
        }

        private void TickTimers(float deltaTime)
        {
            coyote = Body.Grounded ? PlayerTuning.CoyoteTime : coyote - deltaTime;
            jumpBuffer -= deltaTime;
            dashCooldown -= deltaTime;
            attackCooldown -= deltaTime;
            attackBuffer -= deltaTime;
            invulnerable -= deltaTime;
            hurtStun -= deltaTime;
            hasteTime -= deltaTime;
            slowTime -= deltaTime;
            Snore(deltaTime);
            if (attackTime > 0f)
            {
                attackTime -= deltaTime;
                if (attackTime <= 0f)
                {
                    struck.Clear();
                }
            }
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

        private void Run(float deltaTime)
        {
            float move = ControlsEnabled && hurtStun <= 0f && !IsAsleep ? input.MoveX : 0f;
            float acceleration = Body.Grounded ? PlayerTuning.GroundAcceleration : PlayerTuning.AirAcceleration;
            Vector2 velocity = Body.Velocity;
            velocity.x = Mathf.MoveTowards(velocity.x, move * PlayerTuning.MoveSpeed * SpeedScale, acceleration * deltaTime);
            if (!jumpCut && velocity.y < 0f && !input.JumpHeld)
            {
                velocity.y *= PlayerTuning.JumpCutFactor;
                jumpCut = true;
            }

            Body.Velocity = velocity;
            if (Mathf.Abs(move) > 0.01f && attackTime <= 0f)
            {
                Facing = move > 0f ? 1 : -1;
            }
        }

        private void TryJump()
        {
            if (jumpBuffer <= 0f || coyote <= 0f)
            {
                return;
            }

            jumpBuffer = 0f;
            coyote = 0f;
            jumpCut = false;
            Body.Detach();
            Body.Velocity = new Vector2(Body.Velocity.x, -Stats.JumpSpeed * field.Cheats.JumpScale);
            field.Play(UiSound.Jump);
            field.Effects.Play(field.Sprites.FxDust, Body.Feet + new Vector2(0f, -4f), 16f);
            Jumped?.Invoke();
        }

        private void BeginDash()
        {
            float move = input.MoveX;
            if (Mathf.Abs(move) > 0.01f)
            {
                Facing = move > 0f ? 1 : -1;
            }

            dashTime = PlayerTuning.DashDuration;
            Body.GravityScale = 0f;
            field.Play(UiSound.Dash);
            field.Effects.Play(field.Sprites.FxDust, Body.Feet + new Vector2(-Facing * 6f, -4f), 16f, Facing);
            Dashed?.Invoke();
        }

        private void Dash(float deltaTime)
        {
            dashTime -= deltaTime;
            Body.Velocity = new Vector2(Facing * PlayerTuning.DashSpeed, 0f);
            if (dashTime > 0f)
            {
                return;
            }

            Body.GravityScale = 1f;
            dashCooldown = PlayerTuning.DashCooldown;
            Body.Velocity = new Vector2(Body.Velocity.x * 0.4f, 0f);
        }

        private void BeginAttack()
        {
            swingSeconds = Stats.SwingSeconds;
            attackTime = swingSeconds;
            attackCooldown = Stats.AttackInterval;
            struck.Clear();
            field.Play(UiSound.Slash);
            float framesPerSecond = field.Sprites.FxSlash.Count / (swingSeconds * PlayerTuning.AttackActiveFraction * 1.6f);
            int facing = Facing;
            field.Effects.Follow(field.Sprites.FxSlash, () => Body.Center + new Vector2(facing * SlashOffsetX, -2f), framesPerSecond, facing);
            Attacked?.Invoke();
        }

        private void StrikeTargets()
        {
            if (attackTime <= 0f)
            {
                return;
            }

            float progress = 1f - attackTime / swingSeconds;
            if (progress > PlayerTuning.AttackActiveFraction)
            {
                return;
            }

            Rect hitbox = AttackBox();
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || struck.Contains(target) || !hitbox.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                struck.Add(target);
                Rect hurt = target.Hurtbox;
                Vector2 contact = new Vector2(Mathf.Clamp(Body.Center.x + Facing * SlashOffsetX, hurt.xMin, hurt.xMax), Mathf.Clamp(Body.Center.y, hurt.yMin, hurt.yMax));
                int damage = field.Cheats.OneHitKill ? PlayCheats.OneHitDamage : Stats.Attack;
                target.TakeHit(new Hit(damage, Body.Center, new Vector2(Facing * 150f, -90f)));
                field.Effects.Play(field.Sprites.FxHit, contact, 20f);
                field.Play(UiSound.Hit);
                field.HitStop(HitStopSeconds);
                Struck?.Invoke(contact, Facing);
            }
        }

        private Rect AttackBox()
        {
            float x = Facing > 0 ? Body.Center.x : Body.Center.x - PlayerTuning.AttackReach;
            return new Rect(x, Body.Top - AttackTop, PlayerTuning.AttackReach, PlayerTuning.AttackHeight);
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
            Health.Damage(Mathf.Max(1, Mathf.RoundToInt(field.FloorDamagePerSecond * PlayerTuning.FloorDamageInterval)));
            field.Play(UiSound.Hurt);
        }

        private void UpdateView(float deltaTime)
        {
            clock.Advance(deltaTime);
            view.Show(CurrentFrame());
            view.Face(Facing);
            view.Place(Body.Feet);
            bool blinkOff = invulnerable > 0f && dashTime <= 0f && Mathf.FloorToInt(invulnerable / BlinkInterval) % 2 == 1;
            Color tone = IsAsleep ? SleepColor : slowTime > 0f ? SlowColor : Color.white;
            view.SetColor(blinkOff ? new Color(tone.r, tone.g, tone.b, 0.5f) : tone);
        }

        private Sprite CurrentFrame()
        {
            PlaySprites sprites = field.Sprites;
            if (Health.IsDead || hurtStun > 0f)
            {
                return clock.Loop(sprites.PlayerHurt, 10f);
            }

            if (IsAsleep && Body.Grounded)
            {
                return sprites.PlayerIdle[0];
            }

            if (dashTime > 0f)
            {
                return FrameClock.AtProgress(sprites.PlayerDash, 1f - dashTime / PlayerTuning.DashDuration);
            }

            if (attackTime > 0f)
            {
                return FrameClock.AtProgress(sprites.PlayerAttack, 1f - attackTime / swingSeconds);
            }

            if (!Body.Grounded)
            {
                return Body.Velocity.y < 0f ? sprites.PlayerJump[0] : sprites.PlayerFall[0];
            }

            return Mathf.Abs(Body.Velocity.x) > 8f ? clock.Loop(sprites.PlayerRun, 12f) : clock.Loop(sprites.PlayerIdle, 6f);
        }
    }
}
