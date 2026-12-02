using System;
using UnityEngine;

namespace SSW.Play
{
    public enum BossSignature
    {
        CubeRain,
        ErrorSweep,
        TwinLaser
    }

    public interface IBossAttack
    {
        string Message { get; }
        void Begin(Rect boss);
        bool Tick(float deltaTime, Rect boss);
        void Cancel();
        void Dispose();
    }

    public static class BossAttacks
    {
        public static IBossAttack Create(BossSignature signature, Playfield field)
        {
            switch (signature)
            {
                case BossSignature.CubeRain:
                    return new CubeRainAttack(field);
                case BossSignature.ErrorSweep:
                    return new ErrorSweepAttack(field);
                case BossSignature.TwinLaser:
                    return new TwinLaserAttack(field);
                default:
                    throw new ArgumentOutOfRangeException(nameof(signature));
            }
        }
    }
}
