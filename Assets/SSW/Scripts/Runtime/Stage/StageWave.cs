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
        private StageWave(StageWaveKind kind, string description, IReadOnlyList<WavePlan> lanes, IReadOnlyList<StageWindowSpec> layout, int reward)
        {
            Kind = kind;
            Description = description;
            Lanes = lanes;
            Layout = layout;
            Reward = reward;
        }

        public StageWaveKind Kind { get; }
        public string Description { get; }
        public IReadOnlyList<WavePlan> Lanes { get; }
        public IReadOnlyList<StageWindowSpec> Layout { get; }
        public int Reward { get; }
        public BossKind BossKind { get; private set; }
        public int BossHealth { get; private set; }
        public int BossTier { get; private set; }
        public string BossTitle { get; private set; } = string.Empty;
        public string BossStatusFormat { get; private set; } = string.Empty;
        public IReadOnlyList<WaveSpawnKind> Reinforcements { get; private set; } = Array.Empty<WaveSpawnKind>();
        public float CaptureSeconds { get; private set; }
        public float SweepInterval { get; private set; }

        public int PlatformWindows
        {
            get
            {
                int count = 0;
                foreach (StageWindowSpec spec in Layout)
                {
                    if (spec.IsPlatform && spec.Kind != StageWindowKind.Lift)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public static StageWave Battle(string description, IReadOnlyList<WavePlan> lanes, IReadOnlyList<StageWindowSpec> layout)
        {
            return new StageWave(StageWaveKind.Battle, description, lanes, layout, 1);
        }

        public static StageWave Capture(string description, float seconds, IReadOnlyList<WaveSpawnKind> reinforcements, IReadOnlyList<StageWindowSpec> layout, int reward)
        {
            return new StageWave(StageWaveKind.Capture, description, Array.Empty<WavePlan>(), layout, reward)
            {
                CaptureSeconds = seconds,
                Reinforcements = reinforcements
            };
        }

        public static StageWave Boss(string description, BossKind kind, string title, string statusFormat, int health, IReadOnlyList<WaveSpawnKind> reinforcements, IReadOnlyList<StageWindowSpec> layout, int reward)
        {
            return new StageWave(StageWaveKind.Boss, description, Array.Empty<WavePlan>(), layout, reward)
            {
                BossKind = kind,
                BossTitle = title,
                BossStatusFormat = statusFormat,
                BossHealth = health,
                Reinforcements = reinforcements
            };
        }

        public StageWave WithSweeps(float interval)
        {
            SweepInterval = interval;
            return this;
        }

        public StageWave WithBossTier(int tier)
        {
            BossTier = tier;
            return this;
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
                    if (group.Count > 0 && EnemySpawner.CanMorphInto(group.Kind))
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
