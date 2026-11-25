using System;
using System.Collections.Generic;
using SSW.Play;

namespace SSW.Stage
{
    internal enum StageWaveKind
    {
        Battle,
        Capture,
        Boss
    }

    internal sealed class StageWave
    {
        private StageWave(StageWaveKind kind, string description, IReadOnlyList<WavePlan> lanes, int windows, int reward)
        {
            Kind = kind;
            Description = description;
            Lanes = lanes;
            Windows = windows;
            Reward = reward;
        }

        public StageWaveKind Kind { get; }
        public string Description { get; }
        public IReadOnlyList<WavePlan> Lanes { get; }
        public int Windows { get; }
        public int Reward { get; }
        public int BossHealth { get; private set; }
        public string BossTitle { get; private set; } = string.Empty;
        public IReadOnlyList<WaveSpawnKind> Reinforcements { get; private set; } = Array.Empty<WaveSpawnKind>();
        public float CaptureSeconds { get; private set; }

        public static StageWave Battle(string description, IReadOnlyList<WavePlan> lanes, int windows)
        {
            return new StageWave(StageWaveKind.Battle, description, lanes, windows, 1);
        }

        public static StageWave Capture(string description, float seconds, IReadOnlyList<WaveSpawnKind> reinforcements, int windows, int reward)
        {
            return new StageWave(StageWaveKind.Capture, description, Array.Empty<WavePlan>(), windows, reward)
            {
                CaptureSeconds = seconds,
                Reinforcements = reinforcements
            };
        }

        public static StageWave Boss(string description, string title, int health, IReadOnlyList<WaveSpawnKind> reinforcements, int windows, int reward)
        {
            return new StageWave(StageWaveKind.Boss, description, Array.Empty<WavePlan>(), windows, reward)
            {
                BossTitle = title,
                BossHealth = health,
                Reinforcements = reinforcements
            };
        }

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

        public bool TryFindMorphTarget(out WaveSpawnKind kind)
        {
            foreach (WavePlan lane in Lanes)
            {
                foreach (WaveGroup group in lane.Groups)
                {
                    if (EnemySpawner.CanMorphInto(group.Kind))
                    {
                        kind = group.Kind;
                        return true;
                    }
                }
            }

            kind = WaveSpawnKind.FileWorm;
            return false;
        }
    }
}
