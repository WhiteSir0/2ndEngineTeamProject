using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

namespace SSW.PixelUI
{
    public readonly struct PixelFontMetrics
    {
        public PixelFontMetrics(float scale, int lineHeight, int ascender, float ascenderFraction, float lineSpacing)
        {
            Scale = scale;
            LineHeight = lineHeight;
            Ascender = ascender;
            AscenderFraction = ascenderFraction;
            LineSpacing = lineSpacing;
        }

        public float Scale { get; }
        public int LineHeight { get; }
        public int Ascender { get; }
        public float AscenderFraction { get; }
        public float LineSpacing { get; }
    }

    public static class PixelText
    {
        private const float EmUnit = 0.01f;

        public static PixelFontMetrics Metrics(TMP_FontAsset font, int pixelSize)
        {
            FaceInfo face = font.faceInfo;
            float scale = pixelSize / (float)face.pointSize * face.scale;
            float rawLineHeight = face.lineHeight * scale;
            int lineHeight = Mathf.Max(1, Mathf.RoundToInt(rawLineHeight));
            float ascender = face.ascentLine * scale;
            int wholeAscender = Mathf.FloorToInt(ascender + 0.001f);
            float lineSpacing = (lineHeight - rawLineHeight) / (pixelSize * EmUnit);
            return new PixelFontMetrics(scale, lineHeight, wholeAscender, ascender - wholeAscender, lineSpacing);
        }

        public static int MeasureWidth(TMP_FontAsset font, int pixelSize, string plain)
        {
            if (string.IsNullOrEmpty(plain))
            {
                return 0;
            }

            if (font.atlasPopulationMode != AtlasPopulationMode.Static)
            {
                font.TryAddCharacters(plain);
            }

            float scale = Metrics(font, pixelSize).Scale;
            float widest = 0f;
            float line = 0f;
            foreach (char character in plain)
            {
                if (character == '\n')
                {
                    widest = Mathf.Max(widest, line);
                    line = 0f;
                    continue;
                }

                if (font.characterLookupTable.TryGetValue(character, out TMP_Character entry))
                {
                    line += entry.glyph.metrics.horizontalAdvance * scale;
                }
            }

            return Mathf.CeilToInt(Mathf.Max(widest, line) - 0.001f);
        }

        public static int CountLines(string plain)
        {
            if (string.IsNullOrEmpty(plain))
            {
                return 1;
            }

            int lines = 1;
            foreach (char character in plain)
            {
                if (character == '\n')
                {
                    lines++;
                }
            }

            return lines;
        }

        public static TextMeshProUGUI Create(string name, Transform parent, TMP_FontAsset font, int pixelSize, Color color)
        {
            RectTransform rect = PixelNode.Create(name, parent);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            Configure(text, font, pixelSize, color);
            return text;
        }

        public static void Configure(TMP_Text text, TMP_FontAsset font, int pixelSize, Color color)
        {
            PixelFontMetrics metrics = Metrics(font, pixelSize);
            text.font = font;
            text.fontSize = pixelSize;
            text.enableAutoSizing = false;
            text.fontStyle = FontStyles.Normal;
            text.color = color;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.margin = Vector4.zero;
            text.extraPadding = false;
            text.raycastTarget = false;
            text.richText = false;
            text.lineSpacing = metrics.LineSpacing;
        }
    }
}
