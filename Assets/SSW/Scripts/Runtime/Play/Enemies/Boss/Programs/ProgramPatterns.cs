using UnityEngine;

namespace SSW.Play
{
    internal static class ProgramPatterns
    {
        private const float AnchorFraction = 0.32f;
        private const float AnchorMinTop = 150f;
        private const float AnchorFloorGap = 120f;
        private const float ScanArmMargin = 28f;
        private const float SafeCalloutInset = 24f;
        private const float SweepHintReach = 44f;
        private const int SweepHintSparks = 5;
        private const float SweepHintSpeed = 130f;
        private static readonly Color SafeGapColor = new Color32(0x60, 0xF0, 0x80, 0xFF);

        public static Vector2 CardAnchor(Rect area)
        {
            float y = Mathf.Min(area.yMin + Mathf.Max(area.height * AnchorFraction, AnchorMinTop), area.yMax - AnchorFloorGap);
            return new Vector2(area.center.x, y);
        }

        public static float PickScanGap(Rect area, float playerX, float halfGap, float minShift, float maxShift)
        {
            float minX = area.xMin + halfGap + ScanArmMargin;
            float maxX = area.xMax - halfGap - ScanArmMargin;
            if (minX >= maxX)
            {
                return area.center.x;
            }

            float side = Random.value < 0.5f ? -1f : 1f;
            float distance = Random.Range(minShift, maxShift);
            float candidate = playerX + side * distance;
            if (candidate < minX || candidate > maxX)
            {
                candidate = playerX - side * distance;
            }

            return Mathf.Clamp(candidate, minX, maxX);
        }

        public static void ShowSafeGap(Playfield field, Rect area, float gapX, bool downward, string text)
        {
            float y = downward ? area.yMin + SafeCalloutInset : area.yMax - SafeCalloutInset;
            field.Numbers.Show(new Vector2(gapX, y), text, SafeGapColor);
        }

        public static void HintSweep(Playfield field, Vector2 origin, float angle, float turn, Color color)
        {
            float radians = angle * Mathf.Deg2Rad;
            float ahead = (angle + 90f * turn) * Mathf.Deg2Rad;
            Vector2 tip = origin + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * SweepHintReach;
            Vector2 tangent = new Vector2(Mathf.Cos(ahead), Mathf.Sin(ahead));
            field.Sparks.Burst(tip, tangent, SweepHintSparks, SweepHintSpeed, Color.white, color, 28f, 0.32f, 2);
        }

        public static void Wall(DanmakuField danmaku, in DanmakuShot shot, int count, float spacing, int gapStart, int gapSize)
        {
            float radians = shot.Angle * Mathf.Deg2Rad;
            Vector2 across = new Vector2(-Mathf.Sin(radians), Mathf.Cos(radians));
            float start = -(count - 1) * 0.5f * spacing;
            for (int i = 0; i < count; i++)
            {
                if (i >= gapStart && i < gapStart + gapSize)
                {
                    continue;
                }

                danmaku.Fire(shot.At(shot.Position + across * (start + i * spacing)));
            }
        }

        public static void Rain(DanmakuField danmaku, in DanmakuShot shot, Rect area, float spacing, float offset, float safeX, float safeHalfWidth)
        {
            for (float x = area.xMin + offset; x < area.xMax; x += spacing)
            {
                if (!BossCardMath.InSafeLane(x, safeX, safeHalfWidth))
                {
                    danmaku.Fire(shot.At(new Vector2(x, shot.Position.y)));
                }
            }
        }

        public static void Sweep(DanmakuField danmaku, in DanmakuShot shot, Rect area, float spacing, float offset, float safeY, float safeHalfHeight)
        {
            for (float y = area.yMin + offset; y < area.yMax; y += spacing)
            {
                if (!BossCardMath.InSafeLane(y, safeY, safeHalfHeight))
                {
                    danmaku.Fire(shot.At(new Vector2(shot.Position.x, y)));
                }
            }
        }

        public static void RingWithGap(DanmakuField danmaku, in DanmakuShot shot, int count, float gapAngle, float gapHalfWidth)
        {
            float step = 360f / count;
            for (int i = 0; i < count; i++)
            {
                float angle = shot.Angle + step * i;
                if (Mathf.Abs(Mathf.DeltaAngle(angle, gapAngle)) < gapHalfWidth)
                {
                    continue;
                }

                danmaku.Fire(shot.Toward(angle));
            }
        }
    }
}
