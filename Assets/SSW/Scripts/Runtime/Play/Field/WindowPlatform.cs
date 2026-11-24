using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowPlatform : ISurfaceSource
    {
        private const int EdgeInset = 2;
        private readonly IReadOnlyList<RectInt> ledges;
        private Vector2Int lastPosition;

        public WindowPlatform(OsWindow window, IReadOnlyList<RectInt> clientLedges = null)
        {
            Window = window;
            ledges = clientLedges ?? System.Array.Empty<RectInt>();
            lastPosition = window.Bounds.position;
        }

        public OsWindow Window { get; }
        public Vector2Int Delta { get; private set; }
        public float DraggedDistance { get; private set; }
        public bool IsSolid => Window != null && !Window.IsClosing && Window.IsShown && !Window.IsMinimized && Window.gameObject.activeInHierarchy;

        public void Sync()
        {
            if (Window == null)
            {
                Delta = Vector2Int.zero;
                return;
            }

            Vector2Int position = Window.Bounds.position;
            Delta = position - lastPosition;
            lastPosition = position;
            DraggedDistance += Delta.magnitude;
        }

        public void CollectSurfaces(List<Surface> into)
        {
            if (!IsSolid)
            {
                return;
            }

            RectInt bounds = Window.Bounds;
            into.Add(new Surface(bounds.x + EdgeInset, bounds.xMax - EdgeInset, bounds.y, this));
            Vector2Int client = bounds.position + new Vector2Int(OsWindowMetrics.ClientInset, OsWindowMetrics.ClientTop);
            foreach (RectInt ledge in ledges)
            {
                into.Add(new Surface(client.x + ledge.x, client.x + ledge.xMax, client.y + ledge.y, this));
            }
        }
    }
}
