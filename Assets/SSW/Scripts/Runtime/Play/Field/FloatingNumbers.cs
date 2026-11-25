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
        private const int Height = 14;

        private readonly Entry[] entries = new Entry[PoolSize];
        private int next;

        public FloatingNumbers(PixelUi ui, Transform parent)
        {
            PixelLabelStyle style = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Center, PixelTextVertical.Middle);
            style.ShadowColor = Color.black;
            for (int i = 0; i < entries.Length; i++)
            {
                PixelLabel label = PixelLabel.Create(parent, new RectInt(0, 0, Width, Height), style, string.Empty, false);
                label.SetEmbossed(true);
                label.gameObject.SetActive(false);
                entries[i] = new Entry { Label = label };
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
            entry.Label.SetText(text);
            entry.Label.SetColor(color);
            entry.Label.gameObject.SetActive(true);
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
                    entry.Label.gameObject.SetActive(false);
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
                entry.Label.gameObject.SetActive(false);
            }
        }

        private static void Place(Entry entry)
        {
            PixelNode.Move(entry.Label.Box, new Vector2Int(Mathf.RoundToInt(entry.Point.x - Width * 0.5f), Mathf.RoundToInt(entry.Point.y - Height)));
        }

        private sealed class Entry
        {
            public PixelLabel Label;
            public Vector2 Point;
            public float Time;
        }
    }
}
