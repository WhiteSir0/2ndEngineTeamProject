using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FileWorm : IEnemy
    {
        private const int MaxHealth = 2;
        private const float SpawnSeconds = 0.45f;
        private const float WalkSpeed = 46f;
        private const float TriggerRange = 62f;
        private const float SameLevel = 22f;
        private const float WindupSeconds = 0.35f;
        private const float LungeSpeed = 240f;
        private const float LungeSeconds = 0.26f;
        private const float RestSeconds = 1f;
        private const float LungeCooldown = 2f;
        private const float HurtSeconds = 0.25f;
        private const int LungeDamage = 10;
        private const float HopSpeed = 300f;
        private const float HopCooldown = 1.4f;
        private const float HopReach = 44f;

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(16f, 11f));
        private readonly ActorView view;
        private FrameClock clock;
        private WormState state = WormState.Spawning;
        private float stateTime;
        private float cooldown;
        private float hopCooldown;
        private int health = MaxHealth;
        private int facing;
        private bool lungeLanded;

        public FileWorm(Playfield field, Vector2 feet, int facing)
        {
            this.field = field;
            this.facing = facing;
            body.PlaceFeet(feet);
            view = ActorView.Feet(field.ActorRoot, "FileWorm");
            field.Track(body);
            field.Effects.Play(field.Sprites.FxSpawn, body.Center + new Vector2(0f, -4f), 11f);
            field.Play(UiSound.Spawn);
            view.SetVisible(false);
        }

        private enum WormState
        {
            Spawning,
            Walk,
            Windup,
            Lunge,
            Rest,
            Hurt
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => body.Bounds;
        public bool CanBeHit => !IsDefeated && state != WormState.Spawning;

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            stateTime += deltaTime;
            cooldown -= deltaTime;
            hopCooldown -= deltaTime;
            Think(deltaTime);
            field.World.Step(body, deltaTime);
            if (state == WormState.Lunge)
            {
                HurtPlayerOnContact();
            }

            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            health -= hit.Damage;
            if (health <= 0)
            {
                IsDefeated = true;
                IsFinished = true;
                field.Effects.Play(field.Sprites.FxPoof, body.Center, 16f);
                field.Play(UiSound.EnemyDie);
                return;
            }

            Enter(WormState.Hurt);
            body.Detach();
            body.Velocity = new Vector2(Mathf.Sign(body.Center.x - hit.Origin.x) * 110f, -120f);
        }

        public void Dispose()
        {
            field.Untrack(body);
            view.Destroy();
        }

        private void Think(float deltaTime)
        {
            VirusPlayer player = field.Player;
            Vector2 toPlayer = player.Body.Feet - body.Feet;
            switch (state)
            {
                case WormState.Spawning:
                    Stop();
                    if (stateTime >= SpawnSeconds)
                    {
                        view.SetVisible(true);
                        Enter(WormState.Walk);
                    }

                    break;
                case WormState.Walk:
                    Walk(toPlayer);
                    break;
                case WormState.Windup:
                    Stop();
                    if (stateTime >= WindupSeconds)
                    {
                        lungeLanded = false;
                        Enter(WormState.Lunge);
                        field.Play(UiSound.Dash);
                    }

                    break;
                case WormState.Lunge:
                    body.Velocity = new Vector2(facing * LungeSpeed, body.Velocity.y);
                    if (stateTime >= LungeSeconds || body.HitWall)
                    {
                        Enter(WormState.Rest);
                    }

                    break;
                case WormState.Rest:
                    body.Velocity = new Vector2(Mathf.MoveTowards(body.Velocity.x, 0f, 900f * deltaTime), body.Velocity.y);
                    if (stateTime >= RestSeconds)
                    {
                        cooldown = LungeCooldown - RestSeconds;
                        Enter(WormState.Walk);
                    }

                    break;
                case WormState.Hurt:
                    if (stateTime >= HurtSeconds && body.Grounded)
                    {
                        Enter(WormState.Walk);
                    }

                    break;
            }
        }

        private void Walk(Vector2 toPlayer)
        {
            if (Mathf.Abs(toPlayer.x) > 2f)
            {
                facing = toPlayer.x > 0f ? 1 : -1;
            }

            body.Velocity = new Vector2(facing * WalkSpeed, body.Velocity.y);
            if (!body.Grounded)
            {
                return;
            }

            if (cooldown <= 0f && Mathf.Abs(toPlayer.x) <= TriggerRange && Mathf.Abs(toPlayer.y) <= SameLevel)
            {
                Enter(WormState.Windup);
                return;
            }

            if (hopCooldown <= 0f && toPlayer.y < -SameLevel && toPlayer.y > -HopReach && Mathf.Abs(toPlayer.x) < 56f)
            {
                hopCooldown = HopCooldown;
                body.Detach();
                body.Velocity = new Vector2(facing * 70f, -HopSpeed);
            }
        }

        private void Stop()
        {
            body.Velocity = new Vector2(0f, body.Velocity.y);
        }

        private void HurtPlayerOnContact()
        {
            VirusPlayer player = field.Player;
            if (lungeLanded || !body.Bounds.Overlaps(player.Hurtbox))
            {
                return;
            }

            lungeLanded = true;
            player.TakeDamage(LungeDamage, body.Center);
        }

        private void Enter(WormState next)
        {
            state = next;
            stateTime = 0f;
            clock.Reset();
        }

        private void Refresh()
        {
            PlaySprites sprites = field.Sprites;
            Sprite frame;
            switch (state)
            {
                case WormState.Windup:
                    frame = clock.Once(sprites.WormWindup, sprites.WormWindup.Count / WindupSeconds);
                    break;
                case WormState.Lunge:
                    frame = clock.Loop(sprites.WormLunge, 12f);
                    break;
                case WormState.Hurt:
                    frame = sprites.WormHurt[0];
                    break;
                case WormState.Rest:
                    frame = sprites.WormWalk[0];
                    break;
                default:
                    frame = clock.Loop(sprites.WormWalk, 10f);
                    break;
            }

            view.Show(frame);
            view.Face(facing);
            view.Place(body.Feet);
        }
    }
}
