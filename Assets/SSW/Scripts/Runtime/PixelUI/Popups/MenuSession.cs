using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace SSW.PixelUI
{
    internal sealed class MenuSession : IPixelKeyHandler
    {
        private readonly PixelMenus owner;
        private readonly PixelScreen screen;
        private readonly PixelKit kit;
        private readonly PixelKeyboard keys;
        private readonly PopupMenuOptions options;
        private readonly RectTransform layer;
        private readonly Action closed;
        private readonly List<PixelPopupMenu> levels = new List<PixelPopupMenu>(3);
        private PixelRaycastBlocker blocker;
        private bool finished;

        public MenuSession(PixelMenus owner, PixelScreen screen, PixelKit kit, PixelKeyboard keys, PopupMenuOptions options, Action closed)
        {
            this.owner = owner;
            this.screen = screen;
            this.kit = kit;
            this.keys = keys;
            this.options = options;
            this.closed = closed;
            layer = screen.GetLayer(options.Layer);
        }

        public PixelPopupMenu OpenRoot(IReadOnlyList<PopupMenuItem> items, Func<Vector2Int, PopupPlacement> place)
        {
            blocker = PixelRaycastBlocker.Create("MenuBlocker", layer);
            blocker.Pressed += HandleBlockerPressed;
            PixelPopupMenu root = PixelPopupMenu.Create(this, kit, layer, items, options, 0, -1);
            root.Show(place(root.Size));
            levels.Add(root);
            keys.Push(this);
            kit.Sound.Play(UiSound.MenuOpen);
            return root;
        }

        public void Dismiss()
        {
            if (finished)
            {
                return;
            }

            kit.Sound.Play(UiSound.MenuClose);
            Finish();
        }

        public void Finish()
        {
            if (finished)
            {
                return;
            }

            finished = true;
            keys.Remove(this);
            foreach (PixelPopupMenu level in levels)
            {
                if (level != null)
                {
                    level.Close();
                }
            }

            levels.Clear();
            if (blocker != null)
            {
                Object.Destroy(blocker.gameObject);
            }

            owner.Release(this);
            closed?.Invoke();
        }

        public void HandleKeys(Keyboard keyboard)
        {
            PixelPopupMenu level = levels[levels.Count - 1];
            int highlighted = level.Highlighted;
            if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                level.MoveHighlight(1);
            }
            else if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                level.MoveHighlight(-1);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                if (highlighted >= 0 && level.Items[highlighted].HasChildren && level.Items[highlighted].Enabled)
                {
                    OpenChild(level, highlighted, true);
                }
            }
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                if (level.Depth > 0)
                {
                    CloseAbove(level.Depth - 1);
                }
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            {
                if (highlighted >= 0)
                {
                    Invoke(level, highlighted, true);
                }
            }
            else if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (level.Depth > 0)
                {
                    CloseAbove(level.Depth - 1);
                }
                else
                {
                    Dismiss();
                }
            }
            else
            {
                char typed = MnemonicKeys.PressedThisFrame(keyboard);
                if (typed == '\0')
                {
                    return;
                }

                MenuMnemonicResult result = level.HighlightMnemonic(typed);
                if (result.Found && result.Activate)
                {
                    Invoke(level, result.Index, true);
                }
            }
        }

        internal PixelPopupMenu ChildOf(PixelPopupMenu level)
        {
            int childDepth = level.Depth + 1;
            return childDepth < levels.Count ? levels[childDepth] : null;
        }

        internal void SyncSubmenu(PixelPopupMenu level, int index)
        {
            if (finished || level.Highlighted != index)
            {
                return;
            }

            CloseAbove(level.Depth);
            PopupMenuItem item = level.Items[index];
            if (item.HasChildren && item.Enabled)
            {
                OpenChild(level, index, false);
            }
        }

        internal void Invoke(PixelPopupMenu level, int index, bool fromKeyboard)
        {
            PopupMenuItem item = level.Items[index];
            if (finished || item.IsSeparator)
            {
                return;
            }

            if (!item.Enabled)
            {
                kit.Sound.Play(UiSound.Deny);
                return;
            }

            if (item.HasChildren)
            {
                PixelPopupMenu child = ChildOf(level);
                if (child != null && child.ParentIndex == index)
                {
                    return;
                }

                CloseAbove(level.Depth);
                OpenChild(level, index, fromKeyboard);
                return;
            }

            kit.Sound.Play(UiSound.Select);
            Finish();
            item.Invoked?.Invoke();
        }

        private void OpenChild(PixelPopupMenu level, int index, bool highlightFirst)
        {
            CloseAbove(level.Depth);
            PopupMenuItem item = level.Items[index];
            PixelPopupMenu child = PixelPopupMenu.Create(this, kit, layer, item.Children, options.ForSubmenu(), level.Depth + 1, index);
            child.Show(PixelRectMath.PlaceBeside(level.ItemRect(index), child.Size, screen.Bounds));
            levels.Add(child);
            level.SetHighlight(index);
            if (highlightFirst)
            {
                child.MoveHighlight(1);
            }
        }

        private void CloseAbove(int depth)
        {
            for (int i = levels.Count - 1; i > depth; i--)
            {
                levels[i].Close();
                levels.RemoveAt(i);
            }
        }

        private void HandleBlockerPressed(PointerEventData eventData)
        {
            Dismiss();
        }
    }
}
