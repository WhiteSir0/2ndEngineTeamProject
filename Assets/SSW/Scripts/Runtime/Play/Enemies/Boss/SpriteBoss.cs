using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public enum BossGuard
    {
        Normal,
        Guarded,
        Exposed
    }

    public abstract class SpriteBoss : IBoss, IStunImmune
    {
        private const float HurtFlashSeconds = 0.09f;
        private const float GuardedScale = 0.65f;
        private const float ExposedScale = 2f;
        private const float EntrySeconds = 0.55f;
        private const float DieFramesPerSecond = 5f;
        private const float DieHoldSeconds = 0.65f;
        private const float PoofInterval = 0.16f;
        private const float PerchMinDistance = 100f;
        private const int MaxAdds = 4;
        private const float OverloadLimit = 100f;
        private const float BreakDuration = 3f;
        private const float CardDamageScale = 0.78f;
        private const float CardGlideSpeed = 340f;
        private const float CardDriftSpeed = 95f;
        private const float InvulnerableNoticeSeconds = 0.35f;
        private static readonly Color HurtColor = new Color(1f, 0.55f, 0.55f, 1f);
        private static readonly Color GuardedNumber = new Color(0.76f, 0.78f, 0.86f, 1f);
        private static readonly Color ExposedNumber = new Color(1f, 0.55f, 0.2f, 1f);
        private static readonly Color BreakColor = new Color32(0x50, 0xF8, 0xFF, 0xFF);
        private static readonly Color InvulnerableColor = new Color32(0x60, 0xE8, 0xFF, 0xFF);

        private readonly int maxHealth;
        private readonly BossBanner banner;
        private readonly PatternDeclaration declaration;
        private readonly GuardTag guardTag;
        private readonly BossCardRunner cards;
        private readonly PatternRest rest;
        private int health;
        private int summoned;
        private float overload;
        private float breakTimer;
        private float hurtFlash;
        private float invulnerableNotice;
        private float poofTimer;
        private Vector2 glideTarget;
        private Vector2 hopFrom;
        private float hopTime;
        private float hopSeconds;
        private float hopHeight;

        protected SpriteBoss(Playfield field, EnemySpawner spawner, string name, string title, int maxHealth, Vector2 size, Sprite portrait)
        {
            Field = field;
            Spawner = spawner;
            this.maxHealth = maxHealth;
            health = maxHealth;
            Body = new PlatformBody(size)
            {
                FreeFlight = true,
                GravityScale = 0f
            };
            field.Track(Body);
            View = ActorView.Feet(field.ActorRoot, name);
            banner = new BossBanner(field, title);
            declaration = new PatternDeclaration(field, PixelIcons.Boss);
            guardTag = new GuardTag(field);
            cards = new BossCardRunner(field, this, maxHealth, CardDamageScale, new[] { portrait });
            rest = new PatternRest(field);
            Beams = new BossLaserSet(field.Lasers);
            Rect area = field.World.Area;
            float side = field.Player.Body.Center.x < area.center.x ? 1f : -1f;
            float x = area.center.x + side * area.width * 0.25f;
            float y = area.center.y + 10f;
            Body.PlaceFeet(new Vector2(x, area.yMin - 4f));
            GlideTo(new Vector2(x, y), EntrySeconds, 0f);
            banner.Say(Mal.resting, BossMood.Calm);
            field.Play(UiSound.Alarm);
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => Body.Bounds;
        public bool CanBeHit => !IsDefeated && HasEntered;
        public float HealthRatio => health / (float)maxHealth;
        public int Bounty => 14;
        public bool IsGuarded => (Guard == BossGuard.Guarded && breakTimer <= 0f) || cards.IsInvulnerable;
        protected bool IsBroken => breakTimer > 0f;
        protected bool IsCardActive => cards.IsActive;
        protected bool IsCardWindup => cards.IsWindup;

        protected Playfield Field { get; }
        protected EnemySpawner Spawner { get; }
        protected PlatformBody Body { get; }
        protected ActorView View { get; }
        private protected BossLaserSet Beams { get; }
        private protected BossBanner Banner => banner;
        protected VirusPlayer Player => Field.Player;
        protected int Facing { get; set; } = 1;
        protected float StateTime { get; private set; }
        protected BossGuard Guard { get; set; }
        protected Color Tint { get; set; } = Color.white;
        protected bool HasEntered { get; private set; }
        protected bool IsHopping => hopSeconds > 0f;
        protected int AddsAlive => Field.CountEnemiesAlive() - 1;
        protected Vector2 Muzzle => Body.Center + new Vector2(0f, -Body.Size.y * 0.15f);
        protected FrameClock Clock;

        protected abstract IReadOnlyList<Sprite> DieFrames { get; }

        public void AddOverload(float amount)
        {
            if (IsDefeated || !HasEntered || IsBroken || cards.IsActive || amount <= 0f)
            {
                return;
            }

            overload = Mathf.Min(OverloadLimit, overload + amount);
            banner.SetOverload(overload / OverloadLimit, false);
            if (overload < OverloadLimit)
            {
                return;
            }

            TriggerBreak();
        }

        public void Tick(float deltaTime)
        {
            Clock.Advance(deltaTime);
            StateTime += deltaTime;
            hurtFlash -= deltaTime;
            invulnerableNotice -= deltaTime;
            banner.Follow(Field.World.Area);
            declaration.Tick(deltaTime);
            if (IsDefeated)
            {
                cards.Tick(deltaTime, Body.Center);
                Die(deltaTime);
            }
            else if (cards.IsActive)
            {
                TickCard(deltaTime);
            }
            else if (IsBroken)
            {
                cards.Tick(deltaTime, Body.Center);
                breakTimer -= deltaTime;
                banner.SetOverload(breakTimer / BreakDuration, true);
                if (breakTimer <= 0f)
                {
                    Guard = BossGuard.Normal;
                    banner.SetOverload(0f, false);
                    OnBreakEnd();
                }
            }
            else if (IsHopping)
            {
                cards.Tick(deltaTime, Body.Center);
                Hop(deltaTime);
            }
            else
            {
                cards.Tick(deltaTime, Body.Center);
                Think(deltaTime);
                if (!IsHopping && !cards.IsActive)
                {
                    Field.World.Step(Body, deltaTime);
                }
            }

            Beams.Follow(Body.Center);
            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            bool bypass = hit.Damage >= PlayCheats.OneHitDamage;
            if (!bypass && cards.IsInvulnerable)
            {
                if (invulnerableNotice <= 0f)
                {
                    invulnerableNotice = InvulnerableNoticeSeconds;
                    Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), Mal.godmode, InvulnerableColor);
                    Field.Play(UiSound.Deny);
                }

                return;
            }

            int scaled = bypass ? hit.Damage : Mathf.Max(1, Mathf.RoundToInt(hit.Damage * DamageScale()));
            int damage = cards.ClampDamage(health, scaled, bypass);
            if (damage <= 0)
            {
                return;
            }

            health = Mathf.Max(0, health - damage);
            Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), damage, NumberColor());
            hurtFlash = HurtFlashSeconds;
            banner.SetHealth(HealthRatio);
            if (hit.Overload > 0f && !IsBroken && !cards.IsActive)
            {
                AddOverload(hit.Overload);
            }

            if (health <= 0)
            {
                Defeat();
                return;
            }

            if (cards.IsActive)
            {
                if (cards.RecordDamage(damage, Body.Center))
                {
                    FinishCard();
                }

                return;
            }

            if (cards.TryTrigger(HealthRatio, Body.Center, HasEntered))
            {
                StartCard();
                return;
            }

            OnHurt(damage, hit.IsCounter);
        }

        public void Dispose()
        {
            OnDispose();
            cards.Dispose();
            Field.Untrack(Body);
            View.Destroy();
            banner.Destroy();
            declaration.Destroy();
            guardTag.Destroy();
        }

        internal void SetCards(IBossCard[] list)
        {
            cards.SetCards(list);
        }

        protected abstract void Think(float deltaTime);

        protected abstract Sprite Frame();

        protected virtual void OnHurt(int damage, bool isCounter)
        {
        }

        protected virtual void OnBreakStart()
        {
        }

        protected virtual void OnBreakEnd()
        {
        }

        protected virtual void OnCardStarted()
        {
        }

        protected virtual void OnCardEnded()
        {
        }

        protected virtual void OnLanded()
        {
        }

        protected virtual void OnDefeated()
        {
        }

        protected virtual void OnDispose()
        {
        }

        protected void Enter()
        {
            StateTime = 0f;
            Clock.Reset();
            rest.Restart();
        }

        protected bool Rested(float deltaTime)
        {
            return rest.Tick(deltaTime);
        }

        protected void Report(BossMood mood)
        {
            if (mood != BossMood.Danger)
            {
                banner.Say(mood == BossMood.Exposed ? Mal.breaknow : Mal.resting, mood);
            }
        }

        protected void Declare(string pattern)
        {
            declaration.Show(pattern);
            banner.Say(pattern, BossMood.Danger);
        }

        protected void FacePlayer()
        {
            float dx = Player.Body.Center.x - Body.Center.x;
            if (Mathf.Abs(dx) > 2f)
            {
                Facing = dx > 0f ? 1 : -1;
            }
        }

        protected void GlideTo(Vector2 feetTarget, float seconds, float arcHeight)
        {
            glideTarget = feetTarget;
            hopFrom = Body.Feet;
            hopTime = 0f;
            hopSeconds = seconds;
            hopHeight = arcHeight;
            Body.Velocity = Vector2.zero;
        }

        protected Vector2 PickArenaSpot()
        {
            Rect area = Field.World.Area;
            Vector2 here = Body.Feet;
            Vector2 best = new Vector2(area.center.x, area.center.y);
            for (int attempt = 0; attempt < 8; attempt++)
            {
                float x = Random.Range(area.xMin + 56f, area.xMax - 56f);
                float y = Random.Range(area.yMin + 95f, area.yMax - 24f);
                Vector2 candidate = new Vector2(x, y);
                if ((candidate - here).sqrMagnitude >= PerchMinDistance * PerchMinDistance)
                {
                    return candidate;
                }

                best = candidate;
            }

            return best;
        }

        protected void SummonAdds(IReadOnlyList<WaveSpawnKind> adds, int count)
        {
            int alive = AddsAlive;
            for (int i = 0; i < count && alive < MaxAdds && adds.Count > 0; i++)
            {
                Spawner.Spawn(adds[summoned % adds.Count], summoned, 2);
                summoned++;
                alive++;
            }

            Field.Play(UiSound.Alarm);
        }

        protected void Fire(Vector2 from, Vector2 velocity, int damage, IReadOnlyList<Sprite> frames = null, bool encore = false)
        {
            Field.Spawn(new Bullet(Field, from, velocity, Body.Carrier, damage, frames, encore));
        }

        protected void FireRing(Vector2 center, int count, float speed, float offsetDegrees, int damage, IReadOnlyList<Sprite> frames = null, int encoreIndex = -1)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (offsetDegrees + 360f * i / count) * Mathf.Deg2Rad;
                Fire(center, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed, damage, frames, i == encoreIndex);
            }
        }

        protected void FireFan(Vector2 from, Vector2 aim, int count, float stepDegrees, float speed, int damage, IReadOnlyList<Sprite> frames = null, int encoreIndex = -1)
        {
            float start = -(count - 1) * 0.5f * stepDegrees;
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, start + i * stepDegrees) * aim;
                Fire(from, direction * speed, damage, frames, i == encoreIndex);
            }
        }

        protected Vector2 AimAtPlayer(Vector2 from)
        {
            return (Player.Body.Center - from).normalized;
        }

        protected bool HurtOnTouch(int damage)
        {
            Player.TryGraze(Body.Bounds);
            if (Player.IsInvulnerable || !Body.Bounds.Overlaps(Player.Hurtbox))
            {
                return false;
            }

            Player.TakeDamage(damage, Body.Center);
            return true;
        }

        private void TriggerBreak()
        {
            overload = 0f;
            breakTimer = BreakDuration;
            hopSeconds = 0f;
            Beams.CancelAll();
            Body.Velocity = Vector2.zero;
            Guard = BossGuard.Exposed;
            banner.Say(Mal.breakbanner, BossMood.Exposed);
            declaration.Dismiss();
            banner.SetOverload(1f, true);
            Field.Numbers.Show(Body.Center + new Vector2(0f, -14f), Mal.breakpop, BreakColor);
            Field.HitStop(0.11f);
            Field.SlowMo(0.35f, 0.22f);
            Field.Shake(4.2f, 0.35f);
            Field.Play(UiSound.Error);
            OnBreakStart();
        }

        private float DamageScale()
        {
            if (cards.IsActive)
            {
                return cards.DamageScale;
            }

            if (IsBroken || Guard == BossGuard.Exposed)
            {
                return ExposedScale;
            }

            return Guard == BossGuard.Guarded ? GuardedScale : 1f;
        }

        private Color NumberColor()
        {
            if (cards.IsActive)
            {
                return BodyEnemy.DamageNumberColor;
            }

            if (IsBroken || Guard == BossGuard.Exposed)
            {
                return ExposedNumber;
            }

            return Guard == BossGuard.Guarded ? GuardedNumber : BodyEnemy.DamageNumberColor;
        }

        private void StartCard()
        {
            hopSeconds = 0f;
            breakTimer = 0f;
            overload = 0f;
            banner.SetOverload(0f, false);
            Guard = BossGuard.Normal;
            Body.Velocity = Vector2.zero;
            declaration.Dismiss();
            banner.Say(cards.IsSurviveActive ? Mal.surviveit : Mal.fatal0e, BossMood.Danger);
            OnCardStarted();
        }

        private void TickCard(float deltaTime)
        {
            FacePlayer();
            Rect area = Field.World.Area;
            Vector2 target = cards.DesiredCenter(area);
            if (cards.IsRunning)
            {
                float t = cards.CardElapsed;
                target += new Vector2(Mathf.Sin(t * 1.1f) * 20f, Mathf.Sin(t * 1.7f) * 6f);
            }

            float halfW = Body.Size.x * 0.5f + 8f;
            float feetX = Mathf.Clamp(target.x, area.xMin + halfW, area.xMax - halfW);
            float feetY = Mathf.Clamp(target.y + Body.Size.y * 0.5f, area.yMin + Body.Size.y + 8f, area.yMax - 12f);
            float speed = cards.IsWindup ? CardGlideSpeed : CardDriftSpeed;
            Body.PlaceFeet(Vector2.MoveTowards(Body.Feet, new Vector2(feetX, feetY), speed * deltaTime));
            Body.Velocity = Vector2.zero;

            BossCardOutcome outcome = cards.Tick(deltaTime, Muzzle);
            if (outcome == BossCardOutcome.Cleared || outcome == BossCardOutcome.Survived || outcome == BossCardOutcome.TimedOut)
            {
                FinishCard();
            }
        }

        private void FinishCard()
        {
            Guard = BossGuard.Normal;
            Body.Velocity = Vector2.zero;
            banner.Say(Mal.handledbanner, BossMood.Exposed);
            OnCardEnded();
        }

        private void Hop(float deltaTime)
        {
            hopTime += deltaTime;
            float t = Mathf.Clamp01(hopTime / hopSeconds);
            Vector2 feet = Vector2.Lerp(hopFrom, glideTarget, t);
            Body.PlaceFeet(feet - new Vector2(0f, Mathf.Sin(t * Mathf.PI) * hopHeight));
            if (t < 1f)
            {
                return;
            }

            hopSeconds = 0f;
            Body.Velocity = Vector2.zero;
            Field.Effects.Play(Field.Sprites.FxDust, Body.Feet + new Vector2(-Body.Size.x * 0.35f, -4f), 14f, -1);
            Field.Effects.Play(Field.Sprites.FxDust, Body.Feet + new Vector2(Body.Size.x * 0.35f, -4f), 14f);
            Field.Shake(HasEntered ? 2f : 4f, 0.22f);
            Field.Play(UiSound.Land);
            HasEntered = true;
            OnLanded();
        }

        private void Defeat()
        {
            IsDefeated = true;
            hopSeconds = 0f;
            breakTimer = 0f;
            Guard = BossGuard.Normal;
            Body.Velocity = Vector2.zero;
            Enter();
            cards.Abort();
            declaration.Dismiss();
            OnDefeated();
            Field.RequestDismissEnemies(this);
            Field.SpawnExpBits(Body.Center, Bounty);
            Field.HitStop(0.2f);
            Field.SlowMo(0.25f, 0.3f);
            Field.Shake(5.5f, 0.8f);
            Field.Play(UiSound.EnemyDie);
        }

        private void Die(float deltaTime)
        {
            float length = DieFrames.Count / DieFramesPerSecond;
            poofTimer -= deltaTime;
            if (poofTimer <= 0f && StateTime < length)
            {
                poofTimer = PoofInterval;
                Rect box = Hurtbox;
                Field.Effects.Play(Field.Sprites.FxPoof, new Vector2(Random.Range(box.xMin, box.xMax), Random.Range(box.yMin, box.yMax)), 16f);
                Field.Play(UiSound.EnemyDie);
            }

            if (StateTime >= length + DieHoldSeconds)
            {
                IsFinished = true;
            }
        }

        private void Refresh()
        {
            View.Show(IsDefeated ? Clock.Once(DieFrames, DieFramesPerSecond) : Frame());
            View.Face(Facing);
            View.Place(Body.Feet);
            Color tone = hurtFlash > 0f ? HurtColor : IsBroken ? Color.Lerp(Tint, BreakColor, 0.35f) : Tint;
            View.SetColor(tone);
            BossGuard shownGuard = IsDefeated || !HasEntered || cards.IsActive ? BossGuard.Normal : IsBroken ? BossGuard.Exposed : Guard;
            guardTag.Show(shownGuard, Body.Feet - new Vector2(0f, View.Rect.sizeDelta.y), StateTime);
        }
    }
}
