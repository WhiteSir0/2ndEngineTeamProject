using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class PrincipalCore : IEnemy, IStunImmune
    {
        private const int BaseHealth = 60;
        private const float HoverHeight = 6f;
        private const float BobHeight = 2f;
        private const float HurtFlashSeconds = 0.1f;
        private const int FrameInset = 4;
        private const int TitleInset = 3;
        private const int TitleHeight = 14;
        private const int StatusTop = 18;
        private const int StatusHeight = 12;
        private const int BayTop = 31;
        private const int BayPadX = 3;
        private const int MinBayWidth = 66;
        private const int FrameBottom = 3;
        private const int HurtInsetX = 6;
        private const int HurtInsetTop = 6;
        private const int HurtInsetBottom = 2;
        private const string QuarantineTitle = "격리됨";
        private const float FirstDelay = 2f;
        private const float BlobInterval = 2.6f;
        private const int BlobCount = 9;
        private const float BlobSpread = 58f;
        private const float BlobSpeed = 84f;
        private const int BlobDamage = 6;
        private const float NoteInterval = 3.4f;
        private const float NoteSpeed = 55f;
        private const float NoteSleep = 1.5f;
        private const float LaserInterval = 4.6f;
        private const float LaserWarn = 0.45f;
        private const float LaserCharge = 0.55f;
        private const float LaserFire = 1.4f;
        private const float LaserLockLead = 0.3f;
        private const float LaserTurn = 34f;
        private const float LaserWidth = 6f;
        private const int LaserDamage = 8;
        private const float ReflectGap = 0.18f;
        private static readonly Color Captured = new Color(0.78f, 0.92f, 1f, 1f);
        private static readonly Color HurtColor = new Color(1f, 0.55f, 0.55f, 1f);
        private static readonly Color QuarantineScreen = new Color32(0x18, 0x22, 0x32, 0xFF);

        private readonly Playfield field;
        private readonly WindowPlatform platform;
        private readonly int ledge;
        private readonly BossKind kind;
        private readonly RectTransform frame;
        private readonly ActorView view;
        private readonly SteeredLaser laser;
        private readonly Vector2Int spriteSize;
        private readonly int frameWidth;
        private readonly int maxHealth;
        private int health;
        private float timer = FirstDelay;
        private float firingTime;
        private bool lasing;
        private int laserBurst;
        private float hurtFlash;
        private float age;
        private Vector2 feet;

        public PrincipalCore(Playfield field, WindowPlatform platform, int ledge, BossKind kind)
        {
            this.field = field;
            this.platform = platform;
            this.ledge = ledge;
            this.kind = kind;
            maxHealth = field.Threat.Health(BaseHealth);
            health = maxHealth;
            spriteSize = PixelNode.NativeSize(Idle[0]);
            frameWidth = Mathf.Max(MinBayWidth, spriteSize.x + BayPadX * 2) + FrameInset * 2;
            frame = BuildFrame(field.Ui.Theme, Describe(kind));
            view = ActorView.Feet(field.ActorRoot, "PrincipalCore");
            laser = new SteeredLaser(field, "CoreLaserMirror");
            Follow();
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public int Bounty => 4;
        public bool CanBeHit => !IsDefeated && platform.IsSolid;
        public Rect Hurtbox => new Rect(feet.x - spriteSize.x * 0.5f + HurtInsetX, feet.y - spriteSize.y + HurtInsetTop, spriteSize.x - HurtInsetX * 2, spriteSize.y - HurtInsetTop - HurtInsetBottom);
        public BossKind Kind => kind;

        public static string Describe(BossKind kind)
        {
            switch (kind)
            {
                case BossKind.Morph:
                    return "메타몽 코어";
                case BossKind.Singer:
                    return "푸린 코어";
                default:
                    return "곰돌이 코어";
            }
        }

        public void Tick(float deltaTime)
        {
            if (IsDefeated)
            {
                IsFinished = true;
                return;
            }

            age += deltaTime;
            hurtFlash -= deltaTime;
            Follow();
            if (platform.IsSolid)
            {
                Attack(deltaTime);
            }
            else
            {
                StopLaser();
            }

            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            health = Mathf.Max(0, health - hit.Damage);
            field.Numbers.Show(new Vector2(feet.x, Hurtbox.yMin), hit.Damage, BodyEnemy.DamageNumberColor);
            hurtFlash = HurtFlashSeconds;
            if (health > 0)
            {
                return;
            }

            IsDefeated = true;
            StopLaser();
            field.SpawnExpBits(Center, Bounty);
            field.Play(UiSound.EnemyDie);
            field.Shake(4f, 0.4f);
            field.HitStop(0.12f);
            Rect box = Hurtbox;
            for (int i = 0; i < 4; i++)
            {
                field.Effects.Play(field.Sprites.FxPoof, new Vector2(Random.Range(box.xMin, box.xMax), Random.Range(box.yMin, box.yMax)), 16f);
            }
        }

        public void Dispose()
        {
            laser.Destroy();
            view.Destroy();
            Object.Destroy(frame.gameObject);
        }

        private IReadOnlyList<Sprite> Idle
        {
            get
            {
                PlaySprites sprites = field.Sprites;
                switch (kind)
                {
                    case BossKind.Morph:
                        return sprites.MorphBossIdle;
                    case BossKind.Singer:
                        return sprites.SingerBossIdle;
                    default:
                        return sprites.BearBossIdle;
                }
            }
        }

        private Vector2 Center => Hurtbox.center;

        private void Follow()
        {
            float bob = Mathf.Round(Mathf.Sin(age * 3f) * BobHeight);
            feet = platform.LedgePoint(ledge, 0.5f) - new Vector2(0f, HoverHeight + bob);
        }

        private void Attack(float deltaTime)
        {
            if (lasing)
            {
                FireLaser(deltaTime);
                return;
            }

            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            switch (kind)
            {
                case BossKind.Morph:
                    timer = BlobInterval;
                    FireBlobs();
                    break;
                case BossKind.Singer:
                    timer = NoteInterval;
                    FireNotes();
                    break;
                default:
                    timer = LaserInterval;
                    ChargeLaser();
                    break;
            }
        }

        private void FireBlobs()
        {
            Vector2 from = Center;
            DanmakuField danmaku = field.Danmaku;
            float aim = danmaku.AngleTo(from);
            DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, from, aim, BlobSpeed).Hurting(BlobDamage);
            DanmakuShot orbs = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Pink, from, age * 25f, 60f).Hurting(5);
            danmaku.Fan(in stars, danmaku.Scaled(BlobCount), BlobSpread);
            danmaku.Ring(in orbs, danmaku.Scaled(8));
            field.Play(UiSound.Shoot);
        }

        private void FireNotes()
        {
            Vector2 from = Center;
            field.Spawn(new SleepNote(field, from, (field.Player.Body.Center - from).normalized, NoteSpeed, NoteSleep));
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot notes = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Pink, from, age * 20f, 62f).Hurting(5);
            danmaku.Ring(in notes, danmaku.Scaled(12));
            field.Play(UiSound.Notify);
        }

        private void ChargeLaser()
        {
            lasing = true;
            firingTime = 0f;
            laserBurst = 0;
            LaserShot shot = LaserShot.Of(DanmakuTint.Orange, Center, 0f, LaserWidth)
                .Hurting(LaserDamage)
                .Timed(LaserWarn, LaserCharge, LaserFire, LaserShot.DefaultFade);
            laser.Charge(in shot, LaserLockLead);
            field.Play(UiSound.Alarm);
        }

        private void FireLaser(float deltaTime)
        {
            laser.Tick(deltaTime, Center, LaserTurn);
            if (!laser.IsAlive)
            {
                lasing = false;
                return;
            }

            if (!laser.IsFiring)
            {
                return;
            }

            firingTime += deltaTime;
            if ((laserBurst == 0 && firingTime >= 0.25f) || (laserBurst == 1 && firingTime >= 0.85f))
            {
                laserBurst++;
                DanmakuField danmaku = field.Danmaku;
                DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, Center, firingTime * 40f, 78f).Hurting(5);
                danmaku.Ring(in rice, danmaku.Scaled(8));
            }

            if (laser.IsMirrored && Mathf.FloorToInt((firingTime - deltaTime) / ReflectGap) != Mathf.FloorToInt(firingTime / ReflectGap))
            {
                TakeHit(new Hit(field.Player.Stats.Scaled(1.1f), Center, Vector2.zero, 0f, true));
            }
        }

        private void StopLaser()
        {
            laser.Cancel();
            lasing = false;
        }

        private void Refresh()
        {
            view.Show(FrameFor());
            view.Place(feet);
            view.SetColor(hurtFlash > 0f ? HurtColor : Captured);
            view.SetVisible(platform.IsSolid);
            frame.gameObject.SetActive(platform.IsSolid);
            PixelNode.Move(frame, new Vector2Int(Mathf.RoundToInt(feet.x - frameWidth * 0.5f), Mathf.RoundToInt(feet.y) - BayTop - 1 - spriteSize.y));
        }

        private Sprite FrameFor()
        {
            IReadOnlyList<Sprite> idle = Idle;
            return idle[Mathf.FloorToInt(age * 5f) % idle.Count];
        }

        private RectTransform BuildFrame(PixelTheme theme, string name)
        {
            int bayWidth = frameWidth - FrameInset * 2;
            int bayHeight = spriteSize.y + 2;
            int frameHeight = BayTop + bayHeight + FrameBottom;
            RectTransform root = PixelNode.Create("CoreQuarantine", field.ActorRoot);
            PixelNode.Place(root, 0, 0, frameWidth, frameHeight);

            Image window = PixelNode.CreateImage("Window", root, new RectInt(0, 0, frameWidth, frameHeight), theme.Ui.WindowFrame, Color.white);
            window.type = Image.Type.Sliced;

            PixelNode.CreateImage("Title", root, new RectInt(TitleInset, TitleInset, frameWidth - TitleInset * 2, TitleHeight), theme.Ui.TitlebarInactive, Color.white);
            PixelNode.CreateImage("Lock", root, new RectInt(4, 2, 16, 16), theme.Icon(PixelIcons.Lock, PixelIconSize.Small), Color.white);
            PixelLabelStyle titleStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabel.Create(root, new RectInt(21, TitleInset, frameWidth - 24, TitleHeight), titleStyle, QuarantineTitle, false);

            Image status = PixelNode.CreateImage("Status", root, new RectInt(FrameInset, StatusTop, bayWidth, StatusHeight), theme.Ui.PanelThinSunken, Color.white);
            status.type = Image.Type.Sliced;
            PixelLabelStyle nameStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Tiny, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            PixelLabel.Create(root, new RectInt(FrameInset + 1, StatusTop, bayWidth - 2, StatusHeight), nameStyle, name, false);

            Image bayFrame = PixelNode.CreateImage("Bay", root, new RectInt(FrameInset, BayTop, bayWidth, bayHeight), theme.Ui.PanelThinSunken, Color.white);
            bayFrame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Screen", root, new RectInt(FrameInset + 1, BayTop + 1, bayWidth - 2, spriteSize.y), null, QuarantineScreen);

            return root;
        }
    }
}
