using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal enum SiteLamps
    {
        Alternate,
        Chase,
        Flash,
        Alarm
    }

    internal sealed class ClubSiteView
    {
        public const int Width = 140;
        public const int ShotOffsetX = Width / 2;
        private const int ClientHeight = 34;
        private const int PageInset = 2;
        private const int CaptionTop = 4;
        private const int CaptionHeight = 9;
        private const int CounterTop = 14;
        private const int DigitCount = 3;
        private const int DigitWidth = 10;
        private const int DigitHeight = 15;
        private const int DigitGap = 1;
        private const int ButtonLeft = 94;
        private const int ButtonTop = 12;
        private const int ButtonWidth = 34;
        private const int ButtonHeight = 18;
        private const string Unknown = "?";
        private static readonly string[] DigitText = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        private static readonly int[] CounterLefts = { 6, 50 };
        private static readonly Color DigitBack = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color DigitIdle = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        private static readonly Color DigitWin = new Color32(0xFF, 0xFF, 0x00, 0xFF);
        private static readonly Color DigitMiss = new Color32(0xFF, 0x00, 0x00, 0xFF);
        private static readonly Color BadgeColor = new Color32(0xFF, 0x00, 0x00, 0xFF);

        private readonly ProgramWindowView window;
        private readonly PixelLabel[][] digits = new PixelLabel[2][];
        private readonly Image button;
        private readonly RectTransform buttonFace;
        private readonly PixelLabel badge;
        private readonly Sprite buttonUp;
        private readonly Sprite buttonDown;
        private bool leverPulled;
        private bool badgeShown = true;

        public ClubSiteView(Playfield field)
        {
            PixelTheme theme = field.Ui.Theme;
            window = new ProgramWindowView(field, new ProgramWindowSpec(Mal.sitetitle, PixelIcons.Globe, Width, ClientHeight, System.Array.Empty<string>(), false));
            PixelBuilder page = window.Builder;
            Vector2Int client = window.ClientSize;
            page.Panel(new RectInt(0, 0, client.x, client.y), PixelPanel.Sunken);
            PixelLabelStyle captionStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Tiny, theme.Palette.Navy, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabelStyle digitStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, DigitIdle, PixelTextAlign.Center, PixelTextVertical.Middle);
            for (int counter = 0; counter < digits.Length; counter++)
            {
                int left = CounterLefts[counter];
                page.Label(new RectInt(left, CaptionTop, DigitCount * (DigitWidth + DigitGap) + 8, CaptionHeight), counter == 0 ? Mal.mynum : Mal.winnum, captionStyle, false);
                page.Fill(new RectInt(left - 1, CounterTop - 1, DigitCount * (DigitWidth + DigitGap) + 1, DigitHeight + 2), theme.Palette.Shadow);
                digits[counter] = new PixelLabel[DigitCount];
                for (int d = 0; d < DigitCount; d++)
                {
                    RectInt cell = new RectInt(left + d * (DigitWidth + DigitGap), CounterTop, DigitWidth, DigitHeight);
                    page.Fill(cell, DigitBack);
                    digits[counter][d] = page.Label(cell, Unknown, digitStyle, false);
                }
            }

            buttonUp = theme.Ui.ButtonNormal;
            buttonDown = theme.Ui.ButtonPressed;
            button = page.Image(new RectInt(ButtonLeft, ButtonTop, ButtonWidth, ButtonHeight), buttonUp);
            button.type = Image.Type.Sliced;
            buttonFace = page.Node(new RectInt(ButtonLeft, ButtonTop, ButtonWidth, ButtonHeight), "ButtonFace");
            page.In(buttonFace).Label(new RectInt(0, 0, ButtonWidth, ButtonHeight), Mal.drawbtn, PixelFontStyle.Regular, PixelTextAlign.Center, PixelTextVertical.Middle);
            PixelLabelStyle badgeStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Tiny, BadgeColor, PixelTextAlign.Center, PixelTextVertical.Middle);
            badge = page.Label(new RectInt(ButtonLeft, CaptionTop, ButtonWidth, CaptionHeight - PageInset), Mal.newbadge, badgeStyle, false);
            window.SetStatus(Mal.sitedone);
        }

        public int Height => window.Size.y;

        public void Place(Vector2 topLeft)
        {
            window.Place(topLeft);
        }

        public void SetUnfold(float amount)
        {
            window.SetUnfold(amount);
        }

        public void Destroy()
        {
            window.Destroy();
        }

        public void ShowIdle()
        {
            window.SetTitle(ProgramTitleState.Active);
            window.SetStatus(Mal.sitedone);
            for (int counter = 0; counter < digits.Length; counter++)
            {
                foreach (PixelLabel digit in digits[counter])
                {
                    digit.SetText(Unknown);
                    digit.SetColor(DigitIdle);
                }
            }
        }

        public void ShowNumber(int counter, int value)
        {
            PixelLabel[] cells = digits[counter];
            cells[0].SetText(DigitText[value / 100 % 10]);
            cells[1].SetText(DigitText[value / 10 % 10]);
            cells[2].SetText(DigitText[value % 10]);
        }

        public void ShowResult(bool win)
        {
            window.SetStatus(win ? Mal.jackpot : Mal.kkwang);
            Paint(0, win ? DigitWin : DigitMiss);
            Paint(1, win ? DigitWin : DigitIdle);
        }

        public void SetLever(bool pulled)
        {
            if (pulled == leverPulled)
            {
                return;
            }

            leverPulled = pulled;
            button.sprite = pulled ? buttonDown : buttonUp;
            int shift = pulled ? 1 : 0;
            PixelNode.Move(buttonFace, new Vector2Int(ButtonLeft + shift, ButtonTop + shift));
        }

        public void SetLamps(SiteLamps pattern, int step)
        {
            bool lit = step % 2 == 0;
            ShowBadge(pattern == SiteLamps.Alternate && lit);
            switch (pattern)
            {
                case SiteLamps.Chase:
                    window.SetStatus(Mal.drawing[step % Mal.drawing.Length]);
                    break;
                case SiteLamps.Flash:
                    window.SetTitle(lit ? ProgramTitleState.Active : ProgramTitleState.Closed);
                    break;
                case SiteLamps.Alarm:
                    window.SetTitle(ProgramTitleState.Error);
                    break;
            }
        }

        private void ShowBadge(bool shown)
        {
            if (shown == badgeShown)
            {
                return;
            }

            badgeShown = shown;
            badge.gameObject.SetActive(shown);
        }

        private void Paint(int counter, Color color)
        {
            foreach (PixelLabel digit in digits[counter])
            {
                digit.SetColor(color);
            }
        }
    }
}
