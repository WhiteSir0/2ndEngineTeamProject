using System;

namespace SSW.Play
{
    public sealed class Health
    {
        public Health(int max)
        {
            Max = max;
            Current = max;
        }

        public event Action<int> Damaged;
        public event Action<int> Healed;
        public event Action Died;
        public event Action Changed;

        public int Max { get; private set; }
        public int Current { get; private set; }
        public bool IsDead => Current <= 0;
        public float Ratio => Max > 0 ? Current / (float)Max : 0f;

        public void Set(int current, int max)
        {
            Max = Math.Max(1, max);
            Current = Math.Clamp(current, 0, Max);
            Changed?.Invoke();
        }

        public int Damage(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return 0;
            }

            int dealt = Math.Min(amount, Current);
            Current -= dealt;
            Damaged?.Invoke(dealt);
            if (IsDead)
            {
                Died?.Invoke();
            }

            return dealt;
        }

        public int Heal(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return 0;
            }

            int restored = Math.Min(amount, Max - Current);
            Current += restored;
            if (restored > 0)
            {
                Healed?.Invoke(restored);
            }

            return restored;
        }

        public void Restore()
        {
            int restored = Max - Current;
            Current = Max;
            if (restored > 0)
            {
                Healed?.Invoke(restored);
            }
        }
    }
}
