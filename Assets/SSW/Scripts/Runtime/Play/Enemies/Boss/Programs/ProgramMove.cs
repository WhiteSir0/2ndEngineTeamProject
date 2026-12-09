using UnityEngine;

namespace SSW.Play
{
    internal enum ProgramRelocation
    {
        Stay,
        Drag,
        Teleport
    }

    internal readonly struct ProgramMove
    {
        public ProgramMove(IBossAttack attack, string pattern, string status, ProgramRelocation relocation)
        {
            Attack = attack;
            Pattern = pattern;
            Status = status;
            Relocation = relocation;
        }

        public IBossAttack Attack { get; }
        public string Pattern { get; }
        public string Status { get; }
        public ProgramRelocation Relocation { get; }
    }

    internal interface IProgramHost
    {
        IHittable Owner { get; }
        BossLaserSet Beams { get; }
        Rect Bounds { get; }
        Vector2 Center { get; }
        bool IsMoving { get; }
        void DragTo(Vector2 center, float seconds);
        void TeleportTo(Vector2 center, float warnSeconds);
        Vector2 PickSpot(float minDistance);
        void SetStatus(string text);
        void ShakeWindow(float seconds);
        void FlashWindow(float seconds);
    }
}
