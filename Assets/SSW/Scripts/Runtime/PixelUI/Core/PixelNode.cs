using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public static class PixelNode
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);

        public static RectTransform Create(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            RectTransform rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Place(rect, 0, 0, 0, 0);
            return rect;
        }

        public static RectTransform CreateInactive(string name, Transform parent)
        {
            RectTransform rect = Create(name, parent);
            rect.gameObject.SetActive(false);
            return rect;
        }

        public static void Place(RectTransform rect, int x, int y, int width, int height)
        {
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void Place(RectTransform rect, RectInt box)
        {
            Place(rect, box.x, box.y, box.width, box.height);
        }

        public static void Move(RectTransform rect, Vector2Int topLeft)
        {
            rect.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
        }

        public static void PlaceTopRight(RectTransform rect, int right, int y, int width, int height)
        {
            Vector2 anchor = new Vector2(1f, 1f);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = new Vector2(-right, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void PlaceBottomLeft(RectTransform rect, int x, int bottom, int width, int height)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = new Vector2(x, bottom);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void PlaceBottomRight(RectTransform rect, int right, int bottom, int width, int height)
        {
            Vector2 anchor = new Vector2(1f, 0f);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = new Vector2(-right, bottom);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void Stretch(RectTransform rect, int left, int top, int right, int bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = TopLeft;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        public static void StretchTop(RectTransform rect, int left, int top, int right, int height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = Vector2.one;
            rect.pivot = TopLeft;
            rect.offsetMin = new Vector2(left, -top - height);
            rect.offsetMax = new Vector2(-right, -top);
        }

        public static void StretchBottom(RectTransform rect, int left, int bottom, int right, int height)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = Vector2.zero;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, bottom + height);
        }

        public static Image AddImage(RectTransform rect, Sprite sprite, Color color, bool raycastTarget = false)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycastTarget;
            image.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            return image;
        }

        public static Image AddTiledImage(RectTransform rect, Sprite sprite, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            image.type = Image.Type.Tiled;
            return image;
        }

        public static Image AddFocusFrame(RectTransform rect, Sprite sprite)
        {
            Image image = AddImage(rect, sprite, Color.white);
            image.type = Image.Type.Tiled;
            image.enabled = false;
            return image;
        }

        public static Image CreateImage(string name, Transform parent, RectInt box, Sprite sprite, Color color, bool raycastTarget = false)
        {
            RectTransform rect = Create(name, parent);
            Place(rect, box);
            return AddImage(rect, sprite, color, raycastTarget);
        }

        public static Image CreateStretchedImage(string name, Transform parent, Sprite sprite, Color color, bool raycastTarget = false)
        {
            RectTransform rect = Create(name, parent);
            Stretch(rect, 0, 0, 0, 0);
            return AddImage(rect, sprite, color, raycastTarget);
        }

        public static Vector2Int NativeSize(Sprite sprite)
        {
            Rect area = sprite.rect;
            return new Vector2Int(Mathf.RoundToInt(area.width), Mathf.RoundToInt(area.height));
        }

        public static Vector2Int LocalTopLeft(RectTransform space, Vector2 screenPosition, Camera eventCamera)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(space, screenPosition, eventCamera, out Vector2 local);
            Rect area = space.rect;
            return new Vector2Int(Mathf.FloorToInt(local.x - area.xMin), Mathf.FloorToInt(area.yMax - local.y));
        }
    }
}
