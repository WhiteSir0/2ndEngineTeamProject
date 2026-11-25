using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.PixelUI
{
    public sealed class PopupMenuItem
    {
        private PopupMenuItem(string text, Sprite icon, Action invoked, IReadOnlyList<PopupMenuItem> children, bool isSeparator, bool enabled)
        {
            Text = text;
            Icon = icon;
            Invoked = invoked;
            Children = children;
            IsSeparator = isSeparator;
            Enabled = enabled;
        }

        public string Text { get; }
        public Sprite Icon { get; }
        public Action Invoked { get; }
        public IReadOnlyList<PopupMenuItem> Children { get; }
        public bool IsSeparator { get; }
        public bool Enabled { get; set; }
        public bool Checked { get; set; }
        public bool HasChildren => Children != null && Children.Count > 0;

        public static PopupMenuItem Command(string text, Action invoked, Sprite icon = null, bool enabled = true)
        {
            return new PopupMenuItem(text, icon, invoked, null, false, enabled);
        }

        public static PopupMenuItem Submenu(string text, IReadOnlyList<PopupMenuItem> children, Sprite icon = null, bool enabled = true)
        {
            return new PopupMenuItem(text, icon, null, children, false, enabled);
        }

        public static PopupMenuItem Separator()
        {
            return new PopupMenuItem(string.Empty, null, null, null, true, false);
        }

        internal MenuEntryState ToState()
        {
            return new MenuEntryState(IsSeparator, Enabled, IsSeparator ? '\0' : Mnemonic.Parse(Text).Key, HasChildren);
        }
    }

    public sealed class PopupMenuOptions
    {
        public PixelIconSize IconSize { get; set; } = PixelIconSize.Small;
        public PixelFontStyle Font { get; set; } = PixelFontStyle.Regular;
        public int ItemHeight { get; set; }
        public int MinWidth { get; set; }
        public int BannerWidth { get; set; }
        public float RevealDuration { get; set; } = 0.14f;
        public int RevealSteps { get; set; } = 7;
        public PixelLayer Layer { get; set; } = PixelLayer.Popups;

        internal int ResolvedItemHeight => ItemHeight > 0 ? ItemHeight : (IconSize == PixelIconSize.Large ? 36 : 18);
        internal int IconEdge => IconSize == PixelIconSize.Large ? 32 : 16;

        internal PopupMenuOptions ForSubmenu()
        {
            return new PopupMenuOptions
            {
                Font = Font,
                RevealDuration = RevealDuration,
                RevealSteps = RevealSteps,
                Layer = Layer
            };
        }
    }
}
