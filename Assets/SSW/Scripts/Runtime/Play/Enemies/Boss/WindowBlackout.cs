using System.Collections.Generic;
using SSW.PixelUI;

namespace SSW.Play
{
    internal sealed class WindowBlackout
    {
        private readonly List<OsWindow> windows = new List<OsWindow>(4);
        private readonly List<float> timers = new List<float>(4);

        public bool IsBlackedOut(WindowPlatform platform)
        {
            return windows.Contains(platform.Window);
        }

        public void Minimize(WindowPlatform platform, float seconds)
        {
            if (!platform.IsSolid || IsBlackedOut(platform))
            {
                return;
            }

            platform.Window.Minimize();
            windows.Add(platform.Window);
            timers.Add(seconds);
        }

        public void Tick(float deltaTime)
        {
            for (int i = windows.Count - 1; i >= 0; i--)
            {
                OsWindow window = windows[i];
                if (window == null || window.IsClosing)
                {
                    Forget(i);
                    continue;
                }

                timers[i] -= deltaTime;
                if (timers[i] > 0f)
                {
                    continue;
                }

                if (window.IsMinimized)
                {
                    window.Restore();
                }

                if (!window.IsMinimized)
                {
                    Forget(i);
                }
            }
        }

        public void RestoreAll()
        {
            foreach (OsWindow window in windows)
            {
                if (window != null && !window.IsClosing && window.IsMinimized)
                {
                    window.Restore();
                }
            }

            windows.Clear();
            timers.Clear();
        }

        private void Forget(int index)
        {
            windows.RemoveAt(index);
            timers.RemoveAt(index);
        }
    }
}
