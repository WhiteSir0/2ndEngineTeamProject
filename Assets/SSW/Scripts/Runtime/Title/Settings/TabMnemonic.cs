using System;
using SSW.PixelUI;
using UnityEngine.UI;

namespace SSW.Title.Settings
{
    internal sealed class TabMnemonic : IPixelFocusable
    {
        private readonly PixelTabControl tabs;
        private readonly int index;
        private readonly Action<int> select;

        public TabMnemonic(PixelTabControl tabs, int index, Action<int> select)
        {
            this.tabs = tabs;
            this.index = index;
            this.select = select;
        }

        public Selectable Selectable => tabs;
        public bool CapturesTyping => false;
        public bool IsTabStop => false;

        public bool HandleCommand(PixelKeyCommand command)
        {
            return tabs.HandleCommand(command);
        }

        public void OnMnemonic()
        {
            select(index);
        }
    }
}
