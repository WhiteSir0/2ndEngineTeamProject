using SSW.Core.Audio;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SSW.Shell
{
    internal sealed class VolumePopup : IPixelKeyHandler
    {
        private const int Width = 132;
        private const int Height = 76;
        private const int Steps = 10;
        private const int Gap = 2;

        private readonly PixelUi ui;
        private readonly SettingsService settings;
        private PixelRaycastBlocker blocker;
        private RectTransform panel;
        private PixelSlider slider;
        private PixelCheckbox mute;
        private float audibleVolume;

        public VolumePopup(PixelUi ui, SettingsService settings)
        {
            this.ui = ui;
            this.settings = settings;
        }

        public bool IsOpen => panel != null;

        public void Toggle(RectInt anchor)
        {
            if (IsOpen)
            {
                Close();
                return;
            }

            Open(anchor);
        }

        public void HandleKeys(Keyboard keyboard)
        {
            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)
            {
                Close();
                return;
            }

            if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                slider.SetValue(slider.Value - 1);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                slider.SetValue(slider.Value + 1);
            }
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            ui.Keys.Remove(this);
            Object.Destroy(blocker.gameObject);
            Object.Destroy(panel.gameObject);
            blocker = null;
            panel = null;
            ui.Sound.Play(UiSound.MenuClose);
        }

        private void Open(RectInt anchor)
        {
            float volume = settings.Committed.masterVolume;
            audibleVolume = volume > 0f ? volume : GameSettings.DefaultMasterVolume;
            RectTransform layer = ui.Layer(PixelLayer.Popups);
            blocker = PixelRaycastBlocker.Create("VolumeBlocker", layer);
            blocker.Pressed += _ => Close();

            Vector2Int screen = ui.Screen.VirtualSize;
            int x = Mathf.Clamp(anchor.xMax - Width + 8, 0, screen.x - Width);
            int y = anchor.y - Height - Gap - 4;
            panel = PixelNode.Create("VolumePopup", layer);
            PixelNode.Place(panel, x, y, Width, Height);
            PixelBuilder builder = ui.Build(panel);
            builder.Panel(new RectInt(0, 0, Width, Height), PixelPanel.Window, true);
            builder.Icon(8, 6, PixelIcons.Sound, PixelIconSize.Small);
            builder.Label(new RectInt(28, 6, Width - 36, 16), ShellTexts.VolumeTitle, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            slider = builder.Slider(new RectInt(6, 24, Width - 12, PixelSlider.PreferredHeight), 0, Steps, ToStep(volume), OnSliderChanged);
            mute = builder.Checkbox(new RectInt(8, 54, Width - 16, 16), ShellTexts.Mute, volume <= 0f, OnMuteChanged);
            ui.Keys.Push(this);
            ui.Sound.Play(UiSound.MenuOpen);
            ui.Tweens.Move(panel, new Vector2Int(x, y + 6), new Vector2Int(x, y), new PixelTweenSettings(0.12f, PixelEase.OutCubic).WithSteps(3));
        }

        private void OnSliderChanged(int step)
        {
            float volume = step / (float)Steps;
            if (step > 0)
            {
                audibleVolume = volume;
            }

            mute.SetIsOn(step == 0, false);
            CommitVolume(volume);
        }

        private void OnMuteChanged(bool muted)
        {
            float volume = muted ? 0f : audibleVolume;
            slider.SetValue(ToStep(volume), false);
            CommitVolume(volume);
        }

        private void CommitVolume(float volume)
        {
            GameSettings next = settings.Committed;
            next.masterVolume = volume;
            settings.Commit(next);
        }

        private static int ToStep(float volume)
        {
            return Mathf.RoundToInt(volume * Steps);
        }
    }
}
