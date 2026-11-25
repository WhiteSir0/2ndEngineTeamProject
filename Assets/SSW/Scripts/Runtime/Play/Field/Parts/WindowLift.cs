using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowLift : IPlayActor, IHoldable, ISurfaceSource, IWindowPart
    {
        private const float PauseSeconds = 0.7f;

        private readonly Playfield field;
        private readonly RectTransform bar;
        private readonly int left;
        private readonly int width;
        private readonly float top;
        private readonly float bottom;
        private readonly float speed;
        private float offset;
        private float pause;
        private int direction = -1;
        private Vector2 lastWorld;

        public WindowLift(Playfield field, WindowPlatform platform, int left, int width, int top, int bottom, float speed)
        {
            this.field = field;
            this.left = left;
            this.width = width;
            this.top = top;
            this.bottom = bottom;
            this.speed = speed;
            Platform = platform;
            offset = bottom;
            bar = WindowPlatform.DrawLedge(platform.Window.Client, new RectInt(left, bottom, width, WindowPlatform.LedgeThickness));
            lastWorld = World();
            field.AddSurfaceSource(this);
        }

        public WindowPlatform Platform { get; }
        public bool IsFinished => false;
        public object Carrier => Platform;

        public void Tick(float deltaTime)
        {
            if (pause > 0f)
            {
                pause -= deltaTime;
            }
            else
            {
                offset += direction * speed * deltaTime;
                if (offset <= top || offset >= bottom)
                {
                    offset = Mathf.Clamp(offset, top, bottom);
                    direction = -direction;
                    pause = PauseSeconds;
                }
            }

            Follow();
        }

        public void Hold()
        {
            Follow();
        }

        public void CollectSurfaces(List<Surface> into)
        {
            if (!Platform.IsSolid)
            {
                return;
            }

            Vector2 world = World();
            into.Add(new Surface(world.x, world.x + width, world.y, this));
        }

        public void Dispose()
        {
            field.RemoveSurfaceSource(this);
        }

        private Vector2 World()
        {
            Vector2Int origin = Platform.ClientOrigin;
            return new Vector2(origin.x + left, origin.y + Mathf.Round(offset));
        }

        private void Follow()
        {
            Vector2 world = World();
            Vector2 delta = world - lastWorld;
            lastWorld = world;
            if (delta != Vector2.zero)
            {
                field.Carry(this, delta);
            }

            PixelNode.Move(bar, new Vector2Int(left, Mathf.RoundToInt(offset)));
        }
    }
}
