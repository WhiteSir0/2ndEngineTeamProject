namespace SSW.Play
{
    public sealed class Experience
    {
        private const int FirstLevelCost = 5;
        private const int CostGrowth = 2;

        public Experience(int current, int levelsGained)
        {
            Current = current;
            LevelsGained = levelsGained;
        }

        public int Current { get; private set; }
        public int LevelsGained { get; private set; }
        public int Needed => FirstLevelCost + CostGrowth * LevelsGained;
        public float Ratio => Current / (float)Needed;

        public int Add(int amount)
        {
            int levels = 0;
            Current += amount;
            while (Current >= Needed)
            {
                Current -= Needed;
                LevelsGained++;
                levels++;
            }

            return levels;
        }
    }
}
