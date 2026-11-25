using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Hatchling : IPlayActor, IHoldable
    {
        private const float HatchSeconds = 1f;
        private const float IdleLifeSeconds = 4f;
        private const float RunSpeed = 90f;
        private const float PeckRange = 12f;
        private const float PeckInterval = 0.5f;
        private const float SameLevel = 6f;
        private const int MaxPecks = 3;
        private const float PeckPower = 0.5f;

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
        private readonly ActorView view;
        private FrameClock clock;
        private float age;
        private float peckTimer;
        private float peckFlash;
        private int pecks;
        private int facing = 1;
        private bool hatched;

        public Hatchling(Playfield field, Vector2 feet)
        {
            this.field = field;
            body.PlaceFeet(feet);
            view = ActorView.Feet(field.ActorRoot, "Hatchling");
            field.Track(body);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public object Carrier => body.Carrier;

        public void Tick(float deltaTime)
        {
            clock.Advance(deltaTime);
            age += deltaTime;
            peckTimer -= deltaTime;
            peckFlash -= deltaTime;
            if (!hatched)
            {
                if (age >= HatchSeconds)
                {
                    hatched = true;
                    age = 0f;
                    field.Effects.Play(field.Sprites.FxPoof, body.Center, 20f);
                    field.Play(UiSound.Spawn);
                }
            }
            else
            {
                Chase();
            }

            field.World.Step(body, deltaTime);
            if (hatched && (pecks >= MaxPecks || age >= IdleLifeSeconds && pecks == 0 || age >= IdleLifeSeconds * 2f))
            {
                field.Effects.Play(field.Sprites.FxPoof, body.Center, 20f);
                IsFinished = true;
                return;
            }

            Refresh();
        }

        public void Hold()
        {
            Refresh();
        }

        public void Dispose()
        {
            field.Untrack(body);
            view.Destroy();
        }

        private void Chase()
        {
            IHittable target = FindTarget();
            if (target == null)
            {
                body.Velocity = new Vector2(0f, body.Velocity.y);
                return;
            }

            float dx = target.Hurtbox.center.x - body.Center.x;
            facing = dx >= 0f ? 1 : -1;
            float gap = Mathf.Abs(dx) - target.Hurtbox.width * 0.5f;
            if (gap > PeckRange)
            {
                body.Velocity = new Vector2(facing * RunSpeed, body.Velocity.y);
                return;
            }

            body.Velocity = new Vector2(0f, body.Velocity.y);
            if (peckTimer > 0f)
            {
                return;
            }

            peckTimer = PeckInterval;
            peckFlash = 0.2f;
            pecks++;
            target.TakeHit(new Hit(field.Player.Stats.Scaled(PeckPower), body.Center, new Vector2(facing * 60f, -60f)));
            field.Effects.Play(field.Sprites.FxHit, target.Hurtbox.center, 22f);
            field.Play(UiSound.Hit);
        }

        private IHittable FindTarget()
        {
            IReadOnlyList<IHittable> targets = field.Targets;
            IHittable best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                Rect box = target.Hurtbox;
                if (!target.CanBeHit || Mathf.Abs(box.yMax - body.Bottom) > SameLevel + box.height)
                {
                    continue;
                }

                float distance = Mathf.Abs(box.center.x - body.Center.x);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = target;
                }
            }

            return best;
        }

        private void Refresh()
        {
            PlaySprites sprites = field.Sprites;
            Sprite frame;
            if (!hatched)
            {
                frame = clock.Loop(sprites.FxEgg, 6f);
            }
            else if (peckFlash > 0f)
            {
                frame = clock.Loop(sprites.ChickPeck, 12f);
            }
            else
            {
                frame = clock.Loop(sprites.ChickWalk, 10f);
            }

            view.Show(frame);
            view.Face(facing);
            view.Place(body.Feet);
        }
    }
}
