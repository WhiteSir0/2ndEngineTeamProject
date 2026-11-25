using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public static class LeapPlanner
    {
        private const float LandingMargin = 6f;
        private const float MinRise = 6f;
        private const float SideWeight = 0.5f;

        public static bool TryPickLanding(IReadOnlyList<Surface> surfaces, Vector2 feet, Vector2 goal, float maxRise, float maxRun, out Vector2 landing)
        {
            landing = default;
            float bestScore = float.MaxValue;
            for (int i = 0; i < surfaces.Count; i++)
            {
                Surface surface = surfaces[i];
                float rise = feet.y - surface.Top;
                float left = surface.Left + LandingMargin;
                float right = surface.Right - LandingMargin;
                if (rise < MinRise || rise > maxRise || surface.Top < goal.y - 1f || left > right)
                {
                    continue;
                }

                float x = Mathf.Clamp(goal.x, left, right);
                if (Mathf.Abs(x - feet.x) > maxRun)
                {
                    continue;
                }

                float score = surface.Top - goal.y + Mathf.Abs(x - feet.x) * SideWeight;
                if (score < bestScore)
                {
                    bestScore = score;
                    landing = new Vector2(x, surface.Top);
                }
            }

            return bestScore < float.MaxValue;
        }

        public static Vector2 LaunchVelocity(Vector2 from, Vector2 to, float gravity, float clearance)
        {
            float climb = from.y - to.y;
            float apex = Mathf.Max(climb, 0f) + clearance;
            float riseTime = Mathf.Sqrt(2f * apex / gravity);
            float fallTime = Mathf.Sqrt(2f * (apex - climb) / gravity);
            return new Vector2((to.x - from.x) / (riseTime + fallTime), -gravity * riseTime);
        }
    }
}
