using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public abstract class BodyEnemy : IEnemy, IHoldable
    {
        private const float SpawnSeconds = 0.45f;
        private const float HurtFlashSeconds = 0.12f;
        private static readonly Color HurtColor = new Color(1f, 0.55f, 0.55f, 1f);
        public static readonly Color DamageNumberColor = new Color(1f, 0.95f, 0.45f, 1f);

        private readonly bool usesPhysics;
        private int health;
        private float spawnTime;
        private float hurtFlash;

        protected BodyEnemy(Playfield field, string name, Vector2 size, Vector2 feet, int health, int facing, bool usesPhysics = true)
        {
            Field = field;
            Facing = facing;
            this.health = field.Threat.Health(health);
            this.usesPhysics = usesPhysics;
            Body = new PlatformBody(size);
            Body.PlaceFeet(feet);
            if (!usesPhysics)
            {
                Body.GravityScale = 0f;
            }

            View = ActorView.Feet(field.ActorRoot, name);
            View.SetVisible(false);
            field.Track(Body);
            field.Effects.Play(field.Sprites.FxSpawn, Body.Center, 11f);
            field.Play(UiSound.Spawn);
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => Body.Bounds;
        public virtual bool CanBeHit => !IsDefeated && !IsSpawning;
        public object Carrier => Body.Carrier;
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
            if (!CanBeHit)
            {
                return;
            }

            health -= hit.Damage;
            Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), hit.Damage, DamageNumberColor);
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

        protected virtual void OnSpawned()
        {
        }

        protected virtual void OnHurt(Hit hit)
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

        protected void Finish()
        {
            IsFinished = true;
        }

        protected void Defeat()
        {
            IsDefeated = true;
            IsFinished = true;
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 16f);
            Field.Play(UiSound.EnemyDie);
            OnDefeated();
        }

        protected void Stop()
        {
            Body.Velocity = new Vector2(0f, Body.Velocity.y);
        }

        protected void FacePlayer()
        {
            float dx = ToPlayer.x;
            if (Mathf.Abs(dx) > 2f)
            {
                Facing = dx > 0f ? 1 : -1;
            }
        }

        protected void WalkToward(float targetX, float speed)
        {
            if (Body.Grounded && !Body.OnFloor && Player.Body.Feet.y > Body.Feet.y + 20f)
            {
                targetX = DropEdgeToward(targetX);
            }

            float dx = targetX - Body.Feet.x;
            if (Mathf.Abs(dx) > 2f)
            {
                Facing = dx > 0f ? 1 : -1;
            }

            Body.Velocity = new Vector2(Mathf.Abs(dx) > 2f ? Facing * speed : 0f, Body.Velocity.y);
        }

        protected void Knock(Hit hit, float speedX, float speedY)
        {
            Body.Detach();
            Body.Velocity = new Vector2(Mathf.Sign(Body.Center.x - hit.Origin.x) * speedX, speedY);
        }

        private float DropEdgeToward(float targetX)
        {
            if (!Field.World.TryFindSupport(Body.Left, Body.Right, Body.Bottom, out Surface support) || targetX < support.Left || targetX > support.Right)
            {
                return targetX;
            }

            return targetX - support.Left < support.Right - targetX ? support.Left - Body.Size.x : support.Right + Body.Size.x;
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
        }
    }
}
