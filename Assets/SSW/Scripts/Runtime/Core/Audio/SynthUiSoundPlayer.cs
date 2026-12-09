using System;
using SSW.Core.Audio.Synthesis;
using UnityEngine;
using UnityEngine.Audio;

namespace SSW.Core.Audio
{
    public sealed class SynthUiSoundPlayer : MonoBehaviour, IUiSoundPlayer
    {
        private const int OneShotVoiceCount = 8;
        private const int LoopVoiceCount = 2;
        private const int Seed = 98;
        private const float MusicBaseVolume = 0.36f;
        private static readonly int SoundCount = Enum.GetValues(typeof(UiSound)).Length;
        private static readonly int BgmCount = Enum.GetValues(typeof(BgmTrack)).Length;

        private readonly AudioClip[] clips = new AudioClip[SoundCount];
        private readonly AudioClip[] bgmClips = new AudioClip[BgmCount];
        private readonly float[] lastPlayTimes = CreateTimeline(SoundCount);
        private readonly float[] oneShotStartTimes = CreateTimeline(OneShotVoiceCount);
        private readonly float[] loopStartTimes = CreateTimeline(LoopVoiceCount);
        private readonly int[] loopGenerations = new int[LoopVoiceCount];

        private UiSoundSynthesizer synthesizer;
        private BgmSynthesizer bgmSynthesizer;
        private SynthRandom pitchRandom;
        private AudioSource[] oneShotVoices;
        private AudioSource[] loopVoices;
        private AudioSource musicVoice;
        private BgmTrack activeTrack;
        private AudioMixerGroup sfxOutput;
        private AudioMixerGroup musicOutput;

        public void Initialize(AudioMixerGroup sfxOutput, AudioMixerGroup musicOutput)
        {
            this.sfxOutput = sfxOutput;
            this.musicOutput = musicOutput;
            synthesizer = new UiSoundSynthesizer(Seed);
            bgmSynthesizer = new BgmSynthesizer(Seed);
            pitchRandom = new SynthRandom(Seed);
            oneShotVoices = CreateVoices(OneShotVoiceCount, false);
            loopVoices = CreateVoices(LoopVoiceCount, true);
            musicVoice = CreateVoices(1, true)[0];
            musicVoice.outputAudioMixerGroup = musicOutput;
            musicVoice.volume = MusicBaseVolume;
        }

        public void Prewarm(UiSound sound)
        {
            ClipFor(sound);
        }

        public void Play(UiSound sound)
        {
            UiSoundProfile profile = UiSoundProfile.For(sound);
            float now = Time.unscaledTime;
            if (now - lastPlayTimes[(int)sound] < profile.MinInterval)
            {
                return;
            }

            lastPlayTimes[(int)sound] = now;
            AudioSource source = oneShotVoices[AcquireVoice(oneShotVoices, oneShotStartTimes, now)];
            Configure(source, sound, profile);
            source.pitch = 1f + pitchRandom.Range(-profile.PitchVariation, profile.PitchVariation);
            source.Play();
        }

        public UiSoundLoopHandle PlayLoop(UiSound sound)
        {
            int voice = AcquireVoice(loopVoices, loopStartTimes, Time.unscaledTime);
            loopGenerations[voice]++;
            AudioSource source = loopVoices[voice];
            Configure(source, sound, UiSoundProfile.For(sound));
            source.Play();
            return new UiSoundLoopHandle(voice, loopGenerations[voice]);
        }

        public void StopLoop(UiSoundLoopHandle handle)
        {
            if (!handle.IsValid || loopGenerations[handle.Voice] != handle.Generation)
            {
                return;
            }

            loopGenerations[handle.Voice]++;
            loopVoices[handle.Voice].Stop();
        }

        public void PlayMusic(BgmTrack track, float pitch = 1f)
        {
            if (musicVoice == null)
            {
                return;
            }

            if (track == BgmTrack.None)
            {
                StopMusic();
                return;
            }

            if (activeTrack == track && musicVoice.isPlaying)
            {
                musicVoice.pitch = pitch;
                return;
            }

            activeTrack = track;
            musicVoice.clip = BgmClipFor(track);
            musicVoice.outputAudioMixerGroup = musicOutput;
            musicVoice.volume = MusicBaseVolume;
            musicVoice.pitch = pitch;
            musicVoice.Play();
        }

        public void SetMusicPitch(float pitch)
        {
            if (musicVoice != null && musicVoice.isPlaying)
            {
                musicVoice.pitch = pitch;
            }
        }

        public void StopMusic()
        {
            activeTrack = BgmTrack.None;
            if (musicVoice != null)
            {
                musicVoice.Stop();
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < clips.Length; i++)
            {
                if (clips[i] != null)
                {
                    Destroy(clips[i]);
                }
            }

            for (int i = 0; i < bgmClips.Length; i++)
            {
                if (bgmClips[i] != null)
                {
                    Destroy(bgmClips[i]);
                }
            }
        }

        private void Configure(AudioSource source, UiSound sound, UiSoundProfile profile)
        {
            source.clip = ClipFor(sound);
            source.volume = profile.Volume;
            source.outputAudioMixerGroup = profile.IsMusic ? musicOutput : sfxOutput;
        }

        private AudioClip ClipFor(UiSound sound)
        {
            AudioClip cached = clips[(int)sound];
            if (cached != null)
            {
                return cached;
            }

            float[] samples = synthesizer.Render(sound);
            AudioClip clip = AudioClip.Create($"UiSound.{sound}", samples.Length, 1, UiSoundSynthesizer.SampleRate, false);
            clip.SetData(samples, 0);
            clips[(int)sound] = clip;
            return clip;
        }

        private AudioClip BgmClipFor(BgmTrack track)
        {
            AudioClip cached = bgmClips[(int)track];
            if (cached != null)
            {
                return cached;
            }

            float[] samples = bgmSynthesizer.Render(track);
            AudioClip clip = AudioClip.Create($"Bgm.{track}", samples.Length, 1, BgmSynthesizer.SampleRate, false);
            clip.SetData(samples, 0);
            bgmClips[(int)track] = clip;
            return clip;
        }

        private AudioSource[] CreateVoices(int count, bool loop)
        {
            var voices = new AudioSource[count];
            for (int i = 0; i < count; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = loop;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true;
                voices[i] = source;
            }

            return voices;
        }

        private static int AcquireVoice(AudioSource[] voices, float[] startTimes, float now)
        {
            int chosen = 0;
            for (int i = 0; i < voices.Length; i++)
            {
                if (!voices[i].isPlaying)
                {
                    chosen = i;
                    break;
                }

                if (startTimes[i] < startTimes[chosen])
                {
                    chosen = i;
                }
            }

            startTimes[chosen] = now;
            return chosen;
        }

        private static float[] CreateTimeline(int count)
        {
            var times = new float[count];
            Array.Fill(times, float.NegativeInfinity);
            return times;
        }
    }
}
