using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class FakeWindow : IEnemy, IStunImmune
    {
        private const int Width = 96;
        private const int Height = 52;
        private const int CloseSize = 14;
        private const int BaseHealth = 35;
        private const float LifeSeconds = 7f;
        private const int BurstCount = 16;
        private const float BurstSpeed = 74f;
        private const int BurstDamage = 6;
        private const string TitleText = "복사본 - 오류";
        private const string BodyText = "가짜 창!\nX 쏘거나 치워";
        private static readonly Color GlitchTint = new Color32(0xE8, 0xB8, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly Image frame;
        private readonly PixelProgressBar fuseBar;
        private readonly Vector2 topLeft;
        private int health;
        private float age;
        private float shake;

        public FakeWindow(Playfield field, Vector2 topLeft)
        {
            this.field = field;
            this.topLeft = topLeft;
            health = field.Threat.Health(BaseHealth);
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("FakeWindow", field.ActorRoot);
            PixelNode.Place(root, Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y), Width, Height);
            frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, GlitchTint);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), field.Sprites.TitlebarError, GlitchTint);
            PixelLabel.Create(root, new RectInt(6, 3, Width - 26, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), TitleText, false);
            PixelSpriteButton closeBtn = PixelSpriteButton.Create("CloseBtn", root, theme.Ui.TitleClose, theme.Ui.TitleClosePressed);
            PixelNode.Place((RectTransform)closeBtn.transform, Width - 18, 3, 15, CloseSize);
            closeBtn.Clicked += InstantPop;
            PixelLabel.Create(root, new RectInt(6, 20, Width - 12, 20), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text), BodyText, false);
            fuseBar = field.Ui.Build(root).ProgressBar(new RectInt(6, Height - 11, Width - 12, 7));
            fuseBar.SetValue(1f);
            field.Play(UiSound.Error);
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, Width, Height);
        public Rect CloseButtonRect => new Rect(topLeft.x + Width - 18f, topLeft.y + 3f, 16f, CloseSize);
        public bool CanBeHit => !IsDefeated;
        public int Bounty => 2;

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            shake = Mathf.Max(0f, shake - deltaTime);
            fuseBar.SetValue(1f - Mathf.Clamp01(age / LifeSeconds));
            if (age >= LifeSeconds)
            {
                Explode();
                return;
            }

            float jitter = shake > 0f || age > LifeSeconds - 1.5f ? (Mathf.FloorToInt(age * 36f) % 2 == 0 ? 1.5f : -1.5f) : 0f;
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(topLeft.x + jitter), Mathf.RoundToInt(topLeft.y)));
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            bool hitClose = CloseButtonRect.Contains(hit.Origin) || hit.IsCounter;
            int applied = hitClose ? health : hit.Damage;
            health -= applied;
            field.Numbers.Show(Hurtbox.center, applied, BodyEnemy.DamageNumberColor);
            shake = 0.16f;
            if (health > 0)
            {
                return;
            }

            Shatter(hit.IsCounter || hitClose);
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }

        private void InstantPop()
        {
            if (CanBeHit)
            {
                Shatter(true);
            }
        }

        private void Shatter(bool bonusOverload)
        {
            IsDefeated = true;
            IsFinished = true;
            Vector2 center = Hurtbox.center;
            field.Effects.Play(field.Sprites.FxPoof, center, 16f);
            field.Play(UiSound.WindowClose);
            field.Shake(2.2f, 0.14f);
            field.SpawnExpBits(center, Bounty);
            if (bonusOverload)
            {
                field.AddBossOverload(26f);
                field.Numbers.Show(center + new Vector2(0f, -8f), "강제 종료!", new Color32(0x60, 0xF0, 0xFF, 0xFF));
            }
        }

        private void Explode()
        {
            IsDefeated = true;
            IsFinished = true;
            Vector2 center = Hurtbox.center;
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, center, 0f, BurstSpeed).Hurting(BurstDamage);
            DanmakuShot bubbles = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Pink, center, 18f, 52f).Hurting(5);
            danmaku.Ring(in stars, danmaku.Scaled(BurstCount));
            danmaku.Ring(in bubbles, danmaku.Scaled(10));
            field.Effects.Play(field.Sprites.FxPoof, center, 14f);
            field.Play(UiSound.Shockwave);
        }
    }
}
