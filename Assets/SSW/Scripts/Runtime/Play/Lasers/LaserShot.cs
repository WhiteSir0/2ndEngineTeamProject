using UnityEngine;

namespace SSW.Play
{
    public struct LaserShot
    {
        public const int DefaultDamage = 12;
        public const float DefaultWidth = 10f;
        public const float DefaultSustain = 0.9f;
        public const float DefaultFade = 0.2f;
        public const float DefaultLockLead = 0.22f;
        public const float ScreenEdge = 0f;
        private const float BaseWarning = 0.3f;
        private const float WarningPerPixel = 0.008f;
        private const float BaseCharge = 0.42f;
        private const float ChargePerPixel = 0.03f;
        private const float MinCharge = 0.5f;
        private const float MaxCharge = 1.4f;
        private const float MinWidth = 2f;
        private const float MaxWidth = 40f;

        public Vector2 Origin;
        public float Angle;
        public float Length;
        public float Width;
        public DanmakuTint Tint;
        public int Damage;
        public LaserMotion Motion;
        public float EndAngle;
        public float Spin;
        public float LockLead;
        public float WarningSeconds;
        public float ChargeSeconds;
        public float SustainSeconds;
        public float FadeSeconds;
        public bool DangerPip;
        public IHittable Owner;

        public static LaserShot Of(DanmakuTint tint, Vector2 origin, float angle, float width = DefaultWidth)
        {
            LaserShot shot = new LaserShot
            {
                Tint = tint,
                Origin = origin,
                Angle = angle,
                Length = ScreenEdge,
                Damage = DefaultDamage,
                LockLead = DefaultLockLead,
                SustainSeconds = DefaultSustain,
                FadeSeconds = DefaultFade
            };
            return shot.Sized(width);
        }

        public static float WarningFor(float width)
        {
            return BaseWarning + width * WarningPerPixel;
        }

        public static float ChargeFor(float width)
        {
            return Mathf.Clamp(BaseCharge + width * ChargePerPixel, MinCharge, MaxCharge);
        }

        public LaserShot At(Vector2 origin)
        {
            LaserShot copy = this;
            copy.Origin = origin;
            return copy;
        }

        public LaserShot Toward(float angle)
        {
            LaserShot copy = this;
            copy.Angle = angle;
            return copy;
        }

        public LaserShot Reaching(float length)
        {
            LaserShot copy = this;
            copy.Length = Mathf.Max(ScreenEdge, length);
            return copy;
        }

        public LaserShot ToEdge()
        {
            return Reaching(ScreenEdge);
        }

        public LaserShot Sized(float width)
        {
            LaserShot copy = this;
            copy.Width = Mathf.Clamp(width, MinWidth, MaxWidth);
            copy.WarningSeconds = WarningFor(copy.Width);
            copy.ChargeSeconds = ChargeFor(copy.Width);
            return copy;
        }

        public LaserShot Colored(DanmakuTint tint)
        {
            LaserShot copy = this;
            copy.Tint = tint;
            return copy;
        }

        public LaserShot Hurting(int damage)
        {
            LaserShot copy = this;
            copy.Damage = damage;
            return copy;
        }

        public LaserShot Fixed()
        {
            LaserShot copy = this;
            copy.Motion = LaserMotion.Fixed;
            return copy;
        }

        public LaserShot Aimed()
        {
            return Aimed(DefaultLockLead);
        }

        public LaserShot Aimed(float lockLead)
        {
            LaserShot copy = this;
            copy.Motion = LaserMotion.Aimed;
            copy.LockLead = Mathf.Max(0f, lockLead);
            return copy;
        }

        public LaserShot Sweeping(float toAngle)
        {
            LaserShot copy = this;
            copy.Motion = LaserMotion.Sweep;
            copy.EndAngle = toAngle;
            return copy;
        }

        public LaserShot Spinning(float degreesPerSecond)
        {
            LaserShot copy = this;
            copy.Motion = LaserMotion.Spin;
            copy.Spin = degreesPerSecond;
            return copy;
        }

        public LaserShot Warned(float seconds)
        {
            LaserShot copy = this;
            copy.WarningSeconds = Mathf.Max(0f, seconds);
            return copy;
        }

        public LaserShot Charged(float seconds)
        {
            LaserShot copy = this;
            copy.ChargeSeconds = Mathf.Max(0f, seconds);
            return copy;
        }

        public LaserShot Lasting(float seconds)
        {
            LaserShot copy = this;
            copy.SustainSeconds = Mathf.Max(0f, seconds);
            return copy;
        }

        public LaserShot Fading(float seconds)
        {
            LaserShot copy = this;
            copy.FadeSeconds = Mathf.Max(0f, seconds);
            return copy;
        }

        public LaserShot Timed(float warning, float charge, float sustain, float fade)
        {
            return Warned(warning).Charged(charge).Lasting(sustain).Fading(fade);
        }

        public LaserShot Marked()
        {
            LaserShot copy = this;
            copy.DangerPip = true;
            return copy;
        }

        public LaserShot From(IHittable owner)
        {
            LaserShot copy = this;
            copy.Owner = owner;
            return copy;
        }
    }
}
