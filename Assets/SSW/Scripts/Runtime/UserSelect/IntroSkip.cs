using System;
using SSW.PixelUI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace SSW.UserSelect
{
    internal sealed class IntroSkip : IPixelKeyHandler, IDisposable
    {
        private readonly PixelKeyboard keys;
        private readonly PixelRaycastBlocker blocker;

        public IntroSkip(PixelUi ui)
        {
            keys = ui.Keys;
            blocker = PixelRaycastBlocker.Create("IntroSkipArea", ui.Layer(PixelLayer.Overlay));
            blocker.Pressed += HandlePressed;
            keys.Push(this);
        }

        public bool Requested { get; private set; }

        public void HandleKeys(Keyboard keyboard)
        {
            Mouse mouse = Mouse.current;
            bool clicked = mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame);
            if (keyboard.anyKey.wasPressedThisFrame || clicked)
            {
                Requested = true;
            }
        }

        public void Dispose()
        {
            keys.Remove(this);
            if (blocker != null)
            {
                blocker.Pressed -= HandlePressed;
                Object.Destroy(blocker.gameObject);
            }
        }

        private void HandlePressed(PointerEventData eventData)
        {
            Requested = true;
        }
    }
}
