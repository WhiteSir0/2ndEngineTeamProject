using UnityEngine;

namespace SSW.PixelUI
{
    public static class ProgressMath
    {
        public static int Capacity(int innerWidth, int blockWidth, int gap)
        {
            return Mathf.Max(0, (innerWidth + gap) / (blockWidth + gap));
        }

        public static int VisibleBlocks(float value, int capacity)
        {
            return Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(value) * capacity + 0.0001f), 0, capacity);
        }
    }
}
