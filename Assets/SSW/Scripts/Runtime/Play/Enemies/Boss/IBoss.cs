namespace SSW.Play
{
    public enum BossKind
    {
        Admin,
        Morph,
        Singer,
        Bear
    }

    public interface IBoss : IEnemy
    {
        float HealthRatio { get; }
    }
}
