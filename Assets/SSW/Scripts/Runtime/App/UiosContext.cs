using System;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.Core.Scenes;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.App
{
    public sealed class UiosContext : IDisposable
    {
        private readonly SettingsApplier applier;

        public UiosContext(UiosAssets assets, SynthUiSoundPlayer sound, Transform root)
        {
            sound.Initialize(assets.SfxGroup, assets.MusicGroup);
            Sound = sound;
            Ui = PixelUi.Create(PixelScreen.Create(assets.ScreenMode, root), assets.Theme, sound);
            Settings = new SettingsService(new SettingsStore());
            applier = new SettingsApplier(assets.Mixer);
            Saves = new SaveStore();
            Scenes = new SceneLoader();
            Settings.Changed += Apply;
        }

        public PixelUi Ui { get; }
        public SynthUiSoundPlayer Sound { get; }
        public SettingsService Settings { get; }
        public SaveStore Saves { get; }
        public SceneLoader Scenes { get; }

        public void LoadSettings()
        {
            Settings.Load();
        }

        public void Dispose()
        {
            Settings.Changed -= Apply;
        }

        private void Apply(GameSettings value)
        {
            applier.Apply(value);
            Ui.Crt.SetVisible(value.crtFilter);
        }
    }
}
