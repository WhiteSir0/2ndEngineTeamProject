using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class CodePane
    {
        public const int Height = 66;
        private const int Inset = 2;
        private const int MarginWidth = 14;
        private const int NumberWidth = 10;
        private const int FirstLineTop = 3;
        private const int LineHeight = 12;
        private const int BreakpointLine = 3;
        private const int ErrorLine = 3;
        private const int MarkSize = 7;
        private const int ArrowWidth = 9;
        private const int ArrowLeft = Inset + (MarginWidth - ArrowWidth) / 2;
        private const int ArrowLift = (LineHeight - MarkSize) / 2;
        private const int SquiggleDrop = 2;
        private const int FirstLine = 0;
        private const int LoopLine = 1;
        private const int ClosingLine = 4;
        private const int LoopStep = 1;
        private const int BreakpointStep = 2;
        private const float StepSeconds = 0.45f;
        private const float HoldSeconds = 1.2f;
        public static readonly Vector2 BreakpointLocalCenter = new Vector2(Inset + MarginWidth * 0.5f, FirstLineTop + BreakpointLine * LineHeight + LineHeight * 0.5f);
        private static readonly int[] Trace = { FirstLine, LoopLine, BreakpointLine, LoopLine, BreakpointLine, LoopLine, BreakpointLine, ClosingLine };
        private static readonly Color NumberInk = new Color32(0x00, 0x80, 0x80, 0xFF);
        private static readonly Color BreakpointRim = new Color32(0x80, 0x00, 0x00, 0xFF);
        private static readonly Color BreakpointFill = new Color32(0xFF, 0x00, 0x00, 0xFF);
        private static readonly Color BreakpointShine = new Color32(0xFF, 0x80, 0x80, 0xFF);
        private static readonly Color ArrowRim = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color ArrowFill = new Color32(0xFF, 0xFF, 0x00, 0xFF);
        private static readonly Color ErrorInk = new Color32(0xFF, 0x00, 0x00, 0xFF);

        private readonly RectTransform arrow;
        private readonly Squiggle error;
        private int step;
        private float timer = StepSeconds;

        public CodePane(PixelBuilder builder, int width)
        {
            PixelTheme theme = builder.Kit.Theme;
            builder.Panel(new RectInt(0, 0, width, Height), PixelPanel.Sunken);
            builder.Fill(new RectInt(Inset, Inset, width - Inset * 2, Height - Inset * 2), theme.Palette.Highlight);
            builder.Fill(new RectInt(Inset, Inset, MarginWidth, Height - Inset * 2), theme.Palette.Face);
            CodeLinesView code = new CodeLinesView(builder, Inset + MarginWidth + 1, FirstLineTop, NumberWidth, LineHeight, Mal.vscode, NumberInk);
            int markX = Mathf.RoundToInt(BreakpointLocalCenter.x) - MarkSize / 2;
            int markY = Mathf.RoundToInt(BreakpointLocalCenter.y) - MarkSize / 2;
            GlyphPainter.Paint(builder, markX, markY, ProgramGlyphs.Breakpoint, BreakpointRim, BreakpointFill, BreakpointShine);
            error = BuildSquiggle(builder, code);
            arrow = GlyphPainter.PaintNode(builder, ArrowLeft, ArrowTop(Trace[0]), ProgramGlyphs.CurrentLine, ArrowRim, ArrowFill);
        }

        public void Tick(float deltaTime, bool running)
        {
            if (!running)
            {
                return;
            }

            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            GoTo((step + 1) % Trace.Length, StepSeconds);
        }

        public void Continue()
        {
            GoTo(LoopStep, StepSeconds);
        }

        public void Break()
        {
            GoTo(BreakpointStep, HoldSeconds);
        }

        public void SetError(bool visible)
        {
            error.SetVisible(visible);
        }

        private void GoTo(int index, float hold)
        {
            step = index;
            timer = hold;
            PixelNode.Move(arrow, new Vector2Int(ArrowLeft, ArrowTop(Trace[step])));
        }

        private static int ArrowTop(int line)
        {
            return FirstLineTop + line * LineHeight + ArrowLift;
        }

        private static Squiggle BuildSquiggle(PixelBuilder builder, CodeLinesView code)
        {
            string line = Mal.vscode[ErrorLine];
            string statement = line.TrimStart();
            int x = code.CodeLeft + code.Measure(line.Substring(0, line.Length - statement.Length));
            int y = code.LineTop(ErrorLine) + LineHeight - SquiggleDrop;
            return new Squiggle(builder, x, y, code.Measure(statement), ErrorInk);
        }
    }
}
