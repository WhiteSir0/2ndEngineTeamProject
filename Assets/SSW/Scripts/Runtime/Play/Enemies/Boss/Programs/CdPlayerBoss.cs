using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class CdPlayerBoss : ProgramBoss
    {
        private const int WindowWidth = 184;
        private static readonly Color Accent = new Color32(0xFF, 0x60, 0xC0, 0xFF);

        private readonly CdDeck deck;

        public CdPlayerBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, ProgramBossTexts.CdEntry, ProgramBossTexts.CdDefeat, ProgramBossTexts.CdIdleStatus, Accent))
        {
            deck = new CdDeck(View.Builder, View.ClientSize.x);
            Vector2 discOffset = (Vector2)View.ClientOffset + CdDeck.DiscLocalCenter;
            Vector2 discFromCenter = discOffset - (Vector2)View.Size * 0.5f;
            SetMoves(CdPlayerAttacks.Create(field, this, deck, discOffset, tier));
            SetCards(CdPlayerCards.Create(this, discFromCenter, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            deck.Tick(deltaTime, !IsDefeated && !IsBroken);
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(ProgramBossTexts.CdTitle, PixelIcons.DriveCd, WindowWidth, CdDeck.Height, ProgramBossTexts.CdMenu, true);
        }
    }
}
