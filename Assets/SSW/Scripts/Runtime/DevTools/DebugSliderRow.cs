using System;
using SSW.PixelUI;

namespace SSW.DevTools
{
    internal sealed class DebugSliderRow
    {
        private readonly PixelSlider slider;
        private readonly PixelLabel valueLabel;
        private readonly Func<int, string> describe;

        public DebugSliderRow(PixelSlider slider, PixelLabel valueLabel, Func<int, string> describe)
        {
            this.slider = slider;
            this.valueLabel = valueLabel;
            this.describe = describe;
        }

        public void Select(int value)
        {
            slider.SetValue(value);
        }

        public void Sync(int value)
        {
            if (slider.Value == value)
            {
                return;
            }

            slider.SetValue(value, false);
            valueLabel.SetText(describe(value));
        }
    }
}
