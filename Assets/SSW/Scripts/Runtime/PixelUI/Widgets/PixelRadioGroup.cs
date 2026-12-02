using System;
using System.Collections.Generic;
using SSW.Core.Audio;

namespace SSW.PixelUI
{
    public sealed class PixelRadioGroup
    {
        private readonly List<PixelRadioButton> buttons = new List<PixelRadioButton>(4);
        private readonly IUiSoundPlayer sound;

        public PixelRadioGroup(IUiSoundPlayer sound)
        {
            this.sound = sound;
        }

        public event Action<int> SelectionChanged;

        public int SelectedIndex { get; private set; } = -1;
        public IReadOnlyList<PixelRadioButton> Buttons => buttons;

        public void Select(int index, bool notify = true)
        {
            if (index == SelectedIndex)
            {
                return;
            }

            SelectedIndex = index;
            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].SetChecked(i == index);
            }

            if (notify)
            {
                SelectionChanged?.Invoke(index);
            }
        }

        internal int Register(PixelRadioButton button)
        {
            buttons.Add(button);
            return buttons.Count - 1;
        }

        internal void Choose(int index)
        {
            if (index == SelectedIndex)
            {
                return;
            }

            sound.Play(UiSound.Toggle);
            Select(index);
        }

        internal void Step(int fromIndex, int direction)
        {
            int count = buttons.Count;
            for (int step = 1; step < count; step++)
            {
                int index = ((fromIndex + step * direction) % count + count) % count;
                PixelRadioButton candidate = buttons[index];
                if (candidate.isActiveAndEnabled && candidate.IsInteractable())
                {
                    candidate.Select();
                    Choose(index);
                    return;
                }
            }
        }
    }
}
