using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class PatternDeclaration
    {
        private const int Right = 4;
        private const int Top = 102;
        private const int Inset = OsWindowMetrics.TitleInset;
        private const int TitleHeight = OsWindowMetrics.TitleHeight;
        private const int Height = TitleHeight + Inset * 2;
        private const int IconSize = OsWindowMetrics.TitleIconSize;
        private const int IconLeft = Inset + 2;
        private const int TextLeft = IconLeft + IconSize + OsWindowMetrics.TitleTextGap;
        private const int TextRight = Inset + 7;
        private const float SlideSeconds = 0.24f;
        private const int SlideSteps = 8;
        private const float FlashInterval = 0.12f;
        private const int FlashToggles = 4;
        private const float HoldSeconds = 1.5f;
        private const float FadeAt = SlideSeconds + HoldSeconds;
        private const float FadeSeconds = 0.5f;
        private const int FadeSteps = 4;
        private const int FadeDrift = 8;

        private readonly RectTransform root;
        private readonly CanvasGroup group;
        private readonly Image title;
        private readonly PixelLabel label;
        private readonly Sprite activeTitle;
        private readonly Sprite inactiveTitle;
        private readonly Color activeText;
        private readonly Color inactiveText;
        private float time;
        private int width;
        private int shownRight = int.MinValue;
        private int shownFade = -1;
        private bool shownActive = true;

        public PatternDeclaration(Playfield field, string icon)
        {
            PixelTheme theme = field.Ui.Theme;
            activeTitle = theme.Ui.TitlebarActive;
            inactiveTitle = theme.Ui.TitlebarInactive;
            activeText = theme.Palette.Highlight;
            inactiveText = theme.Palette.InactiveTitleText;
            root = PixelNode.Create("PatternDeclaration", field.Ui.Layer(PixelLayer.Taskbar));
            group = root.gameObject.AddComponent<CanvasGroup>();
            Image frame = PixelNode.CreateStretchedImage("Frame", root, theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            RectTransform bar = PixelNode.Create("Title", root);
            PixelNode.StretchTop(bar, Inset, Inset, Inset, TitleHeight);
            title = PixelNode.AddImage(bar, activeTitle, Color.white);
            title.type = Image.Type.Simple;
            int iconTop = Inset + (TitleHeight - IconSize) / 2;
            PixelNode.CreateImage("Icon", root, new RectInt(IconLeft, iconTop, IconSize, IconSize), theme.Icon(icon, PixelIconSize.Small), Color.white);
            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, activeText, PixelTextAlign.Left, PixelTextVertical.Middle);
            label = PixelLabel.Create(root, new RectInt(TextLeft, Inset, 0, TitleHeight), style, string.Empty, false);
            PixelNode.StretchTop(label.Box, TextLeft, Inset, TextRight, TitleHeight);
            root.gameObject.SetActive(false);
        }

        public void Show(string name)
        {
            label.SetText(name);
            width = TextLeft + label.TextWidth + TextRight;
            time = 0f;
            shownRight = int.MinValue;
            shownFade = -1;
            root.gameObject.SetActive(true);
            Apply();
            label.Relayout();
        }

        public void Tick(float deltaTime)
        {
            if (!root.gameObject.activeSelf)
            {
                return;
            }

            time += deltaTime;
            if (time >= FadeAt + FadeSeconds)
            {
                root.gameObject.SetActive(false);
                return;
            }

            Apply();
        }

        public void Dismiss()
        {
            time = Mathf.Max(time, FadeAt);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private void Apply()
        {
            float fade = PixelEasing.Quantize(Mathf.Clamp01((time - FadeAt) / FadeSeconds), FadeSteps);
            float slide = PixelEasing.Evaluate(PixelEase.OutCubic, PixelEasing.Quantize(time / SlideSeconds, SlideSteps));
            int right = Right - Mathf.RoundToInt((1f - slide) * (width + Right)) - Mathf.RoundToInt(fade * FadeDrift);
            if (right != shownRight)
            {
                shownRight = right;
                PixelNode.PlaceTopRight(root, right, Top, width, Height);
            }

            int fadeStep = Mathf.RoundToInt(fade * FadeSteps);
            if (fadeStep != shownFade)
            {
                shownFade = fadeStep;
                group.alpha = 1f - fade;
            }

            int toggle = Mathf.FloorToInt((time - SlideSeconds) / FlashInterval);
            bool active = toggle < 0 || toggle >= FlashToggles || toggle % 2 == 1;
            if (active == shownActive)
            {
                return;
            }

            shownActive = active;
            title.sprite = active ? activeTitle : inactiveTitle;
            label.SetColor(active ? activeText : inactiveText);
        }
    }
}
