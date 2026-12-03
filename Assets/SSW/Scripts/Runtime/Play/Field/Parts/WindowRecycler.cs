using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowRecycler : IPlayActor, IWindowPart
    {
        private const float CooldownSeconds = 0.55f;
        private const int DeleteDamage = 9999;
        private const string CapacityFormat = "삭제 가능 {0}";
        private const string FullText = "휴지통 꽉 참!";
        private const string DeletedText = "휴지통 직행!";
        private static readonly Color DeletedColor = new Color32(0x60, 0xFF, 0xA0, 0xFF);

        private readonly Playfield field;
        private readonly PixelLabel label;
        private int capacity;
        private float cooldown;

        public WindowRecycler(Playfield field, WindowPlatform platform, PixelLabel label, int capacity)
        {
            this.field = field;
            this.label = label;
            this.capacity = capacity;
            Platform = platform;
            ShowCapacity();
        }

        public WindowPlatform Platform { get; }
        public bool IsFinished => false;

        public void Tick(float deltaTime)
        {
            Platform.Sync(deltaTime, field.World.Area);
            cooldown -= deltaTime;
            if (capacity <= 0 || cooldown > 0f || !Platform.IsSolid)
            {
                return;
            }

            Rect area = Platform.WorldRect;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!(target is IHoldable) || target is IStunImmune || !target.CanBeHit || !area.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                Vector2 point = target.Hurtbox.center;
                target.TakeHit(new Hit(DeleteDamage, point, Vector2.zero, 0f, true));
                capacity--;
                cooldown = CooldownSeconds;
                Platform.Window.Shake();
                field.Combo.Add(3);
                field.Shake(2.4f, 0.14f);
                field.HitStop(0.05f);
                field.Numbers.Show(point + new Vector2(0f, -8f), DeletedText, DeletedColor);
                field.Play(UiSound.Drop);
                ShowCapacity();
                return;
            }
        }

        public void Dispose()
        {
        }

        private void ShowCapacity()
        {
            label.SetText(capacity > 0 ? string.Format(CapacityFormat, capacity) : FullText);
        }
    }
}
