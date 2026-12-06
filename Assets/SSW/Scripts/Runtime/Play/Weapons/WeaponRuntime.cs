using System;
using System.Collections.Generic;

namespace SSW.Play
{
    public sealed class WeaponRuntime : IDisposable
    {
        private readonly Playfield field;
        private readonly UpgradeLoadout loadout;
        private readonly IAutoWeapon[] weapons;
        private readonly List<IAutoWeapon> active = new List<IAutoWeapon>(4);

        public WeaponRuntime(Playfield field, UpgradeLoadout loadout)
        {
            this.field = field;
            this.loadout = loadout;
            weapons = new IAutoWeapon[]
            {
                new LaserPointer(field, UpgradeCatalog.Pointer),
                new FloppyOrbit(field, UpgradeCatalog.Floppy),
                new PingPulse(field, UpgradeCatalog.Ping),
                new MailLauncher(field, UpgradeCatalog.Mail)
            };
            loadout.Changed += Refresh;
            Refresh();
        }

        public IAutoWeapon Find(UpgradeCard card)
        {
            foreach (IAutoWeapon weapon in weapons)
            {
                if (weapon.Card == card)
                {
                    return weapon;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(card), card.Id, null);
        }

        public void Tick(float deltaTime)
        {
            VirusPlayer player = field.Player;
            bool armed = player.ControlsEnabled && !player.Health.IsDead && !player.IsAsleep;
            for (int i = 0; i < active.Count; i++)
            {
                active[i].Tick(deltaTime, armed);
            }
        }

        public void Reset()
        {
            foreach (IAutoWeapon weapon in weapons)
            {
                weapon.Reset();
            }
        }

        public void Dispose()
        {
            loadout.Changed -= Refresh;
            foreach (IAutoWeapon weapon in weapons)
            {
                weapon.Dispose();
            }
        }

        private void Refresh()
        {
            float cooldownScale = loadout.WeaponCooldownScale;
            active.Clear();
            foreach (IAutoWeapon weapon in weapons)
            {
                int level = loadout.WeaponLevel(weapon.Card);
                weapon.Configure(level, cooldownScale);
                if (level > 0)
                {
                    active.Add(weapon);
                }
            }
        }
    }
}
