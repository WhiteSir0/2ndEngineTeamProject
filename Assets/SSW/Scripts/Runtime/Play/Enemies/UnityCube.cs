using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class UnityCube : BodyEnemy
    {
        private const int MaxHealth = 32;
        private const float CastSeconds = 0.45f;
        private const float LingerSeconds = 1.5f;
        private const float HiddenSeconds = 1.35f;
        private const float OrbSpeed = 136f;
        private const int RingCount = 8;
        private const float EdgeInset = 32f;
        private const int OrbDamage = 8;

        private CubeState state = CubeState.Cast;
        private int volleyIndex;

        public UnityCube(Playfield field, Vector2 feet)
            : base(field, "UnityCube", new Vector2(18f, 18f), feet, MaxHealth, -1, false)
        {
        }

        private enum CubeState
        {
            Cast,
            Linger,
            Hidden
        }

        public override bool CanBeHit => base.CanBeHit && state != CubeState.Hidden;

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, Mathf.Round(Mathf.Sin(Clock.Time * 4f) * 2f));

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case CubeState.Cast:
                    FacePlayer();
                    if (StateTime >= CastSeconds)
                    {
                        Fire();
                    }

                    break;
                case CubeState.Linger:
                    if (StateTime >= LingerSeconds)
                    {
                        Vanish();
                    }

                    break;
                case CubeState.Hidden:
                    if (StateTime >= HiddenSeconds)
                    {
                        Reappear();
                    }

                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == CubeState.Cast ? Clock.Loop(sprites.CubeCast, 10f) : Clock.Loop(sprites.CubeIdle, 4f);
        }

        private void Fire()
        {
            float offset = (volleyIndex++ % 2) * (180f / RingCount);
            for (int i = 0; i < RingCount; i++)
            {
                float angle = (offset + 360f * i / RingCount) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Field.Spawn(new Bullet(Field, Body.Center, direction * OrbSpeed, null, OrbDamage, Field.Sprites.FxOrb));
            }

            Field.Play(UiSound.Shoot);
            state = CubeState.Linger;
            Enter();
        }

        private void Vanish()
        {
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 18f);
            View.SetVisible(false);
            state = CubeState.Hidden;
            Enter();
        }

        private void Reappear()
        {
            Body.PlaceFeet(PickSpot());
            Field.Effects.Play(Field.Sprites.FxSpawn, Body.Center, 14f);
            Field.Play(UiSound.Spawn);
            View.SetVisible(true);
            state = CubeState.Cast;
            Enter();
        }

        private Vector2 PickSpot()
        {
            Rect area = Field.World.Area;
            return new Vector2(Random.Range(area.xMin + EdgeInset, area.xMax - EdgeInset), Random.Range(area.yMin + 42f, area.yMax - 24f));
        }
    }
}
