using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public interface IWindowPart
    {
        WindowPlatform Platform { get; }
    }

    public sealed class WindowPlatform : ISurfaceSource
    {
        public const int LedgeThickness = 4;
        private static readonly Color LedgeLight = new Color32(0xDF, 0xDF, 0xDF, 0xFF);
        private static readonly Color LedgeFace = new Color32(0x80, 0x80, 0x80, 0xFF);
        private static readonly Color LedgeShadow = new Color32(0x00, 0x00, 0x00, 0xFF);

        private readonly IReadOnlyList<RectInt> ledges;
        private Vector2Int lastPosition;

        public WindowPlatform(OsWindow window, IReadOnlyList<RectInt> ledges)
        {
            Window = window;
            this.ledges = ledges;
            lastPosition = window.Bounds.position;
            foreach (RectInt ledge in ledges)
            {
                DrawLedge(window.Client, ledge);
            }
        }

        public OsWindow Window { get; }
        public IReadOnlyList<RectInt> Ledges => ledges;
        public Vector2Int Delta { get; private set; }
        public float DraggedDistance { get; private set; }
        public bool IsSolid => Window != null && !Window.IsClosing && Window.IsShown && !Window.IsMinimized && Window.gameObject.activeInHierarchy;
        public Vector2Int ClientOrigin => Window.Bounds.position + new Vector2Int(OsWindowMetrics.ClientInset, OsWindowMetrics.ClientTop);
        public RectInt ClientRect => new RectInt(ClientOrigin, OsWindowMetrics.ClientSize(Window.Bounds.size));

        public static IReadOnlyList<RectInt> Shelf(Vector2Int clientSize, int top)
        {
            return new[] { new RectInt(0, top, clientSize.x, LedgeThickness) };
        }

        public static IReadOnlyList<RectInt> Floor(Vector2Int clientSize)
        {
            return Shelf(clientSize, clientSize.y - LedgeThickness);
        }

        public Vector2 LedgePoint(int index, float along)
        {
            RectInt ledge = ledges[Mathf.Clamp(index, 0, ledges.Count - 1)];
            Vector2Int origin = ClientOrigin;
            return new Vector2(origin.x + ledge.x + ledge.width * Mathf.Clamp01(along), origin.y + ledge.y);
        }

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

            Vector2Int origin = ClientOrigin;
            foreach (RectInt ledge in ledges)
            {
                into.Add(new Surface(origin.x + ledge.x, origin.x + ledge.xMax, origin.y + ledge.y, this));
            }
        }

        public static RectTransform DrawLedge(Transform client, RectInt ledge)
        {
            RectTransform bar = PixelNode.Create("Ledge", client);
            PixelNode.Place(bar, ledge.x, ledge.y, ledge.width, LedgeThickness);
            Image face = PixelNode.AddImage(bar, null, LedgeFace);
            face.raycastTarget = false;
            PixelNode.CreateImage("Light", bar, new RectInt(0, 0, ledge.width, 1), null, LedgeLight);
            PixelNode.CreateImage("Shadow", bar, new RectInt(0, LedgeThickness - 1, ledge.width, 1), null, LedgeShadow);
            return bar;
        }
    }
}
