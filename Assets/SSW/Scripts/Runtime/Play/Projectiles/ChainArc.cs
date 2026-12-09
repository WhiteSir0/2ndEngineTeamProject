using UnityEngine;

namespace SSW.Play
{
    public sealed class ChainArc : IPlayActor
    {
        private const float LifeSeconds = 0.14f;
        private const float PeakPhase = 0.4f;
        private const float CrackleSeconds = 0.045f;
        private const float PeakThickness = 3.6f;
        private const float TailThickness = 1.8f;
        private const float MaxJitter = 7f;
        private const float JitterRatio = 0.14f;
        private const int SegmentCount = 3;
        private static readonly Color FlashTint = new Color32(0xC8, 0xFA, 0xFF, 0xFF);

        private readonly BeamView[] segments = new BeamView[SegmentCount];
        private readonly Vector2[] points = new Vector2[SegmentCount + 1];
        private readonly Vector2 from;
        private readonly Vector2 to;
        private readonly Vector2 perpendicular;
        private readonly float jitter;
        private readonly Color color;
        private float time;
        private float crackleTimer;
        private float side;

        public ChainArc(Playfield field, Vector2 from, Vector2 to, Color color)
        {
            this.from = from;
            this.to = to;
            this.color = color;
            Vector2 delta = to - from;
            float length = delta.magnitude;
            perpendicular = length > 0.01f ? new Vector2(-delta.y / length, delta.x / length) : Vector2.zero;
            jitter = Mathf.Min(MaxJitter, length * JitterRatio);
            side = Random.value < 0.5f ? -1f : 1f;
            for (int i = 0; i < SegmentCount; i++)
            {
                segments[i] = new BeamView(field.Fx, "ChainArc");
            }

            RebuildPoints();
            Draw(PeakThickness, Color.Lerp(color, FlashTint, 0.35f));
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            time += deltaTime;
            if (time >= LifeSeconds)
            {
                IsFinished = true;
                return;
            }

            crackleTimer += deltaTime;
            if (crackleTimer >= CrackleSeconds)
            {
                crackleTimer -= CrackleSeconds;
                side = -side;
                RebuildPoints();
            }

            float progress = time / LifeSeconds;
            float alpha = 1f - progress * progress;
            float thickness = progress < PeakPhase ? PeakThickness : TailThickness;
            Color tint = progress < PeakPhase ? Color.Lerp(color, FlashTint, 0.35f) : color;
            Draw(thickness, new Color(tint.r, tint.g, tint.b, alpha));
        }

        public void Dispose()
        {
            for (int i = 0; i < SegmentCount; i++)
            {
                segments[i].Destroy();
            }
        }

        private void RebuildPoints()
        {
            points[0] = from;
            points[SegmentCount] = to;
            for (int i = 1; i < SegmentCount; i++)
            {
                float t = (float)i / SegmentCount;
                float sign = i % 2 == 1 ? side : -side;
                float offset = sign * Random.Range(0.45f, 1f) * jitter;
                points[i] = Vector2.Lerp(from, to, t) + perpendicular * offset;
            }
        }

        private void Draw(float thickness, Color tint)
        {
            for (int i = 0; i < SegmentCount; i++)
            {
                segments[i].Show(points[i], points[i + 1], thickness, tint);
            }
        }
    }
}
