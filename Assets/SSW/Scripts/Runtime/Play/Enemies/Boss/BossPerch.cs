using UnityEngine;

namespace SSW.Play
{
    public readonly struct BossPerch
    {
        private const float FloorMargin = 24f;

        private readonly WindowPlatform platform;
        private readonly int ledge;
        private readonly float along;
        private readonly float floorX;

        private BossPerch(WindowPlatform platform, int ledge, float along, float floorX)
        {
            this.platform = platform;
            this.ledge = ledge;
            this.along = along;
            this.floorX = floorX;
        }

        public bool OnWindow => platform != null && platform.IsSolid;

        public static BossPerch Floor(float x)
        {
            return new BossPerch(null, 0, 0f, x);
        }

        public static BossPerch On(WindowPlatform platform, int ledge, float along)
        {
            return new BossPerch(platform, ledge, along, platform.LedgePoint(ledge, along).x);
        }

        public Vector2 Point(PlatformWorld world)
        {
            if (OnWindow)
            {
                return platform.LedgePoint(ledge, along);
            }

            Rect area = world.Area;
            return new Vector2(Mathf.Clamp(floorX, area.xMin + FloorMargin, area.xMax - FloorMargin), world.FloorY);
        }
    }
}
