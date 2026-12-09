using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.PixelUI
{
    public static class PixelTweenExtensions
    {
        public static PixelTweenHandle Move(this PixelTweenRunner runner, RectTransform rect, Vector2Int fromTopLeft, Vector2Int toTopLeft, PixelTweenSettings settings, Action onComplete = null)
        {
            Vector2 from = fromTopLeft;
            Vector2 to = toTopLeft;
            return runner.Play(settings, t => PixelNode.Move(rect, Vector2Int.RoundToInt(Vector2.LerpUnclamped(from, to, t))), onComplete, rect);
        }

        public static PixelTweenHandle Offset(this PixelTweenRunner runner, RectTransform rect, Vector2Int fromOffset, Vector2Int toOffset, PixelTweenSettings settings, Action onComplete = null)
        {
            Vector2 origin = rect.anchoredPosition;
            Vector2 from = fromOffset;
            Vector2 to = toOffset;
            return runner.Play(settings, t =>
            {
                Vector2Int offset = Vector2Int.RoundToInt(Vector2.LerpUnclamped(from, to, t));
                rect.anchoredPosition = origin + new Vector2(offset.x, -offset.y);
            }, onComplete, rect);
        }

        public static PixelTweenHandle Fade(this PixelTweenRunner runner, CanvasGroup group, float from, float to, PixelTweenSettings settings, Action onComplete = null)
        {
            return runner.Play(settings, t => group.alpha = Mathf.LerpUnclamped(from, to, t), onComplete, group);
        }

        public static PixelTweenHandle Value(this PixelTweenRunner runner, float from, float to, PixelTweenSettings settings, Action<float> onValue, Action onComplete = null, Object owner = null)
        {
            return runner.Play(settings, t => onValue(Mathf.LerpUnclamped(from, to, t)), onComplete, owner);
        }

        public static PixelTweenHandle Pixels(this PixelTweenRunner runner, int from, int to, PixelTweenSettings settings, Action<int> onPixel, Action onComplete = null, Object owner = null)
        {
            int last = int.MinValue;
            return runner.Play(settings, t =>
            {
                int value = Mathf.RoundToInt(Mathf.LerpUnclamped(from, to, t));
                if (value == last)
                {
                    return;
                }

                last = value;
                onPixel(value);
            }, onComplete, owner);
        }
    }
}
