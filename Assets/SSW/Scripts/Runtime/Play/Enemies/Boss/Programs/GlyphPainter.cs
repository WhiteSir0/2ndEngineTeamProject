using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal static class GlyphPainter
    {
        private const char Clear = '.';
        private const char FirstInk = '1';

        public static Image[] Paint(PixelBuilder builder, int x, int y, string[] rows, params Color[] inks)
        {
            List<Image> images = new List<Image>();
            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row];
                int start = 0;
                while (start < line.Length)
                {
                    char key = line[start];
                    int end = start + 1;
                    while (end < line.Length && line[end] == key)
                    {
                        end++;
                    }

                    if (key != Clear)
                    {
                        images.Add(builder.Fill(new RectInt(x + start, y + row, end - start, 1), inks[key - FirstInk]));
                    }

                    start = end;
                }
            }

            return images.ToArray();
        }

        public static RectTransform PaintNode(PixelBuilder builder, int x, int y, string[] rows, params Color[] inks)
        {
            RectTransform node = builder.Node(new RectInt(x, y, rows[0].Length, rows.Length), "Glyph");
            Paint(builder.In(node), 0, 0, rows, inks);
            return node;
        }

        public static void Recolor(Image[] images, Color color)
        {
            for (int i = 0; i < images.Length; i++)
            {
                images[i].color = color;
            }
        }
    }
}
