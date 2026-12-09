using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public enum ShortcutFormation
    {
        SideSweep,
        VeeDive,
        TopArc,
        OrbitRing
    }

    public sealed class ShortcutIcon : BodyEnemy
    {
        public const int FormationCount = 4;

        private const int MaxHealth = 5;
        private const int Reward = 1;
        private const float BodyWidth = 16f;
        private const float BodyHeight = 16f;
        private const int BadgeSize = 9;
        private const int ContactDamage = 5;
        private const float ContactCooldown = 0.6f;
        private const float ExitMargin = 24f;
        private const float MinExitAge = 1.2f;
        private const float MaxLifeSeconds = 9.5f;
        private const float SweepSpeed = 86f;
        private const float SweepWaveAmplitude = 32f;
        private const float SweepWaveFreq = 2.6f;
        private const float VeeTurnSeconds = 2.2f;
        private const float VeeDiveSpeed = 64f;
        private const float VeeBankSpeed = 98f;
        private const float ArcDuration = 5.4f;
        private const float OrbitHoldSeconds = 4.4f;
        private const float OrbitAngularSpeed = 68f;
        private const float OrbitPullSpeed = 140f;
        private const float OrbitBreakSpeed = 128f;

        private static readonly string[] IconPool =
        {
            PixelIcons.Computer,
            PixelIcons.Notepad,
            PixelIcons.Folder,
            PixelIcons.Network,
            PixelIcons.Settings,
            PixelIcons.Display,
            PixelIcons.Sound,
            PixelIcons.Joystick,
            PixelIcons.DriveHdd,
            PixelIcons.DriveFloppy,
            PixelIcons.DriveCd,
            PixelIcons.Help,
            PixelIcons.Paint,
            PixelIcons.Chat,
            PixelIcons.Page,
            PixelIcons.Globe,
            PixelIcons.Weather,
            PixelIcons.Cube
        };

        private readonly Sprite iconSprite;
        private readonly ShortcutFormation formation;
        private readonly int slot;
        private readonly int side;
        private readonly int wing;
        private readonly float speedScale;
        private readonly Vector2 orbitAnchor;
        private readonly Vector2 orbitRadius;
        private float age;
        private float orbitAngle;
        private float fireTimer;
        private float contactTimer;

        public ShortcutIcon(Playfield field, ShortcutFormation formation, int order, int count, int side)
            : base(field, "ShortcutIcon", new Vector2(BodyWidth, BodyHeight), SpawnFeet(field.World.Area, formation, order, count, side), MaxHealth, 1, false)
        {
            Rect area = field.World.Area;
            int total = Mathf.Max(1, count);
            slot = NormalizeSlot(order, total);
            this.formation = formation;
            this.side = side >= 0 ? 1 : -1;
            speedScale = SpeedScaleFor(area);
            float t = total > 1 ? (float)slot / (total - 1) : 0.5f;
            float signed = t * 2f - 1f;
            wing = WingFor(formation, slot, signed);
            orbitAnchor = OrbitAnchorFor(area, this.side);
            orbitRadius = OrbitRadiusFor(area, speedScale);
            orbitAngle = 360f * slot / total;
            fireTimer = InitialFireDelay(formation, slot, t, signed);

            iconSprite = field.Ui.Theme.Icon(IconPool[Random.Range(0, IconPool.Length)], PixelIconSize.Small);
            View.Show(iconSprite);
            RectTransform badge = PixelNode.Create("ShortcutBadge", View.Rect);
            PixelNode.PlaceBottomLeft(badge, 0, 0, BadgeSize, BadgeSize);
            PixelNode.AddImage(badge, field.Sprites.ShortcutBadge, Color.white);
        }

        public override int Bounty => Reward;

        protected override void Think(float deltaTime)
        {
            age += deltaTime;
            Move(deltaTime);
            fireTimer -= deltaTime;
            if (fireTimer <= 0f)
            {
                Fire();
            }

            StrikeOnContact(deltaTime);
            if (ShouldExit())
            {
                Finish();
            }
        }

        protected override Sprite Frame()
        {
            return iconSprite;
        }

        private void Move(float deltaTime)
        {
            switch (formation)
            {
                case ShortcutFormation.SideSweep:
                    MoveSweep(deltaTime);
                    break;
                case ShortcutFormation.VeeDive:
                    MoveVee(deltaTime);
                    break;
                case ShortcutFormation.TopArc:
                    MoveArc(deltaTime);
                    break;
                default:
                    MoveOrbit(deltaTime);
                    break;
            }
        }

        private void MoveSweep(float deltaTime)
        {
            float vx = side * SweepSpeed * speedScale;
            float vy = Mathf.Cos(age * SweepWaveFreq + slot * 0.45f) * SweepWaveAmplitude * speedScale;
            Body.Position += new Vector2(vx, vy) * deltaTime;
        }

        private void MoveVee(float deltaTime)
        {
            Vector2 velocity;
            if (age < VeeTurnSeconds)
            {
                float brake = Mathf.Lerp(1f, 0.35f, age / VeeTurnSeconds);
                velocity = new Vector2(wing * 14f, VeeDiveSpeed * brake) * speedScale;
            }
            else
            {
                velocity = new Vector2(wing * VeeBankSpeed, -18f) * speedScale;
            }

            Body.Position += velocity * deltaTime;
        }

        private void MoveArc(float deltaTime)
        {
            Rect area = Field.World.Area;
            float vx = wing * area.width * 0.2f;
            float vy = Mathf.Cos(age / ArcDuration * Mathf.PI) * area.height * 0.36f;
            Body.Position += new Vector2(vx, vy) * deltaTime;
        }

        private void MoveOrbit(float deltaTime)
        {
            if (age < OrbitHoldSeconds)
            {
                orbitAngle += side * OrbitAngularSpeed * deltaTime;
                float rad = orbitAngle * Mathf.Deg2Rad;
                Vector2 target = new Vector2(
                    orbitAnchor.x + Mathf.Cos(rad) * orbitRadius.x,
                    orbitAnchor.y + Mathf.Sin(rad) * orbitRadius.y);
                Body.PlaceCenter(Vector2.MoveTowards(Body.Center, target, OrbitPullSpeed * speedScale * deltaTime));
                return;
            }

            float exitRad = orbitAngle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(exitRad), Mathf.Sin(exitRad));
            Body.Position += dir * (OrbitBreakSpeed * speedScale * deltaTime);
        }

        private void Fire()
        {
            if (!Field.World.Area.Contains(Body.Center))
            {
                fireTimer = 1.5f;
                return;
            }

            DanmakuField danmaku = Field.Danmaku;
            Vector2 muzzle = Body.Center;
            float aim = danmaku.AngleTo(muzzle);
            switch (formation)
            {
                case ShortcutFormation.SideSweep:
                    DanmakuTint sweepTint = slot % 2 == 0 ? DanmakuTint.Cyan : DanmakuTint.Blue;
                    danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Pellet, sweepTint, muzzle, aim, 84f), danmaku.Scaled(3), 24f);
                    fireTimer = 1.85f;
                    break;
                case ShortcutFormation.VeeDive:
                    danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, muzzle, aim, 88f), danmaku.Scaled(3), 22f);
                    fireTimer = 1.65f;
                    break;
                case ShortcutFormation.TopArc:
                    DanmakuTint arcTint = wing > 0 ? DanmakuTint.Pink : DanmakuTint.Cyan;
                    danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Orb, arcTint, muzzle, aim + 30f, 60f), danmaku.Scaled(6));
                    fireTimer = 2.15f;
                    break;
                default:
                    danmaku.Fire(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Green, muzzle, aim, 78f));
                    danmaku.Fire(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Green, muzzle, aim, 62f));
                    danmaku.Fire(DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.White, muzzle, orbitAngle, 56f));
                    fireTimer = 1.8f;
                    break;
            }

            Field.Play(UiSound.Shoot);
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

        private bool ShouldExit()
        {
            if (age >= MaxLifeSeconds)
            {
                return true;
            }

            if (age < MinExitAge)
            {
                return false;
            }

            Rect area = Field.World.Area;
            Vector2 center = Body.Center;
            return center.x < area.xMin - ExitMargin
                || center.x > area.xMax + ExitMargin
                || center.y < area.yMin - ExitMargin
                || center.y > area.yMax + ExitMargin;
        }

        private static int NormalizeSlot(int order, int total)
        {
            return ((order % total) + total) % total;
        }

        private static float SpeedScaleFor(Rect area)
        {
            return Mathf.Lerp(1f, 1.45f, Mathf.Clamp01((area.width - 480f) / 480f));
        }

        private static int WingFor(ShortcutFormation formation, int slot, float signed)
        {
            if (formation == ShortcutFormation.TopArc)
            {
                return slot % 2 == 0 ? 1 : -1;
            }

            if (Mathf.Abs(signed) > 0.01f)
            {
                return signed < 0f ? -1 : 1;
            }

            return slot % 2 == 0 ? 1 : -1;
        }

        private static Vector2 OrbitAnchorFor(Rect area, int side)
        {
            return new Vector2(area.center.x + side * area.width * 0.08f, area.yMin + area.height * 0.3f);
        }

        private static Vector2 OrbitRadiusFor(Rect area, float scale)
        {
            return new Vector2(Mathf.Min(area.width * 0.22f, 115f * scale), Mathf.Min(area.height * 0.16f, 48f * scale));
        }

        private static float InitialFireDelay(ShortcutFormation formation, int slot, float t, float signed)
        {
            switch (formation)
            {
                case ShortcutFormation.SideSweep:
                    return 0.65f + (slot % 4) * 0.22f;
                case ShortcutFormation.VeeDive:
                    return 0.85f + Mathf.Abs(signed) * 0.35f;
                case ShortcutFormation.TopArc:
                    return 1.1f + (slot % 3) * 0.24f;
                default:
                    return 0.65f + t * 1.4f;
            }
        }

        private static Vector2 SpawnFeet(Rect area, ShortcutFormation formation, int order, int count, int side)
        {
            int total = Mathf.Max(1, count);
            int slot = NormalizeSlot(order, total);
            int dir = side >= 0 ? 1 : -1;
            float t = total > 1 ? (float)slot / (total - 1) : 0.5f;
            float signed = t * 2f - 1f;
            switch (formation)
            {
                case ShortcutFormation.SideSweep:
                    float sweepX = dir > 0 ? area.xMin + 10f : area.xMax - 10f;
                    float sweepY = area.yMin + area.height * (0.2f + (slot % 2) * 0.14f) + Mathf.Sin(t * Mathf.PI) * area.height * 0.08f;
                    return new Vector2(sweepX, Mathf.Clamp(sweepY, area.yMin + 24f, area.yMax - 40f));
                case ShortcutFormation.VeeDive:
                    float span = Mathf.Min(area.width * 0.38f, total * 14f);
                    float veeX = area.center.x + signed * span;
                    float veeY = area.yMin + 20f + (1f - Mathf.Abs(signed)) * 18f;
                    return new Vector2(Mathf.Clamp(veeX, area.xMin + 16f, area.xMax - 16f), veeY);
                case ShortcutFormation.TopArc:
                    int arcWing = slot % 2 == 0 ? 1 : -1;
                    float arcX = arcWing > 0 ? area.xMin + 12f : area.xMax - 12f;
                    float arcY = Mathf.Min(area.yMin + 22f + (slot / 2) * 8f, area.yMin + area.height * 0.35f);
                    return new Vector2(arcX, arcY);
                default:
                    float scale = SpeedScaleFor(area);
                    Vector2 anchor = OrbitAnchorFor(area, dir);
                    Vector2 radius = OrbitRadiusFor(area, scale);
                    float rad = (360f * slot / total) * Mathf.Deg2Rad;
                    float ox = Mathf.Clamp(anchor.x + Mathf.Cos(rad) * radius.x, area.xMin + 18f, area.xMax - 18f);
                    float oy = Mathf.Clamp(anchor.y + Mathf.Sin(rad) * radius.y - 22f, area.yMin + 18f, area.yMax - 36f);
                    return new Vector2(ox, oy);
            }
        }
    }
}
