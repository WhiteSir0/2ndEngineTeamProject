namespace SSW.Play
{
    public sealed class PlayCheats
    {
        public const int OneHitDamage = 99999;
        public const float NormalScale = 1f;

        public bool Invincible { get; set; }
        public bool OneHitKill { get; set; }
        public bool NoCooldowns { get; set; }
        public bool FreezeEnemies { get; set; }
        public float MoveScale { get; set; } = NormalScale;
        public float JumpScale { get; set; } = NormalScale;

        public bool AnyActive => Invincible || OneHitKill || NoCooldowns || FreezeEnemies || MoveScale != NormalScale || JumpScale != NormalScale;

        public void Reset()
        {
            Invincible = false;
            OneHitKill = false;
            NoCooldowns = false;
            FreezeEnemies = false;
            MoveScale = NormalScale;
            JumpScale = NormalScale;
        }
    }
}
