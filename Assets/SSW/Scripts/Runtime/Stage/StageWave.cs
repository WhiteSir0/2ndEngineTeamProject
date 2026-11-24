using System.Collections.Generic;
using SSW.Play;

namespace SSW.Stage
{
    internal sealed class StageWave
    {
        public StageWave(string description, IReadOnlyList<WavePlan> lanes, int windows)
        {
            Description = description;
            Lanes = lanes;
            Windows = windows;
        }

        public string Description { get; }
        public IReadOnlyList<WavePlan> Lanes { get; }
        public int Windows { get; }

        public int EnemyCount
        {
            get
            {
                int total = 0;
                foreach (WavePlan lane in Lanes)
                {
                    foreach (WaveGroup group in lane.Groups)
                    {
                        total += group.Count;
                    }
                }

                return total;
            }
        }
    }
}
