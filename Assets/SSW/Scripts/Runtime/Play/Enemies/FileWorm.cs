using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FileWorm : IEnemy, IHoldable
    {
        private const int MaxHealth = 22;
        private const float SpawnSeconds = 0.25f;
        private const float ChaseSpeed = 86f;
        private const float TriggerRange = 98f;
        private const float WindupSeconds = 0.3f;
        private const float LungeSpeed = 290f;
        private const float LungeSeconds = 0.28f;
        private const float RestSeconds = 0.55f;
        private const float LungeCooldown = 1.4f;
        private const float HurtSeconds = 0.16f;
        private const int LungeDamage = 9;
        private const float AttackSpacing = 0.35f;

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(16f, 11f))
        {
            FreeFlight = true,
            GravityScale = 0f
        };
        private readonly ActorView view;
        private FrameClock clock;
        private WormState state = WormState.Spawning;
        private Vector2 lungeDir = Vector2.right;
        private float stateTime;
        private float cooldown;
        private int health;
        private int facing;
        private bool lungeLanded;

        public FileWorm(Playfield field, Vector2 feet, int facing)
        {
            this.field = field;
            this.facing = facing;
            health = field.Threat.Health(MaxHealth);
            body.PlaceFeet(feet);
            view = ActorView.Feet(field.ActorRoot, "FileWorm");
            field.Track(body);
            field.Effects.Play(field.Sprites.FxSpawn, body.Center + new Vector2(0f, -4f), 14f);
            field.Play(UiSound.Spawn);
            view.SetVisible(false);
        }

        private enum WormState
        {
            Spawning,
            Chase,
            Windup,
            Lunge,
            Rest,
            Hurt
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => body.Bounds;
        public bool CanBeHit => !IsDefeated && state != WormState.Spawning;
        public int Bounty => 1;
        public Color Tint { get; set; } = Color.white;

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            stateTime += deltaTime;
            cooldown -= deltaTime;
            Think(deltaTime);
            field.World.Step(body, deltaTime);
            if (state == WormState.Lunge)
            {
                HurtPlayerOnContact();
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
            field.Numbers.Show(new Vector2(body.Center.x, body.Top), hit.Damage, BodyEnemy.DamageNumberColor);
            if (health <= 0)
            {
                IsDefeated = true;
                IsFinished = true;
                field.Effects.Play(field.Sprites.FxPoof, body.Center, 16f);
                field.Sparks.Burst(body.Center, Vector2.right, 9, 165f, Color.white, BodyEnemy.DamageNumberColor, 180f, 0.24f, 2);
                field.HitStop(0.024f);
                field.Shake(1.5f, 0.08f);
                field.Play(UiSound.EnemyDie);
                field.SpawnExpBits(body.Center, Bounty);
                return;
            }

            Enter(WormState.Hurt);
            Vector2 away = body.Center - hit.Origin;
            body.Velocity = (away.sqrMagnitude > 0.01f ? away.normalized : new Vector2(-facing, 0f)) * 120f;
        }

        public void Dispose()
        {
            field.Untrack(body);
            view.Destroy();
        }

        private void Think(float deltaTime)
        {
            VirusPlayer player = field.Player;
            Vector2 toPlayer = player.Body.Center - body.Center;
            switch (state)
            {
                case WormState.Spawning:
                    body.Velocity = Vector2.zero;
                    if (stateTime >= SpawnSeconds)
                    {
                        view.SetVisible(true);
                        Enter(WormState.Chase);
                    }

                    break;
                case WormState.Chase:
                    if (Mathf.Abs(toPlayer.x) > 2f)
                    {
                        facing = toPlayer.x > 0f ? 1 : -1;
                    }

                    float dist = toPlayer.magnitude;
                    body.Velocity = dist > 2f ? toPlayer / dist * ChaseSpeed : Vector2.zero;
                    if (cooldown <= 0f && dist <= TriggerRange && field.TryReserveAttack(AttackSpacing))
                    {
                        lungeDir = dist > 0.01f ? toPlayer / dist : new Vector2(facing, 0f);
                        Enter(WormState.Windup);
                    }

                    break;
                case WormState.Windup:
                    body.Velocity = Vector2.zero;
                    if (stateTime >= WindupSeconds)
                    {
                        lungeLanded = false;
                        Enter(WormState.Lunge);
                        field.Play(UiSound.Dash);
                    }

                    break;
                case WormState.Lunge:
                    body.Velocity = lungeDir * LungeSpeed;
                    if (stateTime >= LungeSeconds || body.HitWall)
                    {
                        Enter(WormState.Rest);
                    }

                    break;
                case WormState.Rest:
                    body.Velocity = Vector2.MoveTowards(body.Velocity, Vector2.zero, 900f * deltaTime);
                    if (stateTime >= RestSeconds)
                    {
                        cooldown = LungeCooldown - RestSeconds;
                        Enter(WormState.Chase);
                    }

                    break;
                case WormState.Hurt:
                    body.Velocity = Vector2.MoveTowards(body.Velocity, Vector2.zero, 650f * deltaTime);
                    if (stateTime >= HurtSeconds)
                    {
                        Enter(WormState.Chase);
                    }

                    break;
            }
        }

        private void HurtPlayerOnContact()
        {
            VirusPlayer player = field.Player;
            player.TryGraze(body.Bounds);
            if (lungeLanded || player.IsInvulnerable || !body.Bounds.Overlaps(player.Hurtbox))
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
            view.SetColor(Tint);
        }
    }
}
