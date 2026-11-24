using System.Collections.Generic;
using NUnit.Framework;
using SSW.Play;
using SSW.Stage;

namespace SSW.Tests.Stage
{
    public sealed class StageCatalogTests
    {
        [Test]
        public void Resolve_FindsComputerAndNodeFromStageId()
        {
            StageInfo stage = StageCatalog.Resolve("dayul-2");

            Assert.That(stage.Computer.Id, Is.EqualTo("dayul"));
            Assert.That(stage.Index, Is.EqualTo(1));
            Assert.That(stage.Id, Is.EqualTo("dayul-2"));
            Assert.That(stage.IsBoss, Is.False);
            Assert.That(stage.Title, Is.EqualTo("다율쌤 컴퓨터 · 2번 노드"));
        }

        [Test]
        public void Resolve_UnknownIdFallsBackToFirstNode()
        {
            StageInfo stage = StageCatalog.Resolve(string.Empty);

            Assert.That(stage.Id, Is.EqualTo("myeonghui-1"));
            Assert.That(stage.Waves.Count, Is.EqualTo(3));
        }

        [Test]
        public void Resolve_BossNodeIsMarkedAsFinal()
        {
            StageInfo stage = StageCatalog.Resolve("seonhan-boss");

            Assert.That(stage.IsBoss, Is.True);
            Assert.That(stage.Title, Is.EqualTo("선한쌤 컴퓨터 · 최종 노드"));
        }

        [Test]
        public void FirstNode_GoesWormsThenPopupsThenBoth()
        {
            IReadOnlyList<StageWave> waves = StageCatalog.WavesFor(0);

            Assert.That(waves.Count, Is.EqualTo(3));
            Assert.That(Kinds(waves[0]), Is.EqualTo(new[] { WaveSpawnKind.FileWorm }));
            Assert.That(Kinds(waves[1]), Is.EqualTo(new[] { WaveSpawnKind.ErrorPopup }));
            Assert.That(Kinds(waves[2]), Is.EqualTo(new[] { WaveSpawnKind.FileWorm, WaveSpawnKind.ErrorPopup }));
        }

        [Test]
        public void LaterNodes_HaveMoreWavesAndEnemies()
        {
            Assert.That(StageCatalog.WavesFor(0).Count, Is.EqualTo(3));
            Assert.That(StageCatalog.WavesFor(1).Count, Is.EqualTo(4));
            Assert.That(StageCatalog.WavesFor(2).Count, Is.EqualTo(5));
            Assert.That(StageCatalog.WavesFor(3).Count, Is.EqualTo(5));
            Assert.That(Total(StageCatalog.WavesFor(1)), Is.GreaterThan(Total(StageCatalog.WavesFor(0))));
            Assert.That(Total(StageCatalog.WavesFor(3)), Is.GreaterThan(Total(StageCatalog.WavesFor(2))));
        }

        [Test]
        public void EveryWave_OpensAtLeastOneWindowAndHasEnemies()
        {
            for (int index = 0; index < 4; index++)
            {
                foreach (StageWave wave in StageCatalog.WavesFor(index))
                {
                    Assert.That(wave.Windows, Is.InRange(1, 3));
                    Assert.That(wave.EnemyCount, Is.GreaterThan(0));
                }
            }
        }

        private static WaveSpawnKind[] Kinds(StageWave wave)
        {
            List<WaveSpawnKind> kinds = new List<WaveSpawnKind>();
            foreach (WavePlan lane in wave.Lanes)
            {
                foreach (WaveGroup group in lane.Groups)
                {
                    kinds.Add(group.Kind);
                }
            }

            return kinds.ToArray();
        }

        private static int Total(IReadOnlyList<StageWave> waves)
        {
            int total = 0;
            foreach (StageWave wave in waves)
            {
                total += wave.EnemyCount;
            }

            return total;
        }
    }
}
