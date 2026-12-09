using UnityEngine;

namespace SSW.PixelUI
{
    public static class ScrollMath
    {
        public static int MaxTop(int lineCount, int visibleLines)
        {
            return Mathf.Max(0, lineCount - visibleLines);
        }

        public static int ThumbLength(int trackLength, int visibleLines, int lineCount, int minLength)
        {
            if (lineCount <= visibleLines || lineCount <= 0)
            {
                return trackLength;
            }

            int length = Mathf.RoundToInt(trackLength * visibleLines / (float)lineCount);
            return Mathf.Clamp(length, Mathf.Min(minLength, trackLength), trackLength);
        }

        public static int ThumbOffset(int topLine, int maxTop, int trackLength, int thumbLength)
        {
            int free = trackLength - thumbLength;
            if (maxTop <= 0 || free <= 0)
            {
                return 0;
            }

            return Mathf.RoundToInt(Mathf.Clamp(topLine, 0, maxTop) * free / (float)maxTop);
        }

        public static int TopFromThumbOffset(int offset, int maxTop, int trackLength, int thumbLength)
        {
            int free = trackLength - thumbLength;
            if (maxTop <= 0 || free <= 0)
            {
                return 0;
            }

            return Mathf.Clamp(Mathf.RoundToInt(offset * maxTop / (float)free), 0, maxTop);
        }
    }
}
