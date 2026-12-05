using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Hatchling : IPlayActor
    {
        private const float HatchSeconds = 0.55f;
        private const float IdleLifeSeconds = 5f;
        private const float FlySpeed = 165f;
        private const float PeckRange = 14f;
        private const float PeckInterval = 0.35f;
        private const int MaxPecks = 4;
        private const float PeckPower = 0.7f;
        private const float HaloDiameter = 28f;
        private static readonly Color HaloColor = new Color32(0xFF, 0xD8, 0x48, 0xB3);

        private readonly Playfield field;
        private readonly PlatformBody body = new PlatformBody(new Vector2(10f, 10f))
        {
            FreeFlight = true,
            GravityScale = 0f
        };
        private readonly ActorView view;
        private readonly FxView halo;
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
            halo = field.Fx.Create(PixelFxShape.Halo, "HatchlingHalo");
            halo.SetSize(HaloDiameter);
            halo.SetColor(HaloColor);
            field.Track(body);
            Refresh();
        }

        public bool IsFinished { get; private set; }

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
            if (hatched && (pecks >= MaxPecks || age >= IdleLifeSeconds * 1.5f))
            {
                field.Effects.Play(field.Sprites.FxPoof, body.Center, 20f);
                IsFinished = true;
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            field.Untrack(body);
            halo.Destroy();
            view.Destroy();
        }

        private void Chase()
        {
            IHittable target = FindTarget();
            if (target == null)
            {
                body.Velocity = Vector2.zero;
                return;
            }

            Vector2 toTarget = target.Hurtbox.center - body.Center;
            if (Mathf.Abs(toTarget.x) > 1f)
            {
                facing = toTarget.x >= 0f ? 1 : -1;
            }

            float dist = toTarget.magnitude;
            if (dist > PeckRange)
            {
                body.Velocity = toTarget / dist * FlySpeed;
                return;
            }

            body.Velocity = Vector2.zero;
            if (peckTimer > 0f)
            {
                return;
            }

            peckTimer = PeckInterval;
            peckFlash = 0.18f;
            pecks++;
            Vector2 dir = dist > 0.01f ? toTarget / dist : new Vector2(facing, 0f);
            target.TakeHit(new Hit(field.Player.Stats.Scaled(PeckPower), body.Center, dir * 80f, 5f));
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
                if (!(target is IEnemy) || !target.CanBeHit || (target is IBoss boss && boss.IsGuarded))
                {
                    continue;
                }

                float distance = (target.Hurtbox.center - body.Center).sqrMagnitude;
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
            halo.Place(body.Center);
        }
    }
}
