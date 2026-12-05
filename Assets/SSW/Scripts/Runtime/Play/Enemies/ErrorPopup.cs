using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class ErrorPopup : IEnemy
    {
        private const int Width = 110;
        private const int Height = 56;
        private const int BaseHealth = 32;
        private const float AppearSeconds = 0.28f;
        private const float FireCooldown = 2.2f;
        private const float TelegraphSeconds = 0.35f;
        private const float DriftSpeed = 34f;
        private const float SwayWidth = 36f;
        private const float ArrowLaunchSpeed = 76f;
        private const float ArrowBrake = -48f;
        private const float ArrowMinSpeed = 18f;
        private const float ArrowRetargetDelay = 0.85f;
        private const float ArrowRetargetSpeed = 102f;
        private const float ArrowFanSpread = 140f;
        private const int ArrowCount = 6;
        private const float CrossPelletSpeed = 62f;
        private const int CrossPelletCount = 4;
        private const int ArrowDamage = 7;
        private const float BlastRadius = 74f;
        private const string TitleText = "오류";
        private const string BodyText = "응답 없음\n[X] 쏘면 즉사!";
        private const string KillText = "강제 종료!";
        private static readonly Color KillColor = new Color32(0x60, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly Image eye;
        private readonly float phase;
        private readonly float spread;
        private readonly float lift;
        private Vector2 anchor;
        private Vector2 topLeft;
        private int health;
        private float age;
        private float fireTimer;
        private float shake;
        private PopupState state = PopupState.Appearing;
        private FrameClock eyeClock;

        public ErrorPopup(Playfield field, Vector2 anchorTopLeft, float phase, float spread, float lift)
        {
            this.field = field;
            this.phase = phase;
            this.spread = spread;
            this.lift = lift;
            health = field.Threat.Health(BaseHealth);
            anchor = anchorTopLeft;
            topLeft = anchorTopLeft;
            fireTimer = FireCooldown * 0.6f + phase * 0.4f;
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("ErrorPopup", field.ActorRoot);
            PixelNode.Place(root, Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y), Width, Height);
            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), field.Sprites.TitlebarError, Color.white);
            PixelLabel.Create(root, new RectInt(6, 3, 60, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), TitleText, false);
            PixelSpriteButton closeBtn = PixelSpriteButton.Create("Close", root, theme.Ui.TitleClose, theme.Ui.TitleClosePressed);
            PixelNode.Place((RectTransform)closeBtn.transform, Width - 19, 3, 16, 14);
            closeBtn.Clicked += CloseClicked;
            eye = PixelNode.CreateImage("Eye", root, new RectInt(8, 22, 24, 24), field.Sprites.PopupEye[0], Color.white);
            PixelLabel.Create(root, new RectInt(36, 22, Width - 40, 28), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text), BodyText, false);
            root.localScale = new Vector3(1f, 0f, 1f);
            field.Play(UiSound.Error);
        }

        private enum PopupState
        {
            Appearing,
            Hovering,
            Telegraph
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, Width, Height);
        public Rect CloseRect => new Rect(topLeft.x + Width - 22f, topLeft.y, 24f, 20f);
        public bool CanBeHit => !IsDefeated && state != PopupState.Appearing;
        public int Bounty => 2;

        public static float HoverTop(float playerFeetY)
        {
            return Mathf.Max(22f, playerFeetY - 110f);
        }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            eyeClock.Advance(deltaTime);
            shake = Mathf.Max(0f, shake - deltaTime);
            switch (state)
            {
                case PopupState.Appearing:
                    root.localScale = new Vector3(1f, Mathf.Clamp01(Mathf.Floor(age / AppearSeconds * 6f) / 6f), 1f);
                    if (age >= AppearSeconds)
                    {
                        root.localScale = Vector3.one;
                        state = PopupState.Hovering;
                    }

                    break;
                case PopupState.Hovering:
                    Hover(deltaTime);
                    fireTimer -= deltaTime;
                    if (fireTimer <= 0f)
                    {
                        state = PopupState.Telegraph;
                        fireTimer = TelegraphSeconds;
                        eyeClock.Reset();
                    }

                    break;
                case PopupState.Telegraph:
                    fireTimer -= deltaTime;
                    if (fireTimer <= 0f)
                    {
                        Fire();
                    }

                    break;
            }

            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            Vector2 dir = hit.Knockback.sqrMagnitude > 0.01f ? hit.Knockback.normalized : Vector2.zero;
            bool hitClose = CloseRect.Contains(hit.Origin)
                || CloseRect.Contains(hit.Origin + dir * 6f)
                || CloseRect.Contains(hit.Origin + dir * 12f);
            int damage = hitClose || hit.IsCounter ? health : hit.Damage;
            health -= damage;
            field.Numbers.Show(Hurtbox.center, damage, BodyEnemy.DamageNumberColor);
            shake = 0.16f;
            if (health <= 0)
            {
                Explode(hitClose || hit.IsCounter);
            }
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }

        private void CloseClicked()
        {
            if (CanBeHit)
            {
                Explode(true);
            }
        }

        private void Hover(float deltaTime)
        {
            Rect area = field.World.Area;
            Vector2 player = field.Player.Body.Center;
            float targetX = Mathf.Clamp(player.x - Width * 0.5f + spread * 0.5f, area.xMin + 8f, area.xMax - Width - 8f);
            float targetY = Mathf.Clamp(player.y - 70f - lift * 0.4f, area.yMin + 24f, area.yMax - Height - 24f);
            anchor.x = Mathf.MoveTowards(anchor.x, targetX, DriftSpeed * deltaTime);
            anchor.y = Mathf.MoveTowards(anchor.y, targetY, DriftSpeed * deltaTime);
            topLeft = new Vector2(
                Mathf.Clamp(anchor.x + Mathf.Sin(age * 0.9f + phase) * SwayWidth, area.xMin + 4f, area.xMax - Width - 4f),
                Mathf.Clamp(anchor.y + Mathf.Sin(age * 1.5f + phase) * 8f, area.yMin + 20f, area.yMax - Height - 10f));
        }

        private void Fire()
        {
            Vector2 muzzle = Hurtbox.center;
            DanmakuField danmaku = field.Danmaku;
            float aim = danmaku.AngleTo(muzzle);
            danmaku.Fan(
                DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, muzzle, aim, ArrowLaunchSpeed)
                    .Accelerating(ArrowBrake, ArrowMinSpeed)
                    .Retargeting(ArrowRetargetDelay, ArrowRetargetSpeed)
                    .Hurting(ArrowDamage),
                danmaku.Scaled(ArrowCount),
                ArrowFanSpread);
            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, muzzle, aim + 45f, CrossPelletSpeed), danmaku.Scaled(CrossPelletCount));

            field.Play(UiSound.Shoot);
            fireTimer = FireCooldown;
            state = PopupState.Hovering;
        }

        private void Explode(bool shockBlast)
        {
            IsDefeated = true;
            IsFinished = true;
            Vector2 center = Hurtbox.center;
            field.Effects.Play(field.Sprites.FxPoof, center, 14f);
            field.Effects.Play(field.Sprites.FxPoof, center + new Vector2(-26f, 6f), 16f);
            field.Effects.Play(field.Sprites.FxPoof, center + new Vector2(26f, -4f), 16f);
            field.Sparks.Burst(center, Vector2.right, 12, 195f, Color.white, KillColor, 180f, 0.28f, 3);
            field.Play(shockBlast ? UiSound.WindowClose : UiSound.EnemyDie);
            field.SpawnExpBits(center, Bounty);
            if (!shockBlast)
            {
                return;
            }

            field.HitStop(0.05f);
            field.Shake(2.4f, 0.14f);
            field.Combo.Add(3);
            field.Danmaku.Cancel(center, BlastRadius);
            field.Numbers.Show(center + new Vector2(0f, -8f), KillText, KillColor);
            int blastDamage = field.Player.Stats.Scaled(1.5f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable other = targets[i];
                if (other == this || !other.CanBeHit || (other.Hurtbox.center - center).magnitude > BlastRadius)
                {
                    continue;
                }

                other.TakeHit(new Hit(blastDamage, center, (other.Hurtbox.center - center).normalized * 130f, 16f, true));
            }
        }

        private void Refresh()
        {
            float jitter = shake > 0f ? (Mathf.FloorToInt(shake * 40f) % 2 == 0 ? 2f : -2f) : 0f;
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(topLeft.x + jitter), Mathf.RoundToInt(topLeft.y)));
            bool alarmed = state == PopupState.Telegraph;
            eye.sprite = alarmed ? eyeClock.Loop(field.Sprites.PopupEye, 16f) : eyeClock.Loop(field.Sprites.PopupEye, 3f);
            eye.color = alarmed && Mathf.FloorToInt(fireTimer * 12f) % 2 == 0 ? new Color(1f, 0.6f, 0.6f, 1f) : Color.white;
        }
    }
}
