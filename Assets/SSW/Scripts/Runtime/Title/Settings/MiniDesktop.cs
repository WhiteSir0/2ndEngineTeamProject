using System;
using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Title.Settings
{
    internal sealed class MiniDesktop
    {
        private const int TaskbarHeight = 5;
        private const int IconLeft = 2;
        private const int IconTop = 2;
        private const int IconPitch = 8;
        private const int IconWidth = 5;
        private const int IconHeight = 4;
        private const int IconColumnWidth = 9;
        private const int WindowWidthPercent = 46;
        private const int WindowHeightPercent = 48;
        private const int WindowBevel = 2;
        private const int TitleHeight = 3;
        private const int ClientTop = 6;
        private const int TextLineTop = 8;
        private const int TextLinePitch = 3;
        private const int TextLineIndent = 4;

        private static readonly int[] TextLinePercents = { 80, 100, 55 };

        private readonly RectTransform root;
        private readonly PixelBuilder builder;
        private readonly List<Part> parts = new List<Part>(32);

        public MiniDesktop(PixelBuilder screen, PixelPalette palette)
        {
            root = screen.Node(new RectInt(0, 0, 0, 0), "MiniDesktop");
            builder = screen.In(root);
            Add(palette.Desktop, size => new RectInt(0, 0, size.x, size.y));
            AddIcons(palette);
            AddWindow(palette);
            AddTaskbar(palette);
        }

        public void Arrange(RectInt area)
        {
            PixelNode.Place(root, area);
            Vector2Int size = area.size;
            foreach (Part part in parts)
            {
                PixelNode.Place(part.Rect, part.Layout(size));
            }
        }

        private void AddIcons(PixelPalette palette)
        {
            Color[] colors = { palette.Light, palette.Orange, palette.Face, palette.HotPink };
            for (int i = 0; i < colors.Length; i++)
            {
                int slot = i;
                Add(colors[i], size => IconPart(size, slot, 0, IconHeight));
                Add(palette.Highlight, size => IconPart(size, slot, IconHeight + 1, 1));
            }

            Add(palette.Navy, size => Inset(IconPart(size, 0, 0, IconHeight), 1));
        }

        private void AddWindow(PixelPalette palette)
        {
            Add(palette.Face, WindowRect);
            Add(palette.Highlight, size => TopEdge(WindowRect(size), 1));
            Add(palette.Highlight, size => LeftEdge(WindowRect(size), 1));
            Add(palette.Black, size => RightEdge(WindowRect(size)));
            Add(palette.Black, size => BottomEdge(WindowRect(size)));
            Add(palette.Navy, size => TitleHalf(WindowRect(size), false));
            Add(palette.TitleBlue, size => TitleHalf(WindowRect(size), true));
            Add(palette.Face, size => CloseBox(WindowRect(size)));
            Add(palette.Highlight, size => ClientRect(WindowRect(size)));
            for (int i = 0; i < TextLinePercents.Length; i++)
            {
                int line = i;
                Add(palette.Shadow, size => TextLine(WindowRect(size), line));
            }
        }

        private void AddTaskbar(PixelPalette palette)
        {
            Add(palette.Face, size => new RectInt(0, TaskbarTop(size), size.x, TaskbarHeight));
            Add(palette.Highlight, size => new RectInt(0, TaskbarTop(size), size.x, 1));
            Add(palette.Highlight, size => new RectInt(1, TaskbarTop(size) + 1, 9, 3));
            Add(palette.Shadow, size => new RectInt(2, TaskbarTop(size) + 3, 8, 1));
            Add(palette.Face, size => new RectInt(2, TaskbarTop(size) + 2, 7, 1));
            Add(palette.HotPink, size => new RectInt(2, TaskbarTop(size) + 2, 2, 1));
            Add(palette.Shadow, size => new RectInt(size.x - 13, TaskbarTop(size) + 1, 12, 3));
            Add(palette.Face, size => new RectInt(size.x - 12, TaskbarTop(size) + 2, 11, 2));
            Add(palette.Black, size => new RectInt(size.x - 6, TaskbarTop(size) + 2, 4, 1));
        }

        private void Add(Color color, Func<Vector2Int, RectInt> layout)
        {
            Image image = builder.Fill(new RectInt(0, 0, 0, 0), color);
            parts.Add(new Part(image.rectTransform, layout));
        }

        private static int TaskbarTop(Vector2Int size)
        {
            return size.y - TaskbarHeight;
        }

        private static RectInt IconPart(Vector2Int size, int slot, int offsetY, int height)
        {
            int top = IconTop + slot * IconPitch;
            if (top + IconPitch > TaskbarTop(size))
            {
                return new RectInt(IconLeft, top, 0, 0);
            }

            return new RectInt(IconLeft, top + offsetY, IconWidth, height);
        }

        private static RectInt WindowRect(Vector2Int size)
        {
            int bottom = TaskbarTop(size);
            int width = size.x * WindowWidthPercent / 100;
            int height = bottom * WindowHeightPercent / 100;
            int x = IconColumnWidth + (size.x - IconColumnWidth - width) / 2;
            return new RectInt(x, (bottom - height) / 2, width, height);
        }

        private static RectInt TopEdge(RectInt window, int trim)
        {
            return new RectInt(window.x, window.y, window.width - trim, 1);
        }

        private static RectInt LeftEdge(RectInt window, int trim)
        {
            return new RectInt(window.x, window.y, 1, window.height - trim);
        }

        private static RectInt RightEdge(RectInt window)
        {
            return new RectInt(window.xMax - 1, window.y, 1, window.height);
        }

        private static RectInt BottomEdge(RectInt window)
        {
            return new RectInt(window.x, window.yMax - 1, window.width, 1);
        }

        private static RectInt TitleHalf(RectInt window, bool right)
        {
            int width = window.width - WindowBevel * 2;
            int left = width / 2;
            int x = window.x + WindowBevel;
            return right
                ? new RectInt(x + left, window.y + WindowBevel, width - left, TitleHeight)
                : new RectInt(x, window.y + WindowBevel, left, TitleHeight);
        }

        private static RectInt CloseBox(RectInt window)
        {
            return new RectInt(window.xMax - WindowBevel - 3, window.y + WindowBevel, 2, 2);
        }

        private static RectInt ClientRect(RectInt window)
        {
            return new RectInt(window.x + WindowBevel, window.y + ClientTop, window.width - WindowBevel * 2, window.height - ClientTop - WindowBevel);
        }

        private static RectInt TextLine(RectInt window, int line)
        {
            int y = window.y + TextLineTop + line * TextLinePitch;
            if (y >= window.yMax - WindowBevel - 1)
            {
                return new RectInt(window.x, y, 0, 0);
            }

            int width = (window.width - TextLineIndent * 2) * TextLinePercents[line] / 100;
            return new RectInt(window.x + TextLineIndent, y, width, 1);
        }

        private static RectInt Inset(RectInt rect, int amount)
        {
            if (rect.width == 0)
            {
                return rect;
            }

            return new RectInt(rect.x + amount, rect.y + amount, rect.width - amount * 2, rect.height - amount * 2);
        }

        private readonly struct Part
        {
            public Part(RectTransform rect, Func<Vector2Int, RectInt> layout)
            {
                Rect = rect;
                Layout = layout;
            }

            public RectTransform Rect { get; }
            public Func<Vector2Int, RectInt> Layout { get; }
        }
    }
}
