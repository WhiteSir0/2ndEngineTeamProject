using UnityEngine;

namespace SSW.Play
{
    public sealed class ChainArc : IPlayActor
    {
        private const float LifeSeconds = 0.14f;

        private readonly BeamView beam;
        private readonly Vector2 from;
        private readonly Vector2 to;
        private readonly Color color;
        private float time;

        public ChainArc(Playfield field, Vector2 from, Vector2 to, Color color)
        {
            this.from = from;
            this.to = to;
            this.color = color;
            beam = new BeamView(field.ActorRoot, "ChainArc");
            beam.Show(from, to, 2f, color);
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

            float alpha = 1f - time / LifeSeconds;
            beam.Show(from, to, time < LifeSeconds * 0.4f ? 3f : 1.5f, new Color(color.r, color.g, color.b, alpha));
        }

        public void Dispose()
        {
            beam.Destroy();
        }
    }
}
