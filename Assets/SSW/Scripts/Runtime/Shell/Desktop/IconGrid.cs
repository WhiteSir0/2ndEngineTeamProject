using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.Shell
{
    internal readonly struct IconGrid
    {
        public IconGrid(Vector2Int origin, Vector2Int cell, int columns, int rows)
        {
            Origin = origin;
            Cell = cell;
            Columns = Math.Max(1, columns);
            Rows = Math.Max(1, rows);
        }

        public Vector2Int Origin { get; }
        public Vector2Int Cell { get; }
        public int Columns { get; }
        public int Rows { get; }

        public static IconGrid Fit(Vector2Int origin, Vector2Int cell, RectInt area)
        {
            int columns = (area.width - origin.x) / cell.x;
            int rows = (area.height - origin.y) / cell.y;
            return new IconGrid(origin, cell, columns, rows);
        }

        public Vector2Int PositionOf(Vector2Int slot)
        {
            return Origin + new Vector2Int(slot.x * Cell.x, slot.y * Cell.y);
        }

        public Vector2Int SlotOfIndex(int index)
        {
            return new Vector2Int(index / Rows, index % Rows);
        }

        public bool Contains(Vector2Int slot)
        {
            return slot.x >= 0 && slot.y >= 0 && slot.x < Columns && slot.y < Rows;
        }

        public Vector2Int SlotNearest(Vector2Int topLeft)
        {
            int column = Mathf.RoundToInt((topLeft.x - Origin.x) / (float)Cell.x);
            int row = Mathf.RoundToInt((topLeft.y - Origin.y) / (float)Cell.y);
            return new Vector2Int(Mathf.Clamp(column, 0, Columns - 1), Mathf.Clamp(row, 0, Rows - 1));
        }

        public Vector2Int FreeSlotNear(Vector2Int wanted, Func<Vector2Int, bool> isTaken)
        {
            int reach = Math.Max(Columns, Rows);
            for (int radius = 0; radius <= reach; radius++)
            {
                Vector2Int best = wanted;
                int bestScore = int.MaxValue;
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != radius)
                        {
                            continue;
                        }

                        Vector2Int slot = new Vector2Int(wanted.x + dx, wanted.y + dy);
                        if (!Contains(slot) || isTaken(slot))
                        {
                            continue;
                        }

                        int score = (Math.Abs(dx) + Math.Abs(dy)) * 1000 + slot.x * 100 + slot.y;
                        if (score < bestScore)
                        {
                            bestScore = score;
                            best = slot;
                        }
                    }
                }

                if (bestScore != int.MaxValue)
                {
                    return best;
                }
            }

            return wanted;
        }

        public static int Neighbor(IReadOnlyList<Vector2Int> slots, int current, Vector2Int direction)
        {
            Vector2Int from = slots[current];
            int best = current;
            int bestScore = int.MaxValue;
            for (int i = 0; i < slots.Count; i++)
            {
                if (i == current)
                {
                    continue;
                }

                Vector2Int delta = slots[i] - from;
                int along = delta.x * direction.x + delta.y * direction.y;
                if (along <= 0)
                {
                    continue;
                }

                int across = Math.Abs(delta.x * direction.y) + Math.Abs(delta.y * direction.x);
                int score = across * 1000 + along;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = i;
                }
            }

            return best;
        }
    }
}
