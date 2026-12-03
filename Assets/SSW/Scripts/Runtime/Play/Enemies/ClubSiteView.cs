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
        public const int Width = 116;
        public const int Height = 68;
        public const int TrayCenterX = 52;
        private const int CabinetWidth = 104;
        private const int LampCount = 10;
        private const int LampGap = 9;
        private const int ReelWidth = 38;
        private const int ReelGap = 4;
        private const int LeverX = 108;
        private const int LeverBottom = 40;
        private const int KnobSize = 6;
        private const int KnobRestTop = 8;
        private const int KnobPulledTop = 26;
        private const string Title = "동아리 관리";
        private const string WinText = "당첨!";
        private const string LoseText = "꽝!";
        private const string Unknown = "??";
        private const string MineCaption = "내 숫자";
        private const string AnswerCaption = "정답";
        private static readonly Color Outline = new Color32(0x10, 0x08, 0x08, 0xFF);
        private static readonly Color Trim = new Color32(0xF0, 0xC0, 0x38, 0xFF);
        private static readonly Color Cabinet = new Color32(0xB8, 0x20, 0x30, 0xFF);
        private static readonly Color Sign = new Color32(0x38, 0x08, 0x14, 0xFF);
        private static readonly Color Glass = new Color32(0x20, 0x18, 0x18, 0xFF);
        private static readonly Color ReelFace = Color.white;
        private static readonly Color WinFace = new Color32(0x7C, 0xFF, 0x6B, 0xFF);
        private static readonly Color LoseFace = new Color32(0xFF, 0x9C, 0x9C, 0xFF);
        private static readonly Color LampOn = new Color32(0xFF, 0xE8, 0x60, 0xFF);
        private static readonly Color LampAlarm = new Color32(0xFF, 0x40, 0x40, 0xFF);
        private static readonly Color LampOff = new Color32(0x60, 0x10, 0x1C, 0xFF);
        private static readonly Color Metal = new Color32(0x90, 0x90, 0x98, 0xFF);
        private static readonly Color Knob = new Color32(0xE8, 0x28, 0x28, 0xFF);
        private static readonly Color Caption = new Color32(0xFF, 0xE8, 0xA0, 0xFF);

        private readonly Image[] lamps = new Image[LampCount];
        private readonly Image[] reels = new Image[2];
        private readonly PixelLabel[] numbers = new PixelLabel[2];
        private readonly PixelLabel marquee;
        private readonly RectTransform stick;
        private readonly RectTransform knob;
        private bool leverPulled;

        public ClubSiteView(PixelTheme theme, Transform parent)
        {
            Root = PixelNode.Create("ClubSite", parent);
            PixelNode.Place(Root, 0, 0, Width, Height);
            Box("LeverMount", new RectInt(CabinetWidth - 2, LeverBottom - 4, LeverX - CabinetWidth + 4, 6), Metal);
            stick = Box("LeverStick", new RectInt(0, 0, 0, 0), Metal).rectTransform;
            knob = Box("LeverKnob", new RectInt(0, 0, 0, 0), Knob).rectTransform;
            PlaceLever(false);

            Box("CabinetEdge", new RectInt(0, 4, CabinetWidth, Height - 4), Outline);
            Box("CabinetTrim", new RectInt(1, 5, CabinetWidth - 2, Height - 6), Trim);
            Box("Cabinet", new RectInt(2, 6, CabinetWidth - 4, Height - 8), Cabinet);
            Box("SignEdge", new RectInt(6, 0, CabinetWidth - 12, 18), Outline);
            RectInt sign = new RectInt(7, 1, CabinetWidth - 14, 16);
            Box("Sign", sign, Sign);
            marquee = PixelLabel.Create(Root, new RectInt(sign.x, sign.y + 1, sign.width, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, LampOn, PixelTextAlign.Center, PixelTextVertical.Middle), Title, false);
            for (int i = 0; i < LampCount; i++)
            {
                lamps[i] = Box("Lamp", new RectInt(9 + i * LampGap, 21, 3, 3), LampOff);
            }

            Box("GlassEdge", new RectInt(8, 27, CabinetWidth - 16, 26), Outline);
            Box("Glass", new RectInt(9, 28, CabinetWidth - 18, 24), Glass);
            PixelLabelStyle numberStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            PixelLabelStyle captionStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Tiny, Caption, PixelTextAlign.Center, PixelTextVertical.Top);
            for (int i = 0; i < reels.Length; i++)
            {
                RectInt reel = new RectInt(12 + i * (ReelWidth + ReelGap), 30, ReelWidth, 20);
                reels[i] = Box("Reel", reel, ReelFace);
                numbers[i] = PixelLabel.Create(Root, reel, numberStyle, Unknown, false);
                PixelLabel.Create(Root, new RectInt(reel.x, 54, reel.width, 8), captionStyle, i == 0 ? MineCaption : AnswerCaption, false);
            }

            Box("Tray", new RectInt(TrayCenterX - 14, Height - 6, 28, 4), Outline);
        }

        public RectTransform Root { get; }

        public void ShowIdle()
        {
            marquee.SetText(Title);
            for (int i = 0; i < reels.Length; i++)
            {
                reels[i].color = ReelFace;
                numbers[i].SetText(Unknown);
            }
        }

        public void ShowNumber(int reel, int value)
        {
            numbers[reel].SetText(value.ToString());
        }

        public void ShowResult(bool win)
        {
            marquee.SetText(win ? WinText : LoseText);
            Color face = win ? WinFace : LoseFace;
            foreach (Image reel in reels)
            {
                reel.color = face;
            }
        }

        public void SetLever(bool pulled)
        {
            if (pulled == leverPulled)
            {
                return;
            }

            leverPulled = pulled;
            PlaceLever(pulled);
        }

        public void SetLamps(SiteLamps pattern, int step)
        {
            Color lit = pattern == SiteLamps.Alarm ? LampAlarm : LampOn;
            for (int i = 0; i < lamps.Length; i++)
            {
                lamps[i].color = IsLit(pattern, i, step) ? lit : LampOff;
            }
        }

        private static bool IsLit(SiteLamps pattern, int index, int step)
        {
            switch (pattern)
            {
                case SiteLamps.Alternate:
                    return (index + step) % 2 == 0;
                case SiteLamps.Chase:
                    return (index + 3 - step % 3) % 3 == 0;
                default:
                    return step % 2 == 0;
            }
        }

        private void PlaceLever(bool pulled)
        {
            int knobTop = pulled ? KnobPulledTop : KnobRestTop;
            PixelNode.Place(knob, LeverX, knobTop, KnobSize, KnobSize);
            PixelNode.Place(stick, LeverX + 2, knobTop + KnobSize, 2, LeverBottom - knobTop - KnobSize);
        }

        private Image Box(string name, RectInt rect, Color color)
        {
            return PixelNode.CreateImage(name, Root, rect, null, color);
        }
    }
}
