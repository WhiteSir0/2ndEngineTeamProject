namespace SSW.Stage
{
    internal readonly struct StageResult
    {
        public StageResult(bool cleared, string nodeTitle, int wavesDone, int waveCount, int levelsEarned, int levelsHeld, StageRecord record, int maxHealth)
        {
            Record = record;
            MaxHealth = maxHealth;
            Cleared = cleared;
            NodeTitle = nodeTitle;
            WavesDone = wavesDone;
            WaveCount = waveCount;
            LevelsEarned = levelsEarned;
            LevelsHeld = levelsHeld;
        }

        public bool Cleared { get; }
        public string NodeTitle { get; }
        public int WavesDone { get; }
        public int WaveCount { get; }
        public int LevelsEarned { get; }
        public int LevelsHeld { get; }
        public StageRecord Record { get; }
        public int MaxHealth { get; }
    }
}
