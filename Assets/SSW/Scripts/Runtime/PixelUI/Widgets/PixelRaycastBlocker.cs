using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PixelRaycastBlocker : Graphic, IPointerDownHandler
    {
        public event Action<PointerEventData> Pressed;

        public static PixelRaycastBlocker Create(string name, Transform parent)
        {
            RectTransform rect = PixelNode.Create(name, parent);
            PixelNode.Stretch(rect, 0, 0, 0, 0);
            PixelRaycastBlocker blocker = rect.gameObject.AddComponent<PixelRaycastBlocker>();
            blocker.raycastTarget = true;
            return blocker;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Pressed?.Invoke(eventData);
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
        }
    }
}
