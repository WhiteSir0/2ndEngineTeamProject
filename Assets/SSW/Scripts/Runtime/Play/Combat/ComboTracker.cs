using System;
using UnityEngine;

namespace SSW.Play
{
    public sealed class ComboTracker
    {
        private const float DecaySeconds = 4.2f;
        private const float MaxFireBonus = 0.45f;
        private const int MaxBonusCombo = 35;

        private float decayTimer;

        public event Action<int> Changed;

        public int Count { get; private set; }
        public int Best { get; private set; }
        public float FireRateBonus => Mathf.Min(MaxFireBonus, Count * (MaxFireBonus / MaxBonusCombo));
        public float Ratio => Count > 0 ? Mathf.Clamp01(decayTimer / DecaySeconds) : 0f;

        public void Add(int amount = 1)
        {
            if (amount <= 0)
            {
                return;
            }

            Count += amount;
            if (Count > Best)
            {
                Best = Count;
            }

            decayTimer = DecaySeconds;
            Changed?.Invoke(Count);
        }

        public void Reset()
        {
            if (Count == 0)
            {
                return;
            }

            Count = 0;
            decayTimer = 0f;
            Changed?.Invoke(0);
        }

        public void Tick(float deltaTime)
        {
            if (Count <= 0)
            {
                return;
            }

            decayTimer -= deltaTime;
            if (decayTimer <= 0f)
            {
                Reset();
            }
        }
    }
}
