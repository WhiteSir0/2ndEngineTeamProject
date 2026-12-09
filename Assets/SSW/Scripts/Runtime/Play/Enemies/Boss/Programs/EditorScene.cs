using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class EditorScene
    {
        public const int Width = 176;
        public const int Height = 56;
        private const int Columns = 14;
        private const int Rows = 4;
        private const int Pitch = 12;
        private const int CubeSize = 11;
        private const int GridLeft = 4;
        private const int GridTop = 4;
        private const int Count = Columns * Rows;
        private const int GizmoColumn = 12;
        private const int GizmoLeft = 5;
        private const int GizmoTop = 3;
        private const float StepSeconds = 0.12f;
        private const float FillShare = 0.42f;
        private const int Capacity = 30;
        private const int Purge = 6;
        private static readonly Color Backdrop = new Color32(0x40, 0x40, 0x40, 0xFF);
        private static readonly Color GridLine = new Color32(0x58, 0x58, 0x58, 0xFF);
        private static readonly Color Edge = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color Lit = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        private static readonly Color Front = new Color32(0xC0, 0xC0, 0xC0, 0xFF);
        private static readonly Color Shade = new Color32(0x80, 0x80, 0x80, 0xFF);
        private static readonly Color Selection = new Color32(0xFF, 0x90, 0x20, 0xFF);
        private static readonly Color AxisX = new Color32(0xFF, 0x40, 0x40, 0xFF);
        private static readonly Color AxisY = new Color32(0x40, 0xE0, 0x40, 0xFF);
        private static readonly Color AxisZ = new Color32(0x40, 0x80, 0xFF, 0xFF);
        private static readonly Color Origin = new Color32(0xFF, 0xFF, 0xFF, 0xFF);

        private readonly GameObject[] cubes = new GameObject[Count];
        private readonly Image[] edges = new Image[Count];
        private readonly bool[] filled = new bool[Count];
        private int count;
        private int selected = -1;
        private float timer;

        public EditorScene(PixelBuilder builder, int x, int y)
        {
            builder.Panel(new RectInt(x, y, Width, Height), PixelPanel.Sunken);
            builder.Fill(new RectInt(x + 2, y + 2, Width - 4, Height - 4), Backdrop);
            for (int column = 0; column <= Columns; column++)
            {
                builder.Fill(new RectInt(x + GridLeft - 1 + column * Pitch, y + 2, 1, Height - 4), GridLine);
            }

            for (int row = 0; row <= Rows; row++)
            {
                builder.Fill(new RectInt(x + 2, y + GridTop - 1 + row * Pitch, Width - 4, 1), GridLine);
            }

            for (int i = 0; i < Count; i++)
            {
                BuildCube(builder, i, x + GridLeft + i % Columns * Pitch, y + GridTop + i / Columns * Pitch);
            }

            GlyphPainter.Paint(builder, x + GridLeft + GizmoColumn * Pitch + GizmoLeft, y + GizmoTop, ProgramGlyphs.MoveGizmo, AxisX, AxisY, AxisZ, Origin);
            Scramble();
        }

        public void Tick(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = StepSeconds;
            if (Fall())
            {
                return;
            }

            if (count >= Capacity)
            {
                Remove(Purge);
                return;
            }

            Spawn(1);
        }

        public void Scramble()
        {
            for (int i = 0; i < Count; i++)
            {
                Set(i, !IsGizmo(i) && Random.value < FillShare);
            }

            Select(PickFilled());
        }

        public void Spawn(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                int slot = Random.Range(0, GizmoColumn);
                if (!filled[slot])
                {
                    Set(slot, true);
                }
            }
        }

        public void Remove(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                int slot = Random.Range(0, Count);
                if (!filled[slot])
                {
                    continue;
                }

                Set(slot, false);
                if (slot == selected)
                {
                    Select(PickFilled());
                }
            }
        }

        private void BuildCube(PixelBuilder builder, int index, int x, int y)
        {
            RectTransform node = builder.Node(new RectInt(x, y, CubeSize, CubeSize), "Cube");
            PixelBuilder cube = builder.In(node);
            edges[index] = cube.Fill(new RectInt(0, 0, CubeSize, CubeSize), Edge);
            cube.Fill(new RectInt(1, 1, CubeSize - 2, CubeSize - 2), Front);
            cube.Fill(new RectInt(1, 1, CubeSize - 2, 3), Lit);
            cube.Fill(new RectInt(CubeSize - 3, 4, 2, CubeSize - 5), Shade);
            cubes[index] = node.gameObject;
            cubes[index].SetActive(false);
        }

        private bool Fall()
        {
            bool moved = false;
            for (int row = Rows - 2; row >= 0; row--)
            {
                for (int column = 0; column < Columns; column++)
                {
                    int from = row * Columns + column;
                    int to = from + Columns;
                    if (filled[from] && !filled[to])
                    {
                        Set(from, false);
                        Set(to, true);
                        if (from == selected)
                        {
                            Select(to);
                        }

                        moved = true;
                    }
                }
            }

            return moved;
        }

        private int PickFilled()
        {
            int skip = Random.Range(0, count);
            for (int i = 0; i < Count; i++)
            {
                if (filled[i] && skip-- == 0)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Select(int index)
        {
            if (selected >= 0)
            {
                edges[selected].color = Edge;
            }

            selected = index;
            if (selected >= 0)
            {
                edges[selected].color = Selection;
            }
        }

        private void Set(int index, bool value)
        {
            if (filled[index] == value)
            {
                return;
            }

            filled[index] = value;
            count += value ? 1 : -1;
            cubes[index].SetActive(value);
        }

        private static bool IsGizmo(int index)
        {
            return index < Columns && index >= GizmoColumn;
        }
    }
}
