using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class FxView
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 LeftMiddle = new Vector2(0f, 0.5f);
        private readonly RectTransform rect;
        private readonly Image image;

        public FxView(Transform parent, string name, Material material, PixelFxShape shape)
        {
            rect = PixelNode.Create(name, parent);
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = shape == PixelFxShape.Beam ? LeftMiddle : Center;
            image = rect.gameObject.AddComponent<Image>();
            image.material = material;
            image.raycastTarget = false;
        }

        public RectTransform Rect => rect;

        public void Place(Vector2 point)
        {
            rect.anchoredPosition = new Vector2(point.x, -point.y);
        }

        public void SetSize(float width, float height)
        {
            rect.sizeDelta = new Vector2(width, height);
        }

        public void SetSize(float diameter)
        {
            rect.sizeDelta = new Vector2(diameter, diameter);
        }

        public void Point(Vector2 direction)
        {
            rect.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }

        public void Span(Vector2 from, Vector2 to, float thickness)
        {
            Vector2 delta = to - from;
            Place(from);
            SetSize(delta.magnitude, thickness);
            Point(delta);
        }

        public void SetColor(Color color)
        {
            image.color = color;
        }

        public void SetVisible(bool visible)
        {
            rect.gameObject.SetActive(visible);
        }

        public void Destroy()
        {
            Object.Destroy(rect.gameObject);
        }
    }
}
