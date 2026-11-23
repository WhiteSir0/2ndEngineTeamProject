using System;

namespace SSW.Shell
{
    internal static class TaskButtonLayout
    {
        public const int MaxWidth = 128;
        public const int Gap = 3;
        public const string Ellipsis = "...";

        public static int ButtonWidth(int available, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int fair = (available - Gap * (count - 1)) / count;
            return Math.Max(1, Math.Min(MaxWidth, fair));
        }

        public static string Ellipsize(string text, int maxWidth, Func<string, int> measure)
        {
            if (measure(text) <= maxWidth)
            {
                return text;
            }

            for (int length = text.Length - 1; length > 0; length--)
            {
                string candidate = text.Substring(0, length).TrimEnd() + Ellipsis;
                if (measure(candidate) <= maxWidth)
                {
                    return candidate;
                }
            }

            return Ellipsis;
        }
    }
}
