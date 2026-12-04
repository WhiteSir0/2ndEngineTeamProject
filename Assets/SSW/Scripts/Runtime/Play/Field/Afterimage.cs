using UnityEngine;

namespace SSW.Play
{
    public sealed class Afterimage : IPlayActor
    {
        private readonly ActorView view;
        private readonly Color baseColor;
        private readonly float duration;
        private float time;

        public Afterimage(Playfield field, Sprite sprite, Vector2 center, int facing, Color tint, float duration = 0.18f)
        {
            this.duration = duration;
            baseColor = tint;
            view = ActorView.Centered(field.ActorRoot, "Afterimage");
            view.Show(sprite);
            view.Face(facing);
            view.Place(center);
            view.SetColor(tint);
            view.Rect.SetAsFirstSibling();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            time += deltaTime;
            if (time >= duration)
            {
                IsFinished = true;
                return;
            }

            float alpha = baseColor.a * (1f - time / duration);
            view.SetColor(new Color(baseColor.r, baseColor.g, baseColor.b, alpha));
        }

        public void Dispose()
        {
            view.Destroy();
        }
    }
}
