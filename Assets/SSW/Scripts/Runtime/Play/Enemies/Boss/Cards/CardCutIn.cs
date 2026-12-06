using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class CardCutIn
    {
        private const float BackInSeconds = 0.15f;
        private const float SlideSeconds = 0.32f;
        private const float BackOutAt = 1.35f;
        private const float BackOutSeconds = 0.4f;
        private const float EndAt = BackOutAt + BackOutSeconds;
        private const int MoveSteps = 8;
        private const int FadeSteps = 4;
        private const float PortraitHeightRatio = 0.48f;
        private const float PortraitCenterX = 0.68f;
        private const int PortraitDrift = 16;
        private const float FrameDelay = 0.15f;
        private const float FrameSeconds = 0.1f;
        private const int StreakCount = 14;
        private const int StreakMinLength = 18;
        private const int StreakMaxLength = 72;
        private const float StreakMinSpeed = 420f;
        private const float StreakMaxSpeed = 820f;
        private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.45f);
        private static readonly Color StreakLight = new Color(1f, 1f, 1f, 0.55f);

        private readonly Playfield field;
        private readonly IReadOnlyList<Sprite> frames;
        private readonly RectTransform back;
        private readonly CanvasGroup backGroup;
        private readonly RectTransform portrait;
        private readonly Image portraitImage;
        private readonly RectTransform[] streaks = new RectTransform[StreakCount];
        private readonly Image[] streakImages = new Image[StreakCount];
        private readonly int[] streakLength = new int[StreakCount];
        private readonly float[] streakOffset = new float[StreakCount];
        private readonly float[] streakSpeed = new float[StreakCount];
        private readonly float[] streakPhase = new float[StreakCount];
        private Vector2Int portraitSize;
        private Vector2Int shownPortrait;
        private int shownFrame;
        private int shownBackStep;
        private float time;

        public CardCutIn(Playfield field, IReadOnlyList<Sprite> frames)
        {
            this.field = field;
            this.frames = frames;
            back = PixelNode.Create("CardCutIn", field.Ui.Layer(PixelLayer.Taskbar));
            PixelNode.Stretch(back, 0, 0, 0, 0);
            backGroup = back.gameObject.AddComponent<CanvasGroup>();
            PixelNode.CreateStretchedImage("Dim", back, null, DimColor);
            for (int i = 0; i < StreakCount; i++)
            {
                streaks[i] = PixelNode.Create("Streak", back);
                streakImages[i] = PixelNode.AddImage(streaks[i], null, StreakLight);
            }

            portrait = PixelNode.Create("Portrait", back);
            portraitImage = PixelNode.AddImage(portrait, frames[0], Color.white);
            back.gameObject.SetActive(false);
        }

        public void Show(Color accent)
        {
            time = 0f;
            Rect area = field.World.Area;
            Rect source = frames[0].rect;
            int scale = Mathf.Max(1, Mathf.CeilToInt(area.height * PortraitHeightRatio / source.height));
            portraitSize = new Vector2Int(Mathf.RoundToInt(source.width) * scale, Mathf.RoundToInt(source.height) * scale);
            Color streakAccent = new Color(accent.r, accent.g, accent.b, StreakLight.a);
            for (int i = 0; i < StreakCount; i++)
            {
                streakLength[i] = Random.Range(StreakMinLength, StreakMaxLength + 1);
                streakOffset[i] = Random.Range(-1f, 1f);
                streakSpeed[i] = Random.Range(StreakMinSpeed, StreakMaxSpeed);
                streakPhase[i] = Random.value;
                streakImages[i].color = i % 2 == 0 ? streakAccent : StreakLight;
            }

            shownPortrait = new Vector2Int(int.MinValue, int.MinValue);
            shownFrame = 0;
            portraitImage.sprite = frames[0];
            shownBackStep = -1;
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
            Rect area = field.World.Area;
            float shown = Mathf.Min(Mathf.Clamp01(time / BackInSeconds), 1f - Mathf.Clamp01((time - BackOutAt) / BackOutSeconds));
            int step = Mathf.RoundToInt(PixelEasing.Quantize(shown, FadeSteps) * FadeSteps);
            if (step != shownBackStep)
            {
                shownBackStep = step;
                backGroup.alpha = step / (float)FadeSteps;
            }

            int frame = Mathf.Clamp(Mathf.FloorToInt((time - FrameDelay) / FrameSeconds), 0, frames.Count - 1);
            if (frame != shownFrame)
            {
                shownFrame = frame;
                portraitImage.sprite = frames[frame];
            }

            float slide = PixelEasing.Evaluate(PixelEase.OutCubic, PixelEasing.Quantize(Mathf.Clamp01(time / SlideSeconds), MoveSteps));
            float drift = Mathf.Clamp01((time - SlideSeconds) / (EndAt - SlideSeconds));
            int restX = Mathf.RoundToInt(area.xMin + area.width * PortraitCenterX);
            int enter = Mathf.RoundToInt(area.xMax + portraitSize.x * 0.5f) - restX;
            int centerX = restX + Mathf.RoundToInt((1f - slide) * enter) - Mathf.RoundToInt(drift * PortraitDrift);
            int top = Mathf.RoundToInt(area.center.y - portraitSize.y * 0.5f);
            Vector2Int at = new Vector2Int(centerX - portraitSize.x / 2, top);
            if (at != shownPortrait)
            {
                shownPortrait = at;
                PixelNode.Place(portrait, at.x, at.y, portraitSize.x, portraitSize.y);
            }

            float span = area.height + StreakMaxLength;
            for (int i = 0; i < StreakCount; i++)
            {
                float travel = Mathf.Repeat(streakPhase[i] * span + streakSpeed[i] * time, span);
                int x = centerX + Mathf.RoundToInt(streakOffset[i] * portraitSize.x);
                int y = Mathf.RoundToInt(area.yMin + travel) - StreakMaxLength;
                PixelNode.Place(streaks[i], x, y, 1, streakLength[i]);
            }
        }
    }
}
