using System;
using System.Collections.Generic;
using SSW.PixelUI;
using SSW.Shell;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.DevTools
{
    internal sealed class DebugTaskbar
    {
        private const int Height = 28;
        private const int Sliver = 2;
        private const int ButtonTop = 4;
        private const int ButtonHeight = 22;
        private const int MainLeft = 2;
        private const int MainWidth = 104;
        private const int TogglesLeft = MainLeft + MainWidth + 8;
        private const int ToggleGap = 2;
        private const int TogglePadding = 30;
        private const int TrayWidth = 78;
        private const int TrayRight = 2;
        private const int TrayIconLeft = 4;
        private const int TrayIconTop = 3;
        private const int TrayIconSize = 16;
        private const int ClockLeft = 22;
        private const int RevealZone = 3;
        private const float SlideSpeed = 240f;
        private const float HideDelay = 0.5f;
        private const float FastSpeed = 2f;
        private static readonly Vector2Int NoPointer = new Vector2Int(int.MinValue, int.MinValue);

        private readonly PixelUi ui;
        private readonly DebugTools tools;
        private readonly RectTransform root;
        private readonly PixelButton main;
        private readonly RectTransform toggleRow;
        private readonly PixelLabel lockedNote;
        private readonly Image stateIcon;
        private readonly PixelLabel clock;
        private readonly List<QuickToggle> toggles = new List<QuickToggle>(5);
        private float hiddenPixels = Height - Sliver;
        private float hideTimer;
        private int placedPixels = -1;
        private int shownMinute = -1;
        private Vector2Int lastPointer = NoPointer;

        public DebugTaskbar(PixelUi ui, DebugTools tools)
        {
            this.ui = ui;
            this.tools = tools;
            root = PixelNode.Create("DebugTaskbar", ui.Layer(PixelLayer.Taskbar));
            PixelNode.AddImage(root, ui.Theme.Ui.Taskbar, Color.white, true);
            PixelBuilder bar = ui.Build(root);
            main = bar.Button(new RectInt(MainLeft, ButtonTop, MainWidth, ButtonHeight), DebugTexts.BarButton, tools.Toggle, PixelButtonOptions.Push(ui.Theme, ui.Theme.Icon(PixelIcons.Keys, PixelIconSize.Small), PixelFontStyle.Bold));
            ui.Tooltips.Attach(main.gameObject, DebugTexts.BarTip);
            bar.Separator(TogglesLeft - 4, ButtonTop, ButtonHeight, true);

            toggleRow = PixelNode.Create("Toggles", root);
            PixelNode.Stretch(toggleRow, TogglesLeft, ButtonTop, TrayWidth + TrayRight + 4, Height - ButtonTop - ButtonHeight);
            BuildToggles(ui.Build(toggleRow));
            lockedNote = bar.Label(new RectInt(TogglesLeft, ButtonTop, 0, ButtonHeight), DebugTexts.BarLocked, PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, ui.Theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            PixelNode.Place(lockedNote.Box, TogglesLeft, ButtonTop, lockedNote.TextWidth, ButtonHeight);
            lockedNote.Relayout();

            RectTransform tray = PixelNode.Create("Tray", root);
            PixelNode.PlaceTopRight(tray, TrayRight, ButtonTop, TrayWidth, ButtonHeight);
            PixelBuilder trayBuilder = ui.Build(tray);
            trayBuilder.Panel(new RectInt(0, 0, TrayWidth, ButtonHeight), PixelPanel.ThinSunken);
            stateIcon = trayBuilder.Image(new RectInt(TrayIconLeft, TrayIconTop, TrayIconSize, TrayIconSize), ui.Theme.Icon(PixelIcons.Lock, PixelIconSize.Small));
            clock = trayBuilder.Label(new RectInt(ClockLeft, 0, TrayWidth - ClockLeft - 6, ButtonHeight), string.Empty, PixelFontStyle.Regular, PixelTextAlign.Right, PixelTextVertical.Middle);
            Place(Mathf.RoundToInt(hiddenPixels));
            Refresh();
        }

        public void Refresh()
        {
            bool unlocked = DebugSession.Unlocked;
            toggleRow.gameObject.SetActive(unlocked);
            lockedNote.gameObject.SetActive(!unlocked);
            stateIcon.sprite = ui.Theme.Icon(unlocked ? PixelIcons.Keys : PixelIcons.Lock, PixelIconSize.Small);
            main.IsLatched = tools.IsConsoleOpen;
            foreach (QuickToggle toggle in toggles)
            {
                toggle.Button.IsLatched = toggle.IsOn();
            }
        }

        public void Tick(float unscaledDeltaTime)
        {
            Vector2Int pointer = ui.Cursor.Position;
            Vector2Int size = ui.Screen.VirtualSize;
            bool inside = pointer.x >= 0 && pointer.x < size.x && pointer.y >= 0 && pointer.y < size.y;
            bool moved = lastPointer != NoPointer && pointer != lastPointer;
            lastPointer = pointer;
            bool touchedEdge = inside && moved && pointer.y >= size.y - RevealZone;
            bool overBar = inside && placedPixels < Height - Sliver && pointer.y >= size.y - Height + placedPixels;
            if (touchedEdge || overBar)
            {
                hideTimer = HideDelay;
            }
            else
            {
                hideTimer -= unscaledDeltaTime;
            }

            float target = hideTimer > 0f ? 0f : Height - Sliver;
            hiddenPixels = Mathf.MoveTowards(hiddenPixels, target, SlideSpeed * unscaledDeltaTime);
            Place(Mathf.RoundToInt(hiddenPixels));
            TickClock();
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void BuildToggles(PixelBuilder row)
        {
            AddToggle(row, DebugTexts.BarInvincible, PixelIcons.Heal, () => DebugSession.Cheats.Invincible, value => DebugSession.Cheats.Invincible = value);
            AddToggle(row, DebugTexts.BarOneHit, PixelIcons.Shockwave, () => DebugSession.Cheats.OneHitKill, value => DebugSession.Cheats.OneHitKill = value);
            AddToggle(row, DebugTexts.BarNoCooldowns, PixelIcons.Overclock, () => DebugSession.Cheats.NoCooldowns, value => DebugSession.Cheats.NoCooldowns = value);
            AddToggle(row, DebugTexts.BarFreeze, PixelIcons.Freeze, () => DebugSession.Cheats.FreezeEnemies, value => DebugSession.Cheats.FreezeEnemies = value);
            AddToggle(row, DebugTexts.BarFast, PixelIcons.Continue, () => DebugSession.GameSpeed > DebugSession.NormalSpeed, value => tools.SetGameSpeed(value ? FastSpeed : DebugSession.NormalSpeed));
        }

        private void AddToggle(PixelBuilder row, string text, string icon, Func<bool> isOn, Action<bool> set)
        {
            int x = 0;
            foreach (QuickToggle existing in toggles)
            {
                x += existing.Width + ToggleGap;
            }

            int width = PixelText.MeasureWidth(ui.Theme.Fonts.Regular, PixelFonts.RegularSize, text) + TogglePadding;
            PixelButton button = row.Button(new RectInt(x, 0, width, ButtonHeight), text, () =>
            {
                set(!isOn());
                tools.CheatsChanged();
            }, PixelButtonOptions.Task(ui.Theme, ui.Theme.Icon(icon, PixelIconSize.Small)));
            toggles.Add(new QuickToggle(button, width, isOn));
        }

        private void Place(int hidden)
        {
            if (hidden == placedPixels)
            {
                return;
            }

            placedPixels = hidden;
            PixelNode.StretchBottom(root, 0, -hidden, 0, Height);
        }

        private void TickClock()
        {
            DateTime now = DateTime.Now;
            if (now.Minute == shownMinute)
            {
                return;
            }

            shownMinute = now.Minute;
            clock.SetText(ShellClockText.Time(now));
        }

        private sealed class QuickToggle
        {
            public QuickToggle(PixelButton button, int width, Func<bool> isOn)
            {
                Button = button;
                Width = width;
                IsOn = isOn;
            }

            public PixelButton Button { get; }
            public int Width { get; }
            public Func<bool> IsOn { get; }
        }
    }
}
