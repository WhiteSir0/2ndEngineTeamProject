using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class GuardTag
    {
        private const int GuardedWidth = 62;
        private const int GuardedHeight = 20;
        private const int ExposedWidth = 48;
        private const int ExposedHeight = 18;
        private const int Gap = 2;
        private const int MinTop = 2;
        private const string ExposedText = "약점!";
        private const string GuardedText = "방어 중";
        private static readonly Color ExposedColor = new Color32(0xA0, 0x00, 0x00, 0xFF);

        private readonly RectTransform root;
        private readonly RectTransform guardedRoot;
        private readonly RectTransform exposedRoot;
        private BossGuard shown;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);

        public GuardTag(Playfield field)
        {
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("GuardTag", field.ActorRoot);

            guardedRoot = PixelNode.Create("Guarded", root);
            PixelNode.Place(guardedRoot, 0, 0, GuardedWidth, GuardedHeight);
            PixelBuilder guardedBuilder = field.Ui.Build(guardedRoot);
            guardedBuilder.Panel(new RectInt(0, 0, GuardedWidth, GuardedHeight), PixelPanel.Raised);
            guardedBuilder.Icon(3, 2, PixelIcons.Lock, PixelIconSize.Small);
            PixelLabelStyle guardedStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            guardedBuilder.Label(new RectInt(21, 3, GuardedWidth - 24, 14), GuardedText, guardedStyle, false);

            exposedRoot = PixelNode.Create("Exposed", root);
            PixelNode.Place(exposedRoot, 0, 0, ExposedWidth, ExposedHeight);
            PixelBuilder exposedBuilder = field.Ui.Build(exposedRoot);
            exposedBuilder.Panel(new RectInt(0, 0, ExposedWidth, ExposedHeight), PixelPanel.Tooltip);
            PixelLabelStyle exposedStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, ExposedColor, PixelTextAlign.Center, PixelTextVertical.Middle);
            exposedBuilder.Label(new RectInt(0, 0, ExposedWidth, ExposedHeight), ExposedText, exposedStyle, false);

            root.gameObject.SetActive(false);
        }

        public void Show(BossGuard guard, Vector2 headTop, float time)
        {
            if (guard != shown)
            {
                shown = guard;
                bool visible = guard != BossGuard.Normal;
                root.gameObject.SetActive(visible);
                if (visible)
                {
                    bool exposed = guard == BossGuard.Exposed;
                    exposedRoot.gameObject.SetActive(exposed);
                    guardedRoot.gameObject.SetActive(!exposed);
                    placed = new Vector2Int(int.MinValue, int.MinValue);
                }
            }

            if (guard == BossGuard.Normal)
            {
                return;
            }

            bool isExposed = guard == BossGuard.Exposed;
            int width = isExposed ? ExposedWidth : GuardedWidth;
            int height = isExposed ? ExposedHeight : GuardedHeight;
            int bob = isExposed ? Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(time * 8f)) * 3f) : 0;
            int y = Mathf.Max(MinTop, Mathf.RoundToInt(headTop.y) - height - Gap - bob);
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(headTop.x - width * 0.5f), y);
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(root, position);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
