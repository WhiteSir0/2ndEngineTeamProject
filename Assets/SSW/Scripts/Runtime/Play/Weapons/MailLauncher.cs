using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class MailLauncher : IAutoWeapon
    {
        private const float Interval = 2.8f;
        private const int MaxEnvelopes = 3;
        private const float SeekRange = 360f;
        private const float SpreadDegrees = 25f;
        private const float DirectPower = 0.9f;
        private const float SplashPower = 0.5f;

        private readonly Playfield field;
        private WeaponTimer timer;
        private int envelopes;

        public MailLauncher(Playfield field, UpgradeCard card)
        {
            this.field = field;
            Card = card;
        }

        public UpgradeCard Card { get; }
        public float CooldownRatio => timer.Ratio;

        public static int EnvelopesAt(int level)
        {
            return Mathf.Min(level, MaxEnvelopes);
        }

        public void Configure(int level, float cooldownScale)
        {
            envelopes = EnvelopesAt(level);
            timer.SetInterval(Interval * cooldownScale);
        }

        public void Tick(float deltaTime, bool armed)
        {
            timer.Tick(deltaTime);
            if (!armed || !timer.IsReady)
            {
                return;
            }

            Vector2 origin = field.Player.Body.Center;
            IHittable target = WeaponTargets.Nearest(field.Targets, origin, SeekRange);
            if (target == null)
            {
                return;
            }

            timer.Restart();
            Launch(origin, target);
        }

        public void Reset()
        {
            timer.Clear();
        }

        public void Dispose()
        {
        }

        private void Launch(Vector2 origin, IHittable target)
        {
            Vector2 aim = (target.Hurtbox.center - origin).normalized;
            PlayerStats stats = field.Player.Stats;
            int direct = stats.Scaled(DirectPower);
            int splash = stats.Scaled(SplashPower);
            for (int i = 0; i < envelopes; i++)
            {
                field.Spawn(new MailBomb(field, origin, WeaponTargets.Spread(aim, i, envelopes, SpreadDegrees), target, direct, splash));
            }

            field.Play(UiSound.Drop);
        }
    }
}
