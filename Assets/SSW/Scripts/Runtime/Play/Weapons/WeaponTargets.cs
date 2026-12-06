using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    internal static class WeaponTargets
    {
        public static IHittable Nearest(IReadOnlyList<IHittable> targets, Vector2 point, float range)
        {
            IHittable nearest = null;
            float best = range * range;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!(target is IEnemy) || !target.CanBeHit || (target is IBoss boss && boss.IsGuarded))
                {
                    continue;
                }

                float distance = (target.Hurtbox.center - point).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    nearest = target;
                }
            }

            return nearest;
        }

        public static Vector2 Spread(Vector2 aim, int index, int count, float maxDegrees)
        {
            if (count == 1)
            {
                return aim;
            }

            float degrees = Mathf.Lerp(-maxDegrees, maxDegrees, index / (float)(count - 1));
            return Quaternion.Euler(0f, 0f, degrees) * aim;
        }
    }
}
