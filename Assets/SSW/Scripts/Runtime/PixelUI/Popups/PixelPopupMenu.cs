using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelPopupMenu : MonoBehaviour
    {
        private const int Border = 3;
        private const int SeparatorHeight = 8;
        private const int RightPadding = 12;
        private const int SubmenuColumn = 16;
        private const int ArrowWidth = 4;
        private const int ArrowHeight = 7;
        private const int ArrowRight = 6;
        private const int CheckSize = 7;
        private const float HoverDelay = 0.3f;

        private MenuSession session;
        private PixelKit kit;
        private PopupMenuOptions options;
        private IReadOnlyList<PopupMenuItem> items;
        private MenuNavigation navigation;
        private RectTransform root;
        private RectTransform mask;
        private RectTransform content;
        private RectTransform banner;
        private PixelMenuItemView[] views;
        private RectInt[] itemRects;
        private Vector2Int size;
        private RectInt bounds;
        private PopupDirection direction;
        private PixelTweenHandle hoverTimer;

        public int Depth { get; private set; }
        public int ParentIndex { get; private set; }
        public RectTransform Root => root;
        public RectTransform Banner => banner;
        public RectInt Bounds => bounds;
        public Vector2Int Size => size;
        public IReadOnlyList<PopupMenuItem> Items => items;
        public int Highlighted => navigation.Highlighted;

        internal static PixelPopupMenu Create(MenuSession session, PixelKit kit, RectTransform layer, IReadOnlyList<PopupMenuItem> items, PopupMenuOptions options, int depth, int parentIndex)
        {
            RectTransform rootRect = PixelNode.Create("PopupMenu", layer);
            RectTransform maskRect = PixelNode.Create("Reveal", rootRect);
            maskRect.gameObject.AddComponent<RectMask2D>();
            RectTransform contentRect = PixelNode.Create("Content", maskRect);

            PixelPopupMenu menu = rootRect.gameObject.AddComponent<PixelPopupMenu>();
            menu.session = session;
            menu.kit = kit;
            menu.items = items;
            menu.options = options;
            menu.Depth = depth;
            menu.ParentIndex = parentIndex;
            menu.root = rootRect;
            menu.mask = maskRect;
            menu.content = contentRect;
            menu.Build();
            return menu;
        }

        internal void Show(PopupPlacement placement)
        {
            bounds = new RectInt(placement.TopLeft, size);
            direction = placement.Direction;
            PixelNode.Place(root, bounds);
            ConfigureReveal();
            int full = IsVertical ? size.y : size.x;
            if (options.RevealDuration <= 0f)
            {
                SetReveal(full);
                return;
            }

            SetReveal(0);
            kit.Tweens.Pixels(0, full, new PixelTweenSettings(options.RevealDuration).WithSteps(options.RevealSteps), SetReveal, null, root);
        }

        internal RectInt ItemRect(int index)
        {
            RectInt local = itemRects[index];
            return new RectInt(bounds.x + local.x, bounds.y + local.y, local.width, local.height);
        }

        internal void SetHighlight(int index)
        {
            int previous = navigation.Highlighted;
            navigation.Highlight(index);
            ApplyHighlight(previous);
        }

        internal void MoveHighlight(int step)
        {
            int previous = navigation.Highlighted;
            if (step > 0)
            {
                navigation.MoveNext();
            }
            else
            {
                navigation.MovePrevious();
            }

            ApplyHighlight(previous);
        }

        internal MenuMnemonicResult HighlightMnemonic(char typed)
        {
            int previous = navigation.Highlighted;
            MenuMnemonicResult result = navigation.FindMnemonic(typed);
            ApplyHighlight(previous);
            return result;
        }

        internal void OnItemEnter(int index)
        {
            SetHighlight(index);
            hoverTimer.Cancel();
            PixelPopupMenu child = session.ChildOf(this);
            if (child != null && child.ParentIndex == index)
            {
                return;
            }

            if (child == null && !items[index].HasChildren)
            {
                return;
            }

            hoverTimer = kit.Tweens.Delay(HoverDelay, () => session.SyncSubmenu(this, index), root);
        }

        internal void OnItemExit(int index)
        {
            PixelPopupMenu child = session.ChildOf(this);
            if (child != null && child.ParentIndex == index)
            {
                return;
            }

            hoverTimer.Cancel();
            if (navigation.Highlighted == index)
            {
                SetHighlight(-1);
            }
        }

        internal void OnItemClick(int index)
        {
            hoverTimer.Cancel();
            session.Invoke(this, index, false);
        }

        internal void Close()
        {
            hoverTimer.Cancel();
            Destroy(root.gameObject);
        }

        private bool IsVertical => direction == PopupDirection.Down || direction == PopupDirection.Up;

        private void Build()
        {
            PixelLabelStyle style = kit.Text(options.Font, PixelTextAlign.Left, PixelTextVertical.Middle);
            int itemHeight = options.ResolvedItemHeight;
            int iconEdge = options.IconEdge;
            bool large = options.IconSize == PixelIconSize.Large;
            int iconX = large ? 3 : 2;
            int textX = iconX + iconEdge + (large ? 8 : 6);
            int bannerWidth = Mathf.Max(0, options.BannerWidth);

            bool anySubmenu = false;
            int widestText = 0;
            int innerHeight = 0;
            MenuEntryState[] states = new MenuEntryState[items.Count];
            for (int i = 0; i < items.Count; i++)
            {
                PopupMenuItem item = items[i];
                states[i] = item.ToState();
                innerHeight += item.IsSeparator ? SeparatorHeight : itemHeight;
                if (item.IsSeparator)
                {
                    continue;
                }

                anySubmenu |= item.HasChildren;
                widestText = Mathf.Max(widestText, PixelText.MeasureWidth(style.Font, style.PixelSize, Mnemonic.Parse(item.Text).Plain));
            }

            int trailing = anySubmenu ? SubmenuColumn + ArrowRight : RightPadding;
            int innerWidth = Mathf.Max(options.MinWidth - Border * 2 - bannerWidth, textX + widestText + trailing);
            size = new Vector2Int(Border * 2 + bannerWidth + innerWidth, Border * 2 + innerHeight);
            content.sizeDelta = size;

            Image frame = PixelNode.CreateStretchedImage("Frame", content, kit.Sprites.MenuFrame, Color.white, true);
            frame.type = Image.Type.Sliced;
            if (bannerWidth > 0)
            {
                banner = PixelNode.Create("Banner", content);
                PixelNode.Place(banner, Border, Border, bannerWidth, innerHeight);
            }

            views = new PixelMenuItemView[items.Count];
            itemRects = new RectInt[items.Count];
            int x = Border + bannerWidth;
            int y = Border;
            for (int i = 0; i < items.Count; i++)
            {
                PopupMenuItem item = items[i];
                int height = item.IsSeparator ? SeparatorHeight : itemHeight;
                RectInt rect = new RectInt(x, y, innerWidth, height);
                itemRects[i] = rect;
                if (item.IsSeparator)
                {
                    Image separator = PixelNode.CreateImage("Separator", content, new RectInt(x + 1, y + (SeparatorHeight - 2) / 2, innerWidth - 2, 2), kit.Sprites.SeparatorH, Color.white);
                    separator.type = Image.Type.Simple;
                }
                else
                {
                    views[i] = BuildItem(i, item, rect, style, iconX, iconEdge, textX);
                }

                y += height;
            }

            navigation = new MenuNavigation(states);
        }

        private PixelMenuItemView BuildItem(int index, PopupMenuItem item, RectInt rect, PixelLabelStyle style, int iconX, int iconEdge, int textX)
        {
            RectTransform itemRoot = PixelNode.Create("Item", content);
            PixelNode.Place(itemRoot, rect);
            itemRoot.gameObject.AddComponent<PixelHitArea>();
            Image highlight = PixelNode.CreateStretchedImage("Highlight", itemRoot, null, kit.Palette.SelectionBackground);

            if (item.Icon != null)
            {
                PixelNode.CreateImage("Icon", itemRoot, new RectInt(iconX, (rect.height - iconEdge) / 2, iconEdge, iconEdge), item.Icon, Color.white);
            }
            else if (item.Checked)
            {
                PixelNode.CreateImage("Check", itemRoot, new RectInt(iconX + (iconEdge - CheckSize) / 2, (rect.height - CheckSize) / 2, CheckSize, CheckSize), kit.Sprites.MenuCheck, Color.white);
            }

            PixelLabel caption = PixelLabel.Create(itemRoot, new RectInt(textX, 0, rect.width - textX, rect.height), style, item.Text);
            Image arrow = null;
            if (item.HasChildren)
            {
                arrow = PixelNode.CreateImage("Arrow", itemRoot, new RectInt(rect.width - ArrowRight - ArrowWidth, (rect.height - ArrowHeight) / 2, ArrowWidth, ArrowHeight), kit.Sprites.MenuArrow, Color.white);
            }

            PixelMenuItemView view = itemRoot.gameObject.AddComponent<PixelMenuItemView>();
            view.Init(this, index, highlight, caption, arrow, kit, item.Enabled);
            return view;
        }

        private void ApplyHighlight(int previous)
        {
            int current = navigation.Highlighted;
            if (previous == current)
            {
                return;
            }

            if (previous >= 0 && views[previous] != null)
            {
                views[previous].SetHighlighted(false);
            }

            if (current >= 0 && views[current] != null)
            {
                views[current].SetHighlighted(true);
            }
        }

        private void ConfigureReveal()
        {
            switch (direction)
            {
                case PopupDirection.Up:
                    Anchor(mask, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f));
                    Anchor(content, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f));
                    break;
                case PopupDirection.Right:
                    Anchor(mask, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0f));
                    Anchor(content, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f));
                    break;
                case PopupDirection.Left:
                    Anchor(mask, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0f));
                    Anchor(content, Vector2.zero, Vector2.zero, Vector2.zero);
                    break;
                default:
                    Anchor(mask, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f));
                    Anchor(content, Vector2.zero, Vector2.zero, Vector2.zero);
                    break;
            }

            content.sizeDelta = size;
        }

        private void SetReveal(int amount)
        {
            mask.sizeDelta = IsVertical ? new Vector2(0f, amount) : new Vector2(amount, 0f);
        }

        private static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
        }
    }
}
