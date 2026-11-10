using System.Collections.Generic;
using UnityEngine;

internal static class DesktopNetworkMap
{
    internal static readonly Vector2[] Positions =
    {
        new Vector2(0.12f, 0.5f), new Vector2(0.37f, 0.5f),
        new Vector2(0.62f, 0.2f), new Vector2(0.62f, 0.8f), new Vector2(0.88f, 0.8f)
    };
    internal static readonly Vector2Int[] Connections =
    {
        new Vector2Int(0, 1), new Vector2Int(1, 2), new Vector2Int(1, 3), new Vector2Int(3, 4)
    };

    internal static List<int> FindRoute(int from, int to)
    {
        int[] previous = { -1, -1, -1, -1, -1 };
        Queue<int> pending = new Queue<int>();
        previous[from] = from;
        pending.Enqueue(from);
        while (pending.Count > 0)
        {
            int current = pending.Dequeue();
            if (current == to)
                break;
            foreach (Vector2Int connection in Connections)
            {
                int next = connection.x == current ? connection.y : connection.y == current ? connection.x : -1;
                if (next < 0 || previous[next] >= 0)
                    continue;
                previous[next] = current;
                pending.Enqueue(next);
            }
        }
        List<int> route = new List<int>();
        for (int node = to; node != from; node = previous[node])
            route.Add(node);
        route.Add(from);
        route.Reverse();
        return route;
    }
}
