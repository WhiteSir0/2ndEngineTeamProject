using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Shell
{
    internal sealed class ShellIconView
    {
        public const int Width = 72;
        public const int Height = 50;
        private const int PictureSize = 32;
        private const int PictureTop = 2;
        private const int CaptionTop = 36;
        private const int CaptionPadding = 2;
        private const int CaptionMaxWidth = Width - CaptionPadding * 2;
        private static readonly Color FocusDots = new Color32(255, 255, 127, 255);

        private readonly RectTransform root;
        private readonly Image selection;
        private readonly Image captionBack;
        private readonly RectTransform focusFrame;
        private readonly PixelLabel caption;
        private readonly Color idleText;
        private readonly Color selectedText;

        public ShellIconView(PixelUi ui, ShellSprites sprites, Transform parent, Sprite icon, string label, Color textColor)
        {
            idleText = textColor;
            selectedText = ui.Theme.Palette.SelectionText;
            root = PixelNode.Create(label, parent);
            PixelNode.Place(root, 0, 0, Width, Height);
            root.gameObject.AddComponent<PixelHitArea>().raycastTarget = true;
            Relay = PixelPointerRelay.Attach(root.gameObject);

            RectTransform picture = PixelNode.Create("Picture", root);
            PixelNode.Place(picture, PictureRect);
            PixelNode.AddImage(picture, icon, Color.white);
            picture.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            RectTransform tint = PixelNode.Create("Selection", picture);
            PixelNode.Stretch(tint, 0, 0, 0, 0);
            selection = PixelNode.AddTiledImage(tint, sprites.Checker, ui.Theme.Palette.SelectionBackground);
            selection.enabled = false;

            PixelLabelStyle style = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, textColor, PixelTextAlign.Center, PixelTextVertical.Top);
            string text = CaptionLayout.Wrap(label, CaptionMaxWidth, value => PixelText.MeasureWidth(style.Font, style.PixelSize, value));
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, text);
            int textHeight = PixelText.CountLines(text) * PixelText.Metrics(style.Font, style.PixelSize).LineHeight;
            int boxWidth = textWidth + CaptionPadding * 2;
            RectInt captionBox = new RectInt((Width - boxWidth) / 2, CaptionTop, boxWidth, textHeight);
            captionBack = PixelNode.CreateImage("CaptionBack", root, captionBox, null, ui.Theme.Palette.SelectionBackground);
            captionBack.enabled = false;
            caption = PixelLabel.Create(root, captionBox, style, text, false);
            focusFrame = CreateFocusFrame(sprites, captionBox);
        }

        public static RectInt PictureRect => new RectInt((Width - PictureSize) / 2, PictureTop, PictureSize, PictureSize);

        public RectTransform Root => root;
        public PixelPointerRelay Relay { get; }
        public Vector2Int Position => new Vector2Int(Mathf.RoundToInt(root.anchoredPosition.x), Mathf.RoundToInt(-root.anchoredPosition.y));

        public void MoveTo(Vector2Int topLeft)
        {
            PixelNode.Move(root, topLeft);
        }

        public void SetSelected(bool selected, bool focused)
        {
            selection.enabled = selected;
            captionBack.enabled = selected;
            caption.SetColor(selected ? selectedText : idleText);
            focusFrame.gameObject.SetActive(selected && focused);
        }

        public void MakeGhost()
        {
            CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0.5f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private RectTransform CreateFocusFrame(ShellSprites sprites, RectInt box)
        {
            RectTransform frame = PixelNode.Create("Focus", root);
            PixelNode.Place(frame, box);
            AddDots(frame, sprites, new RectInt(0, 0, box.width, 1));
            AddDots(frame, sprites, new RectInt(0, box.height - 1, box.width, 1));
            AddDots(frame, sprites, new RectInt(0, 0, 1, box.height));
            AddDots(frame, sprites, new RectInt(box.width - 1, 0, 1, box.height));
            frame.gameObject.SetActive(false);
            return frame;
        }

        private static void AddDots(RectTransform frame, ShellSprites sprites, RectInt box)
        {
            RectTransform edge = PixelNode.Create("Dots", frame);
            PixelNode.Place(edge, box);
            PixelNode.AddTiledImage(edge, sprites.Checker, FocusDots);
        }
    }
}
