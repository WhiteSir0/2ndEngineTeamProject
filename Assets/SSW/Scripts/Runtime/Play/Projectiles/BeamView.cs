using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class BeamView
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private readonly RectTransform rect;
        private readonly Image image;

        public BeamView(Transform parent, string name)
        {
            GameObject node = new GameObject(name, typeof(RectTransform));
            rect = (RectTransform)node.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = new Vector2(0f, 0.5f);
            image = node.AddComponent<Image>();
            image.raycastTarget = false;
            node.SetActive(false);
        }

        public void Show(Vector2 from, Vector2 to, float thickness, Color color)
        {
            Vector2 delta = to - from;
            rect.anchoredPosition = new Vector2(Mathf.Round(from.x), -Mathf.Round(from.y));
            rect.sizeDelta = new Vector2(delta.magnitude, thickness);
            rect.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            image.color = color;
            rect.gameObject.SetActive(true);
        }

        public void Hide()
        {
            rect.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(rect.gameObject);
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
