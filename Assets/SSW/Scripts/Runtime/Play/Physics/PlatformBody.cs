using UnityEngine;

namespace SSW.Play
{
    public sealed class PlatformBody
    {
        private const float DropSeconds = 0.15f;

        private object droppedFrom;
        private float dropTime;

        public PlatformBody(Vector2 size)
        {
            Size = size;
        }

        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public Vector2 Size { get; }
        public float GravityScale { get; set; } = 1f;
        public bool FreeFlight { get; set; }
        public bool Grounded { get; private set; }
        public bool OnFloor { get; private set; }
        public object Carrier { get; private set; }
        public bool JustLanded { get; private set; }
        public bool HitWall { get; private set; }

        public float Left => Position.x;
        public float Right => Position.x + Size.x;
        public float Top => Position.y;
        public float Bottom => Position.y + Size.y;
        public Vector2 Feet => new Vector2(Position.x + Size.x * 0.5f, Position.y + Size.y);
        public Vector2 Center => Position + Size * 0.5f;
        public Rect Bounds => new Rect(Position, Size);

        public void PlaceFeet(Vector2 feet)
        {
            Position = new Vector2(feet.x - Size.x * 0.5f, feet.y - Size.y);
        }

        public void PlaceCenter(Vector2 center)
        {
            Position = center - Size * 0.5f;
        }

        public bool DropThrough()
        {
            if (!Grounded || OnFloor)
            {
                return false;
            }

            droppedFrom = Carrier;
            dropTime = DropSeconds;
            Detach();
            return true;
        }

        public void Detach()
        {
            Grounded = false;
            OnFloor = false;
            Carrier = null;
        }

        internal bool Ignores(object owner)
        {
            return dropTime > 0f && owner == droppedFrom;
        }

        internal void Land(float top, object carrier, bool onFloor)
        {
            droppedFrom = null;
            dropTime = 0f;
            JustLanded = !Grounded;
            Position = new Vector2(Position.x, top - Size.y);
            Velocity = new Vector2(Velocity.x, 0f);
            Grounded = true;
            OnFloor = onFloor;
            Carrier = carrier;
        }

        internal void BeginStep(float deltaTime)
        {
            dropTime -= deltaTime;
            JustLanded = false;
            HitWall = false;
        }

        internal void MarkWall()
        {
            HitWall = true;
        }
    }
}
