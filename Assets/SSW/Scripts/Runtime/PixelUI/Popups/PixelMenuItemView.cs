using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelMenuItemView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private PixelPopupMenu menu;
        private int index;
        private Image highlight;
        private PixelLabel label;
        private Image arrow;
        private Sprite arrowNormal;
        private Sprite arrowHighlighted;
        private Color textColor;
        private Color highlightTextColor;
        private Color disabledColor;
        private bool itemEnabled;

        public PixelLabel Label => label;

        internal void Init(PixelPopupMenu owner, int itemIndex, Image highlightImage, PixelLabel caption, Image arrowImage, PixelKit kit, bool enabled)
        {
            menu = owner;
            index = itemIndex;
            highlight = highlightImage;
            label = caption;
            arrow = arrowImage;
            arrowNormal = kit.Sprites.MenuArrow;
            arrowHighlighted = kit.Sprites.MenuArrowWhite;
            textColor = kit.Palette.Text;
            highlightTextColor = kit.Palette.SelectionText;
            disabledColor = kit.Palette.DisabledText;
            itemEnabled = enabled;
            SetHighlighted(false);
        }

        internal void SetHighlighted(bool value)
        {
            highlight.enabled = value;
            label.SetColor(!itemEnabled ? disabledColor : value ? highlightTextColor : textColor);
            label.SetEmbossed(!itemEnabled && !value);
            if (arrow != null)
            {
                arrow.sprite = value ? arrowHighlighted : arrowNormal;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            menu.OnItemEnter(index);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            menu.OnItemExit(index);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Middle)
            {
                menu.OnItemClick(index);
            }
        }
    }
}
