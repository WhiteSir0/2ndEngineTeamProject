using System;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Title.Settings
{
    public sealed class SettingsDialog : IDisposable
    {
        private readonly PixelUi ui;
        private readonly SettingsService settings;
        private SettingsSheet sheet;

        public SettingsDialog(PixelUi ui, SettingsService settings)
        {
            this.ui = ui;
            this.settings = settings;
        }

        public void Open(RectInt? zoomFrom = null)
        {
            if (sheet != null)
            {
                sheet.Attract();
                return;
            }

            sheet = new SettingsSheet(ui, settings, ForgetSheet);
            sheet.Show(zoomFrom);
        }

        public void Dispose()
        {
            if (sheet == null)
            {
                return;
            }

            SettingsSheet open = sheet;
            sheet = null;
            open.Abandon();
        }

        private void ForgetSheet()
        {
            sheet = null;
        }
    }
}
