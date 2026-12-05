using System;
using SSW.Core.Audio;

namespace SSW.Stage
{
    internal sealed class ShopOffer
    {
        private readonly Func<string> blockedReason;
        private readonly Func<bool> buy;

        public ShopOffer(string title, string name, string iconName, string summary, int cost, string actionLabel, UiSound boughtSound, Func<string> blockedReason, Func<bool> buy)
        {
            Title = title;
            Name = name;
            IconName = iconName;
            Summary = summary;
            Cost = cost;
            ActionLabel = actionLabel;
            BoughtSound = boughtSound;
            this.blockedReason = blockedReason;
            this.buy = buy;
        }

        public string Title { get; }
        public string Name { get; }
        public string IconName { get; }
        public string Summary { get; }
        public int Cost { get; }
        public string ActionLabel { get; }
        public UiSound BoughtSound { get; }
        public string BlockedReason => blockedReason();

        public bool TryBuy()
        {
            return buy();
        }
    }
}
