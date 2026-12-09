using System;
using SSW.Core.Audio.Recipes;
using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio
{
    public sealed class UiSoundSynthesizer
    {
        public const int SampleRate = SampleBuffer.DefaultSampleRate;
        public const float PeakLevel = 0.89f;

        private readonly int seed;

        public UiSoundSynthesizer(int seed)
        {
            this.seed = seed;
        }

        public float[] Render(UiSound sound)
        {
            SampleBuffer buffer = Compose(sound, new SynthRandom(SeedFor(sound)));
            buffer.Normalize(PeakLevel);
            return buffer.Samples;
        }

        private int SeedFor(UiSound sound)
        {
            return unchecked(seed * 1000003 ^ (int)sound);
        }

        private static SampleBuffer Compose(UiSound sound, SynthRandom random)
        {
            switch (sound)
            {
                case UiSound.Click: return InterfaceSounds.Click(random);
                case UiSound.Hover: return InterfaceSounds.Hover();
                case UiSound.WindowOpen: return WindowSounds.WindowOpen(random);
                case UiSound.WindowClose: return WindowSounds.WindowClose(random);
                case UiSound.Minimize: return WindowSounds.Minimize(random);
                case UiSound.MenuOpen: return WindowSounds.MenuOpen(random);
                case UiSound.MenuClose: return WindowSounds.MenuClose(random);
                case UiSound.Select: return InterfaceSounds.Select();
                case UiSound.KeyPress: return InterfaceSounds.KeyPress(random);
                case UiSound.Error: return AlertSounds.Error();
                case UiSound.Warning: return AlertSounds.Warning();
                case UiSound.Notify: return AlertSounds.Notify();
                case UiSound.Deny: return AlertSounds.Deny();
                case UiSound.Toggle: return InterfaceSounds.Toggle(random);
                case UiSound.SliderTick: return InterfaceSounds.SliderTick(random);
                case UiSound.Drag: return InterfaceSounds.Drag(random);
                case UiSound.Drop: return InterfaceSounds.Drop(random);
                case UiSound.BiosBeep: return MachineSounds.BiosBeep();
                case UiSound.DiskSeek: return MachineSounds.DiskSeek(random);
                case UiSound.CrtOn: return MachineSounds.CrtOn(random);
                case UiSound.CrtOff: return MachineSounds.CrtOff(random);
                case UiSound.Startup: return JingleSounds.Startup(random);
                case UiSound.Logon: return JingleSounds.Logon(random);
                case UiSound.Shutdown: return JingleSounds.Shutdown(random);
                case UiSound.Jump: return GameplaySounds.Jump();
                case UiSound.Land: return GameplaySounds.Land(random);
                case UiSound.Dash: return GameplaySounds.Dash(random);
                case UiSound.Slash: return GameplaySounds.Slash(random);
                case UiSound.Hit: return GameplaySounds.Hit(random);
                case UiSound.Hurt: return GameplaySounds.Hurt();
                case UiSound.EnemyDie: return GameplaySounds.EnemyDie(random);
                case UiSound.Shoot: return GameplaySounds.Shoot();
                case UiSound.Spawn: return GameplaySounds.Spawn(random);
                case UiSound.Shockwave: return GameplaySounds.Shockwave(random);
                case UiSound.PowerUp: return GameplaySounds.PowerUp();
                case UiSound.Install: return GameplaySounds.Install();
                case UiSound.Alarm: return GameplaySounds.Alarm();
                case UiSound.Victory: return GameplaySounds.Victory();
                case UiSound.Static: return MachineSounds.Static(random);
                default: throw new ArgumentOutOfRangeException(nameof(sound), sound, null);
            }
        }
    }
}
