using System;

namespace SSW.Shell
{
    internal static class ShellClockText
    {
        public static string Time(DateTime time)
        {
            int hour = time.Hour % 12 == 0 ? 12 : time.Hour % 12;
            return string.Format(Mal.clockfmt, time.Hour < 12 ? Mal.am : Mal.pm, hour, time.Minute);
        }

        public static string Date(DateTime time)
        {
            return string.Format(Mal.datefmt, time.Year, time.Month, time.Day, Mal.weekdays[(int)time.DayOfWeek]);
        }
    }
}
