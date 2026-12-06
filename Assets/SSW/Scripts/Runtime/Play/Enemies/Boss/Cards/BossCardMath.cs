using UnityEngine;

namespace SSW.Play
{
    internal static class BossCardMath
    {
        public static float PolygonSpeedScale(float angleDegrees, int sides)
        {
            float sector = 360f / sides;
            float halfSector = sector * 0.5f;
            float local = Mathf.Repeat(angleDegrees, sector) - halfSector;
            float edgeCos = Mathf.Cos(halfSector * Mathf.Deg2Rad);
            float pointCos = Mathf.Max(0.45f, Mathf.Cos(local * Mathf.Deg2Rad));
            return edgeCos / pointCos;
        }

        public static bool InSafeLane(float x, float laneCenter, float halfWidth)
        {
            return Mathf.Abs(x - laneCenter) < halfWidth;
        }

        public static Vector2 UpperCenter(Rect area, float heightFraction, float minTop)
        {
            float y = Mathf.Max(area.yMin + minTop, area.yMin + area.height * heightFraction);
            return new Vector2(area.center.x, y);
        }
    }
}
