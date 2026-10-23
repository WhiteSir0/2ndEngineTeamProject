using System.Collections.Generic;
using UnityEngine;

internal sealed class DesktopWindowLayout
{
    private readonly List<Rect> windows = new List<Rect>();
    private readonly System.Random random = new System.Random();
    private readonly Vector2 widthRange;
    private readonly Vector2 heightRange;
    private readonly float overlap;
    private Vector2 viewport;

    internal IReadOnlyList<Rect> Windows => windows;

    internal DesktopWindowLayout(Vector2 widthRange, Vector2 heightRange, float overlap)
    {
        this.widthRange = widthRange;
        this.heightRange = heightRange;
        this.overlap = overlap;
    }

    internal void Resize(Vector2 size)
    {
        if (viewport.y > 0f)
        {
            float scale = size.y / viewport.y;

            for (int i = 0; i < windows.Count; i++)
            {
                Rect window = windows[i];
                window.y *= scale;
                window.height *= scale;
                windows[i] = window;
            }
        }

        viewport = size;
        int count = Mathf.CeilToInt((size.x + widthRange.y) / (widthRange.x * (1f - overlap))) + 2;

        if (windows.Count == 0)
        {
            Vector2 windowSize = NextSize();
            windows.Add(new Rect(size.x, (size.y - windowSize.y) * 0.5f, windowSize.x, windowSize.y));
        }

        while (windows.Count < count)
            windows.Add(NextWindow(windows[windows.Count - 1]));
    }

    internal int Advance(float distance)
    {
        for (int i = 0; i < windows.Count; i++)
        {
            Rect window = windows[i];
            window.x -= distance;
            windows[i] = window;
        }

        int recycled = 0;

        while (windows[0].xMax < 0f)
        {
            Rect next = NextWindow(windows[windows.Count - 1]);
            windows.RemoveAt(0);
            windows.Add(next);
            recycled++;
        }

        return recycled;
    }

    private Rect NextWindow(Rect previous)
    {
        Vector2 size = NextSize();
        float margin = viewport.y * 0.04f;
        float sharedHeight = Mathf.Min(previous.height, size.y) * overlap;
        float minY = Mathf.Max(margin, previous.yMin + sharedHeight - size.y);
        float maxY = Mathf.Min(viewport.y - margin - size.y, previous.yMax - sharedHeight);
        float lane = random.Next(3) * 0.5f;
        float y = Mathf.Clamp(Mathf.Lerp(margin, viewport.y - margin - size.y, lane), minY, maxY);
        float x = previous.xMax - Mathf.Min(previous.width, size.x) * overlap;
        return new Rect(x, y, size.x, size.y);
    }

    private Vector2 NextSize()
    {
        float width = Mathf.Lerp(widthRange.x, widthRange.y, (float)random.NextDouble());
        float height = Mathf.Lerp(heightRange.x, heightRange.y, (float)random.NextDouble());
        return new Vector2(width, Mathf.Min(height, viewport.y * 0.92f));
    }
}
