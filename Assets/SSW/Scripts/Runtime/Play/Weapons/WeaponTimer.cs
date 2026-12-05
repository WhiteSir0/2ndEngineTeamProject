using UnityEngine;

namespace SSW.Play
{
    internal struct WeaponTimer
    {
        private float interval;
        private float remaining;

        public float Ratio => remaining / interval;
        public bool IsReady => remaining <= 0f;

        public void SetInterval(float seconds)
        {
            interval = seconds;
            remaining = Mathf.Min(remaining, seconds);
        }

        public void Tick(float deltaTime)
        {
            remaining = Mathf.Max(0f, remaining - deltaTime);
        }

        public void Restart()
        {
            remaining = interval;
        }

        public void Clear()
        {
            remaining = 0f;
        }
    }
}
