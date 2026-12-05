using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public abstract class BodyEnemy : IEnemy, IHoldable
    {
        private const float SpawnSeconds = 0.28f;
        private const float HurtFlashSeconds = 0.1f;
        private static readonly Color HurtColor = new Color(1f, 0.55f, 0.55f, 1f);
        public static readonly Color DamageNumberColor = new Color(1f, 0.95f, 0.45f, 1f);

        private readonly bool usesPhysics;
        private int health;
        private float spawnTime;
        private float hurtFlash;
        private Vector2 knockVelocity;

        protected BodyEnemy(Playfield field, string name, Vector2 size, Vector2 feet, int health, int facing, bool usesPhysics = true)
        {
            Field = field;
            Facing = facing;
            this.health = field.Threat.Health(health);
            this.usesPhysics = usesPhysics;
            Body = new PlatformBody(size)
            {
                FreeFlight = true,
                GravityScale = 0f
            };
            Body.PlaceFeet(feet);
            View = ActorView.Feet(field.ActorRoot, name);
            View.SetVisible(false);
            field.Track(Body);
            field.Effects.Play(field.Sprites.FxSpawn, Body.Center, 14f);
            field.Play(UiSound.Spawn);
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => Body.Bounds;
        public virtual bool CanBeHit => !IsDefeated && !IsSpawning;
        public Color Tint { get; set; } = Color.white;
        public virtual int Bounty => 2;

        protected Playfield Field { get; }
        protected PlatformBody Body { get; }
        protected ActorView View { get; }
        protected int Facing { get; set; }
        protected float StateTime { get; private set; }
        protected FrameClock Clock;
        protected bool IsSpawning => spawnTime < SpawnSeconds;
        protected VirusPlayer Player => Field.Player;
        protected Vector2 ToPlayer => Field.Player.Body.Center - Body.Center;

        public void Tick(float deltaTime)
        {
            Clock.Advance(deltaTime);
            hurtFlash -= deltaTime;
            if (IsSpawning)
            {
                spawnTime += deltaTime;
                if (!IsSpawning)
                {
                    View.SetVisible(true);
                    OnSpawned();
                }
            }
            else
            {
                StateTime += deltaTime;
                Think(deltaTime);
            }

            if (usesPhysics)
            {
                if (knockVelocity.sqrMagnitude > 4f)
                {
                    Body.Velocity += knockVelocity;
                    knockVelocity *= Mathf.Max(0f, 1f - 9f * deltaTime);
                }

                Field.World.Step(Body, deltaTime);
            }

            Refresh();
        }

        public void Hold()
        {
            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit || TryBlock(hit))
            {
                return;
            }

            int damage = DamageTaken(hit);
            health -= damage;
            Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), damage, DamageNumberColor);
            if (health <= 0)
            {
                Defeat();
                return;
            }

            hurtFlash = HurtFlashSeconds;
            OnHurt(hit);
        }

        public void Dispose()
        {
            OnDispose();
            Field.Untrack(Body);
            View.Destroy();
        }

        protected abstract void Think(float deltaTime);

        protected abstract Sprite Frame();

        protected virtual Vector2 ViewAnchor => Body.Feet;

        protected virtual bool TryBlock(Hit hit)
        {
            return false;
        }

        protected virtual int DamageTaken(Hit hit)
        {
            return hit.Damage;
        }

        protected virtual void OnSpawned()
        {
        }

        protected virtual void OnHurt(Hit hit)
        {
            Knock2D(hit, 75f);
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

        protected void Finish()
        {
            IsFinished = true;
        }

        protected void Defeat()
        {
            IsDefeated = true;
            IsFinished = true;
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 16f);
            Field.Sparks.Burst(Body.Center, Vector2.right, 10, 175f, Color.white, DamageNumberColor, 180f, 0.26f, 2);
            Field.HitStop(0.025f);
            Field.Shake(1.7f, 0.09f);
            Field.Play(UiSound.EnemyDie);
            Field.SpawnExpBits(Body.Center, Bounty);
            OnDefeated();
        }

        protected void Stop()
        {
            Body.Velocity = Vector2.zero;
        }

        protected void FacePlayer()
        {
            float dx = ToPlayer.x;
            if (Mathf.Abs(dx) > 2f)
            {
                Facing = dx > 0f ? 1 : -1;
            }
        }

        protected void MoveTowardPlayer(float speed)
        {
            Vector2 to = ToPlayer;
            FacePlayer();
            Body.Velocity = to.sqrMagnitude > 4f ? to.normalized * speed : Vector2.zero;
        }

        protected void KeepRangeFromPlayer(float minDist, float maxDist, float speed)
        {
            Vector2 to = ToPlayer;
            float dist = to.magnitude;
            FacePlayer();
            if (dist > maxDist)
            {
                Body.Velocity = to / dist * speed;
            }
            else if (dist < minDist && dist > 0.01f)
            {
                Body.Velocity = -to / dist * (speed * 0.85f);
            }
            else
            {
                Vector2 tangent = new Vector2(-to.y, to.x);
                Body.Velocity = tangent.sqrMagnitude > 0.01f ? tangent.normalized * (speed * 0.45f) : Vector2.zero;
            }
        }

        protected void WalkToward(float targetX, float speed)
        {
            MoveTowardPlayer(speed);
        }

        protected void Knock(Hit hit, float speedX, float speedY)
        {
            Knock2D(hit, speedX);
        }

        protected void Knock2D(Hit hit, float speed)
        {
            Vector2 dir = Body.Center - hit.Origin;
            knockVelocity = (dir.sqrMagnitude > 0.01f ? dir.normalized : new Vector2(-Facing, 0f)) * speed;
        }

        private void Refresh()
        {
            if (IsSpawning || IsFinished)
            {
                return;
            }

            View.Show(Frame());
            View.Face(Facing);
            View.Place(ViewAnchor);
            View.SetColor(hurtFlash > 0f ? HurtColor : Tint);
            View.SetStretch(hurtFlash > 0f ? 1.18f : 1f, hurtFlash > 0f ? 0.84f : 1f);
        }
    }
}
