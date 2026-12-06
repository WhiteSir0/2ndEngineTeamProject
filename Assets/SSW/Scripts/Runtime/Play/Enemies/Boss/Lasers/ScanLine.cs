using UnityEngine;

namespace SSW.Play
{
    internal sealed class ScanLine
    {
        private const float EdgeInset = 10f;
        private const float MinArm = 24f;
        private const float MarkGap = 0.22f;
        private const float MarkLife = 0.32f;
        private static readonly Color GapColor = new Color32(0x60, 0xF0, 0x80, 0xFF);

        private readonly Playfield field;
        private int left = LaserField.InvalidHandle;
        private int right = LaserField.InvalidHandle;
        private float clock;
        private float moveAt;
        private float sustain;
        private float fromY;
        private float toY;
        private float gapX;
        private float gapHalf;
        private float markTimer;

        public ScanLine(Playfield field)
        {
            this.field = field;
        }

        public bool IsBusy => field.Lasers.IsAlive(left) || field.Lasers.IsAlive(right);

        public void Launch(in LaserShot template, float centerX, float halfGap, bool downward)
        {
            Rect area = field.World.Area;
            gapHalf = halfGap;
            gapX = Mathf.Clamp(centerX, area.xMin + gapHalf + MinArm, area.xMax - gapHalf - MinArm);
            fromY = downward ? area.yMin + EdgeInset : area.yMax - EdgeInset;
            toY = downward ? area.yMax - EdgeInset : area.yMin + EdgeInset;
            clock = 0f;
            markTimer = 0f;
            moveAt = template.WarningSeconds + template.ChargeSeconds;
            sustain = template.SustainSeconds;
            LaserShot fromLeft = template.At(new Vector2(area.xMin, fromY)).Toward(0f).Reaching(gapX - gapHalf - area.xMin).Fixed().Marked();
            LaserShot fromRight = template.At(new Vector2(area.xMax, fromY)).Toward(180f).Reaching(area.xMax - gapX - gapHalf).Fixed().Marked();
            left = field.Lasers.Charge(in fromLeft);
            right = field.Lasers.Charge(in fromRight);
        }

        public void Tick(float deltaTime)
        {
            if (!IsBusy)
            {
                return;
            }

            clock += deltaTime;
            Rect area = field.World.Area;
            float y = Mathf.Lerp(fromY, toY, Mathf.Clamp01((clock - moveAt) / sustain));
            field.Lasers.Move(left, new Vector2(area.xMin, y));
            field.Lasers.Move(right, new Vector2(area.xMax, y));
            markTimer -= deltaTime;
            if (markTimer > 0f)
            {
                return;
            }

            markTimer = MarkGap;
            field.Rings.Burst(new Vector2(gapX, y), GapColor, gapHalf * 2f, 6f, MarkLife);
        }

        public void Cancel()
        {
            field.Lasers.Cancel(left);
            field.Lasers.Cancel(right);
            left = LaserField.InvalidHandle;
            right = LaserField.InvalidHandle;
        }
    }
}
