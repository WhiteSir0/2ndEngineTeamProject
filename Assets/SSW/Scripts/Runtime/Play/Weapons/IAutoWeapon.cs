using System;

namespace SSW.Play
{
    public interface IAutoWeapon : IDisposable
    {
        UpgradeCard Card { get; }
        float CooldownRatio { get; }
        void Configure(int level, float cooldownScale);
        void Tick(float deltaTime, bool armed);
        void Reset();
    }
}
