using SSW.Play;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Stage
{
    internal static class ArenaLayout
    {
        public const int LiftInset = 22;
        public const int LiftTop = 18;
        public const int SpringLeft = 54;
        public static readonly Vector2Int BaseClient = new Vector2Int(300, 64);
        public static readonly Vector2Int TargetClient = new Vector2Int(118, 40);
        private const int BaseLeft = 12;
        private const int BaseBottomGap = 34;
        private const int TargetRightGap = 20;
        private const int TargetTop = 40;
        private const int LiftBottomGap = 4;
        private const float LiftSpeed = 34f;
        private const float LiftMaxSpeed = 120f;
        private const float LiftTravelSeconds = 2.5f;

        public static Vector2Int BasePosition(Vector2Int screen)
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(BaseClient);
            return new Vector2Int(BaseLeft, screen.y - frame.y - BaseBottomGap);
        }

        public static Vector2Int Scaled(StageWindowSpec spec, Vector2Int screen)
        {
            return new Vector2Int(spec.Position.x * screen.x / StageLayouts.ReferenceWidth, spec.Position.y * screen.y / StageLayouts.ReferenceHeight);
        }

        public static Vector2Int LockedPosition(StageWindowSpec spec, Vector2Int screen)
        {
            int x = spec.Position.x * Mathf.Min(screen.x, StageLayouts.ReferenceWidth) / StageLayouts.ReferenceWidth;
            int y = spec.Kind == StageWindowKind.Lift ? spec.Position.y : spec.Position.y + ExtraHeight(screen);
            return new Vector2Int(x, y);
        }

        public static Vector2Int LockedClientSize(StageWindowSpec spec, Vector2Int screen)
        {
            Vector2Int client = spec.ClientSize;
            return spec.Kind == StageWindowKind.Lift ? new Vector2Int(client.x, client.y + ExtraHeight(screen)) : client;
        }

        public static Vector2Int TargetPosition(Vector2Int screen)
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(TargetClient);
            return new Vector2Int(Mathf.Min(screen.x, StageLayouts.ReferenceWidth) - frame.x - TargetRightGap, TargetTop);
        }

        public static int LiftBottom(Vector2Int client)
        {
            return client.y - WindowPlatform.LedgeThickness - LiftBottomGap;
        }

        public static float LiftSpeedFor(Vector2Int client)
        {
            return Mathf.Clamp((LiftBottom(client) - LiftTop) / LiftTravelSeconds, LiftSpeed, LiftMaxSpeed);
        }

        private static int ExtraHeight(Vector2Int screen)
        {
            return screen.y - StageLayouts.ReferenceHeight;
        }
    }
}
