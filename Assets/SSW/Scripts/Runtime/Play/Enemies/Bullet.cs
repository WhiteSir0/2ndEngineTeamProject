using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Bullet : IPlayActor, IParryable
    {
        private const float LifeSeconds = 4.5f;
        private const int DefaultDamage = 8;
        private const float HomingWarningSeconds = 0.75f;
        private static readonly Vector2 NormalSize = new Vector2(5f, 5f);
        private static readonly Vector2 EncoreSize = new Vector2(10f, 10f);
        private static readonly Color EncoreColor = new Color32(0xFF, 0xEA, 0x50, 0xFF);
        private static readonly Color HomingColor = new Color32(0xFF, 0x58, 0xC8, 0xFF);
        private static readonly Color HomingPulse = new Color32(0xFF, 0xE6, 0x80, 0xFF);

        private readonly Playfield field;
        private readonly ActorView view;
        private readonly int damage;
        private readonly IReadOnlyList<Sprite> frames;
        private readonly bool encore;
        private readonly float lifeSeconds;
        private readonly float homingTurnRate;
        private Vector2 velocity;
        private Vector2 center;
        private FrameClock clock;

        public Bullet(Playfield field, Vector2 center, Vector2 velocity, object ignoredOwner = null, int damage = DefaultDamage, IReadOnlyList<Sprite> frames = null, bool encore = false, float lifeSeconds = LifeSeconds, float homingTurnRate = 0f)
        {
            this.frames = frames ?? field.Sprites.FxBullet;
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            this.damage = damage;
            this.encore = encore;
            this.lifeSeconds = lifeSeconds;
            this.homingTurnRate = homingTurnRate;
            view = ActorView.Centered(field.ActorRoot, encore ? "EncoreBullet" : "Bullet");
            if (encore)
            {
                view.SetScale(2);
                view.SetColor(EncoreColor);
            }
            else if (homingTurnRate > 0f)
            {
                view.SetColor(HomingColor);
            }

            Refresh();
        }

        public bool IsFinished { get; private set; }
        public Vector2 Center => center;
        public Vector2 Velocity => velocity;
        public bool CanParry => !IsFinished;
        public bool IsEncore => encore;
        public Rect Bounds
        {
            get
            {
                Vector2 size = encore ? EncoreSize : NormalSize;
                return new Rect(center - size * 0.5f, size);
            }
        }

        public void Consume()
        {
            IsFinished = true;
        }

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            VirusPlayer player = field.Player;
            if (homingTurnRate > 0f && !player.Health.IsDead)
            {
                SteerToward(player.Body.Center, deltaTime);
            }

            center += velocity * deltaTime;
            if (homingTurnRate > 0f)
            {
                Rect area = field.World.Area;
                center.x = Mathf.Clamp(center.x, area.xMin + 2f, area.xMax - 2f);
                center.y = Mathf.Clamp(center.y, area.yMin + 2f, area.yMax - 2f);
            }

            if (field.Infection.TryAbsorb(center, velocity))
            {
                IsFinished = true;
                return;
            }

            Rect box = Bounds;
            if (player.TryGraze(box))
            {
                if (encore)
                {
                    field.ReflectShot(center, velocity, 3f, 45f, EncoreColor, false);
                    IsFinished = true;
                    return;
                }
            }

            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(damage, center);
                Burst();
                return;
            }

            if (clock.Time >= lifeSeconds || (homingTurnRate <= 0f && !field.World.Area.Contains(center)))
            {
                Burst();
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            view.Destroy();
        }

        private void SteerToward(Vector2 target, float deltaTime)
        {
            float speed = velocity.magnitude;
            if (speed <= 0.01f)
            {
                return;
            }

            Vector2 dir = BeamMath.Rotate(velocity / speed, target - center, homingTurnRate * deltaTime);
            velocity = dir * speed;
        }

        private void Burst()
        {
            field.Effects.Play(field.Sprites.FxHit, center, 24f);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(clock.Loop(frames, 10f));
            view.Place(center);
            if (encore)
            {
                view.SetColor(Mathf.FloorToInt(clock.Time * 12f) % 2 == 0 ? EncoreColor : Color.white);
            }
            else if (homingTurnRate > 0f)
            {
                float blinkRate = lifeSeconds - clock.Time <= HomingWarningSeconds ? 16f : 6f;
                view.SetColor(Mathf.FloorToInt(clock.Time * blinkRate) % 2 == 0 ? HomingColor : HomingPulse);
            }
        }
    }
}
