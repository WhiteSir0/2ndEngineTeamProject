using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class DragOutline
    {
        private const int Thickness = 3;

        private readonly RectTransform root;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private bool shown;

        public DragOutline(Playfield field, string name, Vector2Int size)
        {
            PixelTheme theme = field.Ui.Theme;
            Sprite solid = theme.Ui.White;
            Color gray = theme.Palette.Shadow;
            Color dark = theme.Palette.Black;
            root = PixelNode.Create(name, field.ActorRoot);
            PixelNode.Place(root, 0, 0, size.x, size.y);
            Bars(solid, gray, 0, size, Thickness);
            Bars(solid, dark, Thickness, size, 1);
            root.gameObject.SetActive(false);
        }

        public void Show(Vector2 topLeft, bool visible)
        {
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y));
            if (position != placed)
            {
                placed = position;
                PixelNode.Move(root, position);
            }

            if (visible != shown)
            {
                shown = visible;
                root.gameObject.SetActive(visible);
            }
        }

        public void Hide()
        {
            if (!shown)
            {
                return;
            }

            shown = false;
            root.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private void Bars(Sprite solid, Color color, int inset, Vector2Int size, int thickness)
        {
            int width = size.x - inset * 2;
            int height = size.y - inset * 2;
            PixelNode.CreateImage("Top", root, new RectInt(inset, inset, width, thickness), solid, color);
            PixelNode.CreateImage("Bottom", root, new RectInt(inset, inset + height - thickness, width, thickness), solid, color);
            PixelNode.CreateImage("Left", root, new RectInt(inset, inset + thickness, thickness, height - thickness * 2), solid, color);
            PixelNode.CreateImage("Right", root, new RectInt(inset + width - thickness, inset + thickness, thickness, height - thickness * 2), solid, color);
        }
    }
}
