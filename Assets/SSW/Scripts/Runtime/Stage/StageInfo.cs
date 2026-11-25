using System.Collections.Generic;
using SSW.UserSelect;

namespace SSW.Stage
{
    internal sealed class StageInfo
    {
        public StageInfo(TeacherComputer computer, int index, IReadOnlyList<StageWave> waves)
        {
            Computer = computer;
            Index = index;
            Waves = waves;
        }

        public TeacherComputer Computer { get; }
        public int Index { get; }
        public IReadOnlyList<StageWave> Waves { get; }
        public string Id => Computer.StageIds[Index];
        public bool IsBoss => Index == Computer.StageIds.Count - 1;
        public int ComputerIndex => IndexOf(Computer);
        public string ComputerName => string.Format(StageTexts.ComputerFormat, Computer.Name);
        public string Title => IsBoss ? string.Format(StageTexts.BossNodeFormat, Computer.Name) : string.Format(StageTexts.NodeFormat, Computer.Name, Index + 1);

        public int TotalReward
        {
            get
            {
                int total = 0;
                foreach (StageWave wave in Waves)
                {
                    total += wave.Reward;
                }

                return total;
            }
        }

        private static int IndexOf(TeacherComputer computer)
        {
            for (int i = 0; i < TeacherComputers.Count; i++)
            {
                if (TeacherComputers.All[i] == computer)
                {
                    return i;
                }
            }

            return 0;
        }

        public int RetryWaveIndex(int reachedWave)
        {
            for (int i = reachedWave; i >= 0; i--)
            {
                if (Waves[i].Kind == StageWaveKind.Boss)
                {
                    return i;
                }
            }

            return 0;
        }
    }
}
