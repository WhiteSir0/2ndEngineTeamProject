using System.Collections.Generic;
using SSW.Core.Audio;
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
        private const float HurtFlashSeconds = 0.1f;
        private const float GuardedScale = 0.4f;
        private const float ExposedScale = 2f;
        private const float EntrySeconds = 0.8f;
        private const float DieFramesPerSecond = 6f;
        private const float DieHoldSeconds = 0.8f;
        private const float PoofInterval = 0.2f;
        private const float PerchMinDistance = 90f;
        private const float FloorInset = 40f;
        private const int FloorPerches = 2;
        private const int MaxAdds = 4;
        private static readonly Color HurtColor = new Color(1f, 0.55f, 0.55f, 1f);
        private static readonly Color GuardedNumber = new Color(0.72f, 0.74f, 0.82f, 1f);
        private static readonly Color ExposedNumber = new Color(1f, 0.55f, 0.2f, 1f);

        private readonly int maxHealth;
        private readonly BossBanner banner;
        private readonly GuardTag guardTag;
        private readonly List<BossPerch> perches = new List<BossPerch>(12);
        private int health;
        private int summoned;
        private float hurtFlash;
        private float poofTimer;
        private BossPerch hopTarget;
        private Vector2 hopFrom;
        private float hopTime;
        private float hopSeconds;
        private float hopHeight;

        protected SpriteBoss(Playfield field, EnemySpawner spawner, string name, string title, int maxHealth, Vector2 size)
        {
            Field = field;
            Spawner = spawner;
            this.maxHealth = maxHealth;
            health = maxHealth;
            Body = new PlatformBody(size);
            field.Track(Body);
            View = ActorView.Feet(field.ActorRoot, name);
            banner = new BossBanner(field, title);
            guardTag = new GuardTag(field);
            Rect area = field.World.Area;
            float side = field.Player.Body.Center.x < area.center.x ? 1f : -1f;
            float x = area.center.x + side * area.width * 0.25f;
            Body.PlaceFeet(new Vector2(x, area.yMin - 4f));
            HopTo(BossPerch.Floor(x), EntrySeconds, 0f);
            field.Play(UiSound.Alarm);
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => Body.Bounds;
        public bool CanBeHit => !IsDefeated && HasEntered;
        public float HealthRatio => health / (float)maxHealth;
        public int Bounty => 12;
        public bool IsGuarded => Guard == BossGuard.Guarded;

        protected Playfield Field { get; }
        protected EnemySpawner Spawner { get; }
        protected PlatformBody Body { get; }
        protected ActorView View { get; }
        protected VirusPlayer Player => Field.Player;
        protected int Facing { get; set; } = 1;
        protected float StateTime { get; private set; }
        protected BossGuard Guard { get; set; }
        protected Color Tint { get; set; } = Color.white;
        protected bool HasEntered { get; private set; }
        protected bool IsHopping => hopSeconds > 0f;
        protected int AddsAlive => Field.CountEnemiesAlive() - 1;
        protected Vector2 Muzzle => Body.Center + new Vector2(0f, -Body.Size.y * 0.2f);
        protected FrameClock Clock;

        protected abstract IReadOnlyList<Sprite> DieFrames { get; }

        public void Tick(float deltaTime)
        {
            Clock.Advance(deltaTime);
            StateTime += deltaTime;
            hurtFlash -= deltaTime;
            banner.Follow(Field.World.Area);
            if (IsDefeated)
            {
                Die(deltaTime);
            }
            else if (IsHopping)
            {
                Hop(deltaTime);
            }
            else
            {
                Think(deltaTime);
                if (!IsHopping)
                {
                    Field.World.Step(Body, deltaTime);
                }
            }

            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            int damage = Mathf.Max(1, Mathf.RoundToInt(hit.Damage * DamageScale()));
            health = Mathf.Max(0, health - damage);
            Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), damage, NumberColor());
            hurtFlash = HurtFlashSeconds;
            banner.SetHealth(HealthRatio);
            if (health > 0)
            {
                OnHurt(damage);
                return;
            }

            Defeat();
        }

        public void Dispose()
        {
            OnDispose();
            Field.Untrack(Body);
            View.Destroy();
            banner.Destroy();
            guardTag.Destroy();
        }

        protected abstract void Think(float deltaTime);

        protected abstract Sprite Frame();

        protected virtual void OnHurt(int damage)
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
        }

        protected void Say(string text, BossMood mood)
        {
            banner.Say(text, mood);
        }

        protected void FacePlayer()
        {
            float dx = Player.Body.Center.x - Body.Center.x;
            if (Mathf.Abs(dx) > 2f)
            {
                Facing = dx > 0f ? 1 : -1;
            }
        }

        protected void HopTo(BossPerch target, float seconds, float height)
        {
            hopTarget = target;
            hopFrom = Body.Feet;
            hopTime = 0f;
            hopSeconds = seconds;
            hopHeight = height;
            Body.Detach();
            Body.Velocity = Vector2.zero;
        }

        protected BossPerch PickPerch()
        {
            perches.Clear();
            Rect area = Field.World.Area;
            for (int i = 0; i < FloorPerches; i++)
            {
                float slot = Mathf.Lerp(area.xMin + FloorInset, area.xMax - FloorInset, (i + 0.5f) / FloorPerches);
                perches.Add(BossPerch.Floor(slot + Random.Range(-20f, 20f)));
            }

            foreach (WindowPlatform platform in Field.Platforms)
            {
                if (!platform.IsSolid)
                {
                    continue;
                }

                for (int i = 0; i < platform.Ledges.Count; i++)
                {
                    BossPerch perch = BossPerch.On(platform, i, Random.Range(0.3f, 0.7f));
                    if (platform.Ledges[i].width >= Body.Size.x && perch.Point(Field.World).y - Body.Size.y > area.yMin)
                    {
                        perches.Add(perch);
                    }
                }
            }

            Vector2 here = Body.Feet;
            int start = Random.Range(0, perches.Count);
            for (int i = 0; i < perches.Count; i++)
            {
                BossPerch perch = perches[(start + i) % perches.Count];
                if ((perch.Point(Field.World) - here).sqrMagnitude >= PerchMinDistance * PerchMinDistance)
                {
                    return perch;
                }
            }

            return perches[start];
        }

        protected BossPerch PerchUnderPlayer()
        {
            PlatformBody player = Player.Body;
            Vector2 feet = player.Feet;
            if (player.Grounded && player.Carrier is WindowPlatform platform && platform.IsSolid)
            {
                for (int i = 0; i < platform.Ledges.Count; i++)
                {
                    int width = platform.Ledges[i].width;
                    Vector2 left = platform.LedgePoint(i, 0f);
                    if (Mathf.Abs(left.y - feet.y) <= 2f && feet.x >= left.x && feet.x <= left.x + width && width >= Body.Size.x)
                    {
                        return BossPerch.On(platform, i, (feet.x - left.x) / width);
                    }
                }
            }

            return BossPerch.Floor(feet.x);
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

        protected void Fire(Vector2 from, Vector2 velocity, int damage, IReadOnlyList<Sprite> frames = null)
        {
            Field.Spawn(new Bullet(Field, from, velocity, Body.Carrier, damage, frames));
        }

        protected void FireRing(Vector2 center, int count, float speed, float offsetDegrees, int damage, IReadOnlyList<Sprite> frames = null)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (offsetDegrees + 360f * i / count) * Mathf.Deg2Rad;
                Fire(center, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed, damage, frames);
            }
        }

        protected void FireFan(Vector2 from, Vector2 aim, int count, float stepDegrees, float speed, int damage, IReadOnlyList<Sprite> frames = null)
        {
            float start = -(count - 1) * 0.5f * stepDegrees;
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, start + i * stepDegrees) * aim;
                Fire(from, direction * speed, damage, frames);
            }
        }

        protected Vector2 AimAtPlayer(Vector2 from)
        {
            return (Player.Body.Center - from).normalized;
        }

        protected bool HurtOnTouch(int damage)
        {
            if (Player.IsInvulnerable || !Body.Bounds.Overlaps(Player.Hurtbox))
            {
                return false;
            }

            Player.TakeDamage(damage, Body.Center);
            return true;
        }

        private float DamageScale()
        {
            switch (Guard)
            {
                case BossGuard.Guarded:
                    return GuardedScale;
                case BossGuard.Exposed:
                    return ExposedScale;
                default:
                    return 1f;
            }
        }

        private Color NumberColor()
        {
            switch (Guard)
            {
                case BossGuard.Guarded:
                    return GuardedNumber;
                case BossGuard.Exposed:
                    return ExposedNumber;
                default:
                    return BodyEnemy.DamageNumberColor;
            }
        }

        private void Hop(float deltaTime)
        {
            hopTime += deltaTime;
            float t = Mathf.Clamp01(hopTime / hopSeconds);
            Vector2 feet = Vector2.Lerp(hopFrom, hopTarget.Point(Field.World), t);
            Body.PlaceFeet(feet - new Vector2(0f, Mathf.Sin(t * Mathf.PI) * hopHeight));
            if (t < 1f)
            {
                return;
            }

            hopSeconds = 0f;
            Body.Velocity = Vector2.zero;
            Field.Effects.Play(Field.Sprites.FxDust, Body.Feet + new Vector2(-Body.Size.x * 0.4f, -4f), 14f, -1);
            Field.Effects.Play(Field.Sprites.FxDust, Body.Feet + new Vector2(Body.Size.x * 0.4f, -4f), 14f);
            Field.Shake(HasEntered ? 2f : 4f, 0.25f);
            Field.Play(UiSound.Land);
            HasEntered = true;
            OnLanded();
        }

        private void Defeat()
        {
            IsDefeated = true;
            hopSeconds = 0f;
            Guard = BossGuard.Normal;
            Body.GravityScale = 1f;
            Body.Velocity = Vector2.zero;
            Enter();
            OnDefeated();
            Field.RequestDismissEnemies(this);
            Field.HitStop(0.2f);
            Field.Shake(5f, 0.8f);
            Field.Play(UiSound.EnemyDie);
        }

        private void Die(float deltaTime)
        {
            Field.World.Step(Body, deltaTime);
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
            View.SetColor(hurtFlash > 0f ? HurtColor : Tint);
            guardTag.Show(IsDefeated || !HasEntered ? BossGuard.Normal : Guard, Body.Feet - new Vector2(0f, View.Rect.sizeDelta.y), StateTime);
        }
    }
}
