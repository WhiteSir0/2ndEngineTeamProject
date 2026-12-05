using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class DefragGrid
    {
        public const int Width = 176;
        public const int Height = 44;
        private const int Columns = 28;
        private const int Rows = 6;
        private const int Pitch = 6;
        private const int CellSize = 5;
        private const int CellLeft = 4;
        private const int CellTop = 4;
        private const int Count = Columns * Rows;
        private const float StepSeconds = 0.07f;
        private const float FreeShare = 0.26f;
        private const float FixedShare = 0.05f;
        private static readonly Color[] Colors =
        {
            new Color32(0xFF, 0xFF, 0xFF, 0xFF),
            new Color32(0x00, 0xA8, 0xA8, 0xFF),
            new Color32(0x00, 0x00, 0xA8, 0xFF),
            new Color32(0xA8, 0x00, 0x00, 0xFF),
            new Color32(0x00, 0xA8, 0x00, 0xFF),
            new Color32(0xA8, 0x00, 0xA8, 0xFF)
        };

        private readonly Image[] cells = new Image[Count];
        private readonly Cluster[] kinds = new Cluster[Count];
        private int front;
        private int reading = -1;
        private int writing = -1;
        private float timer;

        public DefragGrid(PixelBuilder builder, int x, int y)
        {
            builder.Panel(new RectInt(x, y, Width, Height), PixelPanel.Sunken);
            builder.Fill(new RectInt(x + 2, y + 2, Width - 4, Height - 4), Colors[(int)Cluster.Free]);
            for (int i = 0; i < Count; i++)
            {
                int column = i % Columns;
                int row = i / Columns;
                cells[i] = builder.Fill(new RectInt(x + CellLeft + column * Pitch, y + CellTop + row * Pitch, CellSize, CellSize), Colors[(int)Cluster.Free]);
            }

            Scramble();
        }

        private enum Cluster
        {
            Free,
            Fragmented,
            Optimized,
            Fixed,
            Reading,
            Writing
        }

        public void Tick(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = StepSeconds;
            Settle();
            while (front < Count && (kinds[front] == Cluster.Optimized || kinds[front] == Cluster.Fixed))
            {
                front++;
            }

            if (front >= Count)
            {
                Scramble();
                return;
            }

            if (kinds[front] == Cluster.Fragmented)
            {
                Set(front, Cluster.Optimized);
                front++;
                return;
            }

            int source = NextFragment(front + 1);
            if (source < 0)
            {
                Scramble();
                return;
            }

            reading = source;
            writing = front;
            Set(source, Cluster.Reading);
            Set(front, Cluster.Writing);
        }

        public void Scramble()
        {
            front = 0;
            reading = -1;
            writing = -1;
            for (int i = 0; i < Count; i++)
            {
                float roll = Random.value;
                Set(i, roll < FreeShare ? Cluster.Free : roll < FreeShare + FixedShare ? Cluster.Fixed : Cluster.Fragmented);
            }
        }

        public void Eject(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                int index = Random.Range(front, Count);
                if (index != reading && index != writing && kinds[index] != Cluster.Fixed)
                {
                    Set(index, Cluster.Free);
                }
            }
        }

        private void Settle()
        {
            if (reading >= 0)
            {
                Set(reading, Cluster.Free);
                reading = -1;
            }

            if (writing >= 0)
            {
                Set(writing, Cluster.Optimized);
                writing = -1;
            }
        }

        private int NextFragment(int from)
        {
            for (int i = from; i < Count; i++)
            {
                if (kinds[i] == Cluster.Fragmented)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Set(int index, Cluster kind)
        {
            if (kinds[index] == kind)
            {
                return;
            }

            kinds[index] = kind;
            cells[index].color = Colors[(int)kind];
        }
    }
}
