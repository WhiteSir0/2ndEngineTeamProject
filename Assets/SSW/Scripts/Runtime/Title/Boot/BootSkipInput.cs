using System;
using System.Collections;
using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace SSW.Title.Boot
{
    internal sealed class BootSkipInput : IPixelKeyHandler, IDisposable
    {
        private readonly PixelKeyboard keys;
        private readonly PixelRaycastBlocker blocker;
        private readonly Stack<IEnumerator> frames = new Stack<IEnumerator>(8);
        private bool armed;
        private bool requested;

        public BootSkipInput(PixelKeyboard keys, Transform blockerParent)
        {
            this.keys = keys;
            blocker = PixelRaycastBlocker.Create("SkipArea", blockerParent);
            blocker.Pressed += HandlePressed;
            keys.Push(this);
        }

        public Action SetupKeyPressed { get; set; }

        public IEnumerator Skippable(IEnumerator body)
        {
            armed = true;
            requested = false;
            frames.Clear();
            frames.Push(body);
            while (!requested && Step())
            {
                yield return null;
            }

            frames.Clear();
            armed = false;
            requested = false;
        }

        public void HandleKeys(Keyboard keyboard)
        {
            if (!armed)
            {
                return;
            }

            if (SetupKeyPressed != null && keyboard.deleteKey.wasPressedThisFrame)
            {
                SetupKeyPressed();
                return;
            }

            if (keyboard.anyKey.wasPressedThisFrame)
            {
                requested = true;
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

        private bool Step()
        {
            while (frames.Count > 0)
            {
                IEnumerator top = frames.Peek();
                if (!top.MoveNext())
                {
                    frames.Pop();
                    continue;
                }

                if (top.Current is IEnumerator nested)
                {
                    frames.Push(nested);
                    continue;
                }

                return true;
            }

            return false;
        }

        private void HandlePressed(PointerEventData eventData)
        {
            if (armed)
            {
                requested = true;
            }
        }
    }
}
