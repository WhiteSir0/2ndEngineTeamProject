using UnityEngine;

namespace SSW.Play
{
    internal sealed class SteeredLaser
    {
        private const float ReachLimit = 2048f;
        private const float SparkGap = 0.08f;
        private const float SparkFramesPerSecond = 24f;
        private const float MirrorThicknessScale = 0.3f;
        private const float MinMirrorThickness = 2f;
        private static readonly Color MirrorColor = new Color32(0x40, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly BeamView mirror;
        private int handle = LaserField.InvalidHandle;
        private float angle;
        private float age;
        private float lockAt;
        private float mirrorThickness;
        private float sparkTimer;

        public SteeredLaser(Playfield field, string name)
        {
            this.field = field;
            mirror = new BeamView(field.Fx, name);
        }

        public bool IsAlive => field.Lasers.IsAlive(handle);
        public bool IsFiring => field.Lasers.IsFiring(handle);
        public bool IsMirrored => field.Lasers.IsBlocked(handle);

        public bool Charge(in LaserShot shot, float lockLead)
        {
            Cancel();
            angle = field.Danmaku.AngleTo(shot.Origin);
            age = 0f;
            sparkTimer = 0f;
            lockAt = shot.WarningSeconds + shot.ChargeSeconds - lockLead;
            mirrorThickness = Mathf.Max(MinMirrorThickness, shot.Width * MirrorThicknessScale);
            handle = field.Lasers.Charge(shot.Toward(angle).Fixed());
            return handle != LaserField.InvalidHandle;
        }

        public void Tick(float deltaTime, Vector2 origin, float turnRate)
        {
            if (!IsAlive)
            {
                mirror.Hide();
                return;
            }

            age += deltaTime;
            float target = field.Danmaku.AngleTo(origin);
            if (age < lockAt)
            {
                angle = target;
            }
            else if (IsFiring)
            {
                angle = Mathf.MoveTowardsAngle(angle, target, turnRate * deltaTime);
            }

            field.Lasers.Move(handle, origin, angle);
            ShowMirror(origin, deltaTime);
        }

        public void Cancel()
        {
            field.Lasers.Cancel(handle);
            handle = LaserField.InvalidHandle;
            mirror.Hide();
        }

        public void Destroy()
        {
            mirror.Destroy();
        }

        private void ShowMirror(Vector2 origin, float deltaTime)
        {
            if (!IsMirrored)
            {
                mirror.Hide();
                return;
            }

            float radians = angle * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            field.Infection.TryBlockBeam(origin, direction, ReachLimit, 0f, out _, out Vector2 hit, out _);
            mirror.Show(hit, origin, mirrorThickness, MirrorColor);
            sparkTimer -= deltaTime;
            if (sparkTimer > 0f)
            {
                return;
            }

            sparkTimer = SparkGap;
            field.Effects.Play(field.Sprites.FxHit, origin, SparkFramesPerSecond);
        }
    }
}
