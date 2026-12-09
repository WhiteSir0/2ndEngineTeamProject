using UnityEngine;

namespace SSW.Play
{
    internal struct LaserState
    {
        public const float FlashSeconds = 0.034f;
        public const float AnticipationSeconds = 0.08f;
        public const float CancelSeconds = 0.12f;
        public const float LockFlashSeconds = 0.08f;

        public int Serial;
        public int Seed;
        public bool Active;
        public LaserPhase Phase;
        public float PhaseTime;
        public float Age;
        public Vector2 Origin;
        public Vector2 Direction;
        public float BaseAngle;
        public float Offset;
        public float SpinSpeed;
        public float Length;
        public float Reach;
        public float Visible;
        public int Width;
        public int BodyWidth;
        public int DrawWidth;
        public int FadeFrom;
        public DanmakuTint Tint;
        public int Damage;
        public LaserMotion Motion;
        public float Sweep;
        public float Spin;
        public float LockLead;
        public float WarningSeconds;
        public float ChargeSeconds;
        public float ExpandSeconds;
        public float SustainSeconds;
        public float FadeSeconds;
        public float LockedAt;
        public float GrazeCooldown;
        public float SparkCooldown;
        public bool Locked;
        public bool DangerPip;
        public bool Fired;
        public bool Igniting;
        public bool Blocked;
        public bool EndVisible;
        public bool Mirrored;
        public float ReflectCooldown;
        public IHittable Owner;

        public Vector2 End => Origin + Direction * Reach;
        public bool IsLethal => Phase == LaserPhase.Fire || Phase == LaserPhase.Sustain;
        public bool IsFlashing => Phase == LaserPhase.Fire && PhaseTime < FlashSeconds;
        public bool IsAnticipating => Phase == LaserPhase.Charge && ChargeSeconds - PhaseTime < AnticipationSeconds;
        public bool IsLockFlashing => Locked && Age - LockedAt < LockFlashSeconds;
        public float Progress => PhaseTime / Duration;

        public float Duration
        {
            get
            {
                switch (Phase)
                {
                    case LaserPhase.Warning:
                        return WarningSeconds;
                    case LaserPhase.Charge:
                        return ChargeSeconds;
                    case LaserPhase.Fire:
                        return FlashSeconds + ExpandSeconds;
                    case LaserPhase.Sustain:
                        return SustainSeconds;
                    default:
                        return Fired ? FadeSeconds : CancelSeconds;
                }
            }
        }
    }
}
