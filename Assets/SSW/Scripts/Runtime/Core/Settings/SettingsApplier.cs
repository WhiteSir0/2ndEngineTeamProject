using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.Audio;

namespace SSW.Core.Settings
{
    public sealed class SettingsApplier
    {
        private const string MasterVolumeParameter = "MainVolume";
        private const string MusicVolumeParameter = "MusicVolume";
        private const string SfxVolumeParameter = "SfxVolume";

        private readonly AudioMixer mixer;

        public SettingsApplier(AudioMixer mixer)
        {
            this.mixer = mixer;
        }

        public void Apply(GameSettings settings)
        {
            SetVolume(MasterVolumeParameter, settings.masterVolume);
            SetVolume(MusicVolumeParameter, settings.musicVolume);
            SetVolume(SfxVolumeParameter, settings.sfxVolume);
            ApplyDisplayMode(settings.fullscreen);
        }

        private void SetVolume(string parameter, float linearVolume)
        {
            if (!mixer.SetFloat(parameter, MixerVolume.ToDecibels(linearVolume)))
            {
                Debug.LogError($"AudioMixer '{mixer.name}' does not expose the parameter '{parameter}'.");
            }
        }

        private static void ApplyDisplayMode(bool fullscreen)
        {
            bool isFullscreen = Screen.fullScreenMode != FullScreenMode.Windowed;
            if (isFullscreen == fullscreen)
            {
                return;
            }

            DisplayInfo display = Screen.mainWindowDisplayInfo;
            if (fullscreen)
            {
                Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
                return;
            }

            Vector2Int windowSize = WindowedResolution.Fit(display.workArea.width, display.workArea.height);
            Screen.SetResolution(windowSize.x, windowSize.y, FullScreenMode.Windowed);
        }
    }
}
