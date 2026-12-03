using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class PracticeDummy : IEnemy
    {
        private const float HitFlashSeconds = 0.12f;
        private const int MaxHealth = 24;
        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(16f, 20f))
        {
            FreeFlight = true,
            GravityScale = 0f
        };
        private readonly ActorView view;
        private FrameClock clock;
        private int health = MaxHealth;
        private float hitFlash;
        private float dieTimer = -1f;

        public PracticeDummy(Playfield field, Vector2 feet)
        {
            this.field = field;
            body.PlaceFeet(feet);
            view = ActorView.Feet(field.ActorRoot, "Dummy");
            field.Track(body);
            field.Effects.Play(field.Sprites.FxSpawn, body.Center, 14f);
            field.Play(UiSound.Spawn);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => body.Bounds;
        public bool CanBeHit => !IsDefeated;
        public int Bounty => 0;

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            hitFlash = Mathf.Max(0f, hitFlash - deltaTime);
            field.World.Step(body, deltaTime);
            if (dieTimer >= 0f)
            {
                dieTimer -= deltaTime;
                if (dieTimer < 0f)
                {
                    Shatter();
                }
            }

            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (IsDefeated)
            {
                return;
            }

            health -= hit.Damage;
            hitFlash = HitFlashSeconds;
            field.Numbers.Show(new Vector2(body.Center.x, body.Top), hit.Damage, BodyEnemy.DamageNumberColor);
            view.Face(hit.Origin.x <= body.Center.x ? 1 : -1);
            if (health > 0)
            {
                return;
            }

            IsDefeated = true;
            dieTimer = HitFlashSeconds;
        }

        public void Dispose()
        {
            field.Untrack(body);
            view.Destroy();
        }

        private void Shatter()
        {
            field.Effects.Play(field.Sprites.FxPoof, body.Center, 16f);
            field.Play(UiSound.EnemyDie);
            IsFinished = true;
        }

        private void Refresh()
        {
            view.Show(IsDefeated || hitFlash > 0f ? field.Sprites.DummyHit[0] : clock.Loop(field.Sprites.DummyIdle, 3f));
            view.Place(body.Feet);
        }
    }
}
