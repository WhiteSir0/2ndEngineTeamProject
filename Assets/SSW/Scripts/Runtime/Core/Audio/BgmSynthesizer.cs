using System;
using SSW.Core.Audio.Recipes;
using SSW.Core.Audio.Synthesis;

namespace SSW.Core.Audio
{
    public sealed class BgmSynthesizer
    {
        public const int SampleRate = SampleBuffer.DefaultSampleRate;
        public const float PeakLevel = 0.85f;

        private readonly int seed;

        public BgmSynthesizer(int seed)
        {
            this.seed = seed;
        }

        public float[] Render(BgmTrack track)
        {
            SampleBuffer buffer = Compose(track, new SynthRandom(unchecked(seed * 7919 ^ (int)track)));
            buffer.Normalize(PeakLevel);
            return buffer.Samples;
        }

        private static SampleBuffer Compose(BgmTrack track, SynthRandom random)
        {
            switch (track)
            {
                case BgmTrack.Desktop:
                    return MusicTracks.Desktop(random);
                case BgmTrack.Battle:
                    return MusicTracks.Battle(random);
                case BgmTrack.Boss:
                    return MusicTracks.Boss(random);
                case BgmTrack.Principal:
                    return MusicTracks.Principal(random);
                default:
                    throw new ArgumentOutOfRangeException(nameof(track), track, null);
            }
        }
    }
}
