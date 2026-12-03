using UnityEngine;

namespace SSW.Play
{
    public readonly struct EnemyThreat
    {
        public static readonly EnemyThreat Normal = new EnemyThreat(1f, 1f, 1f);

        public EnemyThreat(float healthScale, float damageScale, float tempo)
        {
            HealthScale = healthScale;
            DamageScale = damageScale;
            Tempo = tempo;
        }

        public float HealthScale { get; }
        public float DamageScale { get; }
        public float Tempo { get; }

        public int Health(int baseHealth)
        {
            return Mathf.Max(1, Mathf.RoundToInt(baseHealth * HealthScale));
        }

        public int Damage(int baseDamage)
        {
            return Mathf.Max(1, Mathf.RoundToInt(baseDamage * DamageScale));
        }
    }
}
