using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

internal sealed class DesktopNetworkView : VisualElement
{
    private IReadOnlyList<int> route;
    private int segment;
    private float progress;
    private int current;
    private bool travelling;

    internal DesktopNetworkView()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    internal Vector2 Point(int index)
    {
        Vector2 size = contentRect.size;
        return new Vector2(DesktopNetworkMap.Positions[index].x * size.x, DesktopNetworkMap.Positions[index].y * size.y);
    }

    internal void SetState(int computer, IReadOnlyList<int> path, int step, float amount, bool moving)
    {
        current = computer;
        route = path;
        segment = step;
        progress = amount;
        travelling = moving;
        MarkDirtyRepaint();
    }

    private void Draw(MeshGenerationContext context)
    {
        Painter2D painter = context.painter2D;
        painter.lineWidth = 3f;
        painter.strokeColor = new Color32(120, 126, 132, 255);
        foreach (Vector2Int connection in DesktopNetworkMap.Connections)
            Line(painter, Point(connection.x), Point(connection.y));
        if (travelling)
        {
            painter.strokeColor = new Color32(54, 106, 205, 255);
            for (int i = 0; i < segment; i++)
                Line(painter, Point(route[i]), Point(route[i + 1]));
            Line(painter, Point(route[segment]), Vector2.Lerp(Point(route[segment]), Point(route[segment + 1]), progress));
        }
        Vector2 marker = travelling ? Vector2.Lerp(Point(route[segment]), Point(route[segment + 1]), progress) : Point(current);
        if (!travelling)
            marker.y -= 43f;
        painter.fillColor = new Color32(54, 106, 205, 255);
        painter.BeginPath();
        painter.MoveTo(marker + new Vector2(-6f, -6f));
        painter.LineTo(marker + new Vector2(6f, -6f));
        painter.LineTo(marker + new Vector2(0f, 2f));
        painter.ClosePath();
        painter.Fill();
    }

    private static void Line(Painter2D painter, Vector2 start, Vector2 end)
    {
        painter.BeginPath();
        painter.MoveTo(start);
        painter.LineTo(end);
        painter.Stroke();
    }
}
