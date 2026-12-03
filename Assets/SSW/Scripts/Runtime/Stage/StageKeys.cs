using System;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine.InputSystem;

namespace SSW.Stage
{
    internal sealed class StageKeys : IPixelKeyHandler
    {
        private readonly PixelUi ui;
        private readonly AugmentDesktop programs;
        private readonly Action quitRequested;
        private readonly Action statsRequested;

        public StageKeys(PixelUi ui, AugmentDesktop programs, Action quitRequested, Action statsRequested)
        {
            this.ui = ui;
            this.programs = programs;
            this.quitRequested = quitRequested;
            this.statsRequested = statsRequested;
        }

        public void HandleKeys(Keyboard keyboard)
        {
            if (ui.Windows.HasModal)
            {
                ui.Windows.HandleKeys(keyboard);
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                quitRequested();
            }
            else if (keyboard.tabKey.wasPressedThisFrame)
            {
                statsRequested();
            }
            else if (ProgramHotkeys.TryGetPressed(keyboard, out int program))
            {
                programs.Launch(program);
            }
        }
    }
}
