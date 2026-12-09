namespace SSW.Play
{
    internal static class EnemyLaserCap
    {
        public const int PrimaryLimit = 5;
        public const int SecondaryLimit = 4;
        public const float PrimaryStagger = 0.25f;
        public const float SecondaryStagger = 0.35f;

        public static bool TryClaim(Playfield field, int needed, int limit, float stagger)
        {
            return field.Lasers.TryReserve(needed, limit, stagger);
        }
    }
}
