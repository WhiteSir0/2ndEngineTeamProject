using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class AimReticle
    {
        private const int Size = 13;
        private static readonly Color NormalColor = new Color32(0xFF, 0xFF, 0xFF, 0xDD);
        private static readonly Color OverchargeColor = new Color32(0x50, 0xF8, 0xFF, 0xFF);
        private static readonly Color AccentColor = new Color32(0x00, 0x00, 0x00, 0xCC);

        private readonly RectTransform root;
        private readonly Image[] arms = new Image[4];
        private readonly Image center;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private bool shownOvercharge;

        public AimReticle(Transform parent)
        {
            root = PixelNode.Create("AimReticle", parent);
            PixelNode.Place(root, 0, 0, Size, Size);
            PixelNode.CreateImage("TopBorder", root, new RectInt(5, 0, 3, 5), null, AccentColor);
            PixelNode.CreateImage("BottomBorder", root, new RectInt(5, 8, 3, 5), null, AccentColor);
            PixelNode.CreateImage("LeftBorder", root, new RectInt(0, 5, 5, 3), null, AccentColor);
            PixelNode.CreateImage("RightBorder", root, new RectInt(8, 5, 5, 3), null, AccentColor);
            arms[0] = PixelNode.CreateImage("Top", root, new RectInt(6, 1, 1, 3), null, NormalColor);
            arms[1] = PixelNode.CreateImage("Bottom", root, new RectInt(6, 9, 1, 3), null, NormalColor);
            arms[2] = PixelNode.CreateImage("Left", root, new RectInt(1, 6, 3, 1), null, NormalColor);
            arms[3] = PixelNode.CreateImage("Right", root, new RectInt(9, 6, 3, 1), null, NormalColor);
            center = PixelNode.CreateImage("Dot", root, new RectInt(6, 6, 1, 1), null, NormalColor);
        }

        public void Update(Vector2 point, bool visible, bool overcharged)
        {
            if (root.gameObject.activeSelf != visible)
            {
                root.gameObject.SetActive(visible);
            }

            if (!visible)
            {
                return;
            }

            if (overcharged != shownOvercharge)
            {
                shownOvercharge = overcharged;
                Color tint = overcharged ? OverchargeColor : NormalColor;
                for (int i = 0; i < arms.Length; i++)
                {
                    arms[i].color = tint;
                }

                center.color = tint;
            }

            Vector2Int position = new Vector2Int(Mathf.RoundToInt(point.x - Size * 0.5f), Mathf.RoundToInt(point.y - Size * 0.5f));
            if (position != placed)
            {
                placed = position;
                PixelNode.Move(root, position);
            }
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
