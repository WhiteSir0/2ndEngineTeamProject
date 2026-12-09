using System;
using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.Shell
{
    internal readonly struct MenuBarEntry
    {
        public MenuBarEntry(string title, Func<IReadOnlyList<PopupMenuItem>> items)
        {
            Title = title;
            Items = items;
        }

        public string Title { get; }
        public Func<IReadOnlyList<PopupMenuItem>> Items { get; }
    }

    internal static class WindowMenuBar
    {
        public const int Height = 18;
        private const int Padding = 6;

        public static void Build(PixelUi ui, OsWindow window, params MenuBarEntry[] entries)
        {
            PixelLabelStyle style = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Regular, ui.Theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            int x = 0;
            foreach (MenuBarEntry entry in entries)
            {
                string plain = Mnemonic.Parse(entry.Title).Plain;
                int width = PixelText.MeasureWidth(style.Font, style.PixelSize, plain) + Padding * 2;
                RectInt box = new RectInt(x, 0, width, Height);
                RectTransform item = PixelNode.Create(plain, window.Client);
                PixelNode.Place(item, box);
                item.gameObject.AddComponent<PixelHitArea>().raycastTarget = true;
                Image highlight = PixelNode.CreateStretchedImage("Highlight", item, null, ui.Theme.Palette.SelectionBackground);
                highlight.enabled = false;
                PixelLabel label = PixelLabel.Create(item, new RectInt(0, 0, width, Height), style, entry.Title);
                MenuBarEntry captured = entry;
                PixelPointerRelay.Attach(item.gameObject).Down += eventData => Open(ui, window, captured, box, highlight, label, eventData);
                x += width;
            }
        }

        private static void Open(PixelUi ui, OsWindow window, MenuBarEntry entry, RectInt box, Image highlight, PixelLabel label, PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || ui.Menus.IsOpen)
            {
                return;
            }

            Vector2Int origin = window.Bounds.position + new Vector2Int(OsWindowMetrics.ClientInset, OsWindowMetrics.ClientTop);
            RectInt anchor = new RectInt(origin.x + box.x, origin.y + box.y, box.width, box.height);
            highlight.enabled = true;
            label.SetColor(ui.Theme.Palette.SelectionText);
            ui.Menus.OpenBelow(entry.Items(), anchor, null, () =>
            {
                if (highlight == null)
                {
                    return;
                }

                highlight.enabled = false;
                label.SetColor(ui.Theme.Palette.Text);
            });
        }
    }
}
