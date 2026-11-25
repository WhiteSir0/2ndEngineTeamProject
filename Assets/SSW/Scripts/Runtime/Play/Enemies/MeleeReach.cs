using UnityEngine;

namespace SSW.Play
{
    internal static class MeleeReach
    {
        public static bool SharesLevel(Rect attacker, Rect target)
        {
            return attacker.yMin < target.yMax && target.yMin < attacker.yMax;
        }

        public static bool IsAbove(Rect attacker, Rect target)
        {
            return target.yMax <= attacker.yMin;
        }
    }
}
