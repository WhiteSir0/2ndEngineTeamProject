using System;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.PixelUI
{
    public static class ZoomRectEffect
    {
        public const float Duration = 0.24f;

        private const int OutlineCount = 4;
        private const float Lag = 0.12f;
        private const int Steps = 12;

        public static PixelTweenHandle Play(PixelKit kit, RectTransform layer, RectInt from, RectInt to, Action onComplete)
        {
            RectTransform root = PixelNode.Create("ZoomRects", layer);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            Image[] outlines = new Image[OutlineCount];
            for (int i = 0; i < OutlineCount; i++)
            {
                Image outline = PixelNode.AddImage(PixelNode.Create("Outline", root), kit.Sprites.White, kit.Palette.ZoomOutline);
                outline.type = Image.Type.Sliced;
                outline.fillCenter = false;
                outline.enabled = false;
                outlines[i] = outline;
            }

            float span = 1f + Lag * (OutlineCount - 1);
            return kit.Tweens.Play(
                new PixelTweenSettings(Duration).WithSteps(Steps),
                t => Arrange(outlines, from, to, t * span),
                () =>
                {
                    Object.Destroy(root.gameObject);
                    onComplete?.Invoke();
                },
                root);
        }

        private static void Arrange(Image[] outlines, RectInt from, RectInt to, float lead)
        {
            for (int i = 0; i < outlines.Length; i++)
            {
                float local = lead - Lag * i;
                bool visible = local > 0f && local < 1f;
                Image outline = outlines[i];
                outline.enabled = visible;
                if (visible)
                {
                    PixelNode.Place(outline.rectTransform, PixelRectMath.Lerp(from, to, local));
                }
            }
        }
    }
}
