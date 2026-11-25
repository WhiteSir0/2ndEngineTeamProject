using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.Title.Settings
{
    internal sealed class SliderReleaseRelay : MonoBehaviour, IPointerUpHandler
    {
        private Action released;

        public static void Attach(PixelSlider slider, Action onReleased)
        {
            SliderReleaseRelay relay = slider.gameObject.AddComponent<SliderReleaseRelay>();
            relay.released = onReleased;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                released();
            }
        }
    }
}
