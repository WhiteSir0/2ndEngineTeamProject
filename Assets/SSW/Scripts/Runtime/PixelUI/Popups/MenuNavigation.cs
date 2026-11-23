using System.Collections.Generic;

namespace SSW.PixelUI
{
    public readonly struct MenuEntryState
    {
        public MenuEntryState(bool isSeparator, bool enabled, char mnemonic, bool hasSubmenu)
        {
            IsSeparator = isSeparator;
            Enabled = enabled;
            Mnemonic = mnemonic;
            HasSubmenu = hasSubmenu;
        }

        public bool IsSeparator { get; }
        public bool Enabled { get; }
        public char Mnemonic { get; }
        public bool HasSubmenu { get; }
    }

    public readonly struct MenuMnemonicResult
    {
        public MenuMnemonicResult(int index, bool activate)
        {
            Index = index;
            Activate = activate;
        }

        public int Index { get; }
        public bool Activate { get; }
        public bool Found => Index >= 0;
    }

    public sealed class MenuNavigation
    {
        private readonly MenuEntryState[] entries;

        public MenuNavigation(IReadOnlyList<MenuEntryState> source)
        {
            entries = new MenuEntryState[source.Count];
            for (int i = 0; i < entries.Length; i++)
            {
                entries[i] = source[i];
            }
        }

        public int Highlighted { get; private set; } = -1;
        public int Count => entries.Length;

        public MenuEntryState this[int index] => entries[index];

        public bool CanHighlight(int index)
        {
            return index >= 0 && index < entries.Length && !entries[index].IsSeparator;
        }

        public void Highlight(int index)
        {
            Highlighted = CanHighlight(index) ? index : -1;
        }

        public int MoveNext()
        {
            return Step(1);
        }

        public int MovePrevious()
        {
            return Step(-1);
        }

        public MenuMnemonicResult FindMnemonic(char typed)
        {
            int first = -1;
            int afterCurrent = -1;
            int matches = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].IsSeparator || !SSW.PixelUI.Mnemonic.Matches(entries[i].Mnemonic, typed))
                {
                    continue;
                }

                matches++;
                if (first < 0)
                {
                    first = i;
                }

                if (afterCurrent < 0 && i > Highlighted)
                {
                    afterCurrent = i;
                }
            }

            if (matches == 0)
            {
                return new MenuMnemonicResult(-1, false);
            }

            Highlighted = afterCurrent >= 0 ? afterCurrent : first;
            return new MenuMnemonicResult(Highlighted, matches == 1);
        }

        private int Step(int direction)
        {
            int count = entries.Length;
            if (count == 0)
            {
                return -1;
            }

            int start = Highlighted >= 0 ? Highlighted : (direction > 0 ? -1 : count);
            for (int step = 1; step <= count; step++)
            {
                int index = ((start + step * direction) % count + count) % count;
                if (!entries[index].IsSeparator)
                {
                    Highlighted = index;
                    return index;
                }
            }

            return Highlighted;
        }
    }
}
