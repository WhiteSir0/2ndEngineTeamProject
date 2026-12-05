namespace SSW.Play
{
    public enum BossKind
    {
        Principal,
        Morph,
        Singer,
        Bear,
        Defrag,
        CdPlayer,
        Modem,
        Printer
    }

    public interface IBoss : IEnemy
    {
        float HealthRatio { get; }
        bool IsGuarded { get; }
        void AddOverload(float amount);
    }
}
