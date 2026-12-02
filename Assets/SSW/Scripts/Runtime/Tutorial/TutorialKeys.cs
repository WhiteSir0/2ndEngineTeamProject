using System;
using SSW.PixelUI;
using UnityEngine.InputSystem;

namespace SSW.Tutorial
{
    internal sealed class TutorialKeys : IPixelKeyHandler
    {
        private readonly PixelUi ui;
        private readonly Action quitRequested;

        public TutorialKeys(PixelUi ui, Action quitRequested)
        {
            this.ui = ui;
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
        }
    }
}
