using UnityEngine;

namespace SSW.Play
{
    public readonly struct Hit
    {
        public Hit(int damage, Vector2 origin, Vector2 knockback, float overload = 0f, bool isCounter = false)
        {
            Damage = damage;
            Origin = origin;
            Knockback = knockback;
            Overload = overload;
            IsCounter = isCounter;
        }

        public int Damage { get; }
        public Vector2 Origin { get; }
        public Vector2 Knockback { get; }
        public float Overload { get; }
        public bool IsCounter { get; }
    }

    public interface IHittable
    {
        Rect Hurtbox { get; }
        bool CanBeHit { get; }
        void TakeHit(Hit hit);
    }
}
