using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.PixelUI
{
    public sealed class PixelCursorRegion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private PixelCursor cursor;
        private PixelCursorShape shape;
        private bool inside;

        public static PixelCursorRegion Attach(GameObject target, PixelCursor cursor, PixelCursorShape shape)
        {
            PixelCursorRegion region = target.AddComponent<PixelCursorRegion>();
            region.cursor = cursor;
            region.shape = shape;
            return region;
        }

        public PixelCursorShape Shape
        {
            get => shape;
            set
            {
                shape = value;
                if (inside)
                {
                    cursor.EnterHover(this, shape);
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            inside = true;
            cursor.EnterHover(this, shape);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            inside = false;
            cursor.ExitHover(this);
        }

        private void OnDisable()
        {
            if (!inside)
            {
                return;
            }

            inside = false;
            if (cursor != null)
            {
                cursor.ExitHover(this);
            }
        }
    }
}
