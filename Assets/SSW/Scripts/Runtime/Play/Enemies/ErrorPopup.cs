using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class ErrorPopup : IEnemy, ISurfaceSource
    {
        private const int Width = 112;
        private const int Height = 58;
        private const int ButtonWidth = 40;
        private const int ButtonHeight = 16;
        private const int ButtonOverhang = 6;
        private const float AppearSeconds = 0.4f;
        private const float FireCooldown = 2f;
        private const float TelegraphSeconds = 0.4f;
        private const float FirePause = 1f;
        private const float DriftSpeed = 22f;
        private const float SwayWidth = 34f;
        private const float BulletSpeed = 150f;
        private const float PressedSeconds = 0.25f;
        private const float HoverAbovePlayer = 114f;
        private const float MinTop = 22f;
        private const float ClimbSpeed = 40f;

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly Image eye;
        private readonly Image button;
        private readonly Sprite buttonNormal;
        private readonly Sprite buttonPressed;
        private readonly float phase;
        private readonly float spread;
        private readonly float lift;
        private float playerGround;
        private Vector2 anchor;
        private Vector2 topLeft;
        private float age;
        private float fireTimer;
        private float pressedTimer = -1f;
        private float shake;
        private PopupState state = PopupState.Appearing;
        private FrameClock eyeClock;

        public ErrorPopup(Playfield field, Vector2 anchorTopLeft, float phase, float spread, float lift)
        {
            this.field = field;
            this.phase = phase;
            this.spread = spread;
            this.lift = lift;
            playerGround = field.Player.Body.Feet.y;
            anchor = anchorTopLeft;
            topLeft = anchorTopLeft;
            fireTimer = FireCooldown * 0.6f + phase;
            PixelTheme theme = field.Ui.Theme;
            buttonNormal = theme.Ui.ButtonNormal;
            buttonPressed = theme.Ui.ButtonPressed;
            root = PixelNode.Create("ErrorPopup", field.ActorRoot);
            PixelNode.Place(root, Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y), Width, Height + ButtonOverhang + ButtonHeight);
            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), field.Sprites.TitlebarError, Color.white);
            PixelLabel.Create(root, new RectInt(6, 3, 60, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), "오류", false);
            PixelNode.CreateImage("Close", root, new RectInt(Width - 19, 3, 16, 14), theme.Ui.TitleClose, Color.white);
            eye = PixelNode.CreateImage("Eye", root, new RectInt(8, 22, 24, 24), field.Sprites.PopupEye[0], Color.white);
            PixelLabel.Create(root, new RectInt(38, 24, Width - 42, 28), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text), "오류가\n발생했습니다.", false);
            button = PixelNode.CreateImage("Run", root, new RectInt((Width - ButtonWidth) / 2, Height - ButtonHeight + ButtonOverhang, ButtonWidth, ButtonHeight), buttonNormal, Color.white);
            button.type = Image.Type.Sliced;
            PixelLabel.Create(button.rectTransform, new RectInt(0, 0, ButtonWidth, ButtonHeight), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), "실행", false);
            root.localScale = new Vector3(1f, 0f, 1f);
            field.AddSurfaceSource(this);
            field.Play(UiSound.Error);
        }

        private enum PopupState
        {
            Appearing,
            Hovering,
            Telegraph,
            Pressed
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, Width, Height);
        public bool CanBeHit => !IsDefeated && state != PopupState.Appearing;
        public int Bounty => 2;
        private Rect ButtonRect => new Rect(topLeft.x + (Width - ButtonWidth) / 2f, topLeft.y + Height - ButtonHeight + ButtonOverhang, ButtonWidth, ButtonHeight);

        public static float HoverTop(float playerFeetY)
        {
            return Mathf.Max(MinTop, playerFeetY - HoverAbovePlayer);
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
                case PopupState.Pressed:
                    pressedTimer -= deltaTime;
                    if (pressedTimer <= 0f)
                    {
                        Explode();
                    }

                    break;
            }

            CheckButtonPress();
            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit || state == PopupState.Pressed)
            {
                return;
            }

            if (hit.Origin.y > topLeft.y + Height)
            {
                Press();
                return;
            }

            shake = 0.2f;
            field.Play(UiSound.Deny);
        }

        public void CollectSurfaces(List<Surface> into)
        {
            if (IsDefeated || state == PopupState.Appearing)
            {
                return;
            }

            into.Add(new Surface(topLeft.x + 2f, topLeft.x + Width - 2f, topLeft.y, this));
        }

        public void Dispose()
        {
            field.RemoveSurfaceSource(this);
            Object.Destroy(root.gameObject);
        }

        private void Hover(float deltaTime)
        {
            PlatformBody player = field.Player.Body;
            if (player.Grounded)
            {
                playerGround = player.Feet.y;
            }

            float targetX = Mathf.Clamp(player.Center.x - Width * 0.5f + spread, 4f, field.World.Area.width - Width - 4f);
            anchor.x = Mathf.MoveTowards(anchor.x, targetX, DriftSpeed * deltaTime);
            anchor.y = Mathf.MoveTowards(anchor.y, HoverTop(playerGround) - lift, ClimbSpeed * deltaTime);
            Vector2 next = new Vector2(anchor.x + Mathf.Sin(age * 0.7f + phase) * SwayWidth, anchor.y + Mathf.Sin(age * 1.4f + phase) * 5f);
            next.x = Mathf.Clamp(next.x, 2f, field.World.Area.width - Width - 2f);
            Vector2 delta = next - topLeft;
            topLeft = next;
            field.Carry(this, delta);
        }

        private void Fire()
        {
            Vector2 muzzle = new Vector2(topLeft.x + Width * 0.5f, topLeft.y + Height + ButtonOverhang + 2f);
            field.Spawn(new Bullet(field, muzzle, new Vector2(0f, BulletSpeed)));
            field.Play(UiSound.Shoot);
            fireTimer = FireCooldown + FirePause;
            state = PopupState.Hovering;
        }

        private void CheckButtonPress()
        {
            if (state == PopupState.Appearing || state == PopupState.Pressed)
            {
                return;
            }

            PlatformBody player = field.Player.Body;
            if (player.Velocity.y < 0f && player.Bounds.Overlaps(ButtonRect))
            {
                Press();
            }
        }

        private void Press()
        {
            state = PopupState.Pressed;
            pressedTimer = PressedSeconds;
            IsDefeated = true;
            button.sprite = buttonPressed;
            field.Play(UiSound.Click);
            field.HitStop(0.06f);
        }

        private void Explode()
        {
            Rect area = Hurtbox;
            field.Effects.Play(field.Sprites.FxPoof, area.center, 14f);
            field.Effects.Play(field.Sprites.FxPoof, area.center + new Vector2(-28f, 6f), 16f);
            field.Effects.Play(field.Sprites.FxPoof, area.center + new Vector2(28f, -4f), 16f);
            field.Play(UiSound.EnemyDie);
            IsFinished = true;
        }

        private void Refresh()
        {
            float jitter = shake > 0f ? (Mathf.FloorToInt(shake * 40f) % 2 == 0 ? 2f : -2f) : 0f;
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(topLeft.x + jitter), Mathf.RoundToInt(topLeft.y)));
            bool alarmed = state == PopupState.Telegraph;
            eye.sprite = alarmed ? eyeClock.Loop(field.Sprites.PopupEye, 16f) : eyeClock.Loop(field.Sprites.PopupEye, 3f);
            eye.color = alarmed && Mathf.FloorToInt(fireTimer * 12f) % 2 == 0 ? new Color(1f, 0.6f, 0.6f, 1f) : Color.white;
            if (state != PopupState.Pressed)
            {
                button.sprite = buttonNormal;
            }
        }
    }
}
