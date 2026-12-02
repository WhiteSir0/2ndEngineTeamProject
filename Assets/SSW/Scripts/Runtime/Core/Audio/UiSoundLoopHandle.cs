namespace SSW.Core.Audio
{
    public readonly struct UiSoundLoopHandle
    {
        internal UiSoundLoopHandle(int voice, int generation)
        {
            Voice = voice;
            Generation = generation;
        }

        public bool IsValid => Generation > 0;

        internal int Voice { get; }

        internal int Generation { get; }
    }
}
