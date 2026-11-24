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
        public string ComputerName => string.Format(StageTexts.ComputerFormat, Computer.Name);
        public string Title => IsBoss ? string.Format(StageTexts.BossNodeFormat, Computer.Name) : string.Format(StageTexts.NodeFormat, Computer.Name, Index + 1);
    }
}
