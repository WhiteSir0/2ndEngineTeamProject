using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class RiderPanel
    {
        public const int Height = 58;
        private const int Inset = 2;
        private const int CodeHeight = 42;
        private const int FirstLineTop = 3;
        private const int LineHeight = 12;
        private const int NumberWidth = 10;
        private const int GutterLeft = Inset + 2;
        private const int StripeWidth = 5;
        private const int InspectionSize = 5;
        private const int MarkHeight = 2;
        private const int SquiggleDrop = 2;
        private const int GraphTop = CodeHeight + 2;
        private const int LabelWidth = 38;
        private const int CollectingFrame = -1;
        private static readonly int[] WarningLines = { 1, 2 };
        private static readonly Color WarningInk = new Color32(0xC0, 0x80, 0x00, 0xFF);
        private static readonly Color CleanInk = new Color32(0x00, 0xA0, 0x00, 0xFF);

        private readonly Squiggle[] squiggles;
        private readonly GameObject[] marks;
        private readonly Image inspection;
        private readonly ProfilerGraph graph;
        private readonly PixelLabel frameLabel;
        private int shownFrame = int.MinValue;
        private bool collecting;
        private bool clean;

        public RiderPanel(PixelBuilder builder, int width)
        {
            PixelTheme theme = builder.Kit.Theme;
            builder.Panel(new RectInt(0, 0, width, CodeHeight), PixelPanel.Sunken);
            builder.Fill(new RectInt(Inset, Inset, width - Inset * 2, CodeHeight - Inset * 2), theme.Palette.Highlight);
            CodeLinesView code = new CodeLinesView(builder, GutterLeft, FirstLineTop, NumberWidth, LineHeight, Mal.ridercode, theme.Palette.Shadow);
            builder.Fill(new RectInt(code.CodeLeft - 2, Inset, 1, CodeHeight - Inset * 2), theme.Palette.Light);
            int stripeLeft = width - Inset - StripeWidth;
            builder.Fill(new RectInt(stripeLeft, Inset, StripeWidth, CodeHeight - Inset * 2), theme.Palette.Face);
            inspection = builder.Fill(new RectInt(stripeLeft, Inset + 1, InspectionSize, InspectionSize), WarningInk);
            squiggles = new Squiggle[WarningLines.Length];
            marks = new GameObject[WarningLines.Length];
            for (int i = 0; i < WarningLines.Length; i++)
            {
                squiggles[i] = BuildSquiggle(builder, code, WarningLines[i]);
                squiggles[i].SetVisible(true);
                int markTop = code.LineTop(WarningLines[i]) + (LineHeight - MarkHeight) / 2;
                marks[i] = builder.Fill(new RectInt(stripeLeft + 1, markTop, StripeWidth - 2, MarkHeight), WarningInk).gameObject;
            }

            graph = new ProfilerGraph(builder, new RectInt(0, GraphTop, width - LabelWidth, Height - GraphTop));
            frameLabel = builder.Label(new RectInt(width - LabelWidth + 2, GraphTop, LabelWidth - 2, Height - GraphTop), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
        }

        public void SetCollecting(bool value)
        {
            collecting = value;
        }

        public void SetClean(bool value)
        {
            if (value == clean)
            {
                return;
            }

            clean = value;
            inspection.color = value ? CleanInk : WarningInk;
            for (int i = 0; i < squiggles.Length; i++)
            {
                squiggles[i].SetVisible(!value);
                marks[i].SetActive(!value);
            }
        }

        public void Tick(float deltaTime, int frameIndex, bool busy, bool stalled)
        {
            if (stalled)
            {
                return;
            }

            graph.Tick(deltaTime, collecting ? ProfilerLoad.Collecting : busy ? ProfilerLoad.Busy : ProfilerLoad.Idle);
            ShowFrame(collecting ? CollectingFrame : frameIndex);
        }

        private void ShowFrame(int frame)
        {
            if (frame == shownFrame)
            {
                return;
            }

            shownFrame = frame;
            frameLabel.SetText(frame == CollectingFrame ? Mal.gclabel : Mal.frametimes[frame]);
        }

        private static Squiggle BuildSquiggle(PixelBuilder builder, CodeLinesView code, int line)
        {
            string text = Mal.ridercode[line];
            string statement = text.Trim().TrimEnd(';');
            int x = code.CodeLeft + code.Measure(text.Substring(0, text.Length - text.TrimStart().Length));
            int y = code.LineTop(line) + LineHeight - SquiggleDrop;
            return new Squiggle(builder, x, y, code.Measure(statement), WarningInk);
        }
    }
}
