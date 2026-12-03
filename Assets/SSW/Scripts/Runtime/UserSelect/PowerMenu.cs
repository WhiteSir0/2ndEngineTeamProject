using System;
using SSW.Core.Settings;
using SSW.PixelUI;
using SSW.Shell;
using UnityEngine;

namespace SSW.UserSelect
{
    internal sealed class PowerMenu : IDisposable
    {
        private const int MenuMinWidth = 150;

        private readonly PixelUi ui;
        private readonly VolumePopup volume;
        private readonly PixelButton button;
        private readonly Action logoffRequested;
        private readonly Action shutdownRequested;
        private RectInt bounds;

        public PowerMenu(PixelUi ui, SettingsService settings, PixelBuilder parent, Action logoffRequested, Action shutdownRequested)
        {
            this.ui = ui;
            this.logoffRequested = logoffRequested;
            this.shutdownRequested = shutdownRequested;
            volume = new VolumePopup(ui, settings);
            Sprite icon = ui.Theme.Icon(PixelIcons.Shutdown, PixelIconSize.Small);
            button = parent.Button(new RectInt(0, 0, UserSelectLayout.PowerWidth, UserSelectLayout.PowerHeight), string.Empty, Toggle, icon);
            parent.WithTooltip(button, UserSelectTexts.PowerTip);
        }

        public void Place(RectInt rect)
        {
            bounds = rect;
            PixelNode.Place((RectTransform)button.transform, rect);
            Close();
        }

        public void Toggle()
        {
            if (ui.Menus.IsOpen)
            {
                ui.Menus.CloseAll();
                return;
            }

            volume.Close();
            PopupMenuItem[] items =
            {
                PopupMenuItem.Command(UserSelectTexts.VolumeItem, OpenVolume, SmallIcon(PixelIcons.Sound)),
                PopupMenuItem.Separator(),
                PopupMenuItem.Command(UserSelectTexts.LogoffItem, logoffRequested, SmallIcon(PixelIcons.Keys)),
                PopupMenuItem.Command(UserSelectTexts.ShutdownItem, shutdownRequested, SmallIcon(PixelIcons.Shutdown))
            };

            button.IsLatched = true;
            ui.Menus.OpenAbove(items, bounds, new PopupMenuOptions { MinWidth = MenuMinWidth }, Unlatch);
        }

        public void Close()
        {
            volume.Close();
            if (ui.Menus.IsOpen)
            {
                ui.Menus.CloseAll();
            }
        }

        public void Dispose()
        {
            Close();
        }

        private void OpenVolume()
        {
            volume.Toggle(bounds);
        }

        private void Unlatch()
        {
            if (button != null)
            {
                button.IsLatched = false;
            }
        }

        private Sprite SmallIcon(string name)
        {
            return ui.Theme.Icon(name, PixelIconSize.Small);
        }
    }
}
