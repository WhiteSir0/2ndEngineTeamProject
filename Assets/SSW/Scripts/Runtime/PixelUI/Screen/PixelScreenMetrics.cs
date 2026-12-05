using System;
using UnityEngine;

namespace SSW.PixelUI
{
    public enum PixelScreenMode
    {
        CameraCanvas,
        OverlayFallback
    }

    public readonly struct PixelScreenMetrics : IEquatable<PixelScreenMetrics>
    {
        public PixelScreenMetrics(int scale, Vector2Int virtualSize, Vector2Int offset)
        {
            Scale = scale;
            VirtualSize = virtualSize;
            Offset = offset;
        }

        public int Scale { get; }
        public Vector2Int VirtualSize { get; }
        public Vector2Int Offset { get; }
        public RectInt Bounds => new RectInt(0, 0, VirtualSize.x, VirtualSize.y);

        public static PixelScreenMetrics Compute(int screenWidth, int screenHeight, int referenceWidth, int referenceHeight)
        {
            return AtScale(screenWidth, screenHeight, FitScale(screenWidth, screenHeight, referenceWidth, referenceHeight));
        }

        public static PixelScreenMetrics ZoomedOut(int screenWidth, int screenHeight, int referenceWidth, int referenceHeight, int steps, int maxHeight)
        {
            int fit = FitScale(screenWidth, screenHeight, referenceWidth, referenceHeight);
            int tallest = Math.Min(fit, Math.Max(1, (screenHeight + maxHeight - 1) / maxHeight));
            return AtScale(screenWidth, screenHeight, Math.Max(tallest, fit - steps));
        }

        private static int FitScale(int screenWidth, int screenHeight, int referenceWidth, int referenceHeight)
        {
            return Math.Max(1, Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight));
        }

        private static PixelScreenMetrics AtScale(int screenWidth, int screenHeight, int scale)
        {
            int width = scale > 1 ? screenWidth / scale / 2 * 2 : screenWidth;
            int height = scale > 1 ? screenHeight / scale / 2 * 2 : screenHeight;
            Vector2Int offset = new Vector2Int((screenWidth - width * scale) / 2, (screenHeight - height * scale) / 2);
            return new PixelScreenMetrics(scale, new Vector2Int(width, height), offset);
        }

        public Vector2Int ScreenToVirtual(Vector2 screenPosition)
        {
            int x = Mathf.FloorToInt((screenPosition.x - Offset.x) / Scale);
            int yFromBottom = Mathf.FloorToInt((screenPosition.y - Offset.y) / Scale);
            return new Vector2Int(x, VirtualSize.y - 1 - yFromBottom);
        }

        public bool Equals(PixelScreenMetrics other)
        {
            return Scale == other.Scale && VirtualSize == other.VirtualSize && Offset == other.Offset;
        }

        public override bool Equals(object obj)
        {
            return obj is PixelScreenMetrics other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Scale, VirtualSize, Offset);
        }
    }
}
