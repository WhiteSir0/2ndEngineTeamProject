namespace SSW.Play
{
    internal static class DanmakuShapes
    {
        private static readonly float[] Radii = { 1.8f, 2.8f, 2.4f, 2f, 2.4f, 2.8f, 4.6f, 6.4f };

        public static float Radius(DanmakuStyle style)
        {
            return Radii[(int)style];
        }

        public static bool FacesMotion(DanmakuStyle style)
        {
            return style == DanmakuStyle.Rice || style == DanmakuStyle.Arrow;
        }

        public static bool Spins(DanmakuStyle style)
        {
            return style == DanmakuStyle.Star;
        }
    }
}
