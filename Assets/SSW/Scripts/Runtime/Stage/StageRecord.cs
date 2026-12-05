using UnityEngine;

namespace SSW.Stage
{
    internal sealed class StageRecord
    {
        private const float GradeALoss = 0.25f;
        private const float GradeBLoss = 0.6f;

        public int Kills { get; private set; }
        public int DamageTaken { get; private set; }
        public int HitsTaken { get; private set; }
        public float Seconds { get; private set; }
        public int BestCombo { get; private set; }

        public void AddKill()
        {
            Kills++;
        }

        public void AddDamage(int amount)
        {
            DamageTaken += amount;
            HitsTaken++;
        }

        public void Tick(float deltaTime, int combo)
        {
            Seconds += deltaTime;
            BestCombo = Mathf.Max(BestCombo, combo);
        }

        public void Reset()
        {
            Kills = 0;
            DamageTaken = 0;
            HitsTaken = 0;
            Seconds = 0f;
            BestCombo = 0;
        }

        public string Grade(int maxHealth)
        {
            if (HitsTaken == 0)
            {
                return "S";
            }

            if (DamageTaken <= maxHealth * GradeALoss)
            {
                return "A";
            }

            return DamageTaken <= maxHealth * GradeBLoss ? "B" : "C";
        }
    }
}
