using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class CodeLinesView
    {
        private const int NumberGap = 4;
        private static readonly Color KeywordInk = new Color32(0x00, 0x00, 0xFF, 0xFF);
        private static readonly Color CommentInk = new Color32(0x00, 0x80, 0x00, 0xFF);
        private static readonly Color LiteralInk = new Color32(0x80, 0x00, 0x00, 0xFF);

        private readonly PixelLabelStyle plain;
        private readonly int top;
        private readonly int lineHeight;

        public CodeLinesView(PixelBuilder builder, int left, int top, int numberWidth, int lineHeight, string[] lines, Color numberInk)
        {
            PixelTheme theme = builder.Kit.Theme;
            this.top = top;
            this.lineHeight = lineHeight;
            plain = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabelStyle numbers = PixelLabelStyle.Of(theme, PixelFontStyle.Small, numberInk, PixelTextAlign.Right, PixelTextVertical.Middle);
            CodeLeft = left + numberWidth + NumberGap;
            for (int i = 0; i < lines.Length; i++)
            {
                builder.Label(new RectInt(left, LineTop(i), numberWidth, lineHeight), (i + 1).ToString(), numbers, false);
                DrawLine(builder, lines[i], LineTop(i));
            }
        }

        public int CodeLeft { get; }

        public int LineTop(int line)
        {
            return top + line * lineHeight;
        }

        public int Measure(string text)
        {
            return PixelText.MeasureWidth(plain.Font, plain.PixelSize, text);
        }

        private void DrawLine(PixelBuilder builder, string line, int y)
        {
            CodeRun[] runs = CodeSyntax.Split(line);
            for (int i = 0; i < runs.Length; i++)
            {
                string text = line.Substring(runs[i].Start, runs[i].Length);
                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                PixelLabelStyle style = plain;
                style.Color = InkColor(runs[i].Ink, plain.Color);
                int x = CodeLeft + Measure(line.Substring(0, runs[i].Start));
                builder.Label(new RectInt(x, y, Measure(text) + 1, lineHeight), text, style, false);
            }
        }

        private static Color InkColor(CodeInk ink, Color text)
        {
            switch (ink)
            {
                case CodeInk.Keyword:
                    return KeywordInk;
                case CodeInk.Comment:
                    return CommentInk;
                case CodeInk.Literal:
                    return LiteralInk;
                default:
                    return text;
            }
        }
    }
}
