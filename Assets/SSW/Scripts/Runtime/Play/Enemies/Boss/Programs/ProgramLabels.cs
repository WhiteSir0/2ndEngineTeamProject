using UnityEngine;

namespace SSW.Play
{
    internal static class ProgramLabels
    {
        private const int MaxPages = 99;
        private static readonly string[] Pages = Build(MaxPages, Mal.pagesfmt);

        public static string PrinterPages(int pages)
        {
            return Pages[Mathf.Clamp(pages, 0, MaxPages)];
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
    }
}
