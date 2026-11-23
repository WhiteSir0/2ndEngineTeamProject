using System;
using UnityEngine;

namespace SSW.PixelUI
{
    public enum PixelScreenMode
    {
        UpscaleCamera,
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
            int scale = Math.Max(1, Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight));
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
