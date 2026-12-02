using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class UnityCube : BodyEnemy
    {
        private const int MaxHealth = 30;
        private const float CastSeconds = 0.6f;
        private const float LingerSeconds = 2f;
        private const float HiddenSeconds = 3f;
        private const float OrbSpeed = 120f;
        private const float SpreadDegrees = 18f;
        private const float FloatHeight = 8f;
        private const float EdgeInset = 20f;
        private const int OrbDamage = 8;

        private CubeState state = CubeState.Cast;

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

        protected override Vector2 ViewAnchor => Body.Feet + new Vector2(0f, Mathf.Round(Mathf.Sin(Clock.Time * 4f) * 1.5f));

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
            Vector2 aim = (Player.Body.Center - Body.Center).normalized;
            for (int i = -1; i <= 1; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, i * SpreadDegrees) * aim;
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
            int count = Field.World.Surfaces.Count;
            int pick = Random.Range(0, count + 1);
            if (pick >= count)
            {
                return new Vector2(Random.Range(area.xMin + EdgeInset, area.xMax - EdgeInset), area.yMax - FloatHeight);
            }

            Surface surface = Field.World.Surfaces[pick];
            float x = Random.Range(surface.Left, surface.Right);
            return new Vector2(Mathf.Clamp(x, area.xMin + EdgeInset, area.xMax - EdgeInset), Mathf.Max(area.yMin + Body.Size.y + 4f, surface.Top - FloatHeight));
        }
    }
}
