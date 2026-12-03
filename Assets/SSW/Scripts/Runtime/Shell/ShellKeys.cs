using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SSW.Shell
{
    internal sealed class ShellKeys : IPixelKeyHandler
    {
        private readonly PixelUi ui;
        private readonly DesktopIcons icons;
        private readonly Action openStartMenu;
        private readonly Action shutdownRequested;

        public ShellKeys(PixelUi ui, DesktopIcons icons, Action openStartMenu, Action shutdownRequested)
        {
            this.ui = ui;
            this.icons = icons;
            this.openStartMenu = openStartMenu;
            this.shutdownRequested = shutdownRequested;
        }

        public void HandleKeys(Keyboard keyboard)
        {
            if (StartMenuPressed(keyboard))
            {
                openStartMenu();
                return;
            }

            OsWindow active = ui.Windows.ActiveWindow;
            if (keyboard.altKey.isPressed && keyboard.f4Key.wasPressedThisFrame && (active == null || !active.IsModal))
            {
                CloseOrShutdown(active);
                return;
            }

            if (active != null)
            {
                ui.Windows.HandleKeys(keyboard);
                return;
            }

            HandleDesktopKeys(keyboard);
        }

        private static bool StartMenuPressed(Keyboard keyboard)
        {
            return keyboard.leftMetaKey.wasPressedThisFrame
                || keyboard.rightMetaKey.wasPressedThisFrame
                || (keyboard.ctrlKey.isPressed && keyboard.escapeKey.wasPressedThisFrame);
        }

        private void CloseOrShutdown(OsWindow active)
        {
            if (active != null)
            {
                active.RequestClose();
                return;
            }

            shutdownRequested();
        }

        private void HandleDesktopKeys(Keyboard keyboard)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                icons.MoveSelection(Vector2Int.down);
            }
            else if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                icons.MoveSelection(Vector2Int.up);
            }
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                icons.MoveSelection(Vector2Int.left);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                icons.MoveSelection(Vector2Int.right);
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                icons.LaunchSelected();
            }
        }
    }
}
