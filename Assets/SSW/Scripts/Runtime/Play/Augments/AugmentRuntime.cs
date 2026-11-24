using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class AugmentRuntime : IDisposable
    {
        private const float ShockwaveRadius = 72f;
        private const float ShockwavePush = 230f;

        private readonly Playfield field;
        private readonly List<AugmentInfo> installed = new List<AugmentInfo>(4);
        private readonly ActorView aura;
        private FrameClock auraClock;
        private float overclockTime;

        public AugmentRuntime(Playfield field)
        {
            this.field = field;
            aura = ActorView.Centered(field.ActorRoot, "OverclockAura");
            aura.SetVisible(false);
        }

        public event Action<AugmentInfo> Activated;

        public AugmentCooldowns Cooldowns { get; } = new AugmentCooldowns();
        public IReadOnlyList<AugmentInfo> Installed => installed;
        public bool IsOverclocked => overclockTime > 0f;

        public void Install(AugmentInfo info)
        {
            if (!installed.Contains(info))
            {
                installed.Add(info);
            }
        }

        public bool TryActivate(AugmentInfo info)
        {
            if (!Cooldowns.IsReady(info.Kind) || field.Player.Health.IsDead)
            {
                return false;
            }

            Cooldowns.Start(info);
            switch (info.Kind)
            {
                case AugmentKind.Shockwave:
                    Shockwave();
                    break;
                case AugmentKind.Overclock:
                    Overclock(info.Duration);
                    break;
            }

            Activated?.Invoke(info);
            return true;
        }

        public void Tick(float deltaTime)
        {
            Cooldowns.Tick(deltaTime);
            if (overclockTime <= 0f)
            {
                return;
            }

            overclockTime -= deltaTime;
            auraClock.Advance(deltaTime);
            aura.Show(auraClock.Loop(field.Sprites.FxOverclock, 14f));
            aura.Place(field.Player.Body.Center + new Vector2(0f, -4f));
            if (overclockTime <= 0f)
            {
                field.Player.AttackDuration = PlayerTuning.AttackDuration;
                aura.SetVisible(false);
            }
        }

        public void Dispose()
        {
            aura.Destroy();
        }

        private void Shockwave()
        {
            Vector2 center = field.Player.Body.Center;
            field.Effects.Play(field.Sprites.FxShockwave, center, 16f);
            field.Play(UiSound.Shockwave);
            field.HitStop(0.08f);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                Vector2 offset = target.Hurtbox.center - center;
                if (!target.CanBeHit || offset.magnitude > ShockwaveRadius)
                {
                    continue;
                }

                Vector2 push = new Vector2(Mathf.Sign(offset.x == 0f ? 1f : offset.x) * ShockwavePush, -140f);
                target.TakeHit(new Hit(1, center, push));
            }
        }

        private void Overclock(float duration)
        {
            overclockTime = duration;
            field.Player.AttackDuration = PlayerTuning.OverclockedAttackDuration;
            auraClock.Reset();
            aura.SetVisible(true);
            field.Play(UiSound.PowerUp);
        }
    }
}
