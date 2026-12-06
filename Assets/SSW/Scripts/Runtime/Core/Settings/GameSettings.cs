using System;

namespace SSW.Core.Settings
{
    [Serializable]
    public sealed class GameSettings
    {
        public const float DefaultMasterVolume = 0.8f;
        public const float DefaultMusicVolume = 0.7f;
        public const float DefaultSfxVolume = 0.8f;

        public float masterVolume = DefaultMasterVolume;
        public float musicVolume = DefaultMusicVolume;
        public float sfxVolume = DefaultSfxVolume;
        public bool fullscreen = true;
        public bool crtFilter = true;
        public bool screenShake = true;
        public bool quickBoot;
        public bool easyMode;

        public GameSettings Clone()
        {
            return (GameSettings)MemberwiseClone();
        }

        public void Clamp()
        {
            masterVolume = ClampVolume(masterVolume, DefaultMasterVolume);
            musicVolume = ClampVolume(musicVolume, DefaultMusicVolume);
            sfxVolume = ClampVolume(sfxVolume, DefaultSfxVolume);
        }

        public bool HasSameValues(GameSettings other)
        {
            return masterVolume.Equals(other.masterVolume)
                && musicVolume.Equals(other.musicVolume)
                && sfxVolume.Equals(other.sfxVolume)
                && fullscreen == other.fullscreen
                && crtFilter == other.crtFilter
                && screenShake == other.screenShake
                && quickBoot == other.quickBoot
                && easyMode == other.easyMode;
        }

        private static float ClampVolume(float volume, float fallback)
        {
            return float.IsNaN(volume) ? fallback : Math.Clamp(volume, 0f, 1f);
        }
    }
}
