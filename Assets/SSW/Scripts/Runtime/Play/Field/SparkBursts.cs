using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SparkBursts
    {
        private const int Capacity = 192;
        private const int MaxPerBurst = 24;
        private const float Drag = 5.5f;
        private const float BaseLength = 3f;
        private const float LengthPerSpeed = 0.045f;

        private readonly Spark[] sparks = new Spark[Capacity];
        private int next;

        public SparkBursts(FxLayer fx)
        {
            for (int i = 0; i < Capacity; i++)
            {
                FxView view = fx.Create(PixelFxShape.Bolt, "Spark");
                view.SetVisible(false);
                sparks[i] = new Spark(view);
            }
        }

        public void Burst(Vector2 origin, Vector2 direction, int count, float speed, Color primary, Color accent, float spreadDegrees = 180f, float duration = 0.22f, int size = 2)
        {
            int clamped = Mathf.Clamp(count, 1, MaxPerBurst);
            Vector2 basis = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            bool ring = spreadDegrees >= 179f;
            for (int i = 0; i < clamped; i++)
            {
                float angle = ring ? 360f * i / clamped + Random.Range(-14f, 14f) : Random.Range(-spreadDegrees, spreadDegrees);
                Vector2 velocity = (Vector2)(Quaternion.Euler(0f, 0f, angle) * basis) * (speed * Random.Range(0.55f, 1.25f));
                sparks[next].Launch(origin, velocity, i % 2 == 0 ? primary : accent, i % 3 == 0 ? size + 1 : size, duration);
                next = (next + 1) % Capacity;
            }
        }

        public void Tick(float deltaTime)
        {
            float damping = Mathf.Max(0f, 1f - Drag * deltaTime);
            foreach (Spark spark in sparks)
            {
                spark.Tick(deltaTime, damping);
            }
        }

        public void Clear()
        {
            foreach (Spark spark in sparks)
            {
                spark.Stop();
            }
        }

        private sealed class Spark
        {
            private readonly FxView view;
            private Vector2 position;
            private Vector2 velocity;
            private Color tone;
            private float width;
            private float duration;
            private float remaining;

            public Spark(FxView view)
            {
                this.view = view;
            }

            public void Launch(Vector2 origin, Vector2 launchVelocity, Color color, int pixelSize, float seconds)
            {
                position = origin;
                velocity = launchVelocity;
                tone = color;
                width = pixelSize;
                duration = seconds;
                remaining = seconds;
                Show(1f);
                view.SetVisible(true);
            }

            public void Tick(float deltaTime, float damping)
            {
                if (remaining <= 0f)
                {
                    return;
                }

                remaining -= deltaTime;
                if (remaining <= 0f)
                {
                    Stop();
                    return;
                }

                position += velocity * deltaTime;
                velocity *= damping;
                Show(remaining / duration);
            }

            public void Stop()
            {
                remaining = 0f;
                view.SetVisible(false);
            }

            private void Show(float alpha)
            {
                float speed = velocity.magnitude;
                view.Place(position);
                view.SetSize(BaseLength + speed * LengthPerSpeed, width);
                if (speed > 0.01f)
                {
                    view.Point(velocity);
                }

                view.SetColor(new Color(tone.r, tone.g, tone.b, tone.a * alpha));
            }
        }
    }
}
