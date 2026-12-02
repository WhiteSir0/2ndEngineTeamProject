using System;
using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.Shell
{
    internal sealed class DesktopIcons : IDisposable
    {
        private const float LaunchCursorSeconds = 0.45f;
        private const float RefreshBlinkSeconds = 0.08f;
        private static readonly Vector2Int Origin = new Vector2Int(2, 6);
        private static readonly Vector2Int Cell = new Vector2Int(ShellIconView.Width, 54);

        private readonly PixelUi ui;
        private readonly ShellSprites sprites;
        private readonly RectTransform root;
        private readonly List<Entry> entries = new List<Entry>(8);
        private readonly List<Vector2Int> slotBuffer = new List<Vector2Int>(8);
        private IconGrid grid;
        private int selected = -1;
        private bool focused = true;
        private int dragging = -1;
        private ShellIconView ghost;
        private Vector2Int grabOffset;

        public DesktopIcons(PixelUi ui, ShellSprites sprites, RectTransform root, RectInt workArea)
        {
            this.ui = ui;
            this.sprites = sprites;
            this.root = root;
            grid = IconGrid.Fit(Origin, Cell, workArea);
        }

        public void Add(DesktopItem item)
        {
            int index = entries.Count;
            ShellIconView view = new ShellIconView(ui, sprites, root, ui.Theme.Icon(item.IconName, PixelIconSize.Large), item.Label, Color.white);
            Vector2Int wanted = item.HomeSlot ?? grid.SlotOfIndex(index);
            Entry entry = new Entry(item, view, grid.FreeSlotNear(wanted, slot => IsTaken(slot, index)));
            entries.Add(entry);
            view.MoveTo(grid.PositionOf(entry.Slot));
            view.Root.gameObject.SetActive(false);
            view.Relay.Down += eventData => OnDown(index, eventData);
            view.Relay.Clicked += eventData => OnClicked(index, eventData);
            view.Relay.DragStarted += eventData => OnDragStarted(index, eventData);
            view.Relay.Dragged += OnDragged;
            view.Relay.DragEnded += OnDragEnded;
        }

        public IEnumerator Reveal(float interval)
        {
            WaitForSecondsRealtime wait = new WaitForSecondsRealtime(interval);
            foreach (Entry entry in entries)
            {
                Vector2Int home = grid.PositionOf(entry.Slot);
                entry.View.Root.gameObject.SetActive(true);
                ui.Tweens.Move(entry.View.Root, home + new Vector2Int(0, -6), home, new PixelTweenSettings(0.25f, PixelEase.OutBounce).WithSteps(6));
                ui.Sound.Play(UiSound.Hover);
                yield return wait;
            }
        }

        public void Relayout(RectInt workArea)
        {
            grid = IconGrid.Fit(Origin, Cell, workArea);
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                if (!grid.Contains(entry.Slot))
                {
                    int self = i;
                    entry.Slot = grid.FreeSlotNear(grid.SlotNearest(grid.PositionOf(entry.Slot)), slot => IsTaken(slot, self));
                }

                entry.View.MoveTo(grid.PositionOf(entry.Slot));
            }
        }

        public void Arrange()
        {
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                Vector2Int from = entry.View.Position;
                entry.Slot = entry.Item.HomeSlot ?? grid.SlotOfIndex(i);
                ui.Tweens.Move(entry.View.Root, from, grid.PositionOf(entry.Slot), new PixelTweenSettings(0.2f, PixelEase.OutCubic).WithSteps(5));
            }

            ui.Sound.Play(UiSound.Drop);
        }

        public void Refresh()
        {
            root.gameObject.SetActive(false);
            ui.Tweens.Delay(RefreshBlinkSeconds, () => root.gameObject.SetActive(true), root);
        }

        public void ClearSelection()
        {
            Select(-1);
        }

        public void SetFocused(bool value)
        {
            focused = value;
            RefreshSelection();
        }

        public void MoveSelection(Vector2Int direction)
        {
            if (entries.Count == 0)
            {
                return;
            }

            if (selected < 0)
            {
                Select(0);
                return;
            }

            slotBuffer.Clear();
            foreach (Entry entry in entries)
            {
                slotBuffer.Add(entry.Slot);
            }

            Select(IconGrid.Neighbor(slotBuffer, selected, direction));
        }

        public void LaunchSelected()
        {
            if (selected >= 0)
            {
                Launch(selected);
            }
        }

        public void Dispose()
        {
            DestroyGhost();
        }

        private void OnDown(int index, PointerEventData eventData)
        {
            Select(index);
        }

        private void OnClicked(int index, PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                OpenContextMenu(index, ui.Screen.ScreenToVirtual(eventData.position));
                return;
            }

            if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount >= 2)
            {
                Launch(index);
            }
        }

        private void Launch(int index)
        {
            PixelCursorRequest working = ui.Cursor.Push(PixelCursorShape.Working);
            ui.Tweens.Delay(LaunchCursorSeconds, working.Release);
            entries[index].Item.Open(PictureRect(index));
        }

        private void OpenContextMenu(int index, Vector2Int point)
        {
            DesktopItem item = entries[index].Item;
            PopupMenuItem[] items =
            {
                PopupMenuItem.Command(ShellTexts.MenuOpen, () => Launch(index)),
                PopupMenuItem.Separator(),
                PopupMenuItem.Command(ShellTexts.MenuCut, null, null, false),
                PopupMenuItem.Command(ShellTexts.MenuCopy, null, null, false),
                PopupMenuItem.Separator(),
                PopupMenuItem.Command(ShellTexts.MenuDelete, () => RefuseDelete(item)),
                PopupMenuItem.Command(ShellTexts.MenuRename, null, null, false)
            };
            ui.Menus.OpenAt(items, point);
        }

        private void RefuseDelete(DesktopItem item)
        {
            ui.MessageBoxes.Show(ShellTexts.DeleteTitle, string.Format(ShellTexts.DeleteFormat, item.Label, item.DeleteRefusal), MessageBoxIcon.Error, MessageBoxButtons.Ok);
        }

        private void OnDragStarted(int index, PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            DestroyGhost();
            dragging = index;
            Entry entry = entries[index];
            ghost = new ShellIconView(ui, sprites, root, ui.Theme.Icon(entry.Item.IconName, PixelIconSize.Large), entry.Item.Label, Color.white);
            ghost.MakeGhost();
            ghost.SetSelected(true, false);
            ghost.MoveTo(entry.View.Position);
            grabOffset = ui.Screen.ScreenToVirtual(eventData.position) - entry.View.Position;
            ui.Sound.Play(UiSound.Drag);
        }

        private void OnDragged(PointerEventData eventData)
        {
            if (ghost == null)
            {
                return;
            }

            ghost.MoveTo(ui.Screen.ScreenToVirtual(eventData.position) - grabOffset);
        }

        private void OnDragEnded(PointerEventData eventData)
        {
            if (ghost == null)
            {
                return;
            }

            int index = dragging;
            Entry entry = entries[index];
            Vector2Int dropped = ghost.Position;
            DestroyGhost();
            Vector2Int wanted = grid.SlotNearest(dropped);
            int target = EntryAt(wanted, index);
            if (target >= 0 && entries[target].Item.AcceptsDeletes)
            {
                ui.Sound.Play(UiSound.Drop);
                RefuseDelete(entry.Item);
                return;
            }

            entry.Slot = grid.FreeSlotNear(wanted, slot => IsTaken(slot, index));
            ui.Tweens.Move(entry.View.Root, dropped, grid.PositionOf(entry.Slot), new PixelTweenSettings(0.1f, PixelEase.OutCubic).WithSteps(3));
            ui.Sound.Play(UiSound.Drop);
        }

        private void DestroyGhost()
        {
            if (ghost == null)
            {
                return;
            }

            ghost.Destroy();
            ghost = null;
            dragging = -1;
        }

        private void Select(int index)
        {
            selected = index;
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            for (int i = 0; i < entries.Count; i++)
            {
                entries[i].View.SetSelected(i == selected, focused);
            }
        }

        private bool IsTaken(Vector2Int slot, int except)
        {
            return EntryAt(slot, except) >= 0;
        }

        private int EntryAt(Vector2Int slot, int except)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (i != except && entries[i].Slot == slot)
                {
                    return i;
                }
            }

            return -1;
        }

        private RectInt PictureRect(int index)
        {
            RectInt picture = ShellIconView.PictureRect;
            Vector2Int position = entries[index].View.Position;
            return new RectInt(position.x + picture.x, position.y + picture.y, picture.width, picture.height);
        }

        private sealed class Entry
        {
            public Entry(DesktopItem item, ShellIconView view, Vector2Int slot)
            {
                Item = item;
                View = view;
                Slot = slot;
            }

            public DesktopItem Item { get; }
            public ShellIconView View { get; }
            public Vector2Int Slot { get; set; }
        }
    }
}
