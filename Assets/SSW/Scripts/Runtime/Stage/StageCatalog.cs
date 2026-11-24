using System.Collections.Generic;
using SSW.Play;
using SSW.UserSelect;

namespace SSW.Stage
{
    internal static class StageCatalog
    {
        private const float WormInterval = 1.4f;
        private const float PopupInterval = 1.1f;

        public static StageInfo Resolve(string stageId)
        {
            foreach (TeacherComputer computer in TeacherComputers.All)
            {
                for (int i = 0; i < computer.StageIds.Count; i++)
                {
                    if (computer.StageIds[i] == stageId)
                    {
                        return new StageInfo(computer, i, WavesFor(i));
                    }
                }
            }

            return new StageInfo(TeacherComputers.All[0], 0, WavesFor(0));
        }

        public static IReadOnlyList<StageWave> WavesFor(int index)
        {
            switch (index)
            {
                case 0:
                    return new[] { Worms(4, 1), Popups(3, 2), Mixed(3, 2, 3) };
                case 1:
                    return new[] { Worms(5, 1), Popups(3, 2), Mixed(4, 2, 3), Mixed(5, 3, 3) };
                case 2:
                    return new[] { Worms(5, 1), Popups(4, 2), Mixed(4, 2, 3), Worms(7, 2), Mixed(5, 4, 3) };
                default:
                    return new[] { Worms(6, 1), Popups(4, 2), Mixed(5, 3, 3), Mixed(6, 3, 3), Mixed(8, 4, 3) };
            }
        }

        private static StageWave Worms(int count, int windows)
        {
            return new StageWave(StageTexts.WormWave, new[] { Lane(WaveSpawnKind.FileWorm, count, WormInterval) }, windows);
        }

        private static StageWave Popups(int count, int windows)
        {
            return new StageWave(StageTexts.PopupWave, new[] { Lane(WaveSpawnKind.ErrorPopup, count, PopupInterval) }, windows);
        }

        private static StageWave Mixed(int worms, int popups, int windows)
        {
            return new StageWave(StageTexts.MixedWave, new[] { Lane(WaveSpawnKind.FileWorm, worms, WormInterval), Lane(WaveSpawnKind.ErrorPopup, popups, PopupInterval * 2f) }, windows);
        }

        private static WavePlan Lane(WaveSpawnKind kind, int count, float interval)
        {
            return new WavePlan(string.Empty, new[] { new WaveGroup(kind, count, interval, string.Empty) });
        }
    }
}
