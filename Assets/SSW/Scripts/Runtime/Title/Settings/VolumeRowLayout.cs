using System;

namespace SSW.Title.Settings
{
    internal readonly struct VolumeRowLayout
    {
        public const int SliderThumbWidth = 11;
        public const int SliderBodyHeight = 21;
        private const int Gap = 4;

        public VolumeRowLayout(int labelWidth, int lowWidth, int highWidth, int rowWidth)
        {
            LabelWidth = labelWidth;
            LowWidth = lowWidth;
            HighWidth = highWidth;
            LowX = labelWidth + Gap;
            SliderX = LowX + lowWidth + Gap;
            SliderWidth = FitSliderWidth(rowWidth - SliderX - Gap - highWidth, VolumeScale.Steps);
            HighX = SliderX + SliderWidth + Gap;
        }

        public int LabelWidth { get; }
        public int LowX { get; }
        public int LowWidth { get; }
        public int SliderX { get; }
        public int SliderWidth { get; }
        public int HighX { get; }
        public int HighWidth { get; }

        public static int FitSliderWidth(int space, int steps)
        {
            int travel = Math.Max(0, space - SliderThumbWidth) / steps * steps;
            return SliderThumbWidth + travel;
        }
    }
}
