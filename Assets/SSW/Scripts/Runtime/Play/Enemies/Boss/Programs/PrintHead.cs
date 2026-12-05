using UnityEngine;

namespace SSW.Play
{
    internal sealed class PrintHead
    {
        private const int WordLength = 5;
        private const int SpaceLength = 2;
        private const int LineShift = 3;
        private const float EdgeInset = 8f;

        private readonly float dotSpacing;
        private readonly float lineStep;
        private Vector2 position;
        private float speed;
        private float direction;
        private float travelled;
        private float topY;
        private float bottomY;
        private int column;

        public PrintHead(float dotSpacing, float lineStep)
        {
            this.dotSpacing = dotSpacing;
            this.lineStep = lineStep;
        }

        public Vector2 Position => position;
        public int Lines { get; private set; }

        public void Begin(Rect area, float top, float bottom, bool fromLeft, float lineSeconds)
        {
            speed = (area.width - EdgeInset * 2f) / lineSeconds;
            topY = top;
            bottomY = Mathf.Max(top, bottom);
            direction = fromLeft ? 1f : -1f;
            position = new Vector2(fromLeft ? area.xMin + EdgeInset : area.xMax - EdgeInset, top);
            travelled = 0f;
            column = 0;
            Lines = 0;
        }

        public void Tick(float deltaTime, Rect area, DanmakuField danmaku, in DanmakuShot shot)
        {
            float step = speed * deltaTime;
            position.x += direction * step;
            travelled += step;
            while (travelled >= dotSpacing)
            {
                travelled -= dotSpacing;
                column++;
                if ((column + Lines * LineShift) % (WordLength + SpaceLength) < WordLength)
                {
                    Vector2 dot = new Vector2(position.x - direction * travelled, position.y);
                    danmaku.Fire(shot.At(dot));
                }
            }

            bool pastEdge = direction > 0f ? position.x >= area.xMax - EdgeInset : position.x <= area.xMin + EdgeInset;
            if (!pastEdge)
            {
                return;
            }

            Lines++;
            direction = -direction;
            position.x = Mathf.Clamp(position.x, area.xMin + EdgeInset, area.xMax - EdgeInset);
            position.y += lineStep;
            if (position.y > bottomY)
            {
                position.y = topY;
            }
        }
    }
}
