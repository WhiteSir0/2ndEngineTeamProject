using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class RiderIdeBoss : ProgramBoss
    {
        private const int WindowWidth = 184;
        private static readonly Color Accent = new Color32(0xFF, 0xD8, 0x40, 0xFF);

        private readonly RiderPanel panel;

        public RiderIdeBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, Mal.rideridle, Accent, field.Sprites.BearBossIdle[0]))
        {
            panel = new RiderPanel(View.Builder, View.ClientSize.x);
            SetMoves(RiderIdeAttacks.Create(field, this, panel, tier));
            SetCards(RiderIdeCards.Create(this, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            int frames = Mal.frametimes.Length;
            int frame = Mathf.Clamp(Mathf.FloorToInt((1f - HealthRatio) * frames), 0, frames - 1);
            panel.SetClean(IsDefeated);
            panel.Tick(deltaTime, frame, IsAttacking || IsCardActive, IsBroken || IsDefeated);
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(Mal.riderwin, PixelIcons.Notepad, WindowWidth, RiderPanel.Height, Array.Empty<string>(), false);
        }
    }
}
