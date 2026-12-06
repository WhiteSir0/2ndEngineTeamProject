using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FloppyOrbit : IAutoWeapon
    {
        private const int MaxDisks = 4;
        private const int WipeLevel = 3;
        private const float Radius = 40f;
        private const float DegreesPerSecond = 200f;
        private const float Power = 0.6f;
        private const float HitCooldown = 0.45f;
        private const float DiskSize = 14f;
        private const float Knockback = 70f;
        private const float Overload = 1f;
        private const float FramesPerSecond = 8f;
        private const float HitFramesPerSecond = 24f;
        private const float WipeRingFrom = 4f;
        private const float WipeRingTo = 14f;
        private const float WipeRingSeconds = 0.16f;
        private static readonly Color WipeColor = new Color32(0x9C, 0xC8, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly ActorView[] disks = new ActorView[MaxDisks];
        private readonly Rect[] boxes = new Rect[MaxDisks];
        private readonly Dictionary<IHittable, float> readyAt = new Dictionary<IHittable, float>(16);
        private readonly List<IHittable> expired = new List<IHittable>(16);
        private FrameClock clock;
        private int count;
        private bool wipesBullets;
        private float hitCooldown;
        private float angle;

        public FloppyOrbit(Playfield field, UpgradeCard card)
        {
            this.field = field;
            Card = card;
            for (int i = 0; i < MaxDisks; i++)
            {
                disks[i] = ActorView.Centered(field.ActorRoot, "FloppyDisk");
                disks[i].SetVisible(false);
            }
        }

        public UpgradeCard Card { get; }
        public float CooldownRatio => 0f;

        public static int DisksAt(int level)
        {
            return Mathf.Min(level, MaxDisks);
        }

        public void Configure(int level, float cooldownScale)
        {
            count = DisksAt(level);
            wipesBullets = level >= WipeLevel;
            hitCooldown = HitCooldown * cooldownScale;
            for (int i = 0; i < MaxDisks; i++)
            {
                disks[i].SetVisible(i < count);
            }
        }

        public void Tick(float deltaTime, bool armed)
        {
            clock.Advance(deltaTime);
            angle = Mathf.Repeat(angle + DegreesPerSecond * deltaTime, 360f);
            ForgetExpired();
            Vector2 center = field.Player.Body.Center;
            Orbit(center);
            if (!armed)
            {
                return;
            }

            int damage = field.Player.Stats.Scaled(Power);
            for (int i = 0; i < count; i++)
            {
                Strike(boxes[i], center, damage);
                if (wipesBullets)
                {
                    Wipe(boxes[i]);
                }
            }
        }

        public void Reset()
        {
            readyAt.Clear();
        }

        public void Dispose()
        {
            foreach (ActorView disk in disks)
            {
                disk.Destroy();
            }
        }

        private void Orbit(Vector2 center)
        {
            Sprite frame = clock.Loop(field.Sprites.FxFloppy, FramesPerSecond);
            for (int i = 0; i < count; i++)
            {
                float radians = (angle + 360f * i / count) * Mathf.Deg2Rad;
                Vector2 point = center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * Radius;
                disks[i].Show(frame);
                disks[i].Place(point);
                boxes[i] = new Rect(point.x - DiskSize * 0.5f, point.y - DiskSize * 0.5f, DiskSize, DiskSize);
            }
        }

        private void Strike(Rect box, Vector2 center, int damage)
        {
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || readyAt.ContainsKey(target) || !box.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                readyAt[target] = clock.Time + hitCooldown;
                Vector2 point = target.Hurtbox.center;
                target.TakeHit(new Hit(damage, center, (point - center).normalized * Knockback, Overload));
                field.Effects.Play(field.Sprites.FxHit, point, HitFramesPerSecond);
            }
        }

        private void Wipe(Rect box)
        {
            IReadOnlyList<IPlayActor> actors = field.Actors;
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i] is IParryable bullet && bullet.CanParry && box.Overlaps(bullet.Bounds))
                {
                    bullet.Consume();
                    field.Rings.Burst(bullet.Center, WipeColor, WipeRingFrom, WipeRingTo, WipeRingSeconds);
                }
            }
        }

        private void ForgetExpired()
        {
            expired.Clear();
            foreach (KeyValuePair<IHittable, float> entry in readyAt)
            {
                if (entry.Value <= clock.Time)
                {
                    expired.Add(entry.Key);
                }
            }

            foreach (IHittable target in expired)
            {
                readyAt.Remove(target);
            }
        }
    }
}
