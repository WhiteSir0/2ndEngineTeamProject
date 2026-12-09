using UnityEngine;

namespace SSW.PixelUI
{
    public static class SliderMath
    {
        public static int OffsetFromValue(int value, int min, int max, int travel)
        {
            if (max <= min || travel <= 0)
            {
                return 0;
            }

            int clamped = Mathf.Clamp(value, min, max);
            return Mathf.RoundToInt((clamped - min) * (float)travel / (max - min));
        }

        public static int ValueFromOffset(int offset, int min, int max, int travel)
        {
            if (max <= min || travel <= 0)
            {
                return min;
            }

            int clamped = Mathf.Clamp(offset, 0, travel);
            return min + Mathf.RoundToInt(clamped * (float)(max - min) / travel);
        }
    }
}
