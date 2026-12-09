using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public sealed class EffectPlayer
    {
        private readonly Transform root;
        private readonly List<Effect> effects = new List<Effect>(16);

        public EffectPlayer(Transform root)
        {
            this.root = root;
        }

        public void Play(IReadOnlyList<Sprite> frames, Vector2 center, float framesPerSecond, int facing = 1)
        {
            ActorView view = ActorView.Centered(root, "Effect");
            view.Face(facing);
            view.Place(center);
            view.Show(frames[0]);
            effects.Add(new Effect(view, frames, framesPerSecond, null));
        }

        public void Follow(IReadOnlyList<Sprite> frames, System.Func<Vector2> anchor, float framesPerSecond, int facing = 1, float rotationDegrees = 0f)
        {
            ActorView view = ActorView.Centered(root, "Effect");
            view.Face(facing);
            if (!Mathf.Approximately(rotationDegrees, 0f))
            {
                view.SetRotation(rotationDegrees);
            }

            view.Place(anchor());
            view.Show(frames[0]);
            effects.Add(new Effect(view, frames, framesPerSecond, anchor));
        }

        public void Tick(float deltaTime)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                Effect effect = effects[i];
                effect.Clock.Advance(deltaTime);
                if (effect.Clock.Finished(effect.Frames, effect.FramesPerSecond))
                {
                    effect.View.Destroy();
                    effects.RemoveAt(i);
                    continue;
                }

                effect.View.Show(effect.Clock.Once(effect.Frames, effect.FramesPerSecond));
                if (effect.Anchor != null)
                {
                    effect.View.Place(effect.Anchor());
                }

                effects[i] = effect;
            }
        }

        public void Clear()
        {
            foreach (Effect effect in effects)
            {
                effect.View.Destroy();
            }

            effects.Clear();
        }

        private struct Effect
        {
            public Effect(ActorView view, IReadOnlyList<Sprite> frames, float framesPerSecond, System.Func<Vector2> anchor)
            {
                View = view;
                Frames = frames;
                FramesPerSecond = framesPerSecond;
                Anchor = anchor;
                Clock = default;
            }

            public ActorView View { get; }
            public IReadOnlyList<Sprite> Frames { get; }
            public float FramesPerSecond { get; }
            public System.Func<Vector2> Anchor { get; }
            public FrameClock Clock;
        }
    }
}
