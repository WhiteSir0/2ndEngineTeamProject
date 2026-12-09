using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal enum ProfilerLoad
    {
        Idle,
        Busy,
        Collecting
    }

    internal sealed class ProfilerGraph
    {
        private const int Inset = 2;
        private const int BarWidth = 3;
        private const int BarPitch = 4;
        private const int BudgetHeight = 5;
        private const int CalmMin = 2;
        private const int CalmMax = 5;
        private const int SpikeMin = 6;
        private const int SpikeMax = 9;
        private const int CollectMin = 9;
        private const float SpikeChance = 0.4f;
        private const float StepSeconds = 0.1f;
        private const int CalmKind = 0;
        private const int SpikeKind = 1;
        private const int CollectKind = 2;
        private static readonly Color Backdrop = new Color32(0x00, 0x00, 0x00, 0xFF);
        private static readonly Color BudgetInk = new Color32(0x00, 0x60, 0x00, 0xFF);
        private static readonly Color[] KindInks =
        {
            new Color32(0x00, 0xC0, 0x00, 0xFF),
            new Color32(0xFF, 0xD0, 0x00, 0xFF),
            new Color32(0xFF, 0x30, 0x30, 0xFF)
        };

        private readonly RectInt plot;
        private readonly Image[] bars;
        private readonly int[] heights;
        private readonly int[] kinds;
        private float timer = StepSeconds;

        public ProfilerGraph(PixelBuilder builder, RectInt box)
        {
            builder.Panel(box, PixelPanel.Sunken);
            plot = new RectInt(box.x + Inset, box.y + Inset, box.width - Inset * 2, box.height - Inset * 2);
            builder.Fill(plot, Backdrop);
            builder.Fill(new RectInt(plot.x, plot.yMax - BudgetHeight - 1, plot.width, 1), BudgetInk);
            int count = (plot.width + BarPitch - BarWidth) / BarPitch;
            bars = new Image[count];
            heights = new int[count];
            kinds = new int[count];
            for (int i = 0; i < count; i++)
            {
                heights[i] = Random.Range(CalmMin, CalmMax);
                bars[i] = builder.Fill(BarBox(i, heights[i]), KindInks[CalmKind]);
            }
        }

        public void Tick(float deltaTime, ProfilerLoad load)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = StepSeconds;
            int last = bars.Length - 1;
            for (int i = 0; i < last; i++)
            {
                Show(i, heights[i + 1], kinds[i + 1]);
            }

            int kind = NextKind(load);
            Show(last, NextHeight(kind), kind);
        }

        private static int NextKind(ProfilerLoad load)
        {
            switch (load)
            {
                case ProfilerLoad.Collecting:
                    return CollectKind;
                case ProfilerLoad.Busy:
                    return Random.value < SpikeChance ? SpikeKind : CalmKind;
                default:
                    return CalmKind;
            }
        }

        private int NextHeight(int kind)
        {
            switch (kind)
            {
                case CollectKind:
                    return Random.Range(CollectMin, plot.height + 1);
                case SpikeKind:
                    return Random.Range(SpikeMin, SpikeMax + 1);
                default:
                    return Random.Range(CalmMin, CalmMax);
            }
        }

        private void Show(int index, int height, int kind)
        {
            if (heights[index] != height)
            {
                heights[index] = height;
                PixelNode.Place(bars[index].rectTransform, BarBox(index, height));
            }

            if (kinds[index] != kind)
            {
                kinds[index] = kind;
                bars[index].color = KindInks[kind];
            }
        }

        private RectInt BarBox(int index, int height)
        {
            return new RectInt(plot.x + index * BarPitch, plot.yMax - height, BarWidth, height);
        }
    }
}
