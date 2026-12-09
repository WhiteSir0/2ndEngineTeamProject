using SSW.Core.Settings;

namespace SSW.Title.Settings
{
    internal sealed class SettingsDraft
    {
        private GameSettings working;
        private GameSettings baseline;
        private float unmutedMasterVolume;

        public SettingsDraft(GameSettings committed, GameSettings current)
        {
            baseline = committed.Clone();
            working = current.Clone();
            unmutedMasterVolume = AudibleOrDefault(working.masterVolume);
        }

        public bool CanApply => !working.HasSameValues(baseline);
        public bool IsMuted => working.masterVolume <= 0f;
        public bool Fullscreen => working.fullscreen;
        public bool CrtFilter => working.crtFilter;
        public bool ScreenShake => working.screenShake;
        public bool QuickBoot => working.quickBoot;
        public bool EasyMode => working.easyMode;

        public GameSettings CommitSnapshot()
        {
            return working.Clone();
        }

        public GameSettings PreviewSnapshot()
        {
            GameSettings preview = working.Clone();
            preview.fullscreen = baseline.fullscreen;
            return preview;
        }

        public int VolumeStep(VolumeChannel channel)
        {
            switch (channel)
            {
                case VolumeChannel.Music:
                    return VolumeScale.ToStep(working.musicVolume);
                case VolumeChannel.Effects:
                    return VolumeScale.ToStep(working.sfxVolume);
                default:
                    return VolumeScale.ToStep(working.masterVolume);
            }
        }

        public void SetVolumeStep(VolumeChannel channel, int step)
        {
            float volume = VolumeScale.ToVolume(step);
            switch (channel)
            {
                case VolumeChannel.Music:
                    working.musicVolume = volume;
                    break;
                case VolumeChannel.Effects:
                    working.sfxVolume = volume;
                    break;
                default:
                    SetMasterVolume(volume);
                    break;
            }
        }

        public void SetMuted(bool muted)
        {
            if (muted == IsMuted)
            {
                return;
            }

            working.masterVolume = muted ? 0f : unmutedMasterVolume;
        }

        public void SetFullscreen(bool value)
        {
            working.fullscreen = value;
        }

        public void SetCrtFilter(bool value)
        {
            working.crtFilter = value;
        }

        public void SetScreenShake(bool value)
        {
            working.screenShake = value;
        }

        public void SetQuickBoot(bool value)
        {
            working.quickBoot = value;
        }

        public void SetEasyMode(bool value)
        {
            working.easyMode = value;
        }

        public void ResetToDefaults()
        {
            working = new GameSettings();
            unmutedMasterVolume = AudibleOrDefault(working.masterVolume);
        }

        public void MarkCommitted()
        {
            baseline = working.Clone();
        }

        private void SetMasterVolume(float volume)
        {
            working.masterVolume = volume;
            if (volume > 0f)
            {
                unmutedMasterVolume = volume;
            }
        }

        private static float AudibleOrDefault(float volume)
        {
            return volume > 0f ? volume : GameSettings.DefaultMasterVolume;
        }
    }
}
