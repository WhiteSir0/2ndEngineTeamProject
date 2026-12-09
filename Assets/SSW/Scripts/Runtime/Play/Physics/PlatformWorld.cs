using System.Collections.Generic;
using UnityEngine;

namespace SSW.Play
{
    public interface ISurfaceSource
    {
        void CollectSurfaces(List<Surface> into);
    }

    public sealed class PlatformWorld
    {
        public const float Gravity = 900f;
        public const float MaxFallSpeed = 420f;
        private const float LandingTolerance = 1f;

        private readonly List<ISurfaceSource> sources = new List<ISurfaceSource>(8);
        private readonly List<Surface> surfaces = new List<Surface>(32);

        public PlatformWorld(Rect area)
        {
            Area = area;
        }

        public Rect Area { get; set; }
        public float FloorY => Area.yMax;
        public IReadOnlyList<Surface> Surfaces => surfaces;

        public void AddSource(ISurfaceSource source)
        {
            sources.Add(source);
        }

        public void RemoveSource(ISurfaceSource source)
        {
            sources.Remove(source);
        }

        public void RefreshSurfaces()
        {
            surfaces.Clear();
            foreach (ISurfaceSource source in sources)
            {
                source.CollectSurfaces(surfaces);
            }
        }

        public void Step(PlatformBody body, float deltaTime)
        {
            body.BeginStep(deltaTime);
            if (body.FreeFlight)
            {
                StepFree(body, deltaTime);
                return;
            }

            Vector2 velocity = body.Velocity;
            float startFall = velocity.y;
            if (!body.Grounded)
            {
                velocity.y = Mathf.Min(velocity.y + Gravity * body.GravityScale * deltaTime, MaxFallSpeed);
            }

            body.Velocity = velocity;
            MoveHorizontally(body, velocity.x * deltaTime);
            if (body.Grounded)
            {
                KeepSupport(body);
            }

            if (!body.Grounded || body.Velocity.y < 0f)
            {
                MoveVertically(body, (startFall + body.Velocity.y) * 0.5f * deltaTime);
            }
        }

        public void Fit(PlatformBody body)
        {
            float x = Mathf.Clamp(body.Position.x, Area.xMin, Area.xMax - body.Size.x);
            if (body.FreeFlight)
            {
                float y = Mathf.Clamp(body.Position.y, Area.yMin, Area.yMax - body.Size.y);
                body.Position = new Vector2(x, y);
                return;
            }

            body.Position = new Vector2(x, body.Position.y);
            if (body.OnFloor || body.Bottom > FloorY)
            {
                body.Land(FloorY, null, true);
            }
        }

        private void StepFree(PlatformBody body, float deltaTime)
        {
            body.Detach();
            Vector2 velocity = body.Velocity;
            float x = body.Position.x + velocity.x * deltaTime;
            float y = body.Position.y + velocity.y * deltaTime;
            float minX = Area.xMin;
            float maxX = Area.xMax - body.Size.x;
            float minY = Area.yMin;
            float maxY = Area.yMax - body.Size.y;
            if (x < minX || x > maxX)
            {
                x = Mathf.Clamp(x, minX, maxX);
                velocity.x = 0f;
                body.MarkWall();
            }

            if (y < minY || y > maxY)
            {
                y = Mathf.Clamp(y, minY, maxY);
                velocity.y = 0f;
                body.MarkWall();
            }

            body.Position = new Vector2(x, y);
            body.Velocity = velocity;
        }

        public bool TryFindSupport(float left, float right, float bottom, out Surface support)
        {
            support = default;
            bool found = false;
            foreach (Surface surface in surfaces)
            {
                if (surface.Spans(left, right) && Mathf.Abs(surface.Top - bottom) <= LandingTolerance)
                {
                    support = surface;
                    found = true;
                }
            }

            return found;
        }

        private void MoveHorizontally(PlatformBody body, float dx)
        {
            float x = body.Position.x + dx;
            float min = Area.xMin;
            float max = Area.xMax - body.Size.x;
            if (x < min || x > max)
            {
                x = Mathf.Clamp(x, min, max);
                body.MarkWall();
                body.Velocity = new Vector2(0f, body.Velocity.y);
            }

            body.Position = new Vector2(x, body.Position.y);
        }

        private void KeepSupport(PlatformBody body)
        {
            if (body.OnFloor)
            {
                return;
            }

            if (TryFindCarrierSurface(body, out Surface surface))
            {
                body.Position = new Vector2(body.Position.x, surface.Top - body.Size.y);
                return;
            }

            body.Detach();
        }

        private bool TryFindCarrierSurface(PlatformBody body, out Surface found)
        {
            foreach (Surface surface in surfaces)
            {
                if (surface.Owner == body.Carrier && surface.Spans(body.Left, body.Right) && Mathf.Abs(surface.Top - body.Bottom) <= LandingTolerance)
                {
                    found = surface;
                    return true;
                }
            }

            found = default;
            return false;
        }

        private void MoveVertically(PlatformBody body, float dy)
        {
            float previousBottom = body.Bottom;
            if (body.Grounded)
            {
                body.Detach();
            }

            body.Position = new Vector2(body.Position.x, body.Position.y + dy);
            if (body.Top < Area.yMin)
            {
                body.Position = new Vector2(body.Position.x, Area.yMin);
                body.Velocity = new Vector2(body.Velocity.x, 0f);
            }

            if (dy < 0f)
            {
                return;
            }

            float bestTop = float.MaxValue;
            object carrier = null;
            foreach (Surface surface in surfaces)
            {
                if (!body.Ignores(surface.Owner) && surface.Spans(body.Left, body.Right) && previousBottom <= surface.Top + LandingTolerance && body.Bottom >= surface.Top && surface.Top < bestTop)
                {
                    bestTop = surface.Top;
                    carrier = surface.Owner;
                }
            }

            if (carrier != null)
            {
                body.Land(bestTop, carrier, false);
                return;
            }

            if (body.Bottom >= FloorY)
            {
                body.Land(FloorY, null, true);
            }
        }
    }
}
