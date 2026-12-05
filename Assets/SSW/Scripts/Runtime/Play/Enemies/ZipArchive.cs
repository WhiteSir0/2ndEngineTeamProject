using UnityEngine;

namespace SSW.Play
{
    public sealed class ZipArchive : BodyEnemy
    {
        private const int MinTier = 1;
        private const int MaxTier = 3;
        private const float BaseWidth = 14f;
        private const float BaseHeight = 13f;
        private const int Tier3Health = 80;
        private const int Tier2Health = 30;
        private const int Tier1Health = 12;
        private const float Tier3Speed = 28f;
        private const float Tier2Speed = 42f;
        private const float Tier1Speed = 62f;
        private const int Tier3ContactDamage = 10;
        private const int Tier2ContactDamage = 7;
        private const int Tier1ContactDamage = 5;
        private const float ContactCooldown = 0.7f;
        private const int Tier3Bounty = 4;
        private const int Tier2Bounty = 2;
        private const int Tier1Bounty = 1;
        private const float Tier3Knockback = 28f;
        private const float Tier2Knockback = 54f;
        private const float Tier1Knockback = 85f;
        private const float HurtPoseSeconds = 0.22f;
        private const float WalkFps = 6f;
        private const float HurtFps = 10f;
        private const float SplitOffsetX = 10f;
        private const float SplitBurstSpeed = 135f;
        private const float SplitLiftSpeed = 42f;
        private const float SplitDrag = 340f;
        private const float SpitCooldown = 2.6f;
        private const float SpitInitialDelay = 1.6f;
        private const int SpitFanCount = 3;
        private const float SpitSpread = 30f;
        private const float SpitSpeed = 64f;
        private const int Tier3RingCount = 10;
        private const int Tier3OuterCount = 6;
        private const int Tier2RingCount = 8;
        private const int Tier1RingCount = 4;
        private const string UnzipText = "압축 해제!";
        private static readonly Color UnzipColor = new Color32(0xFF, 0xE4, 0x6B, 0xFF);

        private readonly int tier;
        private float contactCooldown;
        private float hurtPoseTime;
        private float spitTimer = SpitInitialDelay;
        private Vector2 splitVelocity;

        public ZipArchive(Playfield field, Vector2 feet, int facing, int tier)
            : base(field, "ZipArchive", BodySizeFor(ClampTier(tier)), feet, HealthFor(ClampTier(tier)), facing)
        {
            this.tier = ClampTier(tier);
            View.SetScale(this.tier);
        }

        public override int Bounty => tier >= 3 ? Tier3Bounty : tier == 2 ? Tier2Bounty : Tier1Bounty;

        protected override void Think(float deltaTime)
        {
            contactCooldown = Mathf.Max(0f, contactCooldown - deltaTime);
            hurtPoseTime = Mathf.Max(0f, hurtPoseTime - deltaTime);
            MoveTowardPlayer(SpeedFor(tier));
            if (splitVelocity.sqrMagnitude > 1f)
            {
                Body.Velocity += splitVelocity;
                splitVelocity = Vector2.MoveTowards(splitVelocity, Vector2.zero, SplitDrag * deltaTime);
            }

            if (tier >= MaxTier)
            {
                spitTimer -= deltaTime;
                if (spitTimer <= 0f)
                {
                    spitTimer = SpitCooldown;
                    DanmakuField danmaku = Field.Danmaku;
                    float aim = danmaku.AngleTo(Body.Center);
                    danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, Body.Center, aim, SpitSpeed), danmaku.Scaled(SpitFanCount), SpitSpread);
                }
            }

            HurtPlayerOnContact();
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return hurtPoseTime > 0f ? Clock.Loop(sprites.ZipHurt, HurtFps) : Clock.Loop(sprites.ZipWalk, WalkFps);
        }

        protected override void OnHurt(Hit hit)
        {
            hurtPoseTime = HurtPoseSeconds;
            Knock2D(hit, KnockbackFor(tier));
        }

        protected override void OnDefeated()
        {
            EmitUnzipBurst();
            if (tier <= MinTier)
            {
                return;
            }

            Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), UnzipText, UnzipColor);
            int childTier = tier - 1;
            SpawnChild(childTier, -1);
            SpawnChild(childTier, 1);
        }

        private void EmitUnzipBurst()
        {
            DanmakuField danmaku = Field.Danmaku;
            Vector2 center = Body.Center;
            float aim = danmaku.AngleTo(center);
            if (tier >= MaxTier)
            {
                danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Yellow, center, aim, 62f), danmaku.Scaled(Tier3RingCount));
                danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Orange, center, aim + 30f, 86f), danmaku.Scaled(Tier3OuterCount));
                return;
            }

            if (tier == 2)
            {
                danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, center, aim + 22.5f, 68f), danmaku.Scaled(Tier2RingCount));
                return;
            }

            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Orange, center, aim + 45f, 60f), danmaku.Scaled(Tier1RingCount));
        }

        private void HurtPlayerOnContact()
        {
            VirusPlayer player = Player;
            player.TryGraze(Body.Bounds);
            if (contactCooldown > 0f || player.IsInvulnerable || !Body.Bounds.Overlaps(player.Hurtbox))
            {
                return;
            }

            contactCooldown = ContactCooldown;
            player.TakeDamage(ContactDamageFor(tier), Body.Center);
        }

        private void SpawnChild(int childTier, int direction)
        {
            Vector2 childSize = BodySizeFor(childTier);
            Rect area = Field.World.Area;
            float halfWidth = childSize.x * 0.5f;
            float feetX = Mathf.Clamp(Body.Center.x + direction * SplitOffsetX, area.xMin + halfWidth, area.xMax - halfWidth);
            float feetY = Mathf.Clamp(Body.Center.y + childSize.y * 0.5f, area.yMin + childSize.y, area.yMax);
            ZipArchive child = new ZipArchive(Field, new Vector2(feetX, feetY), direction, childTier);
            child.ApplySplitBurst(direction);
            Field.Spawn(child);
        }

        private void ApplySplitBurst(int direction)
        {
            splitVelocity = new Vector2(direction * SplitBurstSpeed, -SplitLiftSpeed);
        }

        private static int ClampTier(int value)
        {
            return Mathf.Clamp(value, MinTier, MaxTier);
        }

        private static Vector2 BodySizeFor(int value)
        {
            return new Vector2(BaseWidth * value, BaseHeight * value);
        }

        private static int HealthFor(int value)
        {
            return value >= 3 ? Tier3Health : value == 2 ? Tier2Health : Tier1Health;
        }

        private static float SpeedFor(int value)
        {
            return value >= 3 ? Tier3Speed : value == 2 ? Tier2Speed : Tier1Speed;
        }

        private static int ContactDamageFor(int value)
        {
            return value >= 3 ? Tier3ContactDamage : value == 2 ? Tier2ContactDamage : Tier1ContactDamage;
        }

        private static float KnockbackFor(int value)
        {
            return value >= 3 ? Tier3Knockback : value == 2 ? Tier2Knockback : Tier1Knockback;
        }
    }
}
