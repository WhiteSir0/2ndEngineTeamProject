namespace SSW.Play
{
    public enum BossKind
    {
        Principal,
        Morph,
        Singer,
        Bear,
        Editor,
        CodeEditor,
        RiderIde,
        Printer
    }

    public interface IBoss : IEnemy
    {
        float HealthRatio { get; }
        bool IsGuarded { get; }
        void AddOverload(float amount);
    }
}
