using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SSW.Title.Settings
{
    [DefaultExecutionOrder(100)]
    internal sealed class PropertySheetKeys : MonoBehaviour
    {
        private PixelUi ui;
        private OsWindow window;
        private PixelTabControl tabs;
        private Action<int> select;

        public static void Attach(PixelUi ui, OsWindow window, PixelTabControl tabs, Action<int> select)
        {
            PropertySheetKeys keys = window.gameObject.AddComponent<PropertySheetKeys>();
            keys.ui = ui;
            keys.window = window;
            keys.tabs = tabs;
            keys.select = select;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.tabKey.wasPressedThisFrame || !keyboard.ctrlKey.isPressed)
            {
                return;
            }

            if (ui.Windows.ActiveWindow != window || ui.Menus.IsOpen)
            {
                return;
            }

            int count = tabs.PageCount;
            int direction = keyboard.shiftKey.isPressed ? -1 : 1;
            window.Focus.Focus(tabs);
            select(((tabs.SelectedIndex + direction) % count + count) % count);
        }
    }
}
