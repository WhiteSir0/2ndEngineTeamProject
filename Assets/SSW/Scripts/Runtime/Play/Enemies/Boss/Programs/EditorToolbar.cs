using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class EditorToolbar
    {
        public const int Height = 16;
        private const int ButtonSize = 16;
        private const int GlyphInset = 3;
        private const int GlyphSize = 9;
        private const int PlayButtons = 3;

        private readonly Sprite raised;
        private readonly Sprite pressed;
        private readonly Color ink;
        private readonly Color playInk;
        private readonly Image playButton;
        private readonly RectTransform playGlyph;
        private readonly Image[] playStrokes;
        private readonly int playLeft;
        private bool shownPlaying;

        public EditorToolbar(PixelBuilder builder, int width)
        {
            PixelTheme theme = builder.Kit.Theme;
            raised = theme.Ui.ButtonNormal;
            pressed = theme.Ui.ButtonPressed;
            ink = theme.Palette.Text;
            playInk = theme.Palette.TitleBlue;

            Tool(builder, 0, ProgramGlyphs.MoveTool, true);
            Tool(builder, ButtonSize, ProgramGlyphs.RotateTool, false);
            Tool(builder, ButtonSize * 2, ProgramGlyphs.ScaleTool, false);

            playLeft = width / 2 - ButtonSize * PlayButtons / 2;
            playButton = Button(builder, playLeft, false);
            playGlyph = builder.Node(new RectInt(playLeft + GlyphInset, GlyphInset, GlyphSize, GlyphSize), "Play");
            playStrokes = GlyphPainter.Paint(builder.In(playGlyph), 0, 0, ProgramGlyphs.Play, ink);
            Tool(builder, playLeft + ButtonSize, ProgramGlyphs.Pause, false);
            Tool(builder, playLeft + ButtonSize * 2, ProgramGlyphs.Step, false);
        }

        public void SetPlaying(bool playing)
        {
            if (playing == shownPlaying)
            {
                return;
            }

            shownPlaying = playing;
            playButton.sprite = playing ? pressed : raised;
            GlyphPainter.Recolor(playStrokes, playing ? playInk : ink);
            int shift = playing ? 1 : 0;
            PixelNode.Move(playGlyph, new Vector2Int(playLeft + GlyphInset + shift, GlyphInset + shift));
        }

        private void Tool(PixelBuilder builder, int x, string[] glyph, bool down)
        {
            Button(builder, x, down);
            int shift = down ? 1 : 0;
            GlyphPainter.Paint(builder, x + GlyphInset + shift, GlyphInset + shift, glyph, ink);
        }

        private Image Button(PixelBuilder builder, int x, bool down)
        {
            Image image = builder.Image(new RectInt(x, 0, ButtonSize, ButtonSize), down ? pressed : raised);
            image.type = Image.Type.Sliced;
            return image;
        }
    }
}
