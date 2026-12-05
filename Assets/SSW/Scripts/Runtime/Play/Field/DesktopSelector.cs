using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public sealed class DesktopSelector : IDisposable
    {
        private const float DragThreshold = 14f;
        private const float CooldownSeconds = 4.2f;
        private const float DamageScale = 2f;
        private const float FlashSeconds = 0.2f;
        private const float StunSeconds = 0.9f;
        private const int MaxReflected = 6;
        private const string CountFormat = "DEL ({0})  {1}/{2}";
        private const string EmptyFormat = "DEL 0/{0}";
        private const string DeleteText = "DEL!";
        private static readonly Color FillColor = new Color32(0x10, 0x48, 0xB8, 0x50);
        private static readonly Color BorderColor = new Color32(0x88, 0xD8, 0xFF, 0xEE);
        private static readonly Color FlashColor = new Color32(0x80, 0xF0, 0xFF, 0xB0);
        private static readonly Color DeleteCallout = new Color32(0x70, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform boxRoot;
        private readonly Image fill;
        private readonly RectTransform topEdge;
        private readonly RectTransform bottomEdge;
        private readonly RectTransform leftEdge;
        private readonly RectTransform rightEdge;
        private readonly PixelLabel badge;
        private readonly RectTransform flashRoot;
        private readonly Image flashImage;
        private Vector2 startPoint;
        private Vector2 endPoint;
        private bool selecting;
        private float cooldown;
        private float flashTime;
        private int spent;

        public DesktopSelector(Playfield field)
        {
            this.field = field;
            PixelTheme theme = field.Ui.Theme;
            boxRoot = PixelNode.Create("DesktopSelectBox", field.ActorRoot);
            fill = PixelNode.AddImage(boxRoot, null, FillColor);
            fill.raycastTarget = false;
            topEdge = CreateEdge("Top", boxRoot, theme.Ui.ScrollTrack);
            bottomEdge = CreateEdge("Bottom", boxRoot, theme.Ui.ScrollTrack);
            leftEdge = CreateEdge("Left", boxRoot, theme.Ui.ScrollTrack);
            rightEdge = CreateEdge("Right", boxRoot, theme.Ui.ScrollTrack);
            badge = PixelLabel.Create(boxRoot, new RectInt(2, 2, 72, 12), PixelLabelStyle.Of(theme, PixelFontStyle.Small, Color.white, PixelTextAlign.Left, PixelTextVertical.Top), string.Empty, false);
            boxRoot.gameObject.SetActive(false);

            flashRoot = PixelNode.Create("DeleteFlash", field.ActorRoot);
            flashImage = PixelNode.AddImage(flashRoot, null, FlashColor);
            flashImage.raycastTarget = false;
            flashRoot.gameObject.SetActive(false);
        }

        public bool IsSelecting => selecting && (endPoint - startPoint).magnitude >= DragThreshold;
        public float CooldownRemaining => Mathf.Max(0f, cooldown);
        public float ReadyRatio => 1f - Mathf.Clamp01(cooldown / CooldownSeconds);
        public int MaxUses => field.Player.Stats.DeleteCharges;
        public int UsesLeft => Mathf.Max(0, MaxUses - spent);
        public bool IsUnlocked => MaxUses > 0;
        private bool IsBlocked => !field.Cheats.NoCooldowns && (cooldown > 0f || UsesLeft == 0);

        public void Tick(PlayerInput input, float deltaTime, bool controlsEnabled, Action onQuickTap)
        {
            cooldown = Mathf.Max(0f, cooldown - deltaTime);
            TickFlash(deltaTime);

            if (!controlsEnabled || field.Player.Health.IsDead || field.Player.IsAsleep)
            {
                Cancel();
                return;
            }

            Vector2 pointer = field.PointerToField(input.PointerScreen);
            if (input.RightPressed)
            {
                selecting = true;
                startPoint = pointer;
                endPoint = pointer;
            }

            if (!selecting)
            {
                return;
            }

            endPoint = pointer;
            bool dragged = (endPoint - startPoint).magnitude >= DragThreshold;
            if (input.RightHeld && dragged && IsUnlocked)
            {
                DrawBox(CurrentRect());
            }
            else
            {
                boxRoot.gameObject.SetActive(false);
            }

            if (!input.RightReleased)
            {
                return;
            }

            selecting = false;
            boxRoot.gameObject.SetActive(false);
            if (!dragged)
            {
                onQuickTap?.Invoke();
                return;
            }

            if (!IsUnlocked)
            {
                return;
            }

            if (IsBlocked)
            {
                field.Play(UiSound.Deny);
                return;
            }

            ExecuteDelete(CurrentRect());
        }

        public void Cancel()
        {
            selecting = false;
            boxRoot.gameObject.SetActive(false);
        }

        public void Recharge()
        {
            cooldown = 0f;
            spent = 0;
        }

        public void Dispose()
        {
            Object.Destroy(boxRoot.gameObject);
            Object.Destroy(flashRoot.gameObject);
        }

        private Rect CurrentRect()
        {
            float minX = Mathf.Min(startPoint.x, endPoint.x);
            float minY = Mathf.Min(startPoint.y, endPoint.y);
            float maxX = Mathf.Max(startPoint.x, endPoint.x);
            float maxY = Mathf.Max(startPoint.y, endPoint.y);
            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }

        private void DrawBox(Rect rect)
        {
            int w = Mathf.Max(4, Mathf.RoundToInt(rect.width));
            int h = Mathf.Max(4, Mathf.RoundToInt(rect.height));
            PixelNode.Place(boxRoot, Mathf.RoundToInt(rect.xMin), Mathf.RoundToInt(rect.yMin), w, h);
            PixelNode.Place(topEdge, 0, 0, w, 1);
            PixelNode.Place(bottomEdge, 0, h - 1, w, 1);
            PixelNode.Place(leftEdge, 0, 0, 1, h);
            PixelNode.Place(rightEdge, w - 1, 0, 1, h);
            badge.SetText(BadgeText(rect));
            fill.color = IsBlocked ? new Color32(0x80, 0x20, 0x20, 0x38) : FillColor;
            boxRoot.gameObject.SetActive(true);
            boxRoot.SetAsLastSibling();
        }

        private string BadgeText(Rect rect)
        {
            if (field.Cheats.NoCooldowns)
            {
                return string.Format(CountFormat, CountInside(rect), UsesLeft, MaxUses);
            }

            if (UsesLeft == 0)
            {
                return string.Format(EmptyFormat, MaxUses);
            }

            return cooldown > 0f ? string.Format("{0:0.0}s", cooldown) : string.Format(CountFormat, CountInside(rect), UsesLeft, MaxUses);
        }

        private int CountInside(Rect rect)
        {
            int count = 0;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i].CanBeHit && rect.Overlaps(targets[i].Hurtbox))
                {
                    count++;
                }
            }

            IReadOnlyList<IPlayActor> actors = field.Actors;
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i] is IParryable bullet && bullet.CanParry && rect.Overlaps(bullet.Bounds))
                {
                    count++;
                }
            }

            return count;
        }

        private void ExecuteDelete(Rect rect)
        {
            PlayerStats stats = field.Player.Stats;
            int damage = stats.Scaled(DamageScale);
            int hitCount = 0;
            int reflected = 0;

            IReadOnlyList<IPlayActor> actors = field.Actors;
            for (int i = 0; i < actors.Count; i++)
            {
                if (!(actors[i] is IParryable bullet) || !bullet.CanParry || !rect.Overlaps(bullet.Bounds))
                {
                    continue;
                }

                Vector2 point = bullet.Center;
                Vector2 velocity = bullet.Velocity;
                bullet.Consume();
                hitCount++;
                if (reflected < MaxReflected)
                {
                    field.ReflectShot(point, velocity, 1.4f, 8f, DeleteCallout, false);
                    reflected++;
                }
            }

            hitCount += field.Danmaku.Cancel(rect);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!target.CanBeHit || !rect.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                Vector2 pull = (rect.center - target.Hurtbox.center).normalized * 90f;
                int applied = target is ErrorPopup || target is FakeWindow ? 999 : damage;
                target.TakeHit(new Hit(applied, rect.center, pull, 22f, true));
                field.Effects.Play(field.Sprites.FxHit, target.Hurtbox.center, 24f);
                if (target is IPlayActor actor && actor is IHoldable && !(actor is IStunImmune))
                {
                    field.StunActor(actor, StunSeconds);
                }

                hitCount++;
            }

            if (hitCount == 0)
            {
                field.Play(UiSound.Click);
                return;
            }

            cooldown = field.Cheats.NoCooldowns ? 0f : CooldownSeconds;
            spent = field.Cheats.NoCooldowns ? spent : spent + 1;
            flashTime = FlashSeconds;
            PixelNode.Place(flashRoot, Mathf.RoundToInt(rect.xMin), Mathf.RoundToInt(rect.yMin), Mathf.Max(4, Mathf.RoundToInt(rect.width)), Mathf.Max(4, Mathf.RoundToInt(rect.height)));
            flashRoot.gameObject.SetActive(true);
            flashRoot.SetAsLastSibling();
            field.Combo.Add(Mathf.Min(6, hitCount + 1));
            field.HitStop(0.06f);
            field.Shake(3.4f, 0.18f);
            field.Sparks.Burst(rect.center, Vector2.right, 14, 220f, Color.white, DeleteCallout, 180f, 0.28f, 3);
            field.Play(UiSound.Shockwave);
            field.Numbers.Show(rect.center, DeleteText, DeleteCallout);
        }

        private void TickFlash(float deltaTime)
        {
            if (flashTime <= 0f)
            {
                return;
            }

            flashTime -= deltaTime;
            if (flashTime <= 0f)
            {
                flashRoot.gameObject.SetActive(false);
                return;
            }

            float ratio = flashTime / FlashSeconds;
            flashImage.color = new Color(FlashColor.r, FlashColor.g, FlashColor.b, FlashColor.a * ratio);
        }

        private static RectTransform CreateEdge(string name, Transform parent, Sprite pattern)
        {
            RectTransform edge = PixelNode.Create(name, parent);
            Image image = PixelNode.AddTiledImage(edge, pattern, BorderColor);
            image.raycastTarget = false;
            return edge;
        }
    }
}
