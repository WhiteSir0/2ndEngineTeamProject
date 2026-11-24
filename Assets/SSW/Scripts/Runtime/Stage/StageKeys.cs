using System;
using SSW.PixelUI;
using UnityEngine.InputSystem;

namespace SSW.Stage
{
    internal sealed class StageKeys : IPixelKeyHandler
    {
        private readonly PixelUi ui;
        private readonly Action quitRequested;

        public StageKeys(PixelUi ui, Action quitRequested)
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
