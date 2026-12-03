using System;

namespace SSW.Shell
{
    internal static class ShellClockText
    {
        private static readonly string[] DayNames = { "일", "월", "화", "수", "목", "금", "토" };

        public static string Time(DateTime time)
        {
            int hour = time.Hour % 12 == 0 ? 12 : time.Hour % 12;
            return (time.Hour < 12 ? "오전 " : "오후 ") + hour + ":" + time.Minute.ToString("00");
        }

        public static string Date(DateTime time)
        {
            return time.Year + "년 " + time.Month + "월 " + time.Day + "일 " + DayNames[(int)time.DayOfWeek] + "요일";
        }
    }
}
