using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.PixelUI
{
    public sealed class PixelTweenRunner : MonoBehaviour
    {
        private readonly List<PixelTween> running = new List<PixelTween>(32);
        private readonly Stack<PixelTween> pool = new Stack<PixelTween>(32);
        private int nextId = 1;

        public PixelTweenHandle Play(PixelTweenSettings settings, Action<float> onUpdate, Action onComplete = null, Object owner = null)
        {
            PixelTween tween = pool.Count > 0 ? pool.Pop() : new PixelTween();
            int id = nextId++;
            tween.Start(id, settings, onUpdate, onComplete, owner);
            running.Add(tween);
            return new PixelTweenHandle(tween, id);
        }

        public PixelTweenHandle Play(float duration, Action<float> onUpdate, PixelEase ease = PixelEase.Linear, Action onComplete = null, Object owner = null, int steps = 0)
        {
            return Play(new PixelTweenSettings(duration, ease).WithSteps(steps), onUpdate, onComplete, owner);
        }

        public PixelTweenHandle Delay(float seconds, Action onComplete, Object owner = null)
        {
            return Play(new PixelTweenSettings(seconds), null, onComplete, owner);
        }

        public void CancelAll(Object owner)
        {
            foreach (PixelTween tween in running)
            {
                if (tween.Active && tween.IsOwnedBy(owner))
                {
                    tween.Kill();
                }
            }
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            int count = running.Count;
            for (int i = 0; i < count; i++)
            {
                PixelTween tween = running[i];
                if (tween.Active)
                {
                    tween.Advance(deltaTime);
                }
            }

            RecycleFinished();
        }

        private void OnDestroy()
        {
            foreach (PixelTween tween in running)
            {
                tween.Kill();
            }

            running.Clear();
        }

        private void RecycleFinished()
        {
            int write = 0;
            for (int read = 0; read < running.Count; read++)
            {
                PixelTween tween = running[read];
                if (tween.Active)
                {
                    running[write++] = tween;
                    continue;
                }

                pool.Push(tween);
            }

            running.RemoveRange(write, running.Count - write);
        }
    }
}
