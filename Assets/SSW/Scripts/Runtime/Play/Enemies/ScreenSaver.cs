using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class ScreenSaver : BodyEnemy, IStunImmune
    {
        private const int MaxHealth = 90;
        private const int Reward = 6;
        private const float BaseSpeed = 110f;
        private const float SpeedStep = 1.15f;
        private const float FirstThreshold = 0.66f;
        private const float SecondThreshold = 0.33f;
        private const int ContactDamage = 12;
        private const float ContactCooldown = 0.8f;
        private const float RageRingFrom = 20f;
        private const float RageRingTo = 64f;
        private const float RageRingSeconds = 0.3f;
        private const int BounceFanCount = 5;
        private const float BounceFanSpread = 96f;
        private const float BounceBulletSpeed = 68f;
        private const int RageStarCount = 10;
        private const float RageStarSpeed = 80f;
        private static readonly Vector2 Size = new Vector2(40f, 24f);
        private static readonly DanmakuTint[] BulletTints =
        {
            DanmakuTint.White,
            DanmakuTint.Red,
            DanmakuTint.Yellow,
            DanmakuTint.Green,
            DanmakuTint.Cyan,
            DanmakuTint.Blue,
            DanmakuTint.Purple,
            DanmakuTint.Pink
        };
        private static readonly Color[] Palette =
        {
            new Color32(0xFF, 0xFF, 0xFF, 0xFF),
            new Color32(0xFF, 0x00, 0x00, 0xFF),
            new Color32(0xFF, 0xFF, 0x00, 0xFF),
            new Color32(0x00, 0xFF, 0x00, 0xFF),
            new Color32(0x00, 0xFF, 0xFF, 0xFF),
            new Color32(0x00, 0x00, 0xFF, 0xFF),
            new Color32(0xFF, 0x00, 0xFF, 0xFF),
            new Color32(0xC0, 0xC0, 0xC0, 0xFF)
        };

        private readonly int maxHealth;
        private Vector2 direction;
        private float speed = BaseSpeed;
        private float contactTimer;
        private int damageTaken;
        private int speedTier;
        private int paletteIndex;

        public ScreenSaver(Playfield field, Vector2 center, Vector2 direction)
            : base(field, "ScreenSaver", Size, center + new Vector2(0f, Size.y * 0.5f), MaxHealth, 1, false)
        {
            this.direction = direction.normalized;
            maxHealth = field.Threat.Health(MaxHealth);
            Tint = Palette[0];
        }

        public override int Bounty => Reward;

        protected override void Think(float deltaTime)
        {
            Body.Position += direction * (speed * deltaTime);
            if (BounceOffEdges())
            {
                CycleTint();
                SplashBounce();
            }

            StrikeOnContact(deltaTime);
        }

        protected override Sprite Frame()
        {
            return Clock.Loop(Field.Sprites.SaverLogo, 6f);
        }

        protected override void OnHurt(Hit hit)
        {
            damageTaken += hit.Damage;
            int tier = TierFor(maxHealth - damageTaken);
            if (tier <= speedTier)
            {
                return;
            }

            speedTier = tier;
            speed = BaseSpeed * Mathf.Pow(SpeedStep, speedTier);
            DanmakuField danmaku = Field.Danmaku;
            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Star, BulletTints[paletteIndex], Body.Center, danmaku.AngleTo(Body.Center), RageStarSpeed), danmaku.Scaled(RageStarCount));
            Field.Rings.Burst(Body.Center, Tint, RageRingFrom, RageRingTo, RageRingSeconds);
            Field.Play(UiSound.Alarm);
        }

        private static bool ReflectAxis(ref float position, ref float heading, float min, float max)
        {
            if (position < min)
            {
                position = min;
                heading = Mathf.Abs(heading);
                return true;
            }

            if (position > max)
            {
                position = max;
                heading = -Mathf.Abs(heading);
                return true;
            }

            return false;
        }

        private int TierFor(int remaining)
        {
            int tier = 0;
            if (remaining <= maxHealth * FirstThreshold)
            {
                tier++;
            }

            if (remaining <= maxHealth * SecondThreshold)
            {
                tier++;
            }

            return tier;
        }

        private bool BounceOffEdges()
        {
            Rect area = Field.World.Area;
            Vector2 position = Body.Position;
            bool bouncedX = ReflectAxis(ref position.x, ref direction.x, area.xMin, area.xMax - Size.x);
            bool bouncedY = ReflectAxis(ref position.y, ref direction.y, area.yMin, area.yMax - Size.y);
            Body.Position = position;
            return bouncedX || bouncedY;
        }

        private void CycleTint()
        {
            paletteIndex = (paletteIndex + 1) % Palette.Length;
            Tint = Palette[paletteIndex];
            Field.Play(UiSound.Land);
        }

        private void SplashBounce()
        {
            DanmakuField danmaku = Field.Danmaku;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Bubble, BulletTints[paletteIndex], Body.Center, angle, BounceBulletSpeed), danmaku.Scaled(BounceFanCount), BounceFanSpread);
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
