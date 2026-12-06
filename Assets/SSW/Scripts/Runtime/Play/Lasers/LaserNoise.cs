namespace SSW.Play
{
    internal static class LaserNoise
    {
        private const float Resolution = 16777216f;

        public static float Value(int seed, int index)
        {
            unchecked
            {
                uint hash = (uint)seed * 0x9E3779B1u ^ (uint)index * 0x85EBCA77u;
                hash ^= hash >> 15;
                hash *= 0x2C1B3C6Du;
                hash ^= hash >> 12;
                hash *= 0x297A2D39u;
                hash ^= hash >> 15;
                return (hash & 0xFFFFFFu) / Resolution;
            }
        }

        public static int Pick(int seed, int index, int choices)
        {
            return (int)(Value(seed, index) * choices);
        }

        public static int Step(float seconds, float hertz)
        {
            return (int)(seconds * hertz);
        }
    }
}
