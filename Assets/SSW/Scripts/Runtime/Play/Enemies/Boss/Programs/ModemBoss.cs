using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class ModemBoss : ProgramBoss
    {
        private const int WindowWidth = 184;
        private static readonly Color Accent = new Color32(0x40, 0xFF, 0x80, 0xFF);

        private readonly ModemPanel panel;

        public ModemBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, ProgramBossTexts.ModemEntry, ProgramBossTexts.ModemDefeat, ProgramBossTexts.ModemIdleStatus, Accent))
        {
            panel = new ModemPanel(View.Builder, View.ClientSize.x);
            SetMoves(ModemAttacks.Create(field, this, panel, tier));
            SetCards(ModemCards.Create(this, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            int baud = Mathf.Clamp(Mathf.FloorToInt((1f - HealthRatio) * ProgramBossTexts.ModemBauds.Length), 0, ProgramBossTexts.ModemBauds.Length - 1);
            panel.Tick(Age, baud, IsAttacking || IsCardActive, IsBroken || IsDefeated);
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(ProgramBossTexts.ModemTitle, PixelIcons.Network, WindowWidth, ModemPanel.Height, Array.Empty<string>(), false);
        }
    }
}
