using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelFocusScope
    {
        private readonly EventSystem eventSystem;
        private readonly List<IPixelFocusable> focusables = new List<IPixelFocusable>(8);
        private readonly List<KeyValuePair<char, IPixelFocusable>> mnemonics = new List<KeyValuePair<char, IPixelFocusable>>(8);
        private IPixelFocusable remembered;

        public PixelFocusScope(EventSystem eventSystem)
        {
            this.eventSystem = eventSystem;
        }

        public IPixelFocusable DefaultTarget { get; set; }
        public IPixelFocusable InitialFocus { get; set; }
        public Action Cancelled { get; set; }
        public IReadOnlyList<IPixelFocusable> Focusables => focusables;

        public IPixelFocusable Current
        {
            get
            {
                UnityEngine.GameObject selected = eventSystem.currentSelectedGameObject;
                if (selected == null)
                {
                    return null;
                }

                foreach (IPixelFocusable focusable in focusables)
                {
                    Selectable selectable = focusable.Selectable;
                    if (selectable != null && selectable.gameObject == selected)
                    {
                        return focusable;
                    }
                }

                return null;
            }
        }

        public void Add(IPixelFocusable focusable)
        {
            focusables.Add(focusable);
        }

        public void Remove(IPixelFocusable focusable)
        {
            focusables.Remove(focusable);
            mnemonics.RemoveAll(pair => pair.Value == focusable);
        }

        public void AddMnemonic(char key, IPixelFocusable target)
        {
            mnemonics.Add(new KeyValuePair<char, IPixelFocusable>(char.ToUpperInvariant(key), target));
        }

        public void Focus(IPixelFocusable focusable)
        {
            eventSystem.SetSelectedGameObject(focusable.Selectable.gameObject);
        }

        public void ClearFocus()
        {
            if (Current != null)
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }

        public void Remember()
        {
            remembered = Current;
        }

        public void Restore()
        {
            IPixelFocusable target = FirstUsable(remembered, InitialFocus, DefaultTarget, FirstTabStop());
            if (target != null)
            {
                Focus(target);
                return;
            }

            eventSystem.SetSelectedGameObject(null);
        }

        public void HandleKeys(Keyboard keyboard, bool spacePresses)
        {
            IPixelFocusable current = Current;
            if (keyboard.tabKey.wasPressedThisFrame)
            {
                Cycle(current, keyboard.shiftKey.isPressed ? -1 : 1);
                return;
            }

            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                Submit(current);
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                Cancelled?.Invoke();
                return;
            }

            if (spacePresses && keyboard.spaceKey.wasPressedThisFrame)
            {
                if (current != null)
                {
                    current.HandleCommand(PixelKeyCommand.Press);
                }

                return;
            }

            if (TryReadArrow(keyboard, out PixelKeyCommand arrow))
            {
                if (current == null || !current.HandleCommand(arrow))
                {
                    Cycle(current, arrow == PixelKeyCommand.Up || arrow == PixelKeyCommand.Left ? -1 : 1);
                }

                return;
            }

            bool plainLettersAllowed = current == null || !current.CapturesTyping;
            if (mnemonics.Count == 0 || !(plainLettersAllowed || keyboard.altKey.isPressed))
            {
                return;
            }

            char typed = MnemonicKeys.PressedThisFrame(keyboard);
            if (typed != '\0')
            {
                TriggerMnemonic(typed);
            }
        }

        private void Submit(IPixelFocusable current)
        {
            if (current != null && current.HandleCommand(PixelKeyCommand.Submit))
            {
                return;
            }

            if (IsUsable(DefaultTarget))
            {
                DefaultTarget.HandleCommand(PixelKeyCommand.Submit);
            }
        }

        private void TriggerMnemonic(char typed)
        {
            foreach (KeyValuePair<char, IPixelFocusable> pair in mnemonics)
            {
                if (pair.Key == typed && IsUsable(pair.Value))
                {
                    Focus(pair.Value);
                    pair.Value.OnMnemonic();
                    return;
                }
            }
        }

        private void Cycle(IPixelFocusable current, int direction)
        {
            int count = focusables.Count;
            if (count == 0)
            {
                return;
            }

            int start = current != null ? focusables.IndexOf(current) : (direction > 0 ? -1 : count);
            for (int step = 1; step <= count; step++)
            {
                int index = ((start + step * direction) % count + count) % count;
                IPixelFocusable candidate = focusables[index];
                if (candidate.IsTabStop && IsUsable(candidate))
                {
                    Focus(candidate);
                    return;
                }
            }
        }

        private IPixelFocusable FirstTabStop()
        {
            foreach (IPixelFocusable focusable in focusables)
            {
                if (focusable.IsTabStop && IsUsable(focusable))
                {
                    return focusable;
                }
            }

            return null;
        }

        private static IPixelFocusable FirstUsable(params IPixelFocusable[] candidates)
        {
            foreach (IPixelFocusable candidate in candidates)
            {
                if (IsUsable(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        private static bool IsUsable(IPixelFocusable focusable)
        {
            if (focusable == null)
            {
                return false;
            }

            Selectable selectable = focusable.Selectable;
            return selectable != null && selectable.isActiveAndEnabled && selectable.IsInteractable();
        }

        private static bool TryReadArrow(Keyboard keyboard, out PixelKeyCommand command)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                command = PixelKeyCommand.Up;
                return true;
            }

            if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                command = PixelKeyCommand.Down;
                return true;
            }

            if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                command = PixelKeyCommand.Left;
                return true;
            }

            if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                command = PixelKeyCommand.Right;
                return true;
            }

            command = PixelKeyCommand.Submit;
            return false;
        }
    }
}
