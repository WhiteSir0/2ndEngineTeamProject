using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class BeamView
    {
        private const float ThicknessScale = 2.4f;
        private readonly FxView view;

        public BeamView(FxLayer fx, string name)
        {
            view = fx.Create(PixelFxShape.Beam, name);
            view.SetVisible(false);
        }

        public void Show(Vector2 from, Vector2 to, float thickness, Color color)
        {
            view.Span(from, to, thickness * ThicknessScale);
            view.SetColor(color);
            view.SetVisible(true);
        }

        public void Hide()
        {
            view.SetVisible(false);
        }

        public void Destroy()
        {
            view.Destroy();
        }
    }

    public static class BeamMath
    {
        public static bool SegmentHitsRect(Vector2 from, Vector2 to, Rect rect, float halfThickness)
        {
            Rect grown = new Rect(rect.xMin - halfThickness, rect.yMin - halfThickness, rect.width + halfThickness * 2f, rect.height + halfThickness * 2f);
            Vector2 delta = to - from;
            float enter = 0f;
            float exit = 1f;
            return Clip(-delta.x, from.x - grown.xMin, ref enter, ref exit)
                && Clip(delta.x, grown.xMax - from.x, ref enter, ref exit)
                && Clip(-delta.y, from.y - grown.yMin, ref enter, ref exit)
                && Clip(delta.y, grown.yMax - from.y, ref enter, ref exit);
        }

        public static Vector2 Rotate(Vector2 direction, Vector2 toward, float maxDegrees)
        {
            float current = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float goal = Mathf.Atan2(toward.y, toward.x) * Mathf.Rad2Deg;
            float next = Mathf.MoveTowardsAngle(current, goal, maxDegrees) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(next), Mathf.Sin(next));
        }

        private static bool Clip(float p, float q, ref float enter, ref float exit)
        {
            if (Mathf.Approximately(p, 0f))
            {
                return q >= 0f;
            }

            float r = q / p;
            if (p < 0f)
            {
                if (r > exit)
                {
                    return false;
                }

                enter = Mathf.Max(enter, r);
            }
            else
            {
                if (r < enter)
                {
                    return false;
                }

                exit = Mathf.Min(exit, r);
            }

            return true;
        }
    }
}
