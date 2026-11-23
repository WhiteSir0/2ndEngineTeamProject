using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Title.Settings
{
    internal sealed class DisplaySettingsPage
    {
        private const int MonitorTop = 2;
        private const int GroupTop = 100;
        private const int GroupChrome = 28;
        private const int RowHeight = 20;
        private const int RowCount = 3;

        private readonly SettingsDraft draft;
        private readonly Action changed;
        private readonly MonitorPreview monitor;
        private readonly PixelCheckbox fullscreen;
        private readonly PixelCheckbox crtFilter;
        private readonly PixelCheckbox screenShake;

        public DisplaySettingsPage(PixelUi ui, PixelBuilder page, Vector2Int size, SettingsDraft draft, Action changed)
        {
            this.draft = draft;
            this.changed = changed;
            monitor = new MonitorPreview(ui, page, new Vector2Int((size.x - MonitorPreview.Width) / 2, MonitorTop));
            int rowWidth = size.x - PixelGroupBox.ContentInset * 2;
            PixelGroupBox group = page.GroupBox(new RectInt(0, GroupTop, size.x, GroupChrome + RowHeight * RowCount), SettingsTexts.DisplayGroup);
            PixelBuilder rows = page.In(group.Content);
            fullscreen = rows.WithTooltip(rows.Checkbox(Row(0, rowWidth), SettingsTexts.Fullscreen, draft.Fullscreen, OnFullscreenChanged), SettingsTexts.FullscreenTip);
            crtFilter = rows.WithTooltip(rows.Checkbox(Row(1, rowWidth), SettingsTexts.CrtFilter, draft.CrtFilter, OnCrtFilterChanged), SettingsTexts.CrtFilterTip);
            screenShake = rows.WithTooltip(rows.Checkbox(Row(2, rowWidth), SettingsTexts.ScreenShake, draft.ScreenShake, OnScreenShakeChanged), SettingsTexts.ScreenShakeTip);
            monitor.Show(draft.Fullscreen, draft.CrtFilter);
        }

        public void Refresh()
        {
            fullscreen.SetIsOn(draft.Fullscreen, false);
            crtFilter.SetIsOn(draft.CrtFilter, false);
            screenShake.SetIsOn(draft.ScreenShake, false);
            monitor.Show(draft.Fullscreen, draft.CrtFilter);
        }

        private void OnFullscreenChanged(bool value)
        {
            draft.SetFullscreen(value);
            monitor.SwitchFullscreen(draft.Fullscreen, draft.CrtFilter);
            changed();
        }

        private void OnCrtFilterChanged(bool value)
        {
            draft.SetCrtFilter(value);
            monitor.SwitchCrtFilter(draft.Fullscreen, draft.CrtFilter);
            changed();
        }

        private void OnScreenShakeChanged(bool value)
        {
            draft.SetScreenShake(value);
            if (value)
            {
                monitor.Shake();
            }

            changed();
        }

        private static RectInt Row(int index, int width)
        {
            return new RectInt(0, index * RowHeight, width, RowHeight);
        }
    }
}
