using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.PixelUI
{
    public sealed class PixelTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        private PixelTooltips tooltips;

        public string Text { get; set; }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!string.IsNullOrEmpty(Text))
            {
                tooltips.Schedule(this, Text);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            tooltips.Cancel(this);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            tooltips.Cancel(this);
        }

        internal void Init(PixelTooltips owner, string text)
        {
            tooltips = owner;
            Text = text;
        }

        private void OnDisable()
        {
            tooltips.Cancel(this);
        }
    }
}
