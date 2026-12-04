using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class GuardTag
    {
        private const int Width = 56;
        private const int Height = 14;
        private const int Gap = 2;
        private const string ExposedText = "약점!";
        private const string GuardedText = "방어 중";
        private static readonly Color ExposedColor = new Color32(0xFF, 0xD8, 0x30, 0xFF);
        private static readonly Color GuardedColor = new Color32(0xC8, 0xD0, 0xE0, 0xFF);

        private readonly PixelLabel label;
        private BossGuard shown;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);

        public GuardTag(Playfield field)
        {
            PixelLabelStyle style = PixelLabelStyle.Of(field.Ui.Theme, PixelFontStyle.Bold, ExposedColor, PixelTextAlign.Center, PixelTextVertical.Middle);
            style.ShadowColor = Color.black;
            label = PixelLabel.Create(field.ActorRoot, new RectInt(0, 0, Width, Height), style, ExposedText, false);
            label.SetEmbossed(true);
            label.gameObject.SetActive(false);
        }

        public void Show(BossGuard guard, Vector2 headTop, float time)
        {
            if (guard != shown)
            {
                shown = guard;
                label.gameObject.SetActive(guard != BossGuard.Normal);
                label.SetText(guard == BossGuard.Exposed ? ExposedText : GuardedText);
                label.SetColor(guard == BossGuard.Exposed ? ExposedColor : GuardedColor);
            }

            if (guard == BossGuard.Normal)
            {
                return;
            }

            int bob = guard == BossGuard.Exposed ? Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(time * 8f)) * 3f) : 0;
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(headTop.x - Width * 0.5f), Mathf.RoundToInt(headTop.y) - Height - Gap - bob);
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(label.Box, position);
        }

        public void Destroy()
        {
            Object.Destroy(label.gameObject);
        }
    }
}
