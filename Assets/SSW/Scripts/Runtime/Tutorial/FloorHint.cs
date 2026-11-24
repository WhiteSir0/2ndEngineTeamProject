using SSW.Play;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Tutorial
{
    public sealed class FloorHint
    {
        private const float ShowDelay = 0.6f;
        private const int Padding = 5;
        private const int Height = 15;
        private const int GapAbovePlayer = 10;
        private const int ScreenMargin = 2;

        private readonly PixelUi ui;
        private readonly PlatformBody player;
        private readonly RectTransform root;
        private readonly int width;
        private float floorTime;

        public FloorHint(PixelUi ui, PlatformBody player, string message)
        {
            this.ui = ui;
            this.player = player;
            PixelLabelStyle style = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, ui.Theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            width = PixelText.MeasureWidth(style.Font, style.PixelSize, message) + Padding * 2;
            root = PixelNode.Create("FloorHint", ui.Layer(PixelLayer.Popups));
            PixelNode.Place(root, 0, 0, width, Height);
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
            }

            if (!visible)
            {
                return;
            }

            int x = Mathf.Clamp(Mathf.RoundToInt(player.Feet.x) - width / 2, ScreenMargin, ui.Screen.VirtualSize.x - width - ScreenMargin);
            int y = Mathf.RoundToInt(player.Top) - Height - GapAbovePlayer;
            PixelNode.Move(root, new Vector2Int(x, y));
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
