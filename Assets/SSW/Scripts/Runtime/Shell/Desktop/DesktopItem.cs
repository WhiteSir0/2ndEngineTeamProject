using System;
using UnityEngine;

namespace SSW.Shell
{
    internal sealed class DesktopItem
    {
        public DesktopItem(string iconName, string label, Action<RectInt> open, string deleteRefusal, bool acceptsDeletes = false, Vector2Int? homeSlot = null)
        {
            IconName = iconName;
            Label = label;
            Open = open;
            DeleteRefusal = deleteRefusal;
            AcceptsDeletes = acceptsDeletes;
            HomeSlot = homeSlot;
        }

        public string IconName { get; }
        public string Label { get; }
        public Action<RectInt> Open { get; }
        public string DeleteRefusal { get; }
        public bool AcceptsDeletes { get; }
        public Vector2Int? HomeSlot { get; }
    }
}
