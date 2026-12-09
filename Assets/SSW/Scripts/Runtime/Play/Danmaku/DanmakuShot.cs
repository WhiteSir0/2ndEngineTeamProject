using UnityEngine;

namespace SSW.Play
{
    public struct DanmakuShot
    {
        public const int DefaultDamage = 6;
        private const float Unlimited = 9999f;

        public Vector2 Position;
        public float Angle;
        public float Speed;
        public float Acceleration;
        public float MinSpeed;
        public float MaxSpeed;
        public float Turn;
        public float RetargetAt;
        public float RetargetSpeed;
        public DanmakuStyle Style;
        public DanmakuTint Tint;
        public int Damage;

        public static DanmakuShot Of(DanmakuStyle style, DanmakuTint tint, Vector2 position, float angle, float speed)
        {
            return new DanmakuShot
            {
                Style = style,
                Tint = tint,
                Position = position,
                Angle = angle,
                Speed = speed,
                MaxSpeed = Unlimited,
                Damage = DefaultDamage
            };
        }

        public DanmakuShot At(Vector2 position)
        {
            DanmakuShot copy = this;
            copy.Position = position;
            return copy;
        }

        public DanmakuShot Toward(float angle)
        {
            DanmakuShot copy = this;
            copy.Angle = angle;
            return copy;
        }

        public DanmakuShot Moving(float speed)
        {
            DanmakuShot copy = this;
            copy.Speed = speed;
            return copy;
        }

        public DanmakuShot Accelerating(float acceleration, float limit)
        {
            DanmakuShot copy = this;
            copy.Acceleration = acceleration;
            if (acceleration < 0f)
            {
                copy.MinSpeed = limit;
            }
            else
            {
                copy.MaxSpeed = limit;
            }

            return copy;
        }

        public DanmakuShot Curving(float degreesPerSecond)
        {
            DanmakuShot copy = this;
            copy.Turn = degreesPerSecond;
            return copy;
        }

        public DanmakuShot Retargeting(float afterSeconds, float speed)
        {
            DanmakuShot copy = this;
            copy.RetargetAt = afterSeconds;
            copy.RetargetSpeed = speed;
            return copy;
        }

        public DanmakuShot Shaped(DanmakuStyle style)
        {
            DanmakuShot copy = this;
            copy.Style = style;
            return copy;
        }

        public DanmakuShot Colored(DanmakuTint tint)
        {
            DanmakuShot copy = this;
            copy.Tint = tint;
            return copy;
        }

        public DanmakuShot Hurting(int damage)
        {
            DanmakuShot copy = this;
            copy.Damage = damage;
            return copy;
        }
    }
}
