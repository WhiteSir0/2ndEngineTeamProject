using UnityEngine;

namespace SSW.Play
{
    internal sealed class DelayedBursts
    {
        private const int Capacity = 16;

        private readonly Vector2[] points = new Vector2[Capacity];
        private readonly float[] timers = new float[Capacity];
        private int count;

        public void Clear()
        {
            count = 0;
        }

        public bool Add(Vector2 point, float delay)
        {
            if (count >= Capacity)
            {
                return false;
            }

            points[count] = point;
            timers[count] = delay;
            count++;
            return true;
        }

        public void Advance(float deltaTime)
        {
            for (int i = 0; i < count; i++)
            {
                timers[i] -= deltaTime;
            }
        }

        public bool TryTakeReady(out Vector2 point)
        {
            for (int i = 0; i < count; i++)
            {
                if (timers[i] > 0f)
                {
                    continue;
                }

                point = points[i];
                count--;
                points[i] = points[count];
                timers[i] = timers[count];
                return true;
            }

            point = Vector2.zero;
            return false;
        }
    }
}
