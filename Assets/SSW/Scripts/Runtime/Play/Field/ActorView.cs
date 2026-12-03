using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class ActorView
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private readonly RectTransform rect;
        private readonly Image image;
        private Sprite shown;
        private int facing = 1;
        private int scale = 1;
        private Vector2 stretch = Vector2.one;

        public ActorView(Transform parent, string name, Vector2 pivot)
        {
            rect = PixelNode.Create(name, parent);
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = pivot;
            image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.enabled = false;
        }

        public RectTransform Rect => rect;
        public Sprite Current => shown;

        public static ActorView Feet(Transform parent, string name)
        {
            return new ActorView(parent, name, new Vector2(0.5f, 0f));
        }

        public static ActorView Centered(Transform parent, string name)
        {
            return new ActorView(parent, name, new Vector2(0.5f, 0.5f));
        }

        public void Show(Sprite sprite)
        {
            if (sprite == shown)
            {
                return;
            }

            shown = sprite;
            image.sprite = sprite;
            image.enabled = sprite != null;
            if (sprite != null)
            {
                rect.sizeDelta = PixelNode.NativeSize(sprite) * scale;
            }
        }

        public void SetScale(int value)
        {
            if (value == scale)
            {
                return;
            }

            scale = value;
            if (shown != null)
            {
                rect.sizeDelta = PixelNode.NativeSize(shown) * scale;
            }
        }

        public void Place(Vector2 point)
        {
            rect.anchoredPosition = new Vector2(Mathf.Round(point.x), -Mathf.Round(point.y));
        }

        public void Face(int direction)
        {
            if (direction == 0 || direction == facing)
            {
                return;
            }

            facing = direction;
            ApplyScale();
        }

        public void SetStretch(float x, float y)
        {
            if (Mathf.Approximately(stretch.x, x) && Mathf.Approximately(stretch.y, y))
            {
                return;
            }

            stretch = new Vector2(x, y);
            ApplyScale();
        }

        public void SetRotation(float degrees)
        {
            rect.localRotation = Quaternion.Euler(0f, 0f, -degrees);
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

        private void ApplyScale()
        {
            rect.localScale = new Vector3(facing * stretch.x, stretch.y, 1f);
        }
    }
}
