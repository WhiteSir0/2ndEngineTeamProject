using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.Audio;

namespace SSW.App
{
    [Serializable]
    public sealed class UiosAssets
    {
        [SerializeField] private PixelTheme theme;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private PixelScreenMode screenMode = PixelScreenMode.UpscaleCamera;

        public PixelTheme Theme => theme;
        public AudioMixer Mixer => mixer;
        public AudioMixerGroup SfxGroup => sfxGroup;
        public AudioMixerGroup MusicGroup => musicGroup;
        public PixelScreenMode ScreenMode => screenMode;
    }
}
