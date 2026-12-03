using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelProgressBar : MonoBehaviour
    {
        public const int PreferredHeight = 16;

        private const int Inset = 3;
        private const int BlockWidth = 6;
        private const int BlockGap = 2;

        private Image[] blocks;
        private int visible;
        private float value;

        public float Value => value;
        public int Capacity => blocks.Length;

        public static PixelProgressBar Create(PixelKit kit, Transform parent, RectInt box)
        {
            RectTransform rect = PixelNode.Create("Progress", parent);
            PixelNode.Place(rect, box);
            PixelNode.AddImage(rect, kit.Sprites.ProgressFrame, Color.white);
            int capacity = ProgressMath.Capacity(box.width - Inset * 2, BlockWidth, BlockGap);
            int blockHeight = Mathf.Max(1, box.height - Inset * 2);

            PixelProgressBar bar = rect.gameObject.AddComponent<PixelProgressBar>();
            bar.blocks = new Image[capacity];
            for (int i = 0; i < capacity; i++)
            {
                RectInt slot = new RectInt(Inset + i * (BlockWidth + BlockGap), Inset, BlockWidth, blockHeight);
                Image block = PixelNode.CreateImage("Block", rect, slot, kit.Sprites.ProgressBlock, Color.white);
                block.type = Image.Type.Simple;
                block.enabled = false;
                bar.blocks[i] = block;
            }

            return bar;
        }

        public void SetValue(float normalized)
        {
            value = Mathf.Clamp01(normalized);
            int next = ProgressMath.VisibleBlocks(value, blocks.Length);
            if (next == visible)
            {
                return;
            }

            int from = Mathf.Min(next, visible);
            int to = Mathf.Max(next, visible);
            for (int i = from; i < to; i++)
            {
                blocks[i].enabled = i < next;
            }

            visible = next;
        }
    }
}
