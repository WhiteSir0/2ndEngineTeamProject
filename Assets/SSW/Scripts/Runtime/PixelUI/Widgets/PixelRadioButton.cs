using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelRadioButton : Selectable, IPointerClickHandler, IPixelFocusable
    {
        private const int DotSize = 12;
        private const int LabelGap = 5;

        private PixelRadioGroup group;
        private PixelUiSprites sprites;
        private Image dot;
        private Image focusFrame;
        private PixelLabel label;
        private Color textColor;
        private Color disabledColor;
        private int index;
        private bool isChecked;
        private bool pointerInside;
        private bool pointerDown;
        private bool focused;

        public int Index => index;
        public bool IsChecked => isChecked;
        public PixelLabel Label => label;
        public Selectable Selectable => this;
        public bool CapturesTyping => false;
        public bool IsTabStop => isChecked || (group.SelectedIndex < 0 && index == 0);

        public static PixelRadioButton Create(PixelKit kit, PixelRadioGroup group, Transform parent, RectInt area, string text)
        {
            RectTransform rect = PixelNode.CreateInactive("Radio", parent);
            PixelNode.Place(rect, area);
            PixelHitArea hitArea = rect.gameObject.AddComponent<PixelHitArea>();

            Image dotImage = PixelNode.CreateImage("Dot", rect, new RectInt(0, (area.height - DotSize) / 2, DotSize, DotSize), kit.Sprites.Radio, Color.white);
            int labelX = DotSize + LabelGap;
            PixelLabel caption = PixelLabel.Create(rect, new RectInt(labelX, 0, Mathf.Max(0, area.width - labelX), area.height), kit.Text(PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle), text);
            int textTop = (area.height - caption.TextHeight) / 2;
            RectTransform focusRect = PixelNode.Create("Focus", rect);
            PixelNode.Place(focusRect, labelX - 2, textTop - 1, caption.TextWidth + 4, caption.TextHeight + 2);
            Image focusImage = PixelNode.AddFocusFrame(focusRect, kit.Sprites.FocusRect);

            PixelRadioButton radio = rect.gameObject.AddComponent<PixelRadioButton>();
            radio.group = group;
            radio.sprites = kit.Sprites;
            radio.dot = dotImage;
            radio.focusFrame = focusImage;
            radio.label = caption;
            radio.textColor = kit.Palette.Text;
            radio.disabledColor = kit.Palette.DisabledText;
            radio.index = group.Register(radio);
            radio.isChecked = group.SelectedIndex == radio.index;
            radio.transition = Transition.None;
            radio.targetGraphic = hitArea;
            radio.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            rect.gameObject.SetActive(true);
            return radio;
        }

        public bool HandleCommand(PixelKeyCommand command)
        {
            switch (command)
            {
                case PixelKeyCommand.Press:
                    Choose();
                    return true;
                case PixelKeyCommand.Up:
                case PixelKeyCommand.Left:
                    group.Step(index, -1);
                    return true;
                case PixelKeyCommand.Down:
                case PixelKeyCommand.Right:
                    group.Step(index, 1);
                    return true;
                default:
                    return false;
            }
        }

        public void OnMnemonic()
        {
            Choose();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Choose();
            }
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                pointerDown = true;
                Refresh();
            }
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                pointerDown = false;
                Refresh();
            }
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            pointerInside = true;
            Refresh();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            pointerInside = false;
            Refresh();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            focused = true;
            Refresh();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            focused = false;
            Refresh();
        }

        internal void SetChecked(bool value)
        {
            isChecked = value;
            Refresh();
        }

        protected override void InstantClearState()
        {
            base.InstantClearState();
            pointerInside = false;
            pointerDown = false;
            focused = false;
            Refresh();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            Refresh();
        }

        private void Choose()
        {
            if (IsInteractable())
            {
                group.Choose(index);
            }
        }

        private void Refresh()
        {
            bool enabledLook = IsInteractable();
            bool pressedLook = enabledLook && pointerDown && pointerInside && !isChecked;
            dot.sprite = isChecked ? sprites.RadioChecked : pressedLook ? sprites.RadioPressed : sprites.Radio;
            focusFrame.enabled = focused && enabledLook;
            label.SetColor(enabledLook ? textColor : disabledColor);
            label.SetEmbossed(!enabledLook);
        }
    }
}
