using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public enum PixelTextAlign
    {
        Left,
        Center,
        Right
    }

    public enum PixelTextVertical
    {
        Top,
        Middle
    }

    public sealed class PixelLabel : MonoBehaviour
    {
        private const int UnderlineGap = 1;

        private RectTransform box;
        private TextMeshProUGUI text;
        private TextMeshProUGUI shadow;
        private Image underline;
        private Image underlineShadow;
        private TMP_FontAsset font;
        private int pixelSize;
        private PixelFontMetrics metrics;
        private PixelTextAlign align;
        private PixelTextVertical vertical;
        private Color color;
        private Color shadowColor;
        private bool embossed;
        private bool showMnemonic = true;
        private int lineCount = 1;
        private MnemonicText content;

        public bool ParseMnemonics { get; set; } = true;
        public MnemonicText Content => content;
        public int TextWidth { get; private set; }
        public int TextHeight => lineCount * metrics.LineHeight;
        public int LineHeight => metrics.LineHeight;
        public TextMeshProUGUI Text => text;
        public RectTransform Box => box;
        public Color Color => color;

        public static PixelLabel Create(Transform parent, RectInt boxRect, PixelLabelStyle style, string source, bool parseMnemonics = true)
        {
            RectTransform rect = PixelNode.Create("Label", parent);
            PixelNode.Place(rect, boxRect);
            PixelLabel label = rect.gameObject.AddComponent<PixelLabel>();
            label.box = rect;
            label.font = style.Font;
            label.pixelSize = style.PixelSize;
            label.metrics = PixelText.Metrics(style.Font, style.PixelSize);
            label.align = style.Align;
            label.vertical = style.Vertical;
            label.color = style.Color;
            label.shadowColor = style.ShadowColor;
            label.text = PixelText.Create("Text", rect, style.Font, style.PixelSize, style.Color);
            label.ParseMnemonics = parseMnemonics;
            label.SetText(source);
            return label;
        }

        public void SetText(string source)
        {
            content = ParseMnemonics ? Mnemonic.Parse(source) : Mnemonic.Literal(source);
            text.text = content.Plain;
            if (shadow != null)
            {
                shadow.text = content.Plain;
            }

            TextWidth = PixelText.MeasureWidth(font, pixelSize, content.Plain);
            lineCount = PixelText.CountLines(content.Plain);
            Relayout();
        }

        public void SetColor(Color value)
        {
            color = value;
            text.color = value;
            if (underline != null)
            {
                underline.color = value;
            }
        }

        public void SetEmbossed(bool value)
        {
            if (embossed == value)
            {
                return;
            }

            embossed = value;
            if (embossed && shadow == null)
            {
                shadow = PixelText.Create("Shadow", box, font, pixelSize, shadowColor);
                shadow.rectTransform.SetAsFirstSibling();
                shadow.text = content.Plain;
            }

            if (shadow != null)
            {
                shadow.gameObject.SetActive(embossed);
            }

            Relayout();
        }

        public void SetMnemonicVisible(bool value)
        {
            showMnemonic = value;
            Relayout();
        }

        public void Relayout()
        {
            Rect area = box.rect;
            int width = Mathf.RoundToInt(area.width);
            int height = Mathf.RoundToInt(area.height);
            int x = HorizontalOffset(width);
            int y = vertical == PixelTextVertical.Middle ? (height - TextHeight) / 2 : 0;
            PlaceText(text.rectTransform, x, y, width);
            if (shadow != null)
            {
                PlaceText(shadow.rectTransform, x + 1, y + 1, width);
            }

            LayoutUnderline(x, y);
        }

        private int HorizontalOffset(int width)
        {
            switch (align)
            {
                case PixelTextAlign.Center:
                    return (width - TextWidth) / 2;
                case PixelTextAlign.Right:
                    return width - TextWidth;
                default:
                    return 0;
            }
        }

        private void PlaceText(RectTransform rect, int x, int y, int width)
        {
            PixelNode.Place(rect, x, y, Mathf.Max(width - x, TextWidth), TextHeight);
            rect.anchoredPosition += new Vector2(0f, metrics.AscenderFraction);
        }

        private void LayoutUnderline(int x, int y)
        {
            bool visible = showMnemonic && content.HasKey;
            if (!visible)
            {
                SetActive(underline, false);
                SetActive(underlineShadow, false);
                return;
            }

            int lineStart = content.Plain.LastIndexOf('\n', content.Index) + 1;
            int lineIndex = PixelText.CountLines(content.Plain.Substring(0, lineStart)) - 1;
            int prefix = PixelText.MeasureWidth(font, pixelSize, content.Plain.Substring(lineStart, content.Index - lineStart));
            int glyph = Mathf.Max(1, PixelText.MeasureWidth(font, pixelSize, content.Plain.Substring(content.Index, 1)) - 1);
            int row = y + lineIndex * metrics.LineHeight + metrics.Ascender + UnderlineGap;
            RectInt rule = new RectInt(x + prefix, row, glyph, 1);

            underline = underline != null ? underline : CreateRule("Mnemonic", color);
            PixelNode.Place(underline.rectTransform, rule);
            SetActive(underline, true);

            if (!embossed)
            {
                SetActive(underlineShadow, false);
                return;
            }

            underlineShadow = underlineShadow != null ? underlineShadow : CreateRule("MnemonicShadow", shadowColor);
            underlineShadow.rectTransform.SetSiblingIndex(0);
            PixelNode.Place(underlineShadow.rectTransform, new RectInt(rule.x + 1, rule.y + 1, rule.width, 1));
            SetActive(underlineShadow, true);
        }

        private Image CreateRule(string name, Color ruleColor)
        {
            RectTransform rect = PixelNode.Create(name, box);
            return PixelNode.AddImage(rect, null, ruleColor);
        }

        private static void SetActive(Image image, bool active)
        {
            if (image != null)
            {
                image.gameObject.SetActive(active);
            }
        }
    }
}
