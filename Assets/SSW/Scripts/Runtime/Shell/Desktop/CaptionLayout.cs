using System;

namespace SSW.Shell
{
    internal static class CaptionLayout
    {
        public static string Wrap(string text, int maxWidth, Func<string, int> measure)
        {
            if (measure(text) <= maxWidth)
            {
                return text;
            }

            int best = -1;
            int bestWidth = int.MaxValue;
            for (int i = text.IndexOf(' '); i >= 0; i = text.IndexOf(' ', i + 1))
            {
                int width = Math.Max(measure(text.Substring(0, i)), measure(text.Substring(i + 1)));
                if (width < bestWidth)
                {
                    bestWidth = width;
                    best = i;
                }
            }

            return best < 0 ? text : text.Substring(0, best) + "\n" + text.Substring(best + 1);
        }
    }
}
