using System;
using SSW.PixelUI;
using UnityEngine.InputSystem;

namespace SSW.UserSelect
{
    internal sealed class UserSelectKeys : IPixelKeyHandler
    {
        private readonly WindowManager windows;
        private readonly Action<int> moveHorizontal;
        private readonly Action<int> moveVertical;
        private readonly Action start;
        private readonly Action openPower;

        public UserSelectKeys(WindowManager windows, Action<int> moveHorizontal, Action<int> moveVertical, Action start, Action openPower)
        {
            this.windows = windows;
            this.moveHorizontal = moveHorizontal;
            this.moveVertical = moveVertical;
            this.start = start;
            this.openPower = openPower;
        }

        public bool Enabled { get; set; } = true;

        public void HandleKeys(Keyboard keyboard)
        {
            if (windows.ActiveWindow != null)
            {
                windows.HandleKeys(keyboard);
                return;
            }

            if (Enabled)
            {
                HandleScreenKeys(keyboard);
            }
        }

        private void HandleScreenKeys(Keyboard keyboard)
        {
            if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                moveHorizontal(-1);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                moveHorizontal(1);
            }
            else if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                moveVertical(-1);
            }
            else if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                moveVertical(1);
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame)
            {
                start();
            }
            else if (keyboard.escapeKey.wasPressedThisFrame)
            {
                openPower();
            }
        }
    }
}
