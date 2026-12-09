using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class CardDim
    {
        private const float InSeconds = 0.15f;
        private const float OutAt = 1.35f;
        private const float OutSeconds = 0.4f;
        private const float EndAt = OutAt + OutSeconds;
        private const int FadeSteps = 4;
        private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.45f);

        private readonly RectTransform back;
        private readonly CanvasGroup group;
        private int shownStep;
        private float time;

        public CardDim(Playfield field)
        {
            back = PixelNode.Create("CardDim", field.Ui.Layer(PixelLayer.Taskbar));
            PixelNode.Stretch(back, 0, 0, 0, 0);
            group = back.gameObject.AddComponent<CanvasGroup>();
            PixelNode.CreateStretchedImage("Dim", back, null, DimColor);
            back.gameObject.SetActive(false);
        }

        public void Show()
        {
            time = 0f;
            shownStep = -1;
            back.SetAsLastSibling();
            back.gameObject.SetActive(true);
            Apply();
        }

        public void Tick(float deltaTime)
        {
            if (!back.gameObject.activeSelf)
            {
                return;
            }

            time += deltaTime;
            if (time >= EndAt)
            {
                Hide();
                return;
            }

            Apply();
        }

        public void Hide()
        {
            back.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(back.gameObject);
        }

        private void Apply()
        {
            float shown = Mathf.Min(Mathf.Clamp01(time / InSeconds), 1f - Mathf.Clamp01((time - OutAt) / OutSeconds));
            int step = Mathf.RoundToInt(PixelEasing.Quantize(shown, FadeSteps) * FadeSteps);
            if (step != shownStep)
            {
                shownStep = step;
                group.alpha = step / (float)FadeSteps;
            }
        }
    }
}
