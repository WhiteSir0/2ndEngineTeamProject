using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FxRings
    {
        private const int Capacity = 96;

        private readonly Ring[] rings = new Ring[Capacity];
        private int next;

        public FxRings(FxLayer fx)
        {
            for (int i = 0; i < Capacity; i++)
            {
                FxView view = fx.Create(PixelFxShape.Ring, "FxRing");
                view.SetVisible(false);
                rings[i] = new Ring(view);
            }
        }

        public void Burst(Vector2 center, Color color, float fromDiameter, float toDiameter, float seconds)
        {
            rings[next].Launch(center, color, fromDiameter, toDiameter, seconds);
            next = (next + 1) % Capacity;
        }

        public void Tick(float deltaTime)
        {
            foreach (Ring ring in rings)
            {
                ring.Tick(deltaTime);
            }
        }

        public void Clear()
        {
            foreach (Ring ring in rings)
            {
                ring.Stop();
            }
        }

        private sealed class Ring
        {
            private readonly FxView view;
            private Color tone;
            private float fromDiameter;
            private float toDiameter;
            private float duration;
            private float elapsed;
            private bool active;

            public Ring(FxView view)
            {
                this.view = view;
            }

            public void Launch(Vector2 center, Color color, float startDiameter, float endDiameter, float seconds)
            {
                tone = color;
                fromDiameter = startDiameter;
                toDiameter = endDiameter;
                duration = seconds;
                elapsed = 0f;
                active = true;
                view.Place(center);
                Show(0f);
                view.SetVisible(true);
            }

            public void Tick(float deltaTime)
            {
                if (!active)
                {
                    return;
                }

                elapsed += deltaTime;
                if (elapsed >= duration)
                {
                    Stop();
                    return;
                }

                Show(elapsed / duration);
            }

            public void Stop()
            {
                if (!active)
                {
                    return;
                }

                active = false;
                view.SetVisible(false);
            }

            private void Show(float progress)
            {
                float inv = 1f - progress;
                float eased = 1f - inv * inv * inv;
                view.SetSize(Mathf.Lerp(fromDiameter, toDiameter, eased));
                view.SetColor(new Color(tone.r, tone.g, tone.b, tone.a * inv));
            }
        }
    }
}
