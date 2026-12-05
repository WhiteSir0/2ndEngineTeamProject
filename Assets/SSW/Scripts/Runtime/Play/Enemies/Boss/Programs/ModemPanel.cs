using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class ModemPanel
    {
        public const int Height = 58;
        private const int TextLeft = 40;
        private const int LedTop = 44;
        private const int LedPitch = 30;
        private const int CancelWidth = 52;
        private const int CancelHeight = 18;
        private const float DialSeconds = 3f;
        private const int LedOff = 0;
        private const int LedGreen = 1;
        private const int LedRed = 2;
        private static readonly string[] LedNames = { ProgramBossTexts.LedTx, ProgramBossTexts.LedRx, ProgramBossTexts.LedCd, ProgramBossTexts.LedOh };
        private static readonly Color[] LedColors =
        {
            new Color32(0x00, 0x40, 0x00, 0xFF),
            new Color32(0x00, 0xFF, 0x00, 0xFF),
            new Color32(0xFF, 0x00, 0x00, 0xFF)
        };
        private static readonly Color LedRim = new Color32(0x00, 0x00, 0x00, 0xFF);

        private readonly Image[] leds = new Image[4];
        private readonly int[] shownLeds = { -1, -1, -1, -1 };
        private readonly PixelLabel statusLabel;
        private readonly PixelProgressBar bar;
        private int shownBaud = int.MinValue;
        private bool dropped;

        public ModemPanel(PixelBuilder builder, int width)
        {
            PixelTheme theme = builder.Kit.Theme;
            builder.Icon(2, 2, PixelIcons.Network, PixelIconSize.Large);
            builder.Label(new RectInt(TextLeft, 0, width - TextLeft, 12), ProgramBossTexts.ModemTarget, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            statusLabel = builder.Label(new RectInt(TextLeft, 13, width - TextLeft, 12), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            bar = builder.ProgressBar(new RectInt(TextLeft, 27, width - TextLeft, 12));
            for (int i = 0; i < leds.Length; i++)
            {
                int x = 2 + i * LedPitch;
                builder.Fill(new RectInt(x, LedTop, 8, 8), LedRim);
                leds[i] = builder.Fill(new RectInt(x + 1, LedTop + 1, 6, 6), LedColors[LedOff]);
                builder.Label(new RectInt(x + 10, LedTop - 3, LedPitch - 10, 14), LedNames[i], PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            }

            RectInt cancel = new RectInt(width - CancelWidth, LedTop - 4, CancelWidth, CancelHeight);
            Image button = builder.Image(cancel, theme.Ui.ButtonNormal);
            button.type = Image.Type.Sliced;
            builder.Label(cancel, ProgramBossTexts.ModemCancel, PixelFontStyle.Regular, PixelTextAlign.Center, PixelTextVertical.Middle);
        }

        public void SetDropped(bool value)
        {
            dropped = value;
        }

        public void Tick(float age, int baudIndex, bool sending, bool hung)
        {
            bool down = dropped || hung;
            bar.SetValue(down ? 0f : Mathf.Repeat(age / DialSeconds, 1f));
            int baud = down ? -1 : baudIndex;
            if (baud != shownBaud)
            {
                shownBaud = baud;
                statusLabel.SetText(down ? ProgramBossTexts.ModemDropped : ProgramBossTexts.ModemBauds[baudIndex]);
            }

            if (down)
            {
                int alarm = Mathf.FloorToInt(age * 8f) % 2 == 0 ? LedRed : LedOff;
                for (int i = 0; i < leds.Length; i++)
                {
                    SetLed(i, alarm);
                }

                return;
            }

            SetLed(0, sending && Mathf.FloorToInt(age * 14f) % 2 == 0 ? LedGreen : LedOff);
            SetLed(1, Mathf.FloorToInt(age * 9f) % 3 != 0 ? LedGreen : LedOff);
            SetLed(2, LedGreen);
            SetLed(3, LedGreen);
        }

        private void SetLed(int index, int state)
        {
            if (shownLeds[index] == state)
            {
                return;
            }

            shownLeds[index] = state;
            leds[index].color = LedColors[state];
        }
    }
}
