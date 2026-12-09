using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class LaserPointer : IAutoWeapon
    {
        private const float BaseInterval = 2.4f;
        private const float IntervalPerLevel = 0.2f;
        private const float Length = 520f;
        private const float HalfThickness = 3f;
        private const float BeamThickness = 2f;
        private const float FlashSeconds = 0.15f;
        private const float BasePower = 0.8f;
        private const float PowerPerLevel = 0.25f;
        private const float SpreadDegrees = 12f;
        private const float MuzzleOffset = 6f;
        private const float Knockback = 80f;
        private const float Overload = 4f;
        private const float HitFramesPerSecond = 20f;
        private const int TwinLevel = 3;
        private const int TripleLevel = 5;
        private const int MaxBeams = 3;
        private static readonly Color BeamColor = new Color32(0xFF, 0x2A, 0x2A, 0xFF);

        private readonly Playfield field;
        private readonly BeamView[] beams = new BeamView[MaxBeams];
        private readonly Vector2[] starts = new Vector2[MaxBeams];
        private readonly Vector2[] ends = new Vector2[MaxBeams];
        private WeaponTimer timer;
        private int level;
        private int shown;
        private float flash;

        public LaserPointer(Playfield field, UpgradeCard card)
        {
            this.field = field;
            Card = card;
            for (int i = 0; i < MaxBeams; i++)
            {
                beams[i] = new BeamView(field.Fx, "PointerBeam");
            }
        }

        public UpgradeCard Card { get; }
        public float CooldownRatio => timer.Ratio;

        public static float IntervalAt(int level)
        {
            return BaseInterval - IntervalPerLevel * (level - 1);
        }

        public static int BeamsAt(int level)
        {
            if (level >= TripleLevel)
            {
                return 3;
            }

            return level >= TwinLevel ? 2 : 1;
        }

        public void Configure(int level, float cooldownScale)
        {
            this.level = level;
            timer.SetInterval(IntervalAt(level) * cooldownScale);
            Hide();
        }

        public void Tick(float deltaTime, bool armed)
        {
            timer.Tick(deltaTime);
            if (flash > 0f)
            {
                Fade(deltaTime);
            }

            if (!armed || !timer.IsReady)
            {
                return;
            }

            Vector2 origin = field.Player.Body.Center;
            IHittable target = WeaponTargets.Nearest(field.Targets, origin, Length);
            if (target == null)
            {
                return;
            }

            timer.Restart();
            Fire(origin, (target.Hurtbox.center - origin).normalized);
        }

        public void Reset()
        {
            timer.Clear();
            Hide();
        }

        public void Dispose()
        {
            foreach (BeamView beam in beams)
            {
                beam.Destroy();
            }
        }

        private void Fire(Vector2 origin, Vector2 aim)
        {
            int damage = field.Player.Stats.Scaled(BasePower + PowerPerLevel * level);
            shown = BeamsAt(level);
            for (int i = 0; i < shown; i++)
            {
                Vector2 direction = WeaponTargets.Spread(aim, i, shown, SpreadDegrees);
                starts[i] = origin + direction * MuzzleOffset;
                ends[i] = starts[i] + direction * Length;
                Strike(starts[i], ends[i], direction, damage);
            }

            flash = FlashSeconds;
            Draw(1f);
            field.Play(UiSound.Shoot);
        }

        private void Strike(Vector2 from, Vector2 to, Vector2 direction, int damage)
        {
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (target.CanBeHit && BeamMath.SegmentHitsRect(from, to, target.Hurtbox, HalfThickness))
                {
                    target.TakeHit(new Hit(damage, from, direction * Knockback, Overload));
                    field.Effects.Play(field.Sprites.FxHit, target.Hurtbox.center, HitFramesPerSecond);
                }
            }
        }

        private void Fade(float deltaTime)
        {
            flash -= deltaTime;
            if (flash <= 0f)
            {
                Hide();
                return;
            }

            Draw(flash / FlashSeconds);
        }

        private void Draw(float alpha)
        {
            Color color = new Color(BeamColor.r, BeamColor.g, BeamColor.b, alpha);
            for (int i = 0; i < shown; i++)
            {
                beams[i].Show(starts[i], ends[i], BeamThickness, color);
            }
        }

        private void Hide()
        {
            flash = 0f;
            foreach (BeamView beam in beams)
            {
                beam.Hide();
            }
        }
    }
}
