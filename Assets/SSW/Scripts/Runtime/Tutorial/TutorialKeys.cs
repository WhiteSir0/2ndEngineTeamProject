using System;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine.InputSystem;

namespace SSW.Tutorial
{
    internal sealed class TutorialKeys : IPixelKeyHandler
    {
        private readonly PixelUi ui;
        private readonly AugmentDesktop programs;
        private readonly Action quitRequested;

        public TutorialKeys(PixelUi ui, AugmentDesktop programs, Action quitRequested)
        {
            this.ui = ui;
            this.programs = programs;
            this.quitRequested = quitRequested;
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
            else if (ProgramHotkeys.TryGetPressed(keyboard, out int program))
            {
                programs.Launch(program);
            }
        }
    }
}
