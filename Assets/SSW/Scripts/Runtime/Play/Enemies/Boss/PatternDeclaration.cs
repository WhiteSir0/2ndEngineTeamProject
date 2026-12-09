using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class PatternDeclaration
    {
        private const int Right = 4;
        private const int Top = 102;
        private const float SlideSeconds = 0.24f;
        private const int SlideSteps = 8;
        private const float FlashInterval = 0.12f;
        private const int FlashToggles = 4;
        private const float HoldSeconds = 1.5f;
        private const float FadeAt = SlideSeconds + HoldSeconds;
        private const float FadeSeconds = 0.5f;
        private const int FadeSteps = 4;
        private const int FadeDrift = 8;

        private readonly DeclarationChip chip;
        private float time;
        private int shownRight = int.MinValue;
        private int shownFade = -1;

        public PatternDeclaration(Playfield field, string icon)
        {
            chip = new DeclarationChip(field.Ui.Theme, field.Ui.Layer(PixelLayer.Taskbar), "PatternDeclaration", icon);
        }

        public void Show(string name)
        {
            chip.Show(name);
            time = 0f;
            shownRight = int.MinValue;
            shownFade = -1;
            Apply();
            chip.Relayout();
        }

        public void Tick(float deltaTime)
        {
            if (!chip.IsVisible)
            {
                return;
            }

            time += deltaTime;
            if (time >= FadeAt + FadeSeconds)
            {
                chip.Hide();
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
            chip.Destroy();
        }

        private void Apply()
        {
            float fade = PixelEasing.Quantize(Mathf.Clamp01((time - FadeAt) / FadeSeconds), FadeSteps);
            float slide = PixelEasing.Evaluate(PixelEase.OutCubic, PixelEasing.Quantize(time / SlideSeconds, SlideSteps));
            int right = Right - Mathf.RoundToInt((1f - slide) * (chip.Width + Right)) - Mathf.RoundToInt(fade * FadeDrift);
            if (right != shownRight)
            {
                shownRight = right;
                chip.PlaceTopRight(right, Top);
            }

            int fadeStep = Mathf.RoundToInt(fade * FadeSteps);
            if (fadeStep != shownFade)
            {
                shownFade = fadeStep;
                chip.SetAlpha(1f - fade);
            }

            int toggle = Mathf.FloorToInt((time - SlideSeconds) / FlashInterval);
            chip.SetLit(toggle < 0 || toggle >= FlashToggles || toggle % 2 == 1);
        }
    }
}
