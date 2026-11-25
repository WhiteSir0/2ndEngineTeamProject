using UnityEngine;

namespace SSW.PixelUI
{
    public enum PixelEase
    {
        Linear,
        InQuad,
        OutQuad,
        InOutQuad,
        InCubic,
        OutCubic,
        InOutCubic,
        InSine,
        OutSine,
        InOutSine,
        InBack,
        OutBack,
        OutBounce
    }

    public enum PixelTweenLoop
    {
        None,
        Restart,
        PingPong
    }

    public static class PixelEasing
    {
        private const float BackOvershoot = 1.70158f;

        public static float Evaluate(PixelEase ease, float t)
        {
            t = Mathf.Clamp01(t);
            switch (ease)
            {
                case PixelEase.InQuad:
                    return t * t;
                case PixelEase.OutQuad:
                    return 1f - (1f - t) * (1f - t);
                case PixelEase.InOutQuad:
                    return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
                case PixelEase.InCubic:
                    return t * t * t;
                case PixelEase.OutCubic:
                    return 1f - Mathf.Pow(1f - t, 3f);
                case PixelEase.InOutCubic:
                    return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) * 0.5f;
                case PixelEase.InSine:
                    return 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
                case PixelEase.OutSine:
                    return Mathf.Sin(t * Mathf.PI * 0.5f);
                case PixelEase.InOutSine:
                    return -(Mathf.Cos(Mathf.PI * t) - 1f) * 0.5f;
                case PixelEase.InBack:
                    return (BackOvershoot + 1f) * t * t * t - BackOvershoot * t * t;
                case PixelEase.OutBack:
                    float shifted = t - 1f;
                    return 1f + (BackOvershoot + 1f) * shifted * shifted * shifted + BackOvershoot * shifted * shifted;
                case PixelEase.OutBounce:
                    return OutBounce(t);
                default:
                    return t;
            }
        }

        public static float Quantize(float value, int steps)
        {
            if (steps <= 0)
            {
                return value;
            }

            return Mathf.Floor(value * steps + 0.0001f) / steps;
        }

        public static int Snap(float value)
        {
            return Mathf.RoundToInt(value);
        }

        private static float OutBounce(float t)
        {
            const float strength = 7.5625f;
            const float span = 2.75f;
            if (t < 1f / span)
            {
                return strength * t * t;
            }

            if (t < 2f / span)
            {
                t -= 1.5f / span;
                return strength * t * t + 0.75f;
            }

            if (t < 2.5f / span)
            {
                t -= 2.25f / span;
                return strength * t * t + 0.9375f;
            }

            t -= 2.625f / span;
            return strength * t * t + 0.984375f;
        }
    }
}
