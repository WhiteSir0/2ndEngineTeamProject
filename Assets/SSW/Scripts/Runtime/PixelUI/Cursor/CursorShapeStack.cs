using System.Collections.Generic;

namespace SSW.PixelUI
{
    public enum PixelCursorShape
    {
        Arrow,
        Hand,
        Text,
        Move,
        Busy,
        Working
    }

    public sealed class CursorShapeStack
    {
        private readonly List<KeyValuePair<int, PixelCursorShape>> overrides = new List<KeyValuePair<int, PixelCursorShape>>(4);
        private readonly List<KeyValuePair<object, PixelCursorShape>> hovers = new List<KeyValuePair<object, PixelCursorShape>>(4);
        private int nextToken = 1;

        public PixelCursorShape Current
        {
            get
            {
                if (overrides.Count > 0)
                {
                    return overrides[overrides.Count - 1].Value;
                }

                return hovers.Count > 0 ? hovers[hovers.Count - 1].Value : PixelCursorShape.Arrow;
            }
        }

        public int Push(PixelCursorShape shape)
        {
            int token = nextToken++;
            overrides.Add(new KeyValuePair<int, PixelCursorShape>(token, shape));
            return token;
        }

        public bool Release(int token)
        {
            for (int i = overrides.Count - 1; i >= 0; i--)
            {
                if (overrides[i].Key == token)
                {
                    overrides.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public void EnterHover(object owner, PixelCursorShape shape)
        {
            ExitHover(owner);
            hovers.Add(new KeyValuePair<object, PixelCursorShape>(owner, shape));
        }

        public bool ExitHover(object owner)
        {
            for (int i = hovers.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(hovers[i].Key, owner))
                {
                    hovers.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public void ClearHovers()
        {
            hovers.Clear();
        }
    }
}
