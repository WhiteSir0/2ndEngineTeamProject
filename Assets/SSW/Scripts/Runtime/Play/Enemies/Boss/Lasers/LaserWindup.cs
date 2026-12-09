using UnityEngine;

namespace SSW.Play
{
    internal sealed class LaserWindup
    {
        private const float RingEnd = 4f;
        private const float RingLife = 1.7f;
        private const float BurstStart = 6f;
        private const float BurstSeconds = 0.28f;
        private const float HaloGrowth = 1.5f;
        private const int BurstSparks = 14;
        private const float BurstSparkSpeed = 170f;
        private const float BurstSparkSeconds = 0.3f;
        private const float PoseShake = 1.2f;
        private const float PoseShakeSeconds = 0.18f;

        private readonly Playfield field;
        private float timer;

        public LaserWindup(Playfield field)
        {
            this.field = field;
        }

        public void Reset()
        {
            timer = 0f;
        }

        public void Gather(Vector2 point, Color color, float radius, float interval, float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = interval;
            field.Rings.Burst(point, color, radius, RingEnd, interval * RingLife);
        }

        public void Pose(Vector2 point, Color color, float size)
        {
            field.Rings.Burst(point, Color.white, BurstStart, size, BurstSeconds);
            field.Rings.Burst(point, color, size * 0.5f, size * HaloGrowth, BurstSeconds * HaloGrowth);
            field.Sparks.Burst(point, Vector2.up, BurstSparks, BurstSparkSpeed, Color.white, color, 180f, BurstSparkSeconds, 2);
            field.Shake(PoseShake, PoseShakeSeconds);
        }
    }
}
