using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowRecycler : IPlayActor, IHoldable, IWindowPart
    {
        private const float CooldownSeconds = 1.2f;
        private const int DeleteDamage = 9999;
        private const string CapacityFormat = "남은 용량 {0}";
        private const string FullText = "휴지통이 가득 찼습니다.";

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
        public object Carrier => Platform;

        public void Tick(float deltaTime)
        {
            cooldown -= deltaTime;
            if (capacity <= 0 || cooldown > 0f)
            {
                return;
            }

            RectInt client = Platform.ClientRect;
            Rect area = new Rect(client.x, client.y, client.width, client.height);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!(target is IHoldable) || target is IStunImmune || !target.CanBeHit || !area.Overlaps(target.Hurtbox))
                {
                    continue;
                }

                target.TakeHit(new Hit(DeleteDamage, target.Hurtbox.center, Vector2.zero));
                capacity--;
                cooldown = CooldownSeconds;
                field.Play(UiSound.Drop);
                ShowCapacity();
                return;
            }
        }

        public void Hold()
        {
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
