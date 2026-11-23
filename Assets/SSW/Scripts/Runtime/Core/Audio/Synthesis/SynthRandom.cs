namespace SSW.Core.Audio.Synthesis
{
    internal sealed class SynthRandom
    {
        private const uint NonZeroState = 0x9E3779B9u;
        private const float UnitScale = 1f / 16777216f;

        private uint state;

        public SynthRandom(int seed)
        {
            state = Scramble(unchecked((uint)seed));
            if (state == 0u)
            {
                state = NonZeroState;
            }
        }

        public float NextFloat()
        {
            return (NextUInt() >> 8) * UnitScale;
        }

        public float NextSigned()
        {
            return NextFloat() * 2f - 1f;
        }

        public float Range(float min, float max)
        {
            return min + (max - min) * NextFloat();
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return minInclusive + (int)(NextFloat() * (maxExclusive - minInclusive));
        }

        private uint NextUInt()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return state;
        }

        private static uint Scramble(uint value)
        {
            unchecked
            {
                value ^= value >> 16;
                value *= 0x7FEB352Du;
                value ^= value >> 15;
                value *= 0x846CA68Bu;
                value ^= value >> 16;
                return value;
            }
        }
    }
}
