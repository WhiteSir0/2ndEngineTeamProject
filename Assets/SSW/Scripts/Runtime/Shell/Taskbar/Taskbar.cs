using System;
using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Shell
{
    internal sealed class Taskbar : IDisposable
    {
        public const int Height = 28;
        private const int ButtonTop = 4;
        private const int ButtonHeight = 22;
        private const int StartLeft = 2;
        private const int StartWidth = 54;
        private const int FirstTaskLeft = 64;
        private const int ShortcutWidth = 96;
        private const int SeparatorGap = 4;
        private const int TrayWidth = 112;
        private const int TrayRight = 2;
        private const int TrayGap = 4;
        private const int TaskTextPadding = 28;

        private readonly PixelUi ui;
        private readonly SettingsService settings;
        private readonly MonoBehaviour host;
        private readonly RectTransform root;
        private readonly RectTransform tasks;
        private readonly Image speaker;
        private readonly PixelLabel clock;
        private readonly PixelTooltipTrigger clockTip;
        private readonly VolumePopup volume;
        private readonly List<OsWindow> windows = new List<OsWindow>(8);
        private readonly List<PixelButton> buttons = new List<PixelButton>(8);
        private Coroutine clockRoutine;
        private readonly int tasksLeft;
        private int bottom = -Height;

        public Taskbar(PixelUi ui, SettingsService settings, Action startRequested, TaskbarShortcut shortcut, MonoBehaviour host)
        {
            this.ui = ui;
            this.settings = settings;
            this.host = host;
            root = PixelNode.Create("Taskbar", ui.Layer(PixelLayer.Taskbar));
            PixelNode.StretchBottom(root, 0, bottom, 0, Height);
            PixelNode.AddImage(root, ui.Theme.Ui.Taskbar, Color.white, true);

            PixelBuilder bar = ui.Build(root);
            StartButton = bar.Button(new RectInt(StartLeft, ButtonTop, StartWidth, ButtonHeight), ShellTexts.Start, startRequested, PixelButtonOptions.Push(ui.Theme, ui.Theme.Brand.StartLogo, PixelFontStyle.Bold));
            bar.Separator(FirstTaskLeft - SeparatorGap, ButtonTop, ButtonHeight, true);
            tasksLeft = FirstTaskLeft;
            if (shortcut != null)
            {
                PixelButton shortcutButton = bar.Button(new RectInt(FirstTaskLeft, ButtonTop, ShortcutWidth, ButtonHeight), shortcut.Text, shortcut.Run, PixelButtonOptions.Push(ui.Theme, ui.Theme.Icon(shortcut.Icon, PixelIconSize.Small)));
                ui.Tooltips.Attach(shortcutButton.gameObject, shortcut.Tooltip);
                tasksLeft = FirstTaskLeft + ShortcutWidth + SeparatorGap * 2;
                bar.Separator(tasksLeft - SeparatorGap, ButtonTop, ButtonHeight, true);
            }

            tasks = PixelNode.Create("Tasks", root);
            PixelNode.Stretch(tasks, tasksLeft, ButtonTop, TrayWidth + TrayRight + TrayGap, Height - ButtonTop - ButtonHeight);

            RectTransform tray = PixelNode.Create("Tray", root);
            PixelNode.PlaceTopRight(tray, TrayRight, ButtonTop, TrayWidth, ButtonHeight);
            PixelBuilder trayBuilder = ui.Build(tray);
            trayBuilder.Panel(new RectInt(0, 0, TrayWidth, ButtonHeight), PixelPanel.ThinSunken);
            Image network = trayBuilder.Image(new RectInt(4, 3, 16, 16), ui.Theme.Icon(PixelIcons.TrayNetwork, PixelIconSize.Small), true);
            ui.Tooltips.Attach(network.gameObject, ShellTexts.NetworkTrayTip);
            speaker = trayBuilder.Image(new RectInt(22, 3, 16, 16), ui.Theme.Icon(PixelIcons.TraySpeaker, PixelIconSize.Small), true);
            ui.Tooltips.Attach(speaker.gameObject, ShellTexts.VolumeTrayTip);
            PixelPointerRelay.Attach(speaker.gameObject).Clicked += OnSpeakerClicked;
            DateTime now = DateTime.Now;
            clock = trayBuilder.Label(new RectInt(40, 0, TrayWidth - 46, ButtonHeight), ShellClockText.Time(now), PixelFontStyle.Regular, PixelTextAlign.Right, PixelTextVertical.Middle);
            clockTip = ui.Tooltips.Attach(clock.gameObject, ShellClockText.Date(now));
            clock.Text.raycastTarget = true;

            volume = new VolumePopup(ui, settings);
            settings.Changed += OnSettingsChanged;
            OnSettingsChanged(settings.Current);

            ui.Windows.WindowOpened += OnWindowOpened;
            ui.Windows.WindowClosed += OnWindowClosed;
            ui.Windows.ActiveWindowChanged += OnActiveWindowChanged;
            ui.Windows.WindowMinimized += OnActiveWindowChanged;
            ui.Windows.WindowRestored += OnActiveWindowChanged;
            ui.Windows.MinimizeTargetProvider = MinimizeTarget;
            ui.Windows.SetWorkAreaInsets(0, 0, 0, Height);
        }

        public PixelButton StartButton { get; }

        public RectInt StartButtonRect => new RectInt(StartLeft, ui.Screen.VirtualSize.y - Height - bottom + ButtonTop, StartWidth, ButtonHeight);

        public PixelTweenHandle SlideIn()
        {
            ui.Sound.Play(UiSound.WindowOpen);
            return ui.Tweens.Pixels(-Height, 0, new PixelTweenSettings(0.3f, PixelEase.OutCubic).WithSteps(7), SetBottom, null, root);
        }

        public void StartClock()
        {
            clockRoutine = host.StartCoroutine(RunClock());
        }

        public void Relayout()
        {
            volume.Close();
            RebuildButtons();
        }

        public void Dispose()
        {
            if (clockRoutine != null)
            {
                host.StopCoroutine(clockRoutine);
            }

            volume.Close();
            settings.Changed -= OnSettingsChanged;
            ui.Windows.WindowOpened -= OnWindowOpened;
            ui.Windows.WindowClosed -= OnWindowClosed;
            ui.Windows.ActiveWindowChanged -= OnActiveWindowChanged;
            ui.Windows.WindowMinimized -= OnActiveWindowChanged;
            ui.Windows.WindowRestored -= OnActiveWindowChanged;
            ui.Windows.MinimizeTargetProvider = null;
            Object.Destroy(root.gameObject);
        }

        private void SetBottom(int value)
        {
            bottom = value;
            PixelNode.StretchBottom(root, 0, bottom, 0, Height);
        }

        private void OnSpeakerClicked(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            Vector2Int screen = ui.Screen.VirtualSize;
            RectInt anchor = new RectInt(screen.x - TrayRight - TrayWidth + 22, screen.y - Height + ButtonTop + 3, 16, 16);
            volume.Toggle(anchor);
        }

        private void OnSettingsChanged(GameSettings value)
        {
            string icon = value.masterVolume <= 0f ? PixelIcons.TraySpeakerMuted : PixelIcons.TraySpeaker;
            speaker.sprite = ui.Theme.Icon(icon, PixelIconSize.Small);
        }

        private void OnWindowOpened(OsWindow window)
        {
            if (window.IsModal)
            {
                return;
            }

            windows.Add(window);
            RebuildButtons();
        }

        private void OnWindowClosed(OsWindow window)
        {
            if (windows.Remove(window))
            {
                RebuildButtons();
            }
        }

        private void OnActiveWindowChanged(OsWindow window)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                OsWindow owner = windows[i];
                buttons[i].IsLatched = owner == ui.Windows.ActiveWindow && !owner.IsMinimized;
            }
        }

        private void RebuildButtons()
        {
            foreach (PixelButton button in buttons)
            {
                Object.Destroy(button.gameObject);
            }

            buttons.Clear();
            int available = ui.Screen.VirtualSize.x - tasksLeft - TrayWidth - TrayRight - TrayGap;
            int width = TaskButtonLayout.ButtonWidth(available, windows.Count);
            PixelBuilder builder = ui.Build(tasks);
            for (int i = 0; i < windows.Count; i++)
            {
                OsWindow window = windows[i];
                string title = TaskButtonLayout.Ellipsize(window.Title, width - TaskTextPadding, MeasureTitle);
                PixelButton button = builder.Button(new RectInt(i * (width + TaskButtonLayout.Gap), 0, width, ButtonHeight), title, () => ui.Windows.ToggleFromTaskbar(window), PixelButtonOptions.Task(ui.Theme, window.Icon));
                buttons.Add(button);
            }

            OnActiveWindowChanged(ui.Windows.ActiveWindow);
        }

        private int MeasureTitle(string text)
        {
            return PixelText.MeasureWidth(ui.Theme.Fonts.Regular, PixelFonts.RegularSize, text);
        }

        private RectInt MinimizeTarget(OsWindow window)
        {
            int index = windows.IndexOf(window);
            int available = ui.Screen.VirtualSize.x - tasksLeft - TrayWidth - TrayRight - TrayGap;
            int width = TaskButtonLayout.ButtonWidth(available, Math.Max(1, windows.Count));
            int top = ui.Screen.VirtualSize.y - Height + ButtonTop;
            return new RectInt(tasksLeft + Math.Max(0, index) * (width + TaskButtonLayout.Gap), top, width, ButtonHeight);
        }

        private IEnumerator RunClock()
        {
            int shownMinute = DateTime.Now.Minute;
            WaitForSecondsRealtime wait = new WaitForSecondsRealtime(1f);
            while (true)
            {
                yield return wait;
                DateTime now = DateTime.Now;
                if (now.Minute == shownMinute)
                {
                    continue;
                }

                shownMinute = now.Minute;
                clock.SetText(ShellClockText.Time(now));
                clockTip.Text = ShellClockText.Date(now);
            }
        }
    }
}
