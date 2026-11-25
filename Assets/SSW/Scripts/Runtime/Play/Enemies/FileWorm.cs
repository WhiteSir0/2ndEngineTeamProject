using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FileWorm : IEnemy, IHoldable
    {
        private const int MaxHealth = 20;
        private const float SpawnSeconds = 0.45f;
        private const float WalkSpeed = 46f;
        private const float TriggerRange = 62f;
        private const float DropDepth = 22f;
        private const float WindupSeconds = 0.35f;
        private const float LungeSpeed = 240f;
        private const float LungeSeconds = 0.26f;
        private const float RestSeconds = 1f;
        private const float LungeCooldown = 2f;
        private const float HurtSeconds = 0.25f;
        private const int LungeDamage = 10;
        private const float CrouchSeconds = 0.3f;
        private const float LeapCooldown = 1.2f;
        private const float MaxLeapRise = 240f;
        private const float MaxLeapRun = 90f;
        private const float LeapClearance = 14f;
        private const float LeapTimeout = 2.5f;
        private const float AttackSpacing = 0.7f;

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(16f, 11f));
        private readonly ActorView view;
        private FrameClock clock;
        private WormState state = WormState.Spawning;
        private float stateTime;
        private float cooldown;
        private float leapCooldown;
        private Vector2 leapTarget;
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
            Hurt,
            Crouch,
            Leap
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
            leapCooldown -= deltaTime;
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
                    Walk(player, toPlayer);
                    break;
                case WormState.Crouch:
                    Stop();
                    if (stateTime >= CrouchSeconds)
                    {
                        Leap();
                    }

                    break;
                case WormState.Leap:
                    if ((body.Grounded && stateTime > 0.05f) || stateTime >= LeapTimeout)
                    {
                        leapCooldown = LeapCooldown;
                        Enter(WormState.Walk);
                    }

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

        private void Walk(VirusPlayer player, Vector2 toPlayer)
        {
            float targetX = player.Body.Feet.x;
            if (toPlayer.y > DropDepth && body.Grounded && !body.OnFloor)
            {
                targetX = DropEdgeToward(targetX);
            }

            float dx = targetX - body.Feet.x;
            if (Mathf.Abs(dx) > 2f)
            {
                facing = dx > 0f ? 1 : -1;
            }

            body.Velocity = new Vector2(facing * WalkSpeed, body.Velocity.y);
            if (!body.Grounded)
            {
                return;
            }

            Rect reach = body.Bounds;
            Rect target = player.Hurtbox;
            if (cooldown <= 0f && Mathf.Abs(toPlayer.x) <= TriggerRange && MeleeReach.SharesLevel(reach, target) && field.TryReserveAttack(AttackSpacing))
            {
                Enter(WormState.Windup);
                return;
            }

            if (leapCooldown <= 0f && player.Body.Grounded && MeleeReach.IsAbove(reach, target) && LeapPlanner.TryPickLanding(field.World.Surfaces, body.Feet, player.Body.Feet, MaxLeapRise, MaxLeapRun, out leapTarget))
            {
                Enter(WormState.Crouch);
            }
        }

        private float DropEdgeToward(float targetX)
        {
            if (!field.World.TryFindSupport(body.Left, body.Right, body.Bottom, out Surface support) || targetX < support.Left || targetX > support.Right)
            {
                return targetX;
            }

            return targetX - support.Left < support.Right - targetX ? support.Left - body.Size.x : support.Right + body.Size.x;
        }

        private void Leap()
        {
            Vector2 velocity = LeapPlanner.LaunchVelocity(body.Feet, leapTarget, PlatformWorld.Gravity, LeapClearance);
            body.Detach();
            body.Velocity = velocity;
            facing = velocity.x >= 0f ? 1 : -1;
            field.Effects.Play(field.Sprites.FxDust, body.Feet + new Vector2(0f, -4f), 16f);
            Enter(WormState.Leap);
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
                case WormState.Crouch:
                    frame = clock.Once(sprites.WormWindup, sprites.WormWindup.Count / CrouchSeconds);
                    break;
                case WormState.Lunge:
                case WormState.Leap:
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
