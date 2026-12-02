using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.PixelUI
{
    public sealed class PixelMenus
    {
        private readonly PixelScreen screen;
        private readonly PixelKit kit;
        private readonly PixelKeyboard keys;
        private MenuSession current;

        internal PixelMenus(PixelScreen screen, PixelKit kit, PixelKeyboard keys)
        {
            this.screen = screen;
            this.kit = kit;
            this.keys = keys;
        }

        public bool IsOpen => current != null;

        public PixelPopupMenu OpenAt(IReadOnlyList<PopupMenuItem> items, Vector2Int point, PopupMenuOptions options = null, Action closed = null)
        {
            return Open(items, options, closed, size => PixelRectMath.PlaceAtPoint(point, size, screen.Bounds));
        }

        public PixelPopupMenu OpenAbove(IReadOnlyList<PopupMenuItem> items, RectInt anchor, PopupMenuOptions options = null, Action closed = null)
        {
            return Open(items, options, closed, size => PixelRectMath.PlaceAbove(anchor, size, screen.Bounds));
        }

        public PixelPopupMenu OpenBelow(IReadOnlyList<PopupMenuItem> items, RectInt anchor, PopupMenuOptions options = null, Action closed = null)
        {
            return Open(items, options, closed, size => PixelRectMath.PlaceBelow(anchor, size, screen.Bounds));
        }

        public void CloseAll()
        {
            if (current != null)
            {
                current.Finish();
            }
        }

        internal void Release(MenuSession session)
        {
            if (current == session)
            {
                current = null;
            }
        }

        private PixelPopupMenu Open(IReadOnlyList<PopupMenuItem> items, PopupMenuOptions options, Action closed, Func<Vector2Int, PopupPlacement> place)
        {
            CloseAll();
            MenuSession session = new MenuSession(this, screen, kit, keys, options ?? new PopupMenuOptions(), closed);
            current = session;
            return session.OpenRoot(items, place);
        }
    }
}
