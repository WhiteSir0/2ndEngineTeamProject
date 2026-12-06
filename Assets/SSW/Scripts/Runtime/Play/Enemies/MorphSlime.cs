using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class MorphSlime : BodyEnemy
    {
        public static readonly Color MorphTint = new Color(0.86f, 0.62f, 0.95f, 1f);

        private const int MaxHealth = 22;
        private const float ChaseSpeed = 48f;
        private const float MorphAfter = 2.4f;
        private const float MorphSeconds = 0.85f;
        private const int MorphPuffCount = 4;
        private const float MorphPuffSpeed = 55f;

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
                MoveTowardPlayer(ChaseSpeed);
                if (age >= MorphAfter)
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
                DanmakuField danmaku = Field.Danmaku;
                danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Purple, Body.Center, danmaku.AngleTo(Body.Center) + 45f, MorphPuffSpeed), danmaku.Scaled(MorphPuffCount));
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
                Knock2D(hit, 80f);
            }
        }
    }
}
