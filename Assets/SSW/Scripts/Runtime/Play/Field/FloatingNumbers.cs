using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class FloatingNumbers
    {
        private const int PoolSize = 14;
        private const float LifeSeconds = 0.7f;
        private const float RiseSpeed = 26f;
        private const int Width = 64;
        private const int Height = 16;
        private static readonly Vector2Int[] OutlineOffsets =
        {
            new Vector2Int(-1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(0, 1)
        };

        private readonly Entry[] entries = new Entry[PoolSize];
        private int next;

        public FloatingNumbers(PixelUi ui, Transform parent)
        {
            PixelTheme theme = ui.Theme;
            PixelLabelStyle faceStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Highlight, PixelTextAlign.Center, PixelTextVertical.Middle);
            PixelLabelStyle outlineStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Black, PixelTextAlign.Center, PixelTextVertical.Middle);
            for (int i = 0; i < entries.Length; i++)
            {
                RectTransform root = PixelNode.Create("FloatingNumber", parent);
                PixelNode.Place(root, 0, 0, Width, Height);
                PixelLabel[] outline = new PixelLabel[OutlineOffsets.Length];
                for (int j = 0; j < OutlineOffsets.Length; j++)
                {
                    Vector2Int offset = OutlineOffsets[j];
                    outline[j] = PixelLabel.Create(root, new RectInt(offset.x, offset.y, Width, Height), outlineStyle, string.Empty, false);
                }

                PixelLabel label = PixelLabel.Create(root, new RectInt(0, 0, Width, Height), faceStyle, string.Empty, false);
                root.gameObject.SetActive(false);
                entries[i] = new Entry(root, label, outline);
            }
        }

        public void Show(Vector2 point, int amount, Color color)
        {
            Show(point, amount.ToString(), color);
        }

        public void Show(Vector2 point, string text, Color color)
        {
            Entry entry = entries[next];
            next = (next + 1) % entries.Length;
            entry.Point = point + new Vector2(Random.Range(-4f, 4f), -6f);
            entry.Time = LifeSeconds;
            entry.SetText(text);
            entry.SetColor(color);
            entry.Root.SetAsLastSibling();
            entry.Root.gameObject.SetActive(true);
            entry.Placed = new Vector2Int(int.MinValue, int.MinValue);
            Place(entry);
        }

        public void Tick(float deltaTime)
        {
            foreach (Entry entry in entries)
            {
                if (entry.Time <= 0f)
                {
                    continue;
                }

                entry.Time -= deltaTime;
                entry.Point += new Vector2(0f, -RiseSpeed * deltaTime);
                if (entry.Time <= 0f)
                {
                    entry.Root.gameObject.SetActive(false);
                    continue;
                }

                Place(entry);
            }
        }

        public void Clear()
        {
            foreach (Entry entry in entries)
            {
                entry.Time = 0f;
                entry.Root.gameObject.SetActive(false);
            }
        }

        private static void Place(Entry entry)
        {
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(entry.Point.x - Width * 0.5f), Mathf.RoundToInt(entry.Point.y - Height));
            if (position == entry.Placed)
            {
                return;
            }

            entry.Placed = position;
            PixelNode.Move(entry.Root, position);
        }

        private sealed class Entry
        {
            private readonly PixelLabel[] outline;
            private string shownText;
            private Color shownColor;

            public Entry(RectTransform root, PixelLabel label, PixelLabel[] outline)
            {
                Root = root;
                Label = label;
                this.outline = outline;
                shownText = string.Empty;
                shownColor = Color.clear;
            }

            public RectTransform Root { get; }
            public PixelLabel Label { get; }
            public Vector2 Point;
            public Vector2Int Placed;
            public float Time;

            public void SetText(string value)
            {
                if (value == shownText)
                {
                    return;
                }

                shownText = value;
                Label.SetText(value);
                for (int i = 0; i < outline.Length; i++)
                {
                    outline[i].SetText(value);
                }
            }

            public void SetColor(Color value)
            {
                if (value == shownColor)
                {
                    return;
                }

                shownColor = value;
                Label.SetColor(value);
            }
        }
    }
}
