using System;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelButton : Selectable, IPointerClickHandler, IPixelFocusable
    {
        private const int IconGap = 3;
        private const int LeftPadding = 4;

        private IUiSoundPlayer sound;
        private PixelButtonSkin skin;
        private PixelButtonLayout layout;
        private Image frame;
        private Image focusFrame;
        private RectTransform content;
        private PixelLabel label;
        private Image icon;
        private Color textColor;
        private Color disabledColor;
        private bool pointerInside;
        private bool pointerDown;
        private bool focused;
        private bool isDefault;
        private bool latched;

        public event Action Clicked;

        public PixelLabel Label => label;
        public Image Icon => icon;
        public Image Frame => frame;
        public UiSound ClickSound { get; set; } = UiSound.Click;
        public Selectable Selectable => this;
        public bool CapturesTyping => false;
        public bool IsTabStop => true;

        public bool IsDefault
        {
            get => isDefault;
            set
            {
                isDefault = value;
                Refresh();
            }
        }

        public bool IsLatched
        {
            get => latched;
            set
            {
                latched = value;
                Refresh();
            }
        }

        public static PixelButton Create(PixelKit kit, Transform parent, RectInt box, string text, PixelButtonOptions options)
        {
            RectTransform rect = PixelNode.CreateInactive("Button", parent);
            PixelNode.Place(rect, box);
            Image frameImage = PixelNode.AddImage(rect, options.Skin.Normal, Color.white, true);
            frameImage.type = options.Skin.TileFrame ? Image.Type.Tiled : Image.Type.Sliced;

            RectTransform focusRect = PixelNode.Create("Focus", rect);
            int inset = options.Skin.FocusInset;
            PixelNode.Stretch(focusRect, inset, inset, inset, inset);
            Image focusImage = PixelNode.AddFocusFrame(focusRect, kit.Sprites.FocusRect);

            RectTransform contentRect = PixelNode.Create("Content", rect);
            PixelNode.Stretch(contentRect, 0, 0, 0, 0);

            Image iconImage = null;
            if (options.Icon != null)
            {
                RectTransform iconRect = PixelNode.Create("Icon", contentRect);
                iconImage = PixelNode.AddImage(iconRect, options.Icon, Color.white);
            }

            PixelLabelStyle style = kit.Text(options.Font, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabel caption = PixelLabel.Create(contentRect, new RectInt(0, 0, box.width, box.height), style, text);

            PixelButton button = rect.gameObject.AddComponent<PixelButton>();
            button.sound = kit.Sound;
            button.skin = options.Skin;
            button.layout = options.Layout;
            button.frame = frameImage;
            button.focusFrame = focusImage;
            button.content = contentRect;
            button.label = caption;
            button.icon = iconImage;
            button.textColor = kit.Palette.Text;
            button.disabledColor = kit.Palette.DisabledText;
            button.transition = Transition.None;
            button.targetGraphic = frameImage;
            button.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            button.LayoutContent();
            rect.gameObject.SetActive(true);
            return button;
        }

        public void SetText(string text)
        {
            label.SetText(text);
            LayoutContent();
        }

        public void SetIcon(Sprite sprite)
        {
            if (icon == null)
            {
                icon = PixelNode.AddImage(PixelNode.Create("Icon", content), sprite, Color.white);
            }

            icon.sprite = sprite;
            LayoutContent();
        }

        public void SetSkin(PixelButtonSkin value)
        {
            skin = value;
            frame.type = value.TileFrame ? Image.Type.Tiled : Image.Type.Sliced;
            Refresh();
        }

        public void Activate()
        {
            if (!IsInteractable())
            {
                return;
            }

            sound.Play(ClickSound);
            Clicked?.Invoke();
        }

        public bool HandleCommand(PixelKeyCommand command)
        {
            if (command != PixelKeyCommand.Submit && command != PixelKeyCommand.Press)
            {
                return false;
            }

            Activate();
            return true;
        }

        public void OnMnemonic()
        {
            Activate();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Activate();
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
            bool pressedLook = latched || (enabledLook && pointerDown && pointerInside);
            bool defaultLook = enabledLook && skin.HasDefaultLook && (isDefault || focused);
            frame.sprite = SelectFrame(pressedLook, defaultLook, enabledLook && pointerInside);
            content.anchoredPosition = pressedLook ? new Vector2(1f, -1f) : Vector2.zero;
            focusFrame.enabled = skin.ShowsFocus && focused && enabledLook;
            label.SetColor(enabledLook ? textColor : disabledColor);
            label.SetEmbossed(!enabledLook);
        }

        private Sprite SelectFrame(bool pressedLook, bool defaultLook, bool hovered)
        {
            if (pressedLook)
            {
                return defaultLook ? skin.DefaultPressed : skin.Pressed;
            }

            if (defaultLook)
            {
                return skin.Default;
            }

            return hovered ? skin.Hover : skin.Normal;
        }

        private void LayoutContent()
        {
            Rect area = ((RectTransform)transform).rect;
            int width = Mathf.RoundToInt(area.width);
            int height = Mathf.RoundToInt(area.height);
            Vector2Int iconSize = icon != null && icon.sprite != null ? PixelNode.NativeSize(icon.sprite) : Vector2Int.zero;
            int gap = iconSize.x > 0 && label.TextWidth > 0 ? IconGap : 0;
            int groupWidth = iconSize.x + gap + label.TextWidth;
            int start = layout == PixelButtonLayout.Left ? LeftPadding : (width - groupWidth) / 2;

            if (icon != null)
            {
                PixelNode.Place(icon.rectTransform, start, (height - iconSize.y) / 2, iconSize.x, iconSize.y);
            }

            int textX = start + iconSize.x + gap;
            PixelNode.Place(label.Box, textX, 0, Mathf.Max(0, width - textX), height);
            label.Relayout();
        }
    }
}
