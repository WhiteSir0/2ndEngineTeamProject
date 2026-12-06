using UnityEngine;

namespace SSW.Stage
{
    internal static class ShopLayout
    {
        public const int StallCount = 5;
        public static readonly Vector2Int StallClient = new Vector2Int(116, 58);
        public static readonly Vector2Int CounterClient = new Vector2Int(200, 72);
        private static readonly Vector2Int[] StallSpots =
        {
            new Vector2Int(170, 10),
            new Vector2Int(300, 10),
            new Vector2Int(190, 120),
            new Vector2Int(320, 120),
            new Vector2Int(450, 120)
        };
        private static readonly Vector2Int CounterSpot = new Vector2Int(424, 226);

        public static Vector2Int StallPosition(int index, Vector2Int screen)
        {
            return Scale(StallSpots[index], screen);
        }

        public static Vector2Int CounterPosition(Vector2Int screen)
        {
            return Scale(CounterSpot, screen);
        }

        private static Vector2Int Scale(Vector2Int spot, Vector2Int screen)
        {
            return new Vector2Int(spot.x * screen.x / StageLayouts.ReferenceWidth, spot.y * screen.y / StageLayouts.ReferenceHeight);
        }
    }
}
