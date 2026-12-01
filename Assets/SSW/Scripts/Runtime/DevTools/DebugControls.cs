using System;
using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal static class DebugControls
    {
        public const int ButtonHeight = 22;
        public const int CheckboxHeight = 16;
        public const int RowPitch = 18;
        public const int GroupChrome = 28;
        public const int SliderLabelWidth = 60;
        public const int ValueWidth = 48;
        public const int Gap = 4;
        private const int SliderThumbWidth = 11;
        private const int SliderBodyHeight = 21;

        public static int ContentWidth(int pageWidth)
        {
            return pageWidth - PixelGroupBox.ContentInset * 2;
        }

        public static DebugSliderRow SliderRow(PixelBuilder rows, int top, int width, string label, int min, int max, int value, Func<int, string> describe, Action<int> changed)
        {
            rows.Label(new RectInt(0, top, SliderLabelWidth, SliderBodyHeight), label, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            int space = width - SliderLabelWidth - Gap * 2 - ValueWidth;
            int sliderWidth = SliderThumbWidth + Math.Max(0, space - SliderThumbWidth) / (max - min) * (max - min);
            int valueX = width - ValueWidth;
            PixelLabel valueLabel = rows.Label(new RectInt(valueX, top, ValueWidth, SliderBodyHeight), describe(value), PixelFontStyle.Regular, PixelTextAlign.Right, PixelTextVertical.Middle);
            PixelSlider slider = rows.Slider(new RectInt(SliderLabelWidth + Gap, top, sliderWidth, PixelSlider.PreferredHeight), min, max, value, step =>
            {
                valueLabel.SetText(describe(step));
                changed(step);
            });
            return new DebugSliderRow(slider, valueLabel, describe);
        }

        public static void Sync(PixelCheckbox checkbox, bool value)
        {
            if (checkbox.IsOn != value)
            {
                checkbox.SetIsOn(value, false);
            }
        }

        public static int GridHeight(int count)
        {
            return (count + 1) / 2 * (ButtonHeight + 2) - 2;
        }

        public static void CommandGrid(PixelBuilder rows, int width, IReadOnlyList<DebugCommand> commands, DebugTools tools)
        {
            int columnWidth = (width - Gap) / 2;
            for (int i = 0; i < commands.Count; i++)
            {
                DebugCommand command = commands[i];
                int x = i % 2 * (columnWidth + Gap);
                int y = i / 2 * (ButtonHeight + 2);
                rows.Button(new RectInt(x, y, columnWidth, ButtonHeight), command.Text, () => tools.Run(command));
            }
        }

        public static void Disable(params UnityEngine.UI.Selectable[] controls)
        {
            foreach (UnityEngine.UI.Selectable control in controls)
            {
                control.interactable = false;
            }
        }
    }
}
