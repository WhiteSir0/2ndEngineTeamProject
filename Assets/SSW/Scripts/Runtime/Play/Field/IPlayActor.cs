using UnityEngine;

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
        int Bounty { get; }
    }

    public interface IWaveHazard : IPlayActor
    {
    }

    public interface IHoldable
    {
        void Hold();
    }

    public interface IStunImmune
    {
    }

    public interface IParryable
    {
        Rect Bounds { get; }
        Vector2 Center { get; }
        Vector2 Velocity { get; }
        bool CanParry { get; }
        bool IsEncore { get; }
        void Consume();
    }
}
