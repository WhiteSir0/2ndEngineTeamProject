using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.PixelUI
{
    public sealed class PixelTabHeader : MonoBehaviour, IPointerDownHandler
    {
        private PixelTabControl control;
        private int index;

        internal static void Attach(GameObject target, PixelTabControl control, int index)
        {
            PixelTabHeader header = target.AddComponent<PixelTabHeader>();
            header.control = control;
            header.index = index;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                control.Pick(index);
            }
        }
    }
}
