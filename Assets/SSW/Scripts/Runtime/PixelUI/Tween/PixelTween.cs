using System;
using Object = UnityEngine.Object;

namespace SSW.PixelUI
{
    internal sealed class PixelTween
    {
        private float duration;
        private float delay;
        private float elapsed;
        private PixelEase ease;
        private int steps;
        private PixelTweenLoop loop;
        private int loopsRemaining;
        private bool reversed;
        private Action<float> onUpdate;
        private Action onComplete;
        private Object owner;
        private bool hasOwner;

        public int Id { get; private set; }
        public bool Active { get; private set; }

        public void Start(int id, PixelTweenSettings settings, Action<float> update, Action complete, Object tweenOwner)
        {
            Id = id;
            Active = true;
            duration = settings.Duration;
            delay = settings.Delay;
            ease = settings.Ease;
            steps = settings.Steps;
            loop = settings.Loop;
            loopsRemaining = settings.LoopCount;
            elapsed = 0f;
            reversed = false;
            onUpdate = update;
            onComplete = complete;
            owner = tweenOwner;
            hasOwner = tweenOwner != null;
        }

        public bool IsOwnedBy(Object candidate)
        {
            return hasOwner && owner == candidate;
        }

        public void Advance(float deltaTime)
        {
            if (hasOwner && owner == null)
            {
                Kill();
                return;
            }

            if (delay > 0f)
            {
                delay -= deltaTime;
                if (delay > 0f)
                {
                    return;
                }

                deltaTime = -delay;
                delay = 0f;
            }

            elapsed += deltaTime;
            float progress = duration > 0f ? Math.Min(elapsed / duration, 1f) : 1f;
            onUpdate?.Invoke(Sample(progress));

            if (progress < 1f || !Active)
            {
                return;
            }

            if (loop == PixelTweenLoop.None || loopsRemaining == 0)
            {
                Complete();
                return;
            }

            if (loopsRemaining > 0)
            {
                loopsRemaining--;
            }

            elapsed = 0f;
            if (loop == PixelTweenLoop.PingPong)
            {
                reversed = !reversed;
            }
        }

        public void Finish()
        {
            if (loop != PixelTweenLoop.None && loopsRemaining < 0)
            {
                Kill();
                return;
            }

            onUpdate?.Invoke(PixelEasing.Evaluate(ease, reversed ? 0f : 1f));
            Complete();
        }

        public void Kill()
        {
            Active = false;
            Release();
        }

        private float Sample(float progress)
        {
            float t = reversed ? 1f - progress : progress;
            float value = PixelEasing.Evaluate(ease, t);
            bool finalSample = progress >= 1f;
            return finalSample ? value : PixelEasing.Quantize(value, steps);
        }

        private void Complete()
        {
            Action callback = onComplete;
            Active = false;
            Release();
            callback?.Invoke();
        }

        private void Release()
        {
            onUpdate = null;
            onComplete = null;
            owner = null;
            hasOwner = false;
        }
    }
}
