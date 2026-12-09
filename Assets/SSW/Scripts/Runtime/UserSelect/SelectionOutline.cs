using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.UserSelect
{
    internal sealed class SelectionOutline
    {
        private const int Thickness = 2;
        private const float CycleSeconds = 0.48f;

        private readonly PixelTweenRunner tweens;
        private readonly IReadOnlyList<Sprite> frames;
        private readonly RectTransform root;
        private readonly Image[] edges = new Image[4];
        private PixelTweenHandle march;
        private int shownFrame = -1;

        public SelectionOutline(PixelUi ui, Transform parent, UserSelectSprites sprites)
        {
            tweens = ui.Tweens;
            frames = sprites.OutlineFrames;
            root = PixelNode.Create("SelectionOutline", parent);
            for (int i = 0; i < edges.Length; i++)
            {
                RectTransform edge = PixelNode.Create("Edge" + i, root);
                edges[i] = PixelNode.AddTiledImage(edge, frames[0], Color.white);
            }

            root.gameObject.SetActive(false);
        }

        public void AttachTo(RectTransform target, Vector2Int size)
        {
            Vector2Int outer = new Vector2Int(size.x + Thickness * 2, size.y + Thickness * 2);
            root.SetParent(target, false);
            PixelNode.Place(root, -Thickness, -Thickness, outer.x, outer.y);
            PixelNode.Place(edges[0].rectTransform, 0, 0, outer.x, Thickness);
            PixelNode.Place(edges[1].rectTransform, 0, outer.y - Thickness, outer.x, Thickness);
            PixelNode.Place(edges[2].rectTransform, 0, Thickness, Thickness, outer.y - Thickness * 2);
            PixelNode.Place(edges[3].rectTransform, outer.x - Thickness, Thickness, Thickness, outer.y - Thickness * 2);
            root.SetAsLastSibling();
            if (root.gameObject.activeSelf)
            {
                return;
            }

            root.gameObject.SetActive(true);
            StartMarching();
        }

        private void StartMarching()
        {
            march.Cancel();
            int count = frames.Count;
            PixelTweenSettings loop = new PixelTweenSettings(CycleSeconds).WithLoop(PixelTweenLoop.Restart);
            march = tweens.Play(loop, t => ShowFrame(Mathf.Min(count - 1, Mathf.FloorToInt(t * count))), null, root);
        }

        private void ShowFrame(int frame)
        {
            if (frame == shownFrame)
            {
                return;
            }

            shownFrame = frame;
            Sprite sprite = frames[frame];
            foreach (Image edge in edges)
            {
                edge.sprite = sprite;
            }
        }
    }
}
