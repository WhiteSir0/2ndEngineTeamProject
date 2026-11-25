using UnityEngine;

namespace SSW.Play
{
    public sealed class PlayerStats
    {
        public const int BaseMaxHealth = 100;
        public const int BaseAttack = 10;
        public const float BaseAttackSpeed = 1.2f;
        public const float BaseJumpHeight = 3f;
        public const int BaseDefense = 3;
        private const float SwingBeats = 0.6f;
        private const float PixelsPerJumpUnit = 18.375f;
        private const float MaxDamageReduction = 80f;

        public PlayerStats()
        {
            Reset();
        }

        public int MaxHealth { get; set; }
        public int Attack { get; set; }
        public float AttackSpeed { get; set; }
        public float JumpHeight { get; set; }
        public float DamageReduction { get; set; }
        public int Defense { get; set; }
        public float AttackSpeedBonus { get; set; }

        public float AttacksPerSecond => AttackSpeed + AttackSpeedBonus;
        public float AttackInterval => 1f / AttacksPerSecond;
        public float SwingSeconds => SwingBeats / AttacksPerSecond;
        public float JumpSpeed => Mathf.Sqrt(2f * PlatformWorld.Gravity * JumpHeight * PixelsPerJumpUnit);

        public void Reset()
        {
            MaxHealth = BaseMaxHealth;
            Attack = BaseAttack;
            AttackSpeed = BaseAttackSpeed;
            JumpHeight = BaseJumpHeight;
            DamageReduction = 0f;
            Defense = BaseDefense;
        }

        public int Reduce(int rawDamage)
        {
            float reduction = Mathf.Clamp(DamageReduction, 0f, MaxDamageReduction);
            return Mathf.Max(1, Mathf.RoundToInt(rawDamage - rawDamage * reduction / 100f - Defense));
        }

        public int Scaled(float factor)
        {
            return Mathf.Max(1, Mathf.RoundToInt(Attack * factor));
        }
    }
}
