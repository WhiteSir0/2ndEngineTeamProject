using UnityEngine;

namespace SSW.PixelUI
{
    public enum PopupDirection
    {
        Down,
        Up,
        Right,
        Left
    }

    public readonly struct PopupPlacement
    {
        public PopupPlacement(Vector2Int topLeft, PopupDirection direction)
        {
            TopLeft = topLeft;
            Direction = direction;
        }

        public Vector2Int TopLeft { get; }
        public PopupDirection Direction { get; }
    }

    public static class PixelRectMath
    {
        public const int SubmenuOverlap = 3;

        public static RectInt ClampInside(RectInt rect, RectInt bounds)
        {
            int x = ClampAxis(rect.x, rect.width, bounds.xMin, bounds.xMax);
            int y = ClampAxis(rect.y, rect.height, bounds.yMin, bounds.yMax);
            return new RectInt(x, y, rect.width, rect.height);
        }

        public static RectInt ClampTitleInside(RectInt rect, RectInt bounds, int titleHeight)
        {
            int x = ClampAxis(rect.x, rect.width, bounds.xMin, bounds.xMax);
            int y = Mathf.Clamp(rect.y, bounds.yMin, Mathf.Max(bounds.yMin, bounds.yMax - titleHeight));
            return new RectInt(x, y, rect.width, rect.height);
        }

        public static RectInt Lerp(RectInt from, RectInt to, float t)
        {
            return new RectInt(
                Mathf.RoundToInt(Mathf.LerpUnclamped(from.x, to.x, t)),
                Mathf.RoundToInt(Mathf.LerpUnclamped(from.y, to.y, t)),
                Mathf.RoundToInt(Mathf.LerpUnclamped(from.width, to.width, t)),
                Mathf.RoundToInt(Mathf.LerpUnclamped(from.height, to.height, t)));
        }

        public static Vector2Int CenterIn(Vector2Int size, RectInt bounds)
        {
            return new Vector2Int(bounds.x + (bounds.width - size.x) / 2, bounds.y + (bounds.height - size.y) / 2);
        }

        public static RectInt CenterPoint(RectInt rect)
        {
            return new RectInt(rect.x + rect.width / 2, rect.y + rect.height / 2, 0, 0);
        }

        public static bool Contains(RectInt rect, Vector2Int point)
        {
            return point.x >= rect.xMin && point.x < rect.xMax && point.y >= rect.yMin && point.y < rect.yMax;
        }

        public static PopupPlacement PlaceAtPoint(Vector2Int point, Vector2Int size, RectInt bounds)
        {
            int x = point.x + size.x > bounds.xMax ? point.x - size.x : point.x;
            bool upward = point.y + size.y > bounds.yMax && point.y - size.y >= bounds.yMin;
            int y = upward ? point.y - size.y : point.y;
            RectInt clamped = ClampInside(new RectInt(x, y, size.x, size.y), bounds);
            return new PopupPlacement(clamped.position, upward ? PopupDirection.Up : PopupDirection.Down);
        }

        public static PopupPlacement PlaceAbove(RectInt anchor, Vector2Int size, RectInt bounds)
        {
            bool upward = anchor.yMin - size.y >= bounds.yMin;
            int y = upward ? anchor.yMin - size.y : anchor.yMax;
            RectInt clamped = ClampInside(new RectInt(anchor.xMin, y, size.x, size.y), bounds);
            return new PopupPlacement(clamped.position, upward ? PopupDirection.Up : PopupDirection.Down);
        }

        public static PopupPlacement PlaceBelow(RectInt anchor, Vector2Int size, RectInt bounds)
        {
            bool downward = anchor.yMax + size.y <= bounds.yMax || anchor.yMin - size.y < bounds.yMin;
            int y = downward ? anchor.yMax : anchor.yMin - size.y;
            RectInt clamped = ClampInside(new RectInt(anchor.xMin, y, size.x, size.y), bounds);
            return new PopupPlacement(clamped.position, downward ? PopupDirection.Down : PopupDirection.Up);
        }

        public static PopupPlacement PlaceBeside(RectInt item, Vector2Int size, RectInt bounds)
        {
            int rightX = item.xMax - SubmenuOverlap;
            bool toRight = rightX + size.x <= bounds.xMax || item.xMin + SubmenuOverlap - size.x < bounds.xMin;
            int x = toRight ? rightX : item.xMin + SubmenuOverlap - size.x;
            RectInt clamped = ClampInside(new RectInt(x, item.yMin - SubmenuOverlap, size.x, size.y), bounds);
            return new PopupPlacement(clamped.position, toRight ? PopupDirection.Right : PopupDirection.Left);
        }

        private static int ClampAxis(int position, int length, int min, int max)
        {
            if (length >= max - min)
            {
                return min;
            }

            return Mathf.Clamp(position, min, max - length);
        }
    }
}
