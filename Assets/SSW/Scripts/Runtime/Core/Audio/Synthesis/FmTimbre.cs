namespace SSW.Core.Audio.Synthesis
{
    internal readonly struct FmTimbre
    {
        public FmTimbre(float ratio, float index, float indexDecaySeconds)
        {
            Ratio = ratio;
            Index = index;
            IndexDecaySeconds = indexDecaySeconds;
        }

        public static FmTimbre Glass => new FmTimbre(2f, 1.8f, 0.18f);

        public static FmTimbre ElectricPiano => new FmTimbre(1f, 1.3f, 0.35f);

        public static FmTimbre Bell => new FmTimbre(3.5f, 1.1f, 0.6f);

        public static FmTimbre Brass => new FmTimbre(1f, 3f, 0.22f);

        public float Ratio { get; }

        public float Index { get; }

        public float IndexDecaySeconds { get; }
    }
}
