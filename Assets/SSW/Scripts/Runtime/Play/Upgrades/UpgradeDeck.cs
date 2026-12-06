using System;
using System.Collections.Generic;

namespace SSW.Play
{
    public sealed class UpgradeDeck
    {
        private const double TemporaryChance = 0.3;
        private const int RareWeight = 1;
        private const int CommonWeight = 3;

        private readonly Random random;

        public UpgradeDeck(Random random)
        {
            this.random = random;
        }

        public List<UpgradeOffer> Draw(int count, UpgradeLoadout owned)
        {
            List<UpgradeCard> pool = new List<UpgradeCard>(UpgradeCatalog.All.Count);
            foreach (UpgradeCard card in UpgradeCatalog.All)
            {
                if (!owned.IsMaxed(card))
                {
                    pool.Add(card);
                }
            }

            List<UpgradeOffer> offers = new List<UpgradeOffer>(count);
            while (offers.Count < count && pool.Count > 0)
            {
                UpgradeCard card = Pick(pool);
                pool.Remove(card);
                offers.Add(new UpgradeOffer(card, !card.IsInstant && random.NextDouble() < TemporaryChance));
            }

            return offers;
        }

        private UpgradeCard Pick(List<UpgradeCard> pool)
        {
            int total = 0;
            foreach (UpgradeCard card in pool)
            {
                total += card.IsRare ? RareWeight : CommonWeight;
            }

            int roll = random.Next(total);
            foreach (UpgradeCard card in pool)
            {
                roll -= card.IsRare ? RareWeight : CommonWeight;
                if (roll < 0)
                {
                    return card;
                }
            }

            return pool[pool.Count - 1];
        }
    }
}
