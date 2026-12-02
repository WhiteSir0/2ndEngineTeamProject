using System;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelCheckbox : Selectable, IPointerClickHandler, IPixelFocusable
    {
        private const int BoxSize = 13;
        private const int LabelGap = 5;

        private IUiSoundPlayer sound;
        private PixelUiSprites sprites;
        private Image box;
        private Image focusFrame;
        private PixelLabel label;
        private Color textColor;
        private Color disabledColor;
        private bool isOn;
        private bool pointerInside;
        private bool pointerDown;
        private bool focused;

        public event Action<bool> ValueChanged;

        public bool IsOn => isOn;
        public PixelLabel Label => label;
        public Selectable Selectable => this;
        public bool CapturesTyping => false;
        public bool IsTabStop => true;

        public static PixelCheckbox Create(PixelKit kit, Transform parent, RectInt area, string text, bool isOn)
        {
            RectTransform rect = PixelNode.CreateInactive("Checkbox", parent);
            PixelNode.Place(rect, area);
            PixelHitArea hitArea = rect.gameObject.AddComponent<PixelHitArea>();

            Image boxImage = PixelNode.CreateImage("Box", rect, new RectInt(0, (area.height - BoxSize) / 2, BoxSize, BoxSize), kit.Sprites.Checkbox, Color.white);
            int labelX = BoxSize + LabelGap;
            PixelLabel caption = PixelLabel.Create(rect, new RectInt(labelX, 0, Mathf.Max(0, area.width - labelX), area.height), kit.Text(PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle), text);
            int textTop = (area.height - caption.TextHeight) / 2;
            RectTransform focusRect = PixelNode.Create("Focus", rect);
            PixelNode.Place(focusRect, labelX - 2, textTop - 1, caption.TextWidth + 4, caption.TextHeight + 2);
            Image focusImage = PixelNode.AddFocusFrame(focusRect, kit.Sprites.FocusRect);

            PixelCheckbox checkbox = rect.gameObject.AddComponent<PixelCheckbox>();
            checkbox.sound = kit.Sound;
            checkbox.sprites = kit.Sprites;
            checkbox.box = boxImage;
            checkbox.focusFrame = focusImage;
            checkbox.label = caption;
            checkbox.textColor = kit.Palette.Text;
            checkbox.disabledColor = kit.Palette.DisabledText;
            checkbox.isOn = isOn;
            checkbox.transition = Transition.None;
            checkbox.targetGraphic = hitArea;
            checkbox.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            rect.gameObject.SetActive(true);
            return checkbox;
        }

        public void SetIsOn(bool value, bool notify = true)
        {
            if (isOn == value)
            {
                return;
            }

            isOn = value;
            Refresh();
            if (notify)
            {
                ValueChanged?.Invoke(isOn);
            }
        }

        public void Toggle()
        {
            if (!IsInteractable())
            {
                return;
            }

            sound.Play(UiSound.Toggle);
            SetIsOn(!isOn);
        }

        public bool HandleCommand(PixelKeyCommand command)
        {
            if (command != PixelKeyCommand.Press)
            {
                return false;
            }

            Toggle();
            return true;
        }

        public void OnMnemonic()
        {
            Toggle();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Toggle();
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

        private void Refresh()
        {
            bool enabledLook = IsInteractable();
            bool pressedLook = enabledLook && pointerDown && pointerInside;
            box.sprite = !enabledLook ? sprites.CheckboxDisabled
                : pressedLook ? (isOn ? sprites.CheckboxCheckedPressed : sprites.CheckboxPressed)
                : (isOn ? sprites.CheckboxChecked : sprites.Checkbox);
            focusFrame.enabled = focused && enabledLook;
            label.SetColor(enabledLook ? textColor : disabledColor);
            label.SetEmbossed(!enabledLook);
        }
    }
}
