using UnityEngine;

namespace SSW.Play
{
    internal static class ProgramLabels
    {
        private const int MaxPercent = 100;
        private const int MaxTrack = 99;
        private const int MaxSeconds = 600;
        private const int MaxPages = 99;
        private static readonly string[] Percents = Build(MaxPercent, ProgramBossTexts.DefragProgressFormat);
        private static readonly string[] Pages = Build(MaxPages, ProgramBossTexts.PrinterPagesFormat);
        private static readonly string[] Tracks = BuildTracks();
        private static readonly string[] Clock = BuildClock();

        public static string DefragPercent(int percent)
        {
            return Percents[Mathf.Clamp(percent, 0, MaxPercent)];
        }

        public static string PrinterPages(int pages)
        {
            return Pages[Mathf.Clamp(pages, 0, MaxPages)];
        }

        public static string Track(int track)
        {
            return Tracks[Mathf.Clamp(track, 0, MaxTrack)];
        }

        public static string PlayClock(int seconds)
        {
            return Clock[(int)Mathf.Repeat(seconds, MaxSeconds)];
        }

        private static string[] Build(int max, string format)
        {
            string[] table = new string[max + 1];
            for (int i = 0; i <= max; i++)
            {
                table[i] = string.Format(format, i);
            }

            return table;
        }

        private static string[] BuildTracks()
        {
            string[] table = new string[MaxTrack + 1];
            for (int i = 0; i <= MaxTrack; i++)
            {
                table[i] = "[" + i.ToString("00") + "]";
            }

            return table;
        }

        private static string[] BuildClock()
        {
            string[] table = new string[MaxSeconds];
            for (int i = 0; i < MaxSeconds; i++)
            {
                table[i] = (i / 60).ToString("00") + ":" + (i % 60).ToString("00");
            }

            return table;
        }
    }
}
