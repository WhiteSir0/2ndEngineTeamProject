using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class DefragBoss : ProgramBoss
    {
        private const int WindowWidth = 184;
        private const int ClientHeight = 74;
        private const int LabelTop = 47;
        private const int BarTop = 60;
        private const int BarHeight = 14;
        private static readonly Color Accent = new Color32(0x00, 0xC0, 0xC0, 0xFF);

        private readonly DefragGrid grid;
        private readonly PixelLabel progressLabel;
        private readonly PixelProgressBar progressBar;
        private int shownPercent = -1;

        public DefragBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, ProgramBossTexts.DefragEntry, ProgramBossTexts.DefragDefeat, ProgramBossTexts.DefragIdleStatus, Accent))
        {
            PixelBuilder builder = View.Builder;
            int width = View.ClientSize.x;
            grid = new DefragGrid(builder, 0, 0);
            progressLabel = builder.Label(new RectInt(0, LabelTop, width, 12), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            progressBar = builder.ProgressBar(new RectInt(0, BarTop, width, BarHeight));
            SetMoves(DefragAttacks.Create(field, this, grid, tier));
            SetCards(DefragCards.Create(field, this, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            if (!IsDefeated)
            {
                grid.Tick(deltaTime);
            }

            int percent = Mathf.FloorToInt((1f - HealthRatio) * 100f);
            if (percent == shownPercent)
            {
                return;
            }

            shownPercent = percent;
            progressLabel.SetText(ProgramLabels.DefragPercent(percent));
            progressBar.SetValue(1f - HealthRatio);
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(ProgramBossTexts.DefragTitle, PixelIcons.DriveHdd, WindowWidth, ClientHeight, Array.Empty<string>(), false);
        }
    }
}
