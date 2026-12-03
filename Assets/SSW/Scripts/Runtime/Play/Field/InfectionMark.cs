using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class InfectionMark
    {
        private const int FrameInset = 2;
        private const int FrameBorder = 2;
        private const int ProgressInset = 5;
        private const int ProgressHeight = 10;
        private const int ChargeWidth = 30;
        private const int ChargeHeight = OsWindowMetrics.TitleButtonHeight;
        private const float PulseSeconds = 0.35f;
        private const string InfectedTitle = "감염됨";
        private const string ChargeFormat = "{0}/{1}";
        private static readonly Color BorderBright = new Color32(0xC2, 0x18, 0x5B, 0xFF);
        private static readonly Color BorderDim = new Color32(0x88, 0x12, 0x42, 0xFF);
        private static readonly Color TitleBright = new Color32(0xE0, 0x24, 0x6C, 0xFF);
        private static readonly Color TitleDim = new Color32(0xA4, 0x18, 0x50, 0xFF);

        private readonly RectTransform root;
        private readonly PixelProgressBar progressBar;
        private readonly RectTransform infectedRoot;
        private readonly Image topEdge;
        private readonly Image bottomEdge;
        private readonly Image leftEdge;
        private readonly Image rightEdge;
        private readonly Image titleBar;
        private readonly PixelLabel chargeLabel;
        private int shownCharges = -1;
        private bool shownPulse;

        public InfectionMark(Playfield field, WindowPlatform platform)
        {
            Platform = platform;
            PixelTheme theme = field.Ui.Theme;
            Vector2Int size = platform.Window.Bounds.size;
            root = PixelNode.Create("Infection", platform.Window.Rect);
            PixelNode.Place(root, 0, 0, size.x, size.y);

            progressBar = field.Ui.Build(root).ProgressBar(new RectInt(ProgressInset, OsWindowMetrics.ClientTop + 1, size.x - ProgressInset * 2, ProgressHeight));
            progressBar.gameObject.SetActive(false);

            infectedRoot = PixelNode.Create("InfectedState", root);
            PixelNode.Place(infectedRoot, 0, 0, size.x, size.y);
            topEdge = PixelNode.CreateImage("Top", infectedRoot, new RectInt(FrameInset, FrameInset, size.x - FrameInset * 2, 1), null, BorderBright);
            bottomEdge = PixelNode.CreateImage("Bottom", infectedRoot, new RectInt(FrameInset, size.y - FrameInset - FrameBorder, size.x - FrameInset * 2, FrameBorder), null, BorderBright);
            leftEdge = PixelNode.CreateImage("Left", infectedRoot, new RectInt(FrameInset, FrameInset, FrameBorder, size.y - FrameInset * 2), null, BorderBright);
            rightEdge = PixelNode.CreateImage("Right", infectedRoot, new RectInt(size.x - FrameInset - FrameBorder, FrameInset, FrameBorder, size.y - FrameInset * 2), null, BorderBright);

            int titleInset = OsWindowMetrics.TitleInset;
            int titleHeight = OsWindowMetrics.TitleHeight;
            titleBar = PixelNode.CreateImage("TitleBar", infectedRoot, new RectInt(titleInset, titleInset, size.x - titleInset * 2, titleHeight), theme.Ui.TitlebarInactive, TitleBright);
            titleBar.type = Image.Type.Simple;

            int iconX = titleInset + 2;
            int iconY = titleInset + (titleHeight - OsWindowMetrics.TitleIconSize) / 2;
            PixelNode.CreateImage("VirusIcon", infectedRoot, new RectInt(iconX, iconY, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize), theme.Icon(PixelIcons.Virus, PixelIconSize.Small), Color.white);

            int chargeX = size.x - titleInset - OsWindowMetrics.TitleButtonRight - ChargeWidth;
            int chargeY = titleInset + OsWindowMetrics.TitleButtonTop;
            int textX = iconX + OsWindowMetrics.TitleIconSize + OsWindowMetrics.TitleTextGap;
            int textWidth = Mathf.Max(0, chargeX - textX - 2);
            PixelLabelStyle titleStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Highlight, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabel.Create(infectedRoot, new RectInt(textX, titleInset, textWidth, titleHeight), titleStyle, InfectedTitle, false);

            RectInt chargeBox = new RectInt(chargeX, chargeY, ChargeWidth, ChargeHeight);
            PixelNode.CreateImage("ChargePane", infectedRoot, chargeBox, theme.Ui.PanelThinSunken, Color.white);
            PixelLabelStyle chargeStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            chargeLabel = PixelLabel.Create(infectedRoot, chargeBox, chargeStyle, string.Empty, false);
            infectedRoot.gameObject.SetActive(false);
        }

        public WindowPlatform Platform { get; }
        public float Progress { get; set; }
        public int Charges { get; set; }
        public int Order { get; set; }
        public float BeamTime { get; set; }
        public bool WasScrubbed { get; set; }
        public bool IsInfected => Charges > 0;
        public bool IsGone => Platform.Window == null || Platform.Window.IsClosing;

        public void Refresh(float time)
        {
            if (!IsInfected)
            {
                ShowProgress();
                return;
            }

            bool pulse = Mathf.FloorToInt(time / PulseSeconds) % 2 == 0;
            if (shownCharges == Charges && shownPulse == pulse)
            {
                return;
            }

            if (shownCharges != Charges)
            {
                if (shownCharges <= 0)
                {
                    progressBar.gameObject.SetActive(false);
                    infectedRoot.gameObject.SetActive(true);
                }

                chargeLabel.SetText(string.Format(ChargeFormat, Charges, WindowInfection.FullCharges));
                shownCharges = Charges;
            }

            shownPulse = pulse;
            Color borderColor = pulse ? BorderBright : BorderDim;
            topEdge.color = borderColor;
            bottomEdge.color = borderColor;
            leftEdge.color = borderColor;
            rightEdge.color = borderColor;
            titleBar.color = pulse ? TitleBright : TitleDim;
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void ShowProgress()
        {
            if (shownCharges != 0)
            {
                shownCharges = 0;
                infectedRoot.gameObject.SetActive(false);
            }

            bool visible = Progress > 0f;
            if (progressBar.gameObject.activeSelf != visible)
            {
                progressBar.gameObject.SetActive(visible);
            }

            if (visible)
            {
                progressBar.SetValue(Progress);
            }
        }
    }
}
