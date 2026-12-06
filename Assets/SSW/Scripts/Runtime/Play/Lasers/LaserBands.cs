using UnityEngine;

namespace SSW.Play
{
    internal static class LaserBands
    {
        public const int TileLength = 32;
        public const int CoreTop = 6;
        public const int CoreBottom = 9;
        private const int MaxEdgeRows = 6;
        private const int GlowRows = 2;
        private const int MinCore = 2;
        private const float MinHitHalf = 0.5f;

        public static int EdgeRows(int width)
        {
            return Mathf.Clamp((width - MinCore) / 2, 0, MaxEdgeRows);
        }

        public static float HitHalfWidth(int width)
        {
            int glow = Mathf.Max(0, EdgeRows(width) - (MaxEdgeRows - GlowRows));
            return Mathf.Max(MinHitHalf, width * 0.5f - glow);
        }
    }
}
