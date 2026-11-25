using System;
using UnityEngine;

namespace SSW.Core.Settings
{
    internal static class WindowedResolution
    {
        public const int BaseWidth = 640;
        public const int BaseHeight = 360;
        private const float UsableAreaRatio = 0.92f;

        public static Vector2Int Fit(int availableWidth, int availableHeight)
        {
            int widthScale = (int)(availableWidth * UsableAreaRatio) / BaseWidth;
            int heightScale = (int)(availableHeight * UsableAreaRatio) / BaseHeight;
            int scale = Math.Max(1, Math.Min(widthScale, heightScale));
            return new Vector2Int(BaseWidth * scale, BaseHeight * scale);
        }
    }
}
