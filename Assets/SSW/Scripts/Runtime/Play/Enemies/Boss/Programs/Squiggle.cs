using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class Squiggle
    {
        private const int Step = 2;

        private readonly GameObject root;
        private bool shown;

        public Squiggle(PixelBuilder builder, int x, int y, int width, Color color)
        {
            RectTransform node = builder.Node(new RectInt(x, y, width, 2), "Squiggle");
            PixelBuilder line = builder.In(node);
            for (int offset = 0; offset < width; offset += Step)
            {
                line.Fill(new RectInt(offset, offset / Step % 2, Mathf.Min(Step, width - offset), 1), color);
            }

            root = node.gameObject;
            root.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            if (visible == shown)
            {
                return;
            }

            shown = visible;
            root.SetActive(visible);
        }
    }
}
