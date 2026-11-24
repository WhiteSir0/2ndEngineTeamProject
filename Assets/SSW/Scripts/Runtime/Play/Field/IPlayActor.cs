namespace SSW.Play
{
    public interface IPlayActor
    {
        bool IsFinished { get; }
        void Tick(float deltaTime);
        void Dispose();
    }

    public interface IEnemy : IPlayActor, IHittable
    {
        bool IsDefeated { get; }
    }
}
