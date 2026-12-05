using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class CdDeck
    {
        public const int Height = 66;
        private const int TrackCount = 12;
        private const int DisplayWidth = 96;
        private const int DisplayHeight = 30;
        private const int ButtonLeft = 100;
        private const int ButtonRow = 15;
        private const int InfoLeft = 38;
        private const int DiscTop = 34;
        private const int DiscSize = 32;
        public static readonly Vector2 DiscLocalCenter = new Vector2(DiscSize * 0.5f, DiscTop + DiscSize * 0.5f);
        private const float SpinStepSeconds = 0.14f;
        private const float FlashSeconds = 0.18f;
        private static readonly Color LcdBack = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color LcdText = new Color32(0x00, 0xFF, 0x00, 0xFF);

        private readonly PixelLabel trackLabel;
        private readonly PixelLabel clockLabel;
        private readonly Image playButton;
        private readonly Image nextButton;
        private readonly RectTransform disc;
        private readonly Sprite raised;
        private readonly Sprite pressed;
        private int track = 1;
        private float clock;
        private float spin;
        private float nextFlash;
        private int shownSecond = -1;
        private int shownSpin = -1;
        private bool shownPlaying;
        private bool shownNext;

        public CdDeck(PixelBuilder builder, int width)
        {
            PixelTheme theme = builder.Kit.Theme;
            raised = theme.Ui.ButtonNormal;
            pressed = theme.Ui.ButtonPressed;
            Color ink = theme.Palette.Text;

            builder.Panel(new RectInt(0, 0, DisplayWidth, DisplayHeight), PixelPanel.Sunken);
            builder.Fill(new RectInt(2, 2, DisplayWidth - 4, DisplayHeight - 4), LcdBack);
            PixelLabelStyle lcd = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, LcdText, PixelTextAlign.Left, PixelTextVertical.Middle);
            trackLabel = builder.Label(new RectInt(8, 2, 32, DisplayHeight - 4), ProgramLabels.Track(track), lcd, false);
            clockLabel = builder.Label(new RectInt(44, 2, 48, DisplayHeight - 4), ProgramLabels.PlayClock(0), lcd, false);

            playButton = Button(builder, new RectInt(ButtonLeft, 0, 32, ButtonRow));
            RightTriangle(builder, ButtonLeft + 14, 4, ink);
            Button(builder, new RectInt(ButtonLeft + 32, 0, 22, ButtonRow));
            builder.Fill(new RectInt(ButtonLeft + 40, 4, 2, 7), ink);
            builder.Fill(new RectInt(ButtonLeft + 44, 4, 2, 7), ink);
            Button(builder, new RectInt(ButtonLeft + 54, 0, 22, ButtonRow));
            builder.Fill(new RectInt(ButtonLeft + 62, 4, 6, 6), ink);

            int row = ButtonRow;
            Button(builder, new RectInt(ButtonLeft, row, 15, ButtonRow));
            builder.Fill(new RectInt(ButtonLeft + 4, row + 4, 1, 7), ink);
            LeftTriangle(builder, ButtonLeft + 6, row + 4, ink);
            Button(builder, new RectInt(ButtonLeft + 15, row, 15, ButtonRow));
            LeftTriangle(builder, ButtonLeft + 18, row + 4, ink);
            LeftTriangle(builder, ButtonLeft + 22, row + 4, ink);
            Button(builder, new RectInt(ButtonLeft + 30, row, 15, ButtonRow));
            RightTriangle(builder, ButtonLeft + 34, row + 4, ink);
            RightTriangle(builder, ButtonLeft + 38, row + 4, ink);
            nextButton = Button(builder, new RectInt(ButtonLeft + 45, row, 15, ButtonRow));
            RightTriangle(builder, ButtonLeft + 49, row + 4, ink);
            builder.Fill(new RectInt(ButtonLeft + 53, row + 4, 1, 7), ink);
            Button(builder, new RectInt(ButtonLeft + 60, row, 16, ButtonRow));
            UpTriangle(builder, ButtonLeft + 64, row + 3, ink);
            builder.Fill(new RectInt(ButtonLeft + 64, row + 9, 7, 2), ink);

            Image discImage = builder.Icon(0, DiscTop, PixelIcons.DriveCd, PixelIconSize.Large);
            disc = discImage.rectTransform;
            disc.pivot = new Vector2(0.5f, 0.5f);
            disc.anchoredPosition += new Vector2(DiscSize * 0.5f, -DiscSize * 0.5f);
            builder.Label(new RectInt(InfoLeft, DiscTop + 2, width - InfoLeft, 12), ProgramBossTexts.CdArtist, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(InfoLeft, DiscTop + 16, width - InfoLeft, 12), ProgramBossTexts.CdAlbum, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
        }

        public void Tick(float deltaTime, bool playing)
        {
            nextFlash -= deltaTime;
            if (playing)
            {
                clock += deltaTime;
                spin += deltaTime;
            }

            int second = Mathf.FloorToInt(clock);
            if (second != shownSecond)
            {
                shownSecond = second;
                clockLabel.SetText(ProgramLabels.PlayClock(second));
            }

            int step = Mathf.FloorToInt(spin / SpinStepSeconds) % 4;
            if (step != shownSpin)
            {
                shownSpin = step;
                disc.localEulerAngles = new Vector3(0f, 0f, -90f * step);
            }

            if (playing != shownPlaying)
            {
                shownPlaying = playing;
                playButton.sprite = playing ? pressed : raised;
            }

            bool flashing = nextFlash > 0f;
            if (flashing != shownNext)
            {
                shownNext = flashing;
                nextButton.sprite = flashing ? pressed : raised;
            }
        }

        public void SkipTrack()
        {
            track = track % TrackCount + 1;
            clock = 0f;
            nextFlash = FlashSeconds;
            trackLabel.SetText(ProgramLabels.Track(track));
        }

        private Image Button(PixelBuilder builder, RectInt box)
        {
            Image image = builder.Image(box, raised);
            image.type = Image.Type.Sliced;
            return image;
        }

        private static void RightTriangle(PixelBuilder builder, int x, int y, Color color)
        {
            for (int i = 0; i < 4; i++)
            {
                builder.Fill(new RectInt(x + i, y + i, 1, 7 - i * 2), color);
            }
        }

        private static void LeftTriangle(PixelBuilder builder, int x, int y, Color color)
        {
            for (int i = 0; i < 4; i++)
            {
                builder.Fill(new RectInt(x + 3 - i, y + i, 1, 7 - i * 2), color);
            }
        }

        private static void UpTriangle(PixelBuilder builder, int x, int y, Color color)
        {
            for (int i = 0; i < 4; i++)
            {
                builder.Fill(new RectInt(x + 3 - i, y + i, i * 2 + 1, 1), color);
            }
        }
    }
}
