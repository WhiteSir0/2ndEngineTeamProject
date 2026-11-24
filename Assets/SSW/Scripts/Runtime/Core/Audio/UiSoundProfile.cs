using System;

namespace SSW.Core.Audio
{
    internal readonly struct UiSoundProfile
    {
        private UiSoundProfile(float volume, float pitchVariation, float minInterval, bool isMusic)
        {
            Volume = volume;
            PitchVariation = pitchVariation;
            MinInterval = minInterval;
            IsMusic = isMusic;
        }

        public float Volume { get; }

        public float PitchVariation { get; }

        public float MinInterval { get; }

        public bool IsMusic { get; }

        public static UiSoundProfile For(UiSound sound)
        {
            switch (sound)
            {
                case UiSound.Click: return Effect(0.6f, 0.03f, 0.03f);
                case UiSound.Hover: return Effect(0.3f, 0.02f, 0.05f);
                case UiSound.WindowOpen: return Effect(0.55f, 0.02f, 0.05f);
                case UiSound.WindowClose: return Effect(0.5f, 0.02f, 0.05f);
                case UiSound.Minimize: return Effect(0.5f, 0.02f, 0.05f);
                case UiSound.MenuOpen: return Effect(0.45f, 0.02f, 0.04f);
                case UiSound.MenuClose: return Effect(0.4f, 0.02f, 0.04f);
                case UiSound.Select: return Effect(0.5f, 0f, 0.04f);
                case UiSound.KeyPress: return Effect(0.5f, 0.07f, 0.02f);
                case UiSound.Error: return Effect(0.7f, 0f, 0.15f);
                case UiSound.Warning: return Effect(0.7f, 0f, 0.15f);
                case UiSound.Notify: return Effect(0.6f, 0f, 0.15f);
                case UiSound.Deny: return Effect(0.55f, 0f, 0.1f);
                case UiSound.Toggle: return Effect(0.5f, 0.03f, 0.03f);
                case UiSound.SliderTick: return Effect(0.3f, 0.04f, 0.04f);
                case UiSound.Drag: return Effect(0.4f, 0.03f, 0.05f);
                case UiSound.Drop: return Effect(0.5f, 0.03f, 0.05f);
                case UiSound.BiosBeep: return Effect(0.45f, 0f, 0.1f);
                case UiSound.DiskSeek: return Effect(0.45f, 0f, 0f);
                case UiSound.CrtOn: return Effect(0.8f, 0f, 0.2f);
                case UiSound.CrtOff: return Effect(0.8f, 0f, 0.2f);
                case UiSound.Startup: return Music(0.9f);
                case UiSound.Logon: return Music(0.8f);
                case UiSound.Shutdown: return Music(0.9f);
                case UiSound.Jump: return Effect(0.35f, 0.04f, 0.05f);
                case UiSound.Land: return Effect(0.4f, 0.05f, 0.06f);
                case UiSound.Dash: return Effect(0.5f, 0.04f, 0.08f);
                case UiSound.Slash: return Effect(0.5f, 0.08f, 0.05f);
                case UiSound.Hit: return Effect(0.55f, 0.08f, 0.03f);
                case UiSound.Hurt: return Effect(0.6f, 0.03f, 0.2f);
                case UiSound.EnemyDie: return Effect(0.55f, 0.05f, 0.05f);
                case UiSound.Shoot: return Effect(0.4f, 0.06f, 0.05f);
                case UiSound.Spawn: return Effect(0.45f, 0.05f, 0.08f);
                case UiSound.Shockwave: return Effect(0.75f, 0f, 0.2f);
                case UiSound.PowerUp: return Effect(0.55f, 0f, 0.2f);
                case UiSound.Install: return Effect(0.6f, 0f, 0.2f);
                case UiSound.Alarm: return Effect(0.6f, 0f, 0.3f);
                case UiSound.Victory: return Music(0.85f);
                case UiSound.Static: return Effect(0.5f, 0f, 0.3f);
                default: throw new ArgumentOutOfRangeException(nameof(sound), sound, null);
            }
        }

        private static UiSoundProfile Effect(float volume, float pitchVariation, float minInterval)
        {
            return new UiSoundProfile(volume, pitchVariation, minInterval, false);
        }

        private static UiSoundProfile Music(float volume)
        {
            return new UiSoundProfile(volume, 0f, 0.5f, true);
        }
    }
}
