using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.PixelUI
{
    public sealed class PixelPointerRelay : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler,
        IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action<PointerEventData> Down;
        public event Action<PointerEventData> Up;
        public event Action<PointerEventData> Clicked;
        public event Action<PointerEventData> DragStarted;
        public event Action<PointerEventData> Dragged;
        public event Action<PointerEventData> DragEnded;

        public bool UseDragThreshold { get; set; } = true;

        public static PixelPointerRelay Attach(GameObject target)
        {
            return target.AddComponent<PixelPointerRelay>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Down?.Invoke(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Up?.Invoke(eventData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Clicked?.Invoke(eventData);
        }

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            eventData.useDragThreshold = UseDragThreshold;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            DragStarted?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            Dragged?.Invoke(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            DragEnded?.Invoke(eventData);
        }
    }
}
