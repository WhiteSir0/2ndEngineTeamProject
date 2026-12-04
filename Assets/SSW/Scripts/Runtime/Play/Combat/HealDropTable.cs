using UnityEngine;

namespace SSW.Play
{
    public sealed class HealDropTable
    {
        public const float BaseChance = 0.15f;
        public const float ChanceStep = 0.05f;

        private int misses;

        public float Chance => Mathf.Min(1f, BaseChance + ChanceStep * misses);

        public bool Roll(float random)
        {
            if (random < Chance)
            {
                misses = 0;
                return true;
            }

            misses++;
            return false;
        }
    }
}
