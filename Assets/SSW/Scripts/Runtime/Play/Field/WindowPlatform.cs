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
        private const float MaxDragSpeed = 600f;
        private const float FlingThreshold = 95f;
        private const float MaxGlideSpeed = 540f;
        private const float GlideFriction = 3.2f;
        private const float BounceRetention = 0.55f;
        private const float ActiveShieldSeconds = 0.45f;
        private const float SlamGlideSpeed = 140f;
        private const float FlingStrain = 0.34f;
        private const float StrainDecayPerSecond = 0.3f;
        private const float HangSeconds = 3.2f;
        private static readonly Color LedgeLight = new Color32(0xDF, 0xDF, 0xDF, 0xFF);
        private static readonly Color LedgeFace = new Color32(0x80, 0x80, 0x80, 0xFF);
        private static readonly Color LedgeShadow = new Color32(0x00, 0x00, 0x00, 0xFF);

        private readonly IReadOnlyList<RectInt> ledges;
        private Vector2Int lastPosition;
        private Vector2 subPixel;
        private Vector2 flingVelocity;
        private float flingMemory;
        private bool wasDragging;
        private float hangTime;
        private bool hangNotice;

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
        public Vector2 DragVelocity { get; private set; }
        public Vector2 GlideVelocity { get; set; }
        public float RecentlyMoved { get; private set; }
        public float SlamCooldown { get; set; }
        public int FlingCount { get; private set; }
        public bool IsSolid => Window != null && !Window.IsClosing && Window.IsShown && !Window.IsMinimized && Window.gameObject.activeInHierarchy;
        public float Strain { get; private set; }
        public bool IsHung => hangTime > 0f;
        public bool IsActiveShield => IsSolid && Window.IsMovable && !IsHung && (Window.IsDragging || RecentlyMoved > 0f);
        public bool IsSlamming => IsSolid && Window.IsMovable && !IsHung && !Window.IsDragging && GlideVelocity.magnitude >= SlamGlideSpeed;
        public Vector2 KineticVelocity => Window != null && Window.IsDragging ? DragVelocity : GlideVelocity;
        public Vector2Int ClientOrigin => Window.Bounds.position + new Vector2Int(OsWindowMetrics.ClientInset, OsWindowMetrics.ClientTop);
        public RectInt ClientRect => new RectInt(ClientOrigin, OsWindowMetrics.ClientSize(Window.Bounds.size));
        public Rect WorldRect => new Rect(Window.Bounds.x, Window.Bounds.y, Window.Bounds.width, Window.Bounds.height);

        public static IReadOnlyList<RectInt> Shelf(Vector2Int clientSize, int top)
        {
            return new[] { new RectInt(0, top, clientSize.x, LedgeThickness) };
        }

        public static IReadOnlyList<RectInt> Floor(Vector2Int clientSize)
        {
            return Shelf(clientSize, clientSize.y - LedgeThickness);
        }

        public bool AddStrain(float amount)
        {
            if (IsHung)
            {
                return false;
            }

            Strain += amount;
            if (Strain < 1f)
            {
                return false;
            }

            Hang(HangSeconds);
            return true;
        }

        public bool TakeHangNotice()
        {
            bool notice = hangNotice;
            hangNotice = false;
            return notice;
        }

        public Vector2 LedgePoint(int index, float along)
        {
            RectInt ledge = ledges[Mathf.Clamp(index, 0, ledges.Count - 1)];
            Vector2Int origin = ClientOrigin;
            return new Vector2(origin.x + ledge.x + ledge.width * Mathf.Clamp01(along), origin.y + ledge.y);
        }

        public void Sync()
        {
            Sync(0f, default);
        }

        public void Sync(float deltaTime, Rect area)
        {
            if (Window == null)
            {
                Delta = Vector2Int.zero;
                DragVelocity = Vector2.zero;
                GlideVelocity = Vector2.zero;
                return;
            }

            SlamCooldown = Mathf.Max(0f, SlamCooldown - deltaTime);
            Strain = Mathf.Max(0f, Strain - StrainDecayPerSecond * deltaTime);
            if (hangTime > 0f)
            {
                hangTime -= deltaTime;
                if (hangTime <= 0f)
                {
                    Window.SetResponding(true);
                }
            }

            if (!IsSolid)
            {
                wasDragging = false;
                DragVelocity = Vector2.zero;
                GlideVelocity = Vector2.zero;
                RecentlyMoved = 0f;
                lastPosition = Window.Bounds.position;
                Delta = Vector2Int.zero;
                return;
            }

            if (Window.IsDragging)
            {
                Vector2Int position = Window.Bounds.position;
                Delta = position - lastPosition;
                lastPosition = position;
                DraggedDistance += Delta.magnitude;
                GlideVelocity = Vector2.zero;
                subPixel = Vector2.zero;
                if (deltaTime > 0.0001f)
                {
                    Vector2 instant = new Vector2(Delta.x, Delta.y) / deltaTime;
                    DragVelocity = Vector2.ClampMagnitude(Vector2.Lerp(DragVelocity, instant, 0.55f), MaxDragSpeed);
                    if (instant.sqrMagnitude >= flingVelocity.sqrMagnitude || flingMemory <= 0f)
                    {
                        flingVelocity = Vector2.ClampMagnitude(instant, MaxDragSpeed);
                        flingMemory = 0.09f;
                    }
                    else
                    {
                        flingMemory -= deltaTime;
                    }
                }

                if (Delta != Vector2Int.zero)
                {
                    RecentlyMoved = ActiveShieldSeconds;
                }

                wasDragging = true;
                return;
            }

            if (wasDragging)
            {
                wasDragging = false;
                Vector2 launch = flingMemory > 0f && flingVelocity.sqrMagnitude > DragVelocity.sqrMagnitude ? flingVelocity : DragVelocity;
                if (Window.IsMovable && !IsHung && launch.magnitude >= FlingThreshold)
                {
                    GlideVelocity = Vector2.ClampMagnitude(launch * 1.15f, MaxGlideSpeed);
                    RecentlyMoved = ActiveShieldSeconds + 0.1f;
                    FlingCount++;
                    AddStrain(FlingStrain);
                }

                DragVelocity = Vector2.zero;
                flingVelocity = Vector2.zero;
                flingMemory = 0f;
            }

            if (Window.IsMovable && deltaTime > 0f && GlideVelocity.sqrMagnitude > 25f)
            {
                StepGlide(deltaTime, area);
            }
            else
            {
                GlideVelocity = Vector2.zero;
                RecentlyMoved = Mathf.Max(0f, RecentlyMoved - deltaTime);
            }

            Vector2Int current = Window.Bounds.position;
            Delta = current - lastPosition;
            lastPosition = current;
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

        public void Hang(float seconds)
        {
            Strain = 0f;
            hangTime = Mathf.Max(hangTime, seconds);
            hangNotice = true;
            GlideVelocity = Vector2.zero;
            DragVelocity = Vector2.zero;
            RecentlyMoved = 0f;
            Window.SetResponding(false);
        }

        private void StepGlide(float deltaTime, Rect area)
        {
            subPixel += GlideVelocity * deltaTime;
            int stepX = Mathf.RoundToInt(subPixel.x);
            int stepY = Mathf.RoundToInt(subPixel.y);
            subPixel -= new Vector2(stepX, stepY);
            if (stepX != 0 || stepY != 0)
            {
                RectInt bounds = Window.Bounds;
                Vector2Int target = bounds.position + new Vector2Int(stepX, stepY);
                Window.MoveTo(target);
                RectInt moved = Window.Bounds;
                if (area.width > 0f)
                {
                    if ((stepX < 0 && moved.x <= Mathf.RoundToInt(area.xMin) + 1) || (stepX > 0 && moved.xMax >= Mathf.RoundToInt(area.xMax) - 1))
                    {
                        GlideVelocity = new Vector2(-GlideVelocity.x * BounceRetention, GlideVelocity.y);
                    }

                    if ((stepY < 0 && moved.y <= Mathf.RoundToInt(area.yMin) + 1) || (stepY > 0 && moved.yMax >= Mathf.RoundToInt(area.yMax) - 1))
                    {
                        GlideVelocity = new Vector2(GlideVelocity.x, -GlideVelocity.y * BounceRetention);
                    }
                }
            }

            GlideVelocity *= Mathf.Max(0f, 1f - GlideFriction * deltaTime);
            RecentlyMoved = ActiveShieldSeconds;
        }
    }
}
