using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class CodeEditorBoss : ProgramBoss
    {
        private const int WindowWidth = 184;
        private static readonly Color Accent = new Color32(0x40, 0x80, 0xFF, 0xFF);

        private readonly CodePane pane;

        public CodeEditorBoss(Playfield field, string title, int maxHealth, int tier)
            : base(field, Spec(), new ProgramProfile(title, maxHealth, Mal.vsidle, Accent, field.Sprites.SingerBossIdle[0]))
        {
            pane = new CodePane(View.Builder, View.ClientSize.x);
            Vector2 breakpoint = (Vector2)View.ClientOffset + CodePane.BreakpointLocalCenter;
            Vector2 breakpointFromCenter = breakpoint - (Vector2)View.Size * 0.5f;
            SetMoves(CodeEditorAttacks.Create(field, this, pane, breakpoint, tier));
            SetCards(CodeEditorCards.Create(this, breakpointFromCenter, tier));
        }

        protected override void TickClient(float deltaTime)
        {
            pane.Tick(deltaTime, !IsDefeated && !IsBroken);
        }

        private static ProgramWindowSpec Spec()
        {
            return new ProgramWindowSpec(Mal.vswin, PixelIcons.Page, WindowWidth, CodePane.Height, Mal.vsmenu, true);
        }
    }
}
