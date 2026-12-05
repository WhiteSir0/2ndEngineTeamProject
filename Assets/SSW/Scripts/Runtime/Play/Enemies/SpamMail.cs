using UnityEngine;

namespace SSW.Play
{
    public sealed class SpamMail : BodyEnemy
    {
        private const int MaxHealth = 8;
        private const int Reward = 1;
        private const float FlySpeed = 85f;
        private const float WeaveAmplitude = 20f;
        private const float WeaveHertz = 1.2f;
        private const float FollowDelaySeconds = 0.18f;
        private const float FollowSpeed = 480f;
        private const float SpawnGap = 15f;
        private const int ContactDamage = 6;
        private const float ContactCooldown = 0.6f;
        private const int TrailCapacity = 16;
        private const float TrailInterval = 0.03f;
        private const float FacingThreshold = 0.01f;
        private const float LeaderFireInterval = 1.7f;
        private const float FollowerFireInterval = 2.4f;
        private const float LeaderShotSpeed = 82f;
        private const float FollowerShotSpeed = 48f;
        private const float LeaderFanSpread = 28f;
        private const int LeaderFanCount = 3;

        private readonly Vector2[] trail = new Vector2[TrailCapacity];
        private SpamMail leader;
        private Vector2 heading;
        private float flightTime;
        private float fireTimer;
        private float contactTimer;
        private int trailCount;

        public SpamMail(Playfield field, Vector2 feet, int facing, SpamMail leader)
            : base(field, "SpamMail", new Vector2(10f, 8f), feet, MaxHealth, facing, false)
        {
            this.leader = leader;
            heading = new Vector2(facing, 0f);
            trail[0] = Body.Center;
            trailCount = 1;
            fireTimer = leader == null ? 1.1f : 1.2f + Random.Range(0f, 1.1f);
        }

        public override int Bounty => Reward;

        public static void SpawnFlock(Playfield field, Vector2 origin, int facing, int count)
        {
            SpamMail ahead = new SpamMail(field, origin, facing, null);
            field.Spawn(ahead);
            for (int i = 1; i < count; i++)
            {
                SpamMail follower = new SpamMail(field, origin + new Vector2(-facing * SpawnGap * i, 0f), facing, ahead);
                field.Spawn(follower);
                ahead = follower;
            }
        }

        protected override void Think(float deltaTime)
        {
            flightTime += deltaTime;
            Vector2 before = Body.Center;
            if (leader != null && leader.IsFinished)
            {
                leader = null;
            }

            if (leader == null)
            {
                Lead(deltaTime);
            }
            else
            {
                Follow(deltaTime);
            }

            FaceMotion(Body.Center - before);
            RecordTrail();
            TickFire(deltaTime);
            StrikeOnContact(deltaTime);
        }

        private void TickFire(float deltaTime)
        {
            fireTimer -= deltaTime;
            if (fireTimer > 0f || !Field.World.Area.Contains(Body.Center))
            {
                return;
            }

            DanmakuField danmaku = Field.Danmaku;
            if (leader == null)
            {
                fireTimer = LeaderFireInterval;
                float aim = danmaku.AngleTo(Body.Center);
                danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.White, Body.Center, aim, LeaderShotSpeed), danmaku.Scaled(LeaderFanCount), LeaderFanSpread);
                return;
            }

            fireTimer = FollowerFireInterval;
            float back = Mathf.Atan2(-heading.y, -heading.x) * Mathf.Rad2Deg + (trailCount % 2 == 0 ? 40f : -40f);
            danmaku.Fire(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Cyan, Body.Center, back, FollowerShotSpeed));
        }

        protected override Sprite Frame()
        {
            return Clock.Loop(Field.Sprites.SpamFly, 10f);
        }

        private void Lead(float deltaTime)
        {
            Vector2 toPlayer = ToPlayer;
            if (toPlayer.sqrMagnitude > 4f)
            {
                heading = toPlayer.normalized;
            }

            float omega = WeaveHertz * 2f * Mathf.PI;
            Vector2 side = new Vector2(-heading.y, heading.x);
            Vector2 velocity = heading * FlySpeed + side * (WeaveAmplitude * omega * Mathf.Cos(omega * flightTime));
            Body.Position += velocity * deltaTime;
        }

        private void Follow(float deltaTime)
        {
            Vector2 target = leader.TrailPoint(FollowDelaySeconds);
            Body.PlaceCenter(Vector2.MoveTowards(Body.Center, target, FollowSpeed * deltaTime));
        }

        private Vector2 TrailPoint(float delay)
        {
            int newest = trailCount - 1;
            int oldest = Mathf.Max(0, trailCount - TrailCapacity);
            float sample = Mathf.Clamp((flightTime - delay) / TrailInterval, oldest, newest);
            int index = Mathf.FloorToInt(sample);
            int next = Mathf.Min(index + 1, newest);
            return Vector2.Lerp(trail[index % TrailCapacity], trail[next % TrailCapacity], sample - index);
        }

        private void RecordTrail()
        {
            while (flightTime >= trailCount * TrailInterval)
            {
                trail[trailCount % TrailCapacity] = Body.Center;
                trailCount++;
            }
        }

        private void FaceMotion(Vector2 motion)
        {
            if (Mathf.Abs(motion.x) > FacingThreshold)
            {
                Facing = motion.x > 0f ? 1 : -1;
            }
        }

        private void StrikeOnContact(float deltaTime)
        {
            contactTimer -= deltaTime;
            Rect box = Body.Bounds;
            Player.TryGraze(box);
            if (contactTimer > 0f || Player.IsInvulnerable || !box.Overlaps(Player.Hurtbox))
            {
                return;
            }

            contactTimer = ContactCooldown;
            Player.TakeDamage(ContactDamage, Body.Center);
        }
    }
}
