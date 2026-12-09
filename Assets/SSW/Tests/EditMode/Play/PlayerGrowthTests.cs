using System.Collections.Generic;
using NUnit.Framework;
using SSW.Play;

namespace SSW.Tests.Play
{
    public sealed class PlayerGrowthTests
    {
        [Test]
        public void BaseStats_FollowThePlanningTable()
        {
            PlayerStats stats = new PlayerStats();

            Assert.That(stats.MaxHealth, Is.EqualTo(50));
            Assert.That(stats.Attack, Is.EqualTo(10));
            Assert.That(stats.AttackSpeed, Is.EqualTo(1.2f));
            Assert.That(stats.JumpHeight, Is.EqualTo(3f));
            Assert.That(stats.Defense, Is.EqualTo(3));
            Assert.That(stats.SwingSeconds, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(stats.JumpSpeed, Is.EqualTo(315f).Within(0.5f));
        }

        [Test]
        public void Reduce_AppliesRatioThenDefenseAndNeverBelowOne()
        {
            PlayerStats stats = new PlayerStats { DamageReduction = 20f, Defense = 3 };

            Assert.That(stats.Reduce(10), Is.EqualTo(5));
            Assert.That(stats.Reduce(2), Is.EqualTo(1));
            stats.DamageReduction = 500f;
            Assert.That(stats.Reduce(100), Is.EqualTo(17));
        }

        [Test]
        public void EasyMode_DoublesHealthAndCutsDamageTaken()
        {
            PlayerStats stats = new PlayerStats { EasyMode = true };
            new UpgradeLoadout(new string[0]).Apply(stats);

            Assert.That(stats.MaxHealth, Is.EqualTo(PlayerStats.BaseMaxHealth * 2));
            Assert.That(stats.Reduce(23), Is.EqualTo(14));
            stats.EasyMode = false;
            new UpgradeLoadout(new string[0]).Apply(stats);
            Assert.That(stats.MaxHealth, Is.EqualTo(PlayerStats.BaseMaxHealth));
            Assert.That(stats.Reduce(23), Is.EqualTo(20));
        }

        [Test]
        public void Overclock_SpeedsUpTheSwingWithoutChangingTheBaseStat()
        {
            PlayerStats stats = new PlayerStats { AttackSpeedBonus = 0.3f };

            Assert.That(stats.AttackSpeed, Is.EqualTo(1.2f));
            Assert.That(stats.AttackInterval, Is.EqualTo(1f / 1.5f).Within(0.001f));
        }

        [Test]
        public void Experience_CostsMoreForEveryLevelGained()
        {
            Experience experience = new Experience(0, 0);

            Assert.That(experience.Needed, Is.EqualTo(5));
            Assert.That(experience.Add(4), Is.Zero);
            Assert.That(experience.Add(1), Is.EqualTo(1));
            Assert.That(experience.Needed, Is.EqualTo(7));
            Assert.That(experience.Add(16), Is.EqualTo(2));
            Assert.That(experience.Current, Is.Zero);
            Assert.That(experience.LevelsGained, Is.EqualTo(3));
        }

        [Test]
        public void Loadout_AddsPermanentAndDoubledTemporaryCards()
        {
            UpgradeCard paint = UpgradeCatalog.Find("paint");
            UpgradeLoadout loadout = new UpgradeLoadout(new List<string>());
            PlayerStats stats = new PlayerStats();

            loadout.Add(new UpgradeOffer(paint, false));
            loadout.Add(new UpgradeOffer(paint, true));
            loadout.Apply(stats);

            Assert.That(stats.Attack, Is.EqualTo(10 + 2 + 4));
            Assert.That(loadout.Picks(paint), Is.EqualTo(1));
            Assert.That(loadout.PermanentIds(), Is.EqualTo(new[] { "paint" }));
        }

        [Test]
        public void Synergy_TriggersForEveryTwoPermanentCardsOfACategory()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "discord", "kakaotalk" });
            PlayerStats stats = new PlayerStats();

            loadout.Apply(stats);

            Assert.That(loadout.SynergyTier(UpgradeCategory.Social), Is.EqualTo(1));
            Assert.That(stats.AttackSpeed, Is.EqualTo(1.2f + 0.12f + 0.04f + 0.15f).Within(0.001f));
            Assert.That(stats.MaxHealth, Is.EqualTo(56));
            Assert.That(stats.ChainCount, Is.EqualTo(1));
            Assert.That(stats.PingShotTier, Is.EqualTo(1));
        }

        [Test]
        public void Synergy_IgnoresTemporaryCardsAndStopsAtTheTopTier()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "paint", "paint", "paint", "paint", "paint", "paint" });
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Find("discord"), true));
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Find("kakaotalk"), true));

            Assert.That(loadout.SynergyTier(UpgradeCategory.Media), Is.EqualTo(UpgradeCatalog.MaxSynergyTier));
            Assert.That(loadout.SynergyTier(UpgradeCategory.Social), Is.Zero);
        }

        [Test]
        public void Restore_DropsTemporaryCardsAndUnknownIds()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "notepad", "removed-card" });
            loadout.Add(new UpgradeOffer(UpgradeCatalog.Find("notion"), true));
            PlayerStats stats = new PlayerStats();

            loadout.Restore(loadout.PermanentIds());
            loadout.Apply(stats);

            Assert.That(loadout.Permanent.Count, Is.EqualTo(1));
            Assert.That(stats.Defense, Is.EqualTo(4));
            Assert.That(stats.MaxHealth, Is.EqualTo(50));
        }

        [Test]
        public void Deck_OffersDistinctCardsAndNeverTemporaryInstantOnes()
        {
            UpgradeDeck deck = new UpgradeDeck(new System.Random(7));
            UpgradeLoadout owned = new UpgradeLoadout(new List<string>());
            for (int round = 0; round < 50; round++)
            {
                List<UpgradeOffer> offers = deck.Draw(3, owned);

                Assert.That(offers.Count, Is.EqualTo(3));
                Assert.That(offers[0].Card, Is.Not.SameAs(offers[1].Card));
                Assert.That(offers[1].Card, Is.Not.SameAs(offers[2].Card));
                Assert.That(offers[0].Card, Is.Not.SameAs(offers[2].Card));
                foreach (UpgradeOffer offer in offers)
                {
                    Assert.That(offer.Card.IsInstant && offer.IsTemporary, Is.False);
                }
            }
        }

        [Test]
        public void Threat_ScalesEnemyHealthAndDamage()
        {
            EnemyThreat threat = new EnemyThreat(1.5f, 1.3f, 1.2f);

            Assert.That(threat.Health(20), Is.EqualTo(30));
            Assert.That(threat.Damage(10), Is.EqualTo(13));
            Assert.That(threat.Tempo, Is.EqualTo(1.2f));
            Assert.That(EnemyThreat.Normal.Health(20), Is.EqualTo(20));
            Assert.That(EnemyThreat.Normal.Tempo, Is.EqualTo(1f));
        }

        [Test]
        public void Catalog_HasUniqueIdsAndEveryCategory()
        {
            HashSet<string> ids = new HashSet<string>();
            HashSet<UpgradeCategory> categories = new HashSet<UpgradeCategory>();
            foreach (UpgradeCard card in UpgradeCatalog.All)
            {
                Assert.That(ids.Add(card.Id), Is.True, card.Id);
                categories.Add(card.Category);
            }

            Assert.That(categories.Count, Is.EqualTo(System.Enum.GetValues(typeof(UpgradeCategory)).Length));
        }

        [Test]
        public void Loadout_AppliesWeaponEvolutionsAndSynergyBehaviors()
        {
            UpgradeLoadout loadout = new UpgradeLoadout(new[] { "paint", "spotify", "chrome", "edge" });
            PlayerStats stats = new PlayerStats();

            loadout.Apply(stats);

            Assert.That(stats.BonusShots, Is.EqualTo(1));
            Assert.That(stats.PierceCount, Is.EqualTo(1));
            Assert.That(stats.HomingStrength, Is.GreaterThan(0f));
            Assert.That(stats.DashCooldownScale, Is.LessThan(1f));
            Assert.That(stats.SplashRadius, Is.GreaterThan(0f));
            Assert.That(stats.DashBombTier, Is.EqualTo(1));
        }
    }
}
