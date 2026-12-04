using UnityEngine;

namespace SSW.Play
{
    public interface IBossAttack
    {
        string Message { get; }
        void Begin(Rect boss);
        bool Tick(float deltaTime, Rect boss);
        void Cancel();
        void Dispose();
    }
}
