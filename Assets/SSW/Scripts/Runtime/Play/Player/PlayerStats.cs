using UnityEngine;

namespace SSW.Play
{
    public sealed class PlayerStats
    {
        public const int BaseMaxHealth = 50;
        public const int BaseAttack = 10;
        public const float BaseAttackSpeed = 1.2f;
        public const float BaseFireRate = 3.6f;
        public const float BaseJumpHeight = 3f;
        public const int BaseDefense = 3;
        private const float SwingBeats = 0.6f;
        private const float PixelsPerJumpUnit = 18.375f;
        private const float MaxDamageReduction = 80f;
        private const int EasyHealthScale = 2;
        private const float EasyDamageScale = 0.7f;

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

        public int BonusShots { get; set; }
        public int PierceCount { get; set; }
        public float HomingStrength { get; set; }
        public int ChainCount { get; set; }
        public float EchoChance { get; set; }
        public float ShotScale { get; set; } = 1f;
        public float MoveSpeedBonus { get; set; }
        public float DashCooldownScale { get; set; } = 1f;
        public float SlashRadiusScale { get; set; } = 1f;
        public float SplashRadius { get; set; }
        public int DashBombTier { get; set; }
        public int PingShotTier { get; set; }
        public int AutoShieldTier { get; set; }
        public int SystemOverloadTier { get; set; }
        public float InfectionSpeedScale { get; set; } = 1f;
        public int DeleteCharges { get; set; }
        public bool EasyMode { get; set; }

        public float AttacksPerSecond => AttackSpeed + AttackSpeedBonus;
        public float AttackInterval => 1f / AttacksPerSecond;
        public float FireRate => BaseFireRate * (AttacksPerSecond / BaseAttackSpeed);
        public float FireInterval => 1f / Mathf.Max(0.5f, FireRate);
        public float SwingSeconds => SwingBeats / AttacksPerSecond;
        public float JumpSpeed => Mathf.Sqrt(2f * PlatformWorld.Gravity * JumpHeight * PixelsPerJumpUnit);
        public float DamageTakenScale => EasyMode ? EasyDamageScale : 1f;

        public void Reset()
        {
            MaxHealth = BaseMaxHealth;
            Attack = BaseAttack;
            AttackSpeed = BaseAttackSpeed;
            JumpHeight = BaseJumpHeight;
            DamageReduction = 0f;
            Defense = BaseDefense;
            BonusShots = 0;
            PierceCount = 0;
            HomingStrength = 0f;
            ChainCount = 0;
            EchoChance = 0f;
            ShotScale = 1f;
            MoveSpeedBonus = 0f;
            DashCooldownScale = 1f;
            SlashRadiusScale = 1f;
            SplashRadius = 0f;
            DashBombTier = 0;
            PingShotTier = 0;
            AutoShieldTier = 0;
            SystemOverloadTier = 0;
            InfectionSpeedScale = 1f;
            DeleteCharges = 0;
        }

        public void ApplyEasyMode()
        {
            if (EasyMode)
            {
                MaxHealth *= EasyHealthScale;
            }
        }

        public int Reduce(int rawDamage)
        {
            float reduction = Mathf.Clamp(DamageReduction, 0f, MaxDamageReduction);
            float taken = rawDamage - rawDamage * reduction / 100f - Defense;
            return Mathf.Max(1, Mathf.RoundToInt(taken * DamageTakenScale));
        }

        public int Scaled(float factor)
        {
            return Mathf.Max(1, Mathf.RoundToInt(Attack * factor));
        }
    }
}
