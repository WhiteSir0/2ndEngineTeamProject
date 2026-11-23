using System;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelSlider : Selectable, IDragHandler, IInitializePotentialDragHandler, IPixelFocusable
    {
        public const int PreferredHeight = 26;

        private const int ThumbWidth = 11;
        private const int ThumbHeight = 21;
        private const int TrackTop = 8;
        private const int TrackHeight = 4;
        private const int TickTop = 22;
        private const int TickHeight = 4;

        private static readonly Color DisabledTint = new Color(0.75f, 0.75f, 0.75f, 1f);

        private IUiSoundPlayer sound;
        private PixelUiSprites sprites;
        private RectTransform area;
        private Image thumb;
        private Image focusFrame;
        private int minValue;
        private int maxValue;
        private int value;
        private int travel;
        private bool dragging;

        public event Action<int> ValueChanged;

        public int Value => value;
        public int MinValue => minValue;
        public int MaxValue => maxValue;
        public float Normalized => maxValue > minValue ? (value - minValue) / (float)(maxValue - minValue) : 0f;
        public Selectable Selectable => this;
        public bool CapturesTyping => false;
        public bool IsTabStop => true;

        public static PixelSlider Create(PixelKit kit, Transform parent, RectInt box, int min, int max, int value, int tickEvery)
        {
            RectTransform rect = PixelNode.CreateInactive("Slider", parent);
            PixelNode.Place(rect, box);
            PixelHitArea hitArea = rect.gameObject.AddComponent<PixelHitArea>();
            int travel = Mathf.Max(0, box.width - ThumbWidth);

            PixelNode.CreateImage("Track", rect, new RectInt(0, TrackTop, box.width, TrackHeight), kit.Sprites.SliderTrack, Color.white);
            if (tickEvery > 0)
            {
                for (int tick = min; tick <= max; tick += tickEvery)
                {
                    int x = SliderMath.OffsetFromValue(tick, min, max, travel) + ThumbWidth / 2;
                    PixelNode.CreateImage("Tick", rect, new RectInt(x, TickTop, 1, TickHeight), kit.Sprites.SliderTick, Color.white);
                }
            }

            Image thumbImage = PixelNode.CreateImage("Thumb", rect, new RectInt(0, 0, ThumbWidth, ThumbHeight), kit.Sprites.SliderThumb, Color.white);
            RectTransform focusRect = PixelNode.Create("Focus", rect);
            PixelNode.Stretch(focusRect, -2, -2, -2, -2);
            Image focusImage = PixelNode.AddFocusFrame(focusRect, kit.Sprites.FocusRect);

            PixelSlider slider = rect.gameObject.AddComponent<PixelSlider>();
            slider.sound = kit.Sound;
            slider.sprites = kit.Sprites;
            slider.area = rect;
            slider.thumb = thumbImage;
            slider.focusFrame = focusImage;
            slider.minValue = min;
            slider.maxValue = Mathf.Max(min, max);
            slider.travel = travel;
            slider.value = Mathf.Clamp(value, min, slider.maxValue);
            slider.transition = Transition.None;
            slider.targetGraphic = hitArea;
            slider.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            slider.PlaceThumb();
            rect.gameObject.SetActive(true);
            return slider;
        }

        public void SetValue(int next, bool notify = true)
        {
            int clamped = Mathf.Clamp(next, minValue, maxValue);
            if (clamped == value)
            {
                return;
            }

            value = clamped;
            PlaceThumb();
            if (notify)
            {
                ValueChanged?.Invoke(value);
            }
        }

        public bool HandleCommand(PixelKeyCommand command)
        {
            switch (command)
            {
                case PixelKeyCommand.Left:
                case PixelKeyCommand.Down:
                    Step(-1);
                    return true;
                case PixelKeyCommand.Right:
                case PixelKeyCommand.Up:
                    Step(1);
                    return true;
                default:
                    return false;
            }
        }

        public void OnMnemonic()
        {
        }

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            eventData.useDragThreshold = false;
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button != PointerEventData.InputButton.Left || !IsInteractable())
            {
                return;
            }

            dragging = true;
            thumb.sprite = sprites.SliderThumbPressed;
            TrackPointer(eventData);
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                EndDrag();
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragging)
            {
                TrackPointer(eventData);
            }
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
            EndDrag();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            thumb.color = state == SelectionState.Disabled ? DisabledTint : Color.white;
        }

        private void Step(int direction)
        {
            int previous = value;
            SetValue(value + direction);
            if (value != previous)
            {
                sound.Play(UiSound.SliderTick);
            }
        }

        private void TrackPointer(PointerEventData eventData)
        {
            int localX = PixelNode.LocalTopLeft(area, eventData.position, eventData.pressEventCamera).x;
            int next = SliderMath.ValueFromOffset(localX - ThumbWidth / 2, minValue, maxValue, travel);
            if (next == value)
            {
                return;
            }

            SetValue(next);
            sound.Play(UiSound.SliderTick);
        }

        private void EndDrag()
        {
            dragging = false;
            thumb.sprite = sprites.SliderThumb;
        }

        private void PlaceThumb()
        {
            PixelNode.Move(thumb.rectTransform, new Vector2Int(SliderMath.OffsetFromValue(value, minValue, maxValue, travel), 0));
        }
    }
}
