using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class ScreenTransition : MonoBehaviour
    {
        public const int MaxLevel = 16;

        private IReadOnlyList<Sprite> patterns;
        private PixelTweenRunner tweens;
        private Image pattern;
        private Image fill;
        private PixelTweenHandle running;
        private int level;

        public int Level => level;
        public bool IsCovering => level > 0;
        public bool IsRunning => running.IsActive;
        public Color Color => fill.color;

        internal static ScreenTransition Create(PixelScreen screen, PixelTheme theme, PixelTweenRunner tweens)
        {
            RectTransform rect = PixelNode.CreateInactive("ScreenTransition", screen.GetLayer(PixelLayer.Transition));
            PixelNode.Stretch(rect, 0, 0, 0, 0);
            Image patternImage = PixelNode.AddTiledImage(rect, null, Color.white);
            Mask mask = rect.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            Image fillImage = PixelNode.CreateStretchedImage("Fill", rect, null, Color.black, true);

            ScreenTransition transition = rect.gameObject.AddComponent<ScreenTransition>();
            transition.patterns = theme.Ui.DitherFade;
            transition.tweens = tweens;
            transition.pattern = patternImage;
            transition.fill = fillImage;
            return transition;
        }

        public void SetColor(Color color)
        {
            fill.color = color;
        }

        public void SetLevel(int value)
        {
            level = Mathf.Clamp(value, 0, MaxLevel);
            bool covering = level > 0;
            if (covering)
            {
                pattern.sprite = level < patterns.Count ? patterns[level] : null;
            }

            if (gameObject.activeSelf != covering)
            {
                gameObject.SetActive(covering);
            }
        }

        public PixelTweenHandle FadeTo(int targetLevel, float duration, Action onComplete = null)
        {
            running.Cancel();
            int target = Mathf.Clamp(targetLevel, 0, MaxLevel);
            if (duration <= 0f || target == level)
            {
                SetLevel(target);
                onComplete?.Invoke();
                return default;
            }

            running = tweens.Pixels(level, target, new PixelTweenSettings(duration), SetLevel, onComplete, this);
            return running;
        }

        public PixelTweenHandle FadeOut(float duration, Color color, Action onComplete = null)
        {
            SetColor(color);
            return FadeTo(MaxLevel, duration, onComplete);
        }

        public PixelTweenHandle FadeIn(float duration, Action onComplete = null)
        {
            return FadeTo(0, duration, onComplete);
        }

        public void Cover(Color color)
        {
            running.Cancel();
            SetColor(color);
            SetLevel(MaxLevel);
        }

        public void Clear()
        {
            running.Cancel();
            SetLevel(0);
        }

        public IEnumerator FadeOutRoutine(float duration, Color color)
        {
            return FadeOut(duration, color).Wait();
        }

        public IEnumerator FadeInRoutine(float duration)
        {
            return FadeIn(duration).Wait();
        }
    }
}
