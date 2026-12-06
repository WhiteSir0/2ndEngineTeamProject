using System.Collections.Generic;
using NUnit.Framework;
using SSW.Play;

namespace SSW.Tests.Play
{
    public sealed class WeaponLoadoutTests
    {
        [Test]
        public void WeaponLevel_StacksPicksAndDoubledTrialsUpToTheCap()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "pointer", "pointer" });

            Assert.That(loadout.WeaponLevel(UpgradeCatalog.Pointer), Is.EqualTo(2));
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Pointer, true));
            Assert.That(loadout.WeaponLevel(UpgradeCatalog.Pointer), Is.EqualTo(4));
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Pointer, true));
            Assert.That(loadout.WeaponLevel(UpgradeCatalog.Pointer), Is.EqualTo(UpgradeCatalog.MaxWeaponLevel));
            Assert.That(loadout.WeaponLevel(UpgradeCatalog.Mail), Is.Zero);
        }

        [Test]
        public void WeaponCards_LeavePlayerStatsUntouched()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "pointer", "floppy", "ping", "mail" });
            PlayerStats stats = new PlayerStats();

            loadout.Apply(stats);

            Assert.That(stats.Attack, Is.EqualTo(PlayerStats.BaseAttack));
            Assert.That(stats.MaxHealth, Is.EqualTo(PlayerStats.BaseMaxHealth));
            Assert.That(stats.AttackSpeed, Is.EqualTo(PlayerStats.BaseAttackSpeed));
        }

        [Test]
        public void ToolSynergy_CutsWeaponCooldownsPerTier()
        {
            Assert.That(new UpgradeLoadout(new[] { "pointer" }).WeaponCooldownScale, Is.EqualTo(1f));
            Assert.That(new UpgradeLoadout(new[] { "pointer", "ping" }).WeaponCooldownScale, Is.EqualTo(0.8f).Within(0.001f));
            Assert.That(new UpgradeLoadout(new[] { "pointer", "ping", "mail", "floppy" }).WeaponCooldownScale, Is.EqualTo(0.6f).Within(0.001f));
        }

        [Test]
        public void Deck_StopsOfferingWeaponsAtMaxLevel()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "ping", "ping", "ping", "ping", "ping", "paint", "paint", "paint", "paint", "paint" });
            UpgradeDeck deck = new UpgradeDeck(new System.Random(3));
            for (int round = 0; round < 80; round++)
            {
                foreach (UpgradeOffer offer in deck.Draw(3, loadout))
                {
                    Assert.That(offer.Card, Is.Not.SameAs(UpgradeCatalog.Ping));
                }
            }

            Assert.That(loadout.IsMaxed(UpgradeCatalog.Ping), Is.True);
            Assert.That(loadout.IsMaxed(UpgradeCatalog.Mail), Is.False);
            Assert.That(loadout.IsMaxed(UpgradeCatalog.Find("paint")), Is.False);
        }

        [Test]
        public void Changed_FiresWhenCardsAreInstalledOrRestored()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new List<string>());
            int changes = 0;
            loadout.Changed += () => changes++;

            loadout.Add(new UpgradeOffer(UpgradeCatalog.Floppy, false));
            loadout.Restore(loadout.PermanentIds());

            Assert.That(changes, Is.EqualTo(2));
        }

        [Test]
        public void CollectApps_ListsWeaponsFirstOncePerCardWithoutInstantCards()
        {
            UpgradeCard paint = UpgradeCatalog.Find("paint");
            UpgradeCard notion = UpgradeCatalog.Find("notion");
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "paint", "weather", "mail", "paint", "pointer" });
            loadout.Add(new UpgradeOffer(notion, true));
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Mail, true));
            List<UpgradeCard> apps = new List<UpgradeCard>();

            loadout.CollectApps(apps);

            Assert.That(apps, Is.EqualTo(new[] { UpgradeCatalog.Mail, UpgradeCatalog.Pointer, paint, notion }));
            Assert.That(loadout.Installs(paint), Is.EqualTo(2));
            Assert.That(loadout.TrialPicks(notion), Is.EqualTo(1));
            Assert.That(loadout.TrialPicks(paint), Is.Zero);
            Assert.That(loadout.WeaponLevel(UpgradeCatalog.Mail), Is.EqualTo(3));
        }

        [Test]
        public void CollectApps_DropsTrialOnlyAppsAfterRestore()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "floppy" });
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Ping, true));
            List<UpgradeCard> apps = new List<UpgradeCard>();

            loadout.Restore(loadout.PermanentIds());
            loadout.CollectApps(apps);

            Assert.That(apps, Is.EqualTo(new[] { UpgradeCatalog.Floppy }));
            Assert.That(loadout.WeaponLevel(UpgradeCatalog.Ping), Is.Zero);
        }

        [Test]
        public void WeaponLevels_UnlockExtraShotsAtTheirThresholds()
        {
            Assert.That(LaserPointer.BeamsAt(1), Is.EqualTo(1));
            Assert.That(LaserPointer.BeamsAt(3), Is.EqualTo(2));
            Assert.That(LaserPointer.BeamsAt(5), Is.EqualTo(3));
            Assert.That(LaserPointer.IntervalAt(1), Is.EqualTo(2.4f).Within(0.001f));
            Assert.That(LaserPointer.IntervalAt(5), Is.EqualTo(1.6f).Within(0.001f));
            Assert.That(FloppyOrbit.DisksAt(5), Is.EqualTo(4));
            Assert.That(MailLauncher.EnvelopesAt(5), Is.EqualTo(3));
            Assert.That(PingPulse.RadiusAt(5), Is.EqualTo(130f).Within(0.001f));
        }
    }
}
