using System;
using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SSW.Shell
{
    internal sealed class FolderEntry
    {
        public FolderEntry(string iconName, string label, Action<RectInt> open)
        {
            IconName = iconName;
            Label = label;
            Open = open;
        }

        public string IconName { get; }
        public string Label { get; }
        public Action<RectInt> Open { get; }
    }

    internal sealed class FolderWindow
    {
        private const int StatusHeight = 18;
        private const int ContentInset = 2;
        private const int ItemMargin = 4;
        private const int RowHeight = 54;
        private static readonly Vector2Int ClientSize = new Vector2Int(300, 170);

        private readonly PixelUi ui;
        private readonly ShellSprites sprites;
        private readonly IReadOnlyList<FolderEntry> entries;
        private readonly List<ShellIconView> views = new List<ShellIconView>(4);
        private readonly OsWindow window;
        private int selected = -1;

        private FolderWindow(PixelUi ui, ShellSprites sprites, WindowCascade cascade, string title, string iconName, IReadOnlyList<FolderEntry> entries, IReadOnlyList<PopupMenuItem> fileExtras, RectInt zoomFrom)
        {
            this.ui = ui;
            this.sprites = sprites;
            this.entries = entries;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = title,
                Icon = ui.Theme.Icon(iconName, PixelIconSize.Small),
                ClientSize = ClientSize,
                Position = cascade.Next(ClientSize),
                Buttons = TitleBarButtons.Minimize | TitleBarButtons.Close
            };
            window = ui.Windows.Create(spec);
            Build(fileExtras);
            window.Activated += _ => RefreshSelection();
            window.Deactivated += _ => RefreshSelection();
            ui.Windows.Show(window, zoomFrom);
        }

        public static OsWindow Open(PixelUi ui, ShellSprites sprites, WindowCascade cascade, string title, string iconName, IReadOnlyList<FolderEntry> entries, IReadOnlyList<PopupMenuItem> fileExtras, RectInt zoomFrom)
        {
            return new FolderWindow(ui, sprites, cascade, title, iconName, entries, fileExtras, zoomFrom).window;
        }

        private void Build(IReadOnlyList<PopupMenuItem> fileExtras)
        {
            WindowMenuBar.Build(ui, window,
                new MenuBarEntry(ShellTexts.MenuFile, () => FileMenu(fileExtras)),
                new MenuBarEntry(ShellTexts.MenuEdit, () => new[]
                {
                    PopupMenuItem.Command(ShellTexts.MenuCut, null, null, false),
                    PopupMenuItem.Command(ShellTexts.MenuCopy, null, null, false),
                    PopupMenuItem.Command(ShellTexts.MenuPaste, null, null, false),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(ShellTexts.MenuSelectAll, null, null, false)
                }),
                new MenuBarEntry(ShellTexts.MenuView, () => new[]
                {
                    CheckedItem(ShellTexts.MenuLargeIcons),
                    PopupMenuItem.Command(ShellTexts.MenuSmallIcons, null, null, false)
                }),
                new MenuBarEntry(ShellTexts.MenuHelp, () => new[]
                {
                    PopupMenuItem.Command(ShellTexts.MenuAboutUios, () => ui.MessageBoxes.Show(ShellTexts.UiosAboutTitle, ShellTexts.UiosAbout, MessageBoxIcon.Info, MessageBoxButtons.Ok))
                }));

            PixelBuilder builder = ui.Build(window);
            int contentTop = WindowMenuBar.Height + 1;
            int contentHeight = ClientSize.y - contentTop - StatusHeight - 2;
            builder.Panel(new RectInt(0, contentTop, ClientSize.x, contentHeight), PixelPanel.Sunken);
            RectTransform content = builder.Node(new RectInt(ContentInset, contentTop + ContentInset, ClientSize.x - ContentInset * 2, contentHeight - ContentInset * 2), "Content");
            content.gameObject.AddComponent<PixelHitArea>().raycastTarget = true;
            PixelPointerRelay.Attach(content.gameObject).Down += _ => Select(-1);

            int columns = Math.Max(1, (ClientSize.x - ContentInset * 2 - ItemMargin) / ShellIconView.Width);
            for (int i = 0; i < entries.Count; i++)
            {
                int index = i;
                FolderEntry entry = entries[i];
                ShellIconView view = new ShellIconView(ui, sprites, content, ui.Theme.Icon(entry.IconName, PixelIconSize.Large), entry.Label, ui.Theme.Palette.Text);
                view.MoveTo(new Vector2Int(ItemMargin + (i % columns) * ShellIconView.Width, ItemMargin + (i / columns) * RowHeight));
                view.Relay.Down += _ => Select(index);
                view.Relay.Clicked += eventData => OnItemClicked(index, eventData);
                views.Add(view);
            }

            builder.Panel(new RectInt(0, ClientSize.y - StatusHeight, ClientSize.x, StatusHeight), PixelPanel.ThinSunken);
            builder.Label(new RectInt(4, ClientSize.y - StatusHeight, ClientSize.x - 8, StatusHeight), string.Format(ShellTexts.ObjectCountFormat, entries.Count), PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
        }

        private IReadOnlyList<PopupMenuItem> FileMenu(IReadOnlyList<PopupMenuItem> extras)
        {
            List<PopupMenuItem> items = new List<PopupMenuItem>(8)
            {
                PopupMenuItem.Command(ShellTexts.MenuOpen, () => OpenEntry(selected), null, selected >= 0),
                PopupMenuItem.Separator()
            };
            if (extras != null && extras.Count > 0)
            {
                items.AddRange(extras);
                items.Add(PopupMenuItem.Separator());
            }

            items.Add(PopupMenuItem.Command(ShellTexts.MenuClose, window.Close));
            return items;
        }

        private void OnItemClicked(int index, PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount >= 2)
            {
                OpenEntry(index);
            }
        }

        private void OpenEntry(int index)
        {
            if (index < 0)
            {
                return;
            }

            Vector2Int origin = window.Bounds.position + new Vector2Int(OsWindowMetrics.ClientInset + ContentInset, OsWindowMetrics.ClientTop + WindowMenuBar.Height + 1 + ContentInset);
            RectInt picture = ShellIconView.PictureRect;
            Vector2Int position = views[index].Position;
            entries[index].Open(new RectInt(origin.x + position.x + picture.x, origin.y + position.y + picture.y, picture.width, picture.height));
        }

        private void Select(int index)
        {
            selected = index;
            RefreshSelection();
        }

        private static PopupMenuItem CheckedItem(string text)
        {
            PopupMenuItem item = PopupMenuItem.Command(text, null);
            item.Checked = true;
            return item;
        }

        private void RefreshSelection()
        {
            for (int i = 0; i < views.Count; i++)
            {
                views[i].SetSelected(i == selected, window.IsActive);
            }
        }
    }
}
