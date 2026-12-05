using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class PrinterQueue
    {
        public const int Height = 64;
        private const int Inset = 2;
        private const int HeaderHeight = 14;
        private const int RowHeight = 11;
        private const int NameWidth = 92;
        private const int StateWidth = 46;
        private const int TextPad = 4;
        private const int PageWrap = 100;

        private readonly PixelLabel stateLabel;
        private readonly PixelLabel pagesLabel;
        private int pages;
        private bool jammed;
        private bool shownJammed;

        public PrinterQueue(PixelBuilder builder, int width)
        {
            PixelTheme theme = builder.Kit.Theme;
            PixelPalette palette = theme.Palette;
            int inner = width - Inset * 2;
            int pagesX = Inset + NameWidth + StateWidth;
            builder.Panel(new RectInt(0, 0, width, Height), PixelPanel.Sunken);
            builder.Fill(new RectInt(Inset, Inset, inner, Height - Inset * 2), Color.white);
            Header(builder, new RectInt(Inset, Inset, NameWidth, HeaderHeight), ProgramBossTexts.PrinterColumnName);
            Header(builder, new RectInt(Inset + NameWidth, Inset, StateWidth, HeaderHeight), ProgramBossTexts.PrinterColumnState);
            Header(builder, new RectInt(pagesX, Inset, width - Inset - pagesX, HeaderHeight), ProgramBossTexts.PrinterColumnPages);

            int top = Inset + HeaderHeight;
            builder.Fill(new RectInt(Inset, top, inner, RowHeight), palette.SelectionBackground);
            PixelLabelStyle selected = PixelLabelStyle.Of(theme, PixelFontStyle.Small, palette.SelectionText, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabelStyle normal = PixelLabelStyle.Of(theme, PixelFontStyle.Small, palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            string[] documents = ProgramBossTexts.PrinterDocuments;
            for (int i = 0; i < documents.Length; i++)
            {
                int y = top + i * RowHeight;
                PixelLabelStyle style = i == 0 ? selected : normal;
                builder.Label(new RectInt(Inset + TextPad, y, NameWidth - TextPad, RowHeight), documents[i], style, false);
                if (i == 0)
                {
                    stateLabel = builder.Label(new RectInt(Inset + NameWidth + TextPad, y, StateWidth - TextPad, RowHeight), ProgramBossTexts.PrinterPrinting, style, false);
                    pagesLabel = builder.Label(new RectInt(pagesX + TextPad, y, width - Inset - pagesX - TextPad, RowHeight), ProgramLabels.PrinterPages(0), style, false);
                    continue;
                }

                string state = i == 1 ? ProgramBossTexts.PrinterSpooling : ProgramBossTexts.PrinterWaiting;
                builder.Label(new RectInt(Inset + NameWidth + TextPad, y, StateWidth - TextPad, RowHeight), state, style, false);
            }
        }

        public void Print(int sheets)
        {
            pages = (pages + sheets) % PageWrap;
            pagesLabel.SetText(ProgramLabels.PrinterPages(pages));
        }

        public void SetJammed(bool value)
        {
            jammed = value;
        }

        public void Tick(bool hung)
        {
            bool showJam = jammed || hung;
            if (showJam == shownJammed)
            {
                return;
            }

            shownJammed = showJam;
            stateLabel.SetText(showJam ? ProgramBossTexts.PrinterJammed : ProgramBossTexts.PrinterPrinting);
        }

        private static void Header(PixelBuilder builder, RectInt box, string text)
        {
            Image button = builder.Image(box, builder.Kit.Theme.Ui.ButtonNormal);
            button.type = Image.Type.Sliced;
            builder.Label(new RectInt(box.x + TextPad, box.y, box.width - TextPad, box.height), text, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
        }
    }
}
