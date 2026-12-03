using UnityEngine;

namespace SSW.Play
{
    public readonly struct Hit
    {
        public Hit(int damage, Vector2 origin, Vector2 knockback)
        {
            Damage = damage;
            Origin = origin;
            Knockback = knockback;
        }

        public int Damage { get; }
        public Vector2 Origin { get; }
        public Vector2 Knockback { get; }
    }

    public interface IHittable
    {
        Rect Hurtbox { get; }
        bool CanBeHit { get; }
        void TakeHit(Hit hit);
    }
}
