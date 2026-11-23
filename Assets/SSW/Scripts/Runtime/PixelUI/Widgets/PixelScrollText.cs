using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelScrollText : MonoBehaviour, IScrollHandler
    {
        private const int Border = 2;
        private const int Padding = 2;
        private const int ScrollbarWidth = 16;
        private const int ArrowHeight = 16;
        private const int WheelLines = 3;
        private const int MinThumbLength = 8;

        private RectTransform viewport;
        private TextMeshProUGUI text;
        private RectTransform track;
        private RectTransform thumb;
        private PixelFontMetrics metrics;
        private int topLine;
        private int lineCount = 1;
        private int visibleLines = 1;
        private int thumbLength;
        private int thumbOffset;
        private int dragGrab;
        private bool dirty = true;

        public string Text => text.text;
        public int TopLine => topLine;
        public int LineCount => lineCount;

        public static PixelScrollText Create(PixelKit kit, Transform parent, RectInt box, string body)
        {
            RectTransform rect = PixelNode.CreateInactive("ScrollText", parent);
            PixelNode.Place(rect, box);
            PixelNode.AddImage(rect, kit.Sprites.PanelSunken, Color.white, true);

            RectTransform view = PixelNode.Create("Viewport", rect);
            PixelNode.Stretch(view, Border + Padding, Border + Padding, Border + ScrollbarWidth + Padding, Border);
            view.gameObject.AddComponent<RectMask2D>();

            TMP_FontAsset font = kit.Theme.Fonts.Regular;
            PixelFontMetrics fontMetrics = PixelText.Metrics(font, PixelFonts.RegularSize);
            TextMeshProUGUI bodyText = PixelText.Create("Text", view, font, PixelFonts.RegularSize, kit.Palette.Text);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            PixelNode.StretchTop(bodyText.rectTransform, 0, 0, 0, fontMetrics.LineHeight);

            PixelSpriteButton up = PixelSpriteButton.Create("Up", rect, kit.Sprites.ScrollUp, kit.Sprites.ScrollUpPressed, true);
            PixelNode.PlaceTopRight((RectTransform)up.transform, Border, Border, ScrollbarWidth, ArrowHeight);
            PixelSpriteButton down = PixelSpriteButton.Create("Down", rect, kit.Sprites.ScrollDown, kit.Sprites.ScrollDownPressed, true);
            PixelNode.PlaceBottomRight((RectTransform)down.transform, Border, Border, ScrollbarWidth, ArrowHeight);

            RectTransform trackRect = PixelNode.Create("Track", rect);
            trackRect.anchorMin = new Vector2(1f, 0f);
            trackRect.anchorMax = Vector2.one;
            trackRect.pivot = Vector2.one;
            trackRect.offsetMin = new Vector2(-Border - ScrollbarWidth, Border + ArrowHeight);
            trackRect.offsetMax = new Vector2(-Border, -(Border + ArrowHeight));
            Image trackImage = PixelNode.AddTiledImage(trackRect, kit.Sprites.ScrollTrack, Color.white);
            trackImage.raycastTarget = true;

            RectTransform thumbRect = PixelNode.Create("Thumb", trackRect);
            PixelNode.Place(thumbRect, 0, 0, ScrollbarWidth, MinThumbLength);
            PixelNode.AddImage(thumbRect, kit.Sprites.ButtonNormal, Color.white, true);

            PixelScrollText scroll = rect.gameObject.AddComponent<PixelScrollText>();
            scroll.viewport = view;
            scroll.text = bodyText;
            scroll.track = trackRect;
            scroll.thumb = thumbRect;
            scroll.metrics = fontMetrics;
            up.Clicked += () => scroll.ScrollBy(-1);
            down.Clicked += () => scroll.ScrollBy(1);

            PixelPointerRelay trackRelay = PixelPointerRelay.Attach(trackRect.gameObject);
            trackRelay.Down += scroll.PageTowards;
            PixelPointerRelay thumbRelay = PixelPointerRelay.Attach(thumbRect.gameObject);
            thumbRelay.UseDragThreshold = false;
            thumbRelay.DragStarted += scroll.BeginThumbDrag;
            thumbRelay.Dragged += scroll.DragThumb;

            scroll.SetText(body);
            rect.gameObject.SetActive(true);
            return scroll;
        }

        public void SetText(string body)
        {
            text.text = body ?? string.Empty;
            topLine = 0;
            dirty = true;
        }

        public void ScrollBy(int lines)
        {
            ScrollTo(topLine + lines);
        }

        public void ScrollTo(int line)
        {
            topLine = Mathf.Clamp(line, 0, ScrollMath.MaxTop(lineCount, visibleLines));
            text.rectTransform.anchoredPosition = new Vector2(0f, topLine * metrics.LineHeight + metrics.AscenderFraction);
            UpdateThumb();
        }

        public void OnScroll(PointerEventData eventData)
        {
            float delta = eventData.scrollDelta.y;
            if (delta > 0f)
            {
                ScrollBy(-WheelLines);
            }
            else if (delta < 0f)
            {
                ScrollBy(WheelLines);
            }
        }

        private void OnEnable()
        {
            dirty = true;
        }

        private void LateUpdate()
        {
            if (!dirty)
            {
                return;
            }

            dirty = false;
            Measure();
        }

        private void Measure()
        {
            text.ForceMeshUpdate();
            lineCount = Mathf.Max(1, text.textInfo.lineCount);
            visibleLines = Mathf.Max(1, Mathf.FloorToInt(viewport.rect.height) / metrics.LineHeight);
            Vector2 size = text.rectTransform.sizeDelta;
            text.rectTransform.sizeDelta = new Vector2(size.x, lineCount * metrics.LineHeight);
            ScrollTo(topLine);
        }

        private void UpdateThumb()
        {
            int maxTop = ScrollMath.MaxTop(lineCount, visibleLines);
            thumb.gameObject.SetActive(maxTop > 0);
            int trackLength = Mathf.FloorToInt(track.rect.height);
            thumbLength = ScrollMath.ThumbLength(trackLength, visibleLines, lineCount, MinThumbLength);
            thumbOffset = ScrollMath.ThumbOffset(topLine, maxTop, trackLength, thumbLength);
            PixelNode.Place(thumb, 0, thumbOffset, ScrollbarWidth, thumbLength);
        }

        private void PageTowards(PointerEventData eventData)
        {
            int localY = PixelNode.LocalTopLeft(track, eventData.position, eventData.pressEventCamera).y;
            if (localY < thumbOffset)
            {
                ScrollBy(-visibleLines);
            }
            else if (localY >= thumbOffset + thumbLength)
            {
                ScrollBy(visibleLines);
            }
        }

        private void BeginThumbDrag(PointerEventData eventData)
        {
            dragGrab = PixelNode.LocalTopLeft(track, eventData.position, eventData.pressEventCamera).y - thumbOffset;
        }

        private void DragThumb(PointerEventData eventData)
        {
            int localY = PixelNode.LocalTopLeft(track, eventData.position, eventData.pressEventCamera).y;
            int trackLength = Mathf.FloorToInt(track.rect.height);
            int maxTop = ScrollMath.MaxTop(lineCount, visibleLines);
            ScrollTo(ScrollMath.TopFromThumbOffset(localY - dragGrab, maxTop, trackLength, thumbLength));
        }
    }
}
