using SSW.PixelUI;
using UnityEngine;

namespace SSW.Shell
{
    internal sealed class WindowCascade
    {
        private const int Step = 16;
        private const int Positions = 6;
        private const int CenterIndex = 2;

        private readonly WindowManager windows;
        private int next;

        public WindowCascade(WindowManager windows)
        {
            this.windows = windows;
        }

        public Vector2Int Next(Vector2Int clientSize)
        {
            int shift = (next % Positions - CenterIndex) * Step;
            next++;
            Vector2Int frame = OsWindowMetrics.FrameSize(clientSize);
            return PixelRectMath.CenterIn(frame, windows.WorkArea) + new Vector2Int(shift, shift);
        }
    }
}
