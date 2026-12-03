using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SSW.PixelUI
{
    public interface IPixelKeyHandler
    {
        void HandleKeys(Keyboard keyboard);
    }

    public sealed class PixelKeyboard : MonoBehaviour
    {
        private readonly List<IPixelKeyHandler> handlers = new List<IPixelKeyHandler>(4);

        public void Push(IPixelKeyHandler handler)
        {
            handlers.Remove(handler);
            handlers.Add(handler);
        }

        public void PushBase(IPixelKeyHandler handler)
        {
            handlers.Remove(handler);
            handlers.Insert(0, handler);
        }

        public void Remove(IPixelKeyHandler handler)
        {
            handlers.Remove(handler);
        }

        public bool IsTop(IPixelKeyHandler handler)
        {
            return handlers.Count > 0 && handlers[handlers.Count - 1] == handler;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || handlers.Count == 0)
            {
                return;
            }

            handlers[handlers.Count - 1].HandleKeys(keyboard);
        }
    }
}
