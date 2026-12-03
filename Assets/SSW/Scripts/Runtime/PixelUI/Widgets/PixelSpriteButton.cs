using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelSpriteButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler,
        IPointerExitHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler
    {
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.05f;

        private Image image;
        private Sprite normal;
        private Sprite pressed;
        private bool repeatWhileHeld;
        private bool held;
        private bool inside;
        private bool interactable = true;
        private float repeatTimer;

        public event Action Clicked;

        public Image Image => image;

        public bool Interactable
        {
            get => interactable;
            set
            {
                interactable = value;
                held = false;
                Refresh();
            }
        }

        public static PixelSpriteButton Create(string name, Transform parent, Sprite normal, Sprite pressed, bool repeatWhileHeld = false)
        {
            RectTransform rect = PixelNode.Create(name, parent);
            Image image = PixelNode.AddImage(rect, normal, Color.white, true);
            PixelSpriteButton button = rect.gameObject.AddComponent<PixelSpriteButton>();
            button.image = image;
            button.normal = normal;
            button.pressed = pressed;
            button.repeatWhileHeld = repeatWhileHeld;
            return button;
        }

        public void SetSprites(Sprite normalSprite, Sprite pressedSprite)
        {
            normal = normalSprite;
            pressed = pressedSprite;
            Refresh();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!interactable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            held = true;
            inside = true;
            Refresh();
            if (repeatWhileHeld)
            {
                repeatTimer = RepeatDelay;
                Clicked?.Invoke();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            held = false;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            inside = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            inside = false;
            Refresh();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (interactable && !repeatWhileHeld && eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke();
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
        }

        public void OnDrag(PointerEventData eventData)
        {
        }

        private void Update()
        {
            if (!held || !inside || !repeatWhileHeld)
            {
                return;
            }

            repeatTimer -= Time.unscaledDeltaTime;
            if (repeatTimer > 0f)
            {
                return;
            }

            repeatTimer += RepeatInterval;
            Clicked?.Invoke();
        }

        private void OnDisable()
        {
            held = false;
            inside = false;
            Refresh();
        }

        private void Refresh()
        {
            image.sprite = held && inside && interactable ? pressed : normal;
        }
    }
}
