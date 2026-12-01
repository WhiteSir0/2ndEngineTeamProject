using System.Collections.Generic;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.DevTools
{
    internal sealed class HitboxOverlay
    {
        private static readonly Color PlayerColor = new Color(0.3f, 1f, 0.35f, 0.95f);
        private static readonly Color EnemyColor = new Color(1f, 0.3f, 0.3f, 0.95f);
        private static readonly Color OtherColor = new Color(1f, 0.85f, 0.2f, 0.95f);
        private static readonly Color SurfaceColor = new Color(0.3f, 0.9f, 1f, 0.95f);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly List<OutlineBox> boxes = new List<OutlineBox>(16);
        private readonly List<Image> lines = new List<Image>(16);
        private int usedBoxes;
        private int usedLines;

        public HitboxOverlay(PixelUi ui, Playfield field)
        {
            this.field = field;
            root = PixelNode.Create("Hitboxes", ui.Layer(PixelLayer.Popups));
            PixelNode.Stretch(root, 0, 0, 0, 0);
            root.gameObject.SetActive(false);
        }

        public void Tick(bool visible)
        {
            if (root.gameObject.activeSelf != visible)
            {
                root.gameObject.SetActive(visible);
            }

            if (!visible)
            {
                return;
            }

            int boxCount = 0;
            DrawBox(boxCount++, field.Player.Hurtbox, PlayerColor);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (target is IEnemy enemy && enemy.IsDefeated)
                {
                    continue;
                }

                DrawBox(boxCount++, target.Hurtbox, target is IEnemy ? EnemyColor : OtherColor);
            }

            HideBoxes(boxCount);
            IReadOnlyList<Surface> surfaces = field.World.Surfaces;
            for (int i = 0; i < surfaces.Count; i++)
            {
                DrawLine(i, surfaces[i]);
            }

            HideLines(surfaces.Count);
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void DrawBox(int index, Rect area, Color color)
        {
            if (index == boxes.Count)
            {
                boxes.Add(new OutlineBox(root));
            }

            boxes[index].Show(area, color);
            usedBoxes = Mathf.Max(usedBoxes, index + 1);
        }

        private void HideBoxes(int used)
        {
            for (int i = used; i < usedBoxes; i++)
            {
                boxes[i].Hide();
            }

            usedBoxes = used;
        }

        private void DrawLine(int index, Surface surface)
        {
            if (index == lines.Count)
            {
                lines.Add(PixelNode.CreateImage("Surface", root, new RectInt(0, 0, 1, 1), null, SurfaceColor));
            }

            Image line = lines[index];
            if (!line.gameObject.activeSelf)
            {
                line.gameObject.SetActive(true);
            }

            int left = Mathf.RoundToInt(surface.Left);
            PixelNode.Place(line.rectTransform, left, Mathf.RoundToInt(surface.Top), Mathf.Max(1, Mathf.RoundToInt(surface.Right) - left), 1);
            usedLines = Mathf.Max(usedLines, index + 1);
        }

        private void HideLines(int used)
        {
            for (int i = used; i < usedLines; i++)
            {
                lines[i].gameObject.SetActive(false);
            }

            usedLines = used;
        }

        private sealed class OutlineBox
        {
            private readonly RectTransform frame;
            private readonly Image top;
            private readonly Image bottom;
            private readonly Image left;
            private readonly Image right;

            public OutlineBox(RectTransform parent)
            {
                frame = PixelNode.Create("Box", parent);
                top = PixelNode.CreateImage("Top", frame, new RectInt(0, 0, 1, 1), null, Color.white);
                bottom = PixelNode.CreateImage("Bottom", frame, new RectInt(0, 0, 1, 1), null, Color.white);
                left = PixelNode.CreateImage("Left", frame, new RectInt(0, 0, 1, 1), null, Color.white);
                right = PixelNode.CreateImage("Right", frame, new RectInt(0, 0, 1, 1), null, Color.white);
            }

            public void Show(Rect area, Color color)
            {
                if (!frame.gameObject.activeSelf)
                {
                    frame.gameObject.SetActive(true);
                }

                int x = Mathf.RoundToInt(area.xMin);
                int y = Mathf.RoundToInt(area.yMin);
                int width = Mathf.Max(1, Mathf.RoundToInt(area.width));
                int height = Mathf.Max(1, Mathf.RoundToInt(area.height));
                PixelNode.Place(frame, x, y, width, height);
                PixelNode.Place(top.rectTransform, 0, 0, width, 1);
                PixelNode.Place(bottom.rectTransform, 0, height - 1, width, 1);
                PixelNode.Place(left.rectTransform, 0, 0, 1, height);
                PixelNode.Place(right.rectTransform, width - 1, 0, 1, height);
                top.color = color;
                bottom.color = color;
                left.color = color;
                right.color = color;
            }

            public void Hide()
            {
                frame.gameObject.SetActive(false);
            }
        }
    }
}
