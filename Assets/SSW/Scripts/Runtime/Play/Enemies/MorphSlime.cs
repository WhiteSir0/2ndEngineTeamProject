using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class MorphSlime : BodyEnemy
    {
        public static readonly Color MorphTint = new Color(0.86f, 0.62f, 0.95f, 1f);

        private const int MaxHealth = 20;
        private const float WalkSpeed = 22f;
        private const float MorphAfter = 3f;
        private const float MorphSeconds = 1f;

        private readonly EnemySpawner spawner;
        private float age;
        private bool morphing;

        public MorphSlime(Playfield field, EnemySpawner spawner, Vector2 feet, int facing)
            : base(field, "MorphSlime", new Vector2(16f, 12f), feet, MaxHealth, facing)
        {
            this.spawner = spawner;
        }

        protected override void Think(float deltaTime)
        {
            age += deltaTime;
            if (!morphing)
            {
                WalkToward(Player.Body.Feet.x, WalkSpeed);
                if (age >= MorphAfter && Body.Grounded)
                {
                    morphing = true;
                    Enter();
                    Field.Play(UiSound.Static);
                }

                return;
            }

            Stop();
            if (StateTime >= MorphSeconds)
            {
                spawner.SpawnMorphed(Body.Feet, Facing);
                Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 18f);
                Finish();
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return morphing ? Clock.Loop(sprites.SlimeMorph, 9f) : Clock.Loop(sprites.SlimeWalk, 6f);
        }

        protected override void OnHurt(Hit hit)
        {
            if (!morphing)
            {
                Knock(hit, 90f, -100f);
            }
        }
    }
}
