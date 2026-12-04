using SSW.Play;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Tutorial
{
    public sealed class FloorHint
    {
        private const float ShowDelay = 0.6f;
        private const int Padding = 6;
        private const int Height = 16;
        private const int ShadowOffset = 2;
        private const int GapAbovePlayer = 10;
        private const int ScreenMargin = 2;

        private readonly PixelUi ui;
        private readonly PlatformBody player;
        private readonly RectTransform root;
        private readonly int width;
        private float floorTime;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);

        public FloorHint(PixelUi ui, PlatformBody player, string message)
        {
            this.ui = ui;
            this.player = player;
            PixelTheme theme = ui.Theme;
            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            width = PixelText.MeasureWidth(style.Font, style.PixelSize, message) + Padding * 2;
            root = PixelNode.Create("FloorHint", ui.Layer(PixelLayer.Popups));
            PixelNode.Place(root, 0, 0, width, Height);

            RectTransform shadowBottom = PixelNode.Create("ShadowBottom", root);
            PixelNode.Place(shadowBottom, ShadowOffset, Height, width - ShadowOffset + 1, 1);
            PixelNode.AddTiledImage(shadowBottom, theme.Ui.Dither50, Color.white);
            RectTransform shadowRight = PixelNode.Create("ShadowRight", root);
            PixelNode.Place(shadowRight, width, ShadowOffset, 1, Height - ShadowOffset);
            PixelNode.AddTiledImage(shadowRight, theme.Ui.Dither50, Color.white);

            PixelBuilder builder = ui.Build(root);
            builder.Panel(new RectInt(0, 0, width, Height), PixelPanel.Tooltip);
            builder.Label(new RectInt(0, 0, width, Height), message, style, false);
            root.gameObject.SetActive(false);
        }

        public void Tick(float deltaTime)
        {
            floorTime = player.OnFloor ? floorTime + deltaTime : 0f;
            bool visible = floorTime >= ShowDelay;
            if (root.gameObject.activeSelf != visible)
            {
                root.gameObject.SetActive(visible);
                if (visible)
                {
                    placed = new Vector2Int(int.MinValue, int.MinValue);
                }
            }

            if (!visible)
            {
                return;
            }

            int x = Mathf.Clamp(Mathf.RoundToInt(player.Feet.x) - width / 2, ScreenMargin, ui.Screen.VirtualSize.x - width - ScreenMargin - 1);
            int y = Mathf.Max(ScreenMargin, Mathf.RoundToInt(player.Top) - Height - GapAbovePlayer);
            Vector2Int position = new Vector2Int(x, y);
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
