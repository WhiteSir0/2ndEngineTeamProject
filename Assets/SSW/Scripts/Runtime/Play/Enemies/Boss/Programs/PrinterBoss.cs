using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class PrinterBoss : ProgramBoss
    {
        private const int WindowWidth = 200;
        private static readonly Color Accent = new Color32(0xFF, 0xB0, 0x40, 0xFF);

        private readonly PrinterQueue queue;

        public PrinterBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, ProgramBossTexts.PrinterEntry, ProgramBossTexts.PrinterDefeat, ProgramBossTexts.PrinterIdleStatus, Accent))
        {
            queue = new PrinterQueue(View.Builder, View.ClientSize.x);
            SetMoves(PrinterAttacks.Create(field, this, queue, tier));
            SetCards(PrinterCards.Create(field, this, View.Size.y * 0.5f, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            queue.Tick(IsBroken || IsDefeated);
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(ProgramBossTexts.PrinterTitle, PixelIcons.Page, WindowWidth, PrinterQueue.Height, ProgramBossTexts.PrinterMenu, true);
        }
    }
}
