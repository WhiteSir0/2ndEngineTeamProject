using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelTooltips
    {
        private const float ShowDelay = 0.5f;
        private const int CursorGap = 20;
        private const int PaddingX = 3;
        private const int PaddingY = 2;

        private readonly PixelTheme theme;
        private readonly PixelTweenRunner tweens;
        private readonly PixelCursor cursor;
        private readonly PixelScreen screen;
        private readonly RectTransform layer;
        private RectTransform view;
        private PixelLabel label;
        private PixelTweenHandle pending;
        private object owner;

        internal PixelTooltips(PixelTheme theme, PixelTweenRunner tweens, PixelCursor cursor, PixelScreen screen)
        {
            this.theme = theme;
            this.tweens = tweens;
            this.cursor = cursor;
            this.screen = screen;
            layer = screen.GetLayer(PixelLayer.Overlay);
        }

        public PixelTooltipTrigger Attach(GameObject target, string text)
        {
            PixelTooltipTrigger trigger = target.AddComponent<PixelTooltipTrigger>();
            trigger.Init(this, text);
            return trigger;
        }

        public void Show(string text, Vector2Int topLeft)
        {
            EnsureView();
            label.SetText(text);
            Vector2Int size = new Vector2Int(label.TextWidth + PaddingX * 2, label.TextHeight + PaddingY * 2);
            PixelNode.Place(label.Box, PaddingX, PaddingY, label.TextWidth, label.TextHeight);
            label.Relayout();
            RectInt placed = PixelRectMath.ClampInside(new RectInt(topLeft, size), screen.Bounds);
            PixelNode.Place(view, placed);
            view.SetAsLastSibling();
            view.gameObject.SetActive(true);
        }

        public void Hide()
        {
            pending.Cancel();
            owner = null;
            if (view != null)
            {
                view.gameObject.SetActive(false);
            }
        }

        internal void Schedule(object requester, string text)
        {
            Hide();
            owner = requester;
            pending = tweens.Delay(ShowDelay, () => Show(text, cursor.Position + new Vector2Int(0, CursorGap)), layer);
        }

        internal void Cancel(object requester)
        {
            if (ReferenceEquals(owner, requester))
            {
                Hide();
            }
        }

        private void EnsureView()
        {
            if (view != null)
            {
                return;
            }

            view = PixelNode.Create("Tooltip", layer);
            Image frame = PixelNode.AddImage(view, theme.Ui.TooltipFrame, Color.white);
            frame.raycastTarget = false;
            label = PixelLabel.Create(view, new RectInt(PaddingX, PaddingY, 0, 0), PixelLabelStyle.Of(theme, PixelFontStyle.Regular, theme.Palette.Text), string.Empty, false);
        }
    }
}
