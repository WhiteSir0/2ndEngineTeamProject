using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelTabControl : Selectable, IPixelFocusable
    {
        public const int PageTop = 19;
        public const int PageInset = 6;

        private const int FirstTabX = 2;
        private const int InactiveTop = 2;
        private const int TabPadding = 6;
        private const int ActiveGrow = 2;
        private const int PageOverlap = 2;

        private readonly List<Image> headers = new List<Image>(4);
        private readonly List<PixelLabel> captions = new List<PixelLabel>(4);
        private readonly List<RectTransform> pages = new List<RectTransform>(4);
        private readonly List<RectInt> slots = new List<RectInt>(4);

        private IUiSoundPlayer sound;
        private PixelUiSprites sprites;
        private Image focusFrame;
        private int selectedIndex = -1;

        public event Action<int> SelectionChanged;

        public int SelectedIndex => selectedIndex;
        public int PageCount => pages.Count;
        public Selectable Selectable => this;
        public bool CapturesTyping => false;
        public bool IsTabStop => true;

        public static PixelTabControl Create(PixelKit kit, Transform parent, RectInt box, IReadOnlyList<string> titles)
        {
            RectTransform rect = PixelNode.CreateInactive("Tabs", parent);
            PixelNode.Place(rect, box);

            Image page = PixelNode.CreateImage("Page", rect, new RectInt(0, PageTop, box.width, box.height - PageTop), kit.Sprites.TabPage, Color.white, true);
            PixelTabControl control = rect.gameObject.AddComponent<PixelTabControl>();
            control.sound = kit.Sound;
            control.sprites = kit.Sprites;

            PixelLabelStyle style = kit.Text(PixelFontStyle.Regular, PixelTextAlign.Center, PixelTextVertical.Middle);
            int x = FirstTabX;
            for (int i = 0; i < titles.Count; i++)
            {
                RectTransform content = PixelNode.Create("Page" + i, page.rectTransform);
                PixelNode.Stretch(content, PageInset, PageInset, PageInset, PageInset);
                content.gameObject.SetActive(false);
                control.pages.Add(content);

                MnemonicText parsed = Mnemonic.Parse(titles[i]);
                int width = PixelText.MeasureWidth(style.Font, style.PixelSize, parsed.Plain) + TabPadding * 2;
                RectInt slot = new RectInt(x, InactiveTop, width, PageTop - InactiveTop);
                Image header = PixelNode.CreateImage("Tab" + i, rect, slot, kit.Sprites.TabInactive, Color.white, true);
                PixelTabHeader.Attach(header.gameObject, control, i);
                PixelLabel caption = PixelLabel.Create(header.rectTransform, new RectInt(0, 0, width, slot.height), style, titles[i]);
                control.headers.Add(header);
                control.captions.Add(caption);
                control.slots.Add(slot);
                x += width;
            }

            control.focusFrame = PixelNode.AddFocusFrame(PixelNode.Create("Focus", rect), kit.Sprites.FocusRect);
            control.transition = Transition.None;
            control.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            control.SelectTab(0, false);
            rect.gameObject.SetActive(true);
            return control;
        }

        public RectTransform GetPage(int index)
        {
            return pages[index];
        }

        public void SelectTab(int index, bool notify = true)
        {
            if (index == selectedIndex || index < 0 || index >= pages.Count)
            {
                return;
            }

            if (selectedIndex >= 0)
            {
                ApplyTabState(selectedIndex, false);
            }

            selectedIndex = index;
            ApplyTabState(index, true);
            if (notify)
            {
                SelectionChanged?.Invoke(index);
            }
        }

        public bool HandleCommand(PixelKeyCommand command)
        {
            switch (command)
            {
                case PixelKeyCommand.Left:
                    Step(-1);
                    return true;
                case PixelKeyCommand.Right:
                    Step(1);
                    return true;
                default:
                    return false;
            }
        }

        public void OnMnemonic()
        {
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            focusFrame.enabled = true;
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            focusFrame.enabled = false;
        }

        protected override void InstantClearState()
        {
            base.InstantClearState();
            focusFrame.enabled = false;
        }

        internal void Pick(int index)
        {
            if (!IsInteractable())
            {
                return;
            }

            Select();
            if (index != selectedIndex)
            {
                sound.Play(UiSound.Click);
                SelectTab(index);
            }
        }

        private void Step(int direction)
        {
            int count = pages.Count;
            Pick(((selectedIndex + direction) % count + count) % count);
        }

        private void ApplyTabState(int index, bool active)
        {
            RectInt slot = slots[index];
            RectInt rect = active
                ? new RectInt(slot.x - ActiveGrow, 0, slot.width + ActiveGrow * 2, PageTop + PageOverlap)
                : slot;
            Image header = headers[index];
            header.sprite = active ? sprites.TabActive : sprites.TabInactive;
            PixelNode.Place(header.rectTransform, rect);
            PixelLabel caption = captions[index];
            PixelNode.Place(caption.Box, 0, 0, rect.width, active ? rect.height - PageOverlap : rect.height);
            caption.Relayout();
            pages[index].gameObject.SetActive(active);

            if (!active)
            {
                return;
            }

            header.rectTransform.SetAsLastSibling();
            int textLeft = (rect.width - caption.TextWidth) / 2;
            int textTop = (rect.height - PageOverlap - caption.TextHeight) / 2;
            PixelNode.Place(focusFrame.rectTransform, rect.x + textLeft - 2, rect.y + textTop - 1, caption.TextWidth + 4, caption.TextHeight + 2);
            focusFrame.rectTransform.SetAsLastSibling();
        }
    }
}
