using System.Collections;
using UnityEngine;

namespace SSW.Title.Boot
{
    internal sealed class BootTiming
    {
        private const float QuickPace = 0.25f;

        private BootTiming(float pace)
        {
            Pace = pace;
        }

        public static BootTiming Full { get; } = new BootTiming(1f);
        public static BootTiming Quick { get; } = new BootTiming(QuickPace);

        public float Pace { get; }

        public static BootTiming For(bool quickBoot)
        {
            return quickBoot ? Quick : Full;
        }

        public float Of(float seconds)
        {
            return seconds * Pace;
        }

        public IEnumerator Wait(float seconds)
        {
            return BootWait.Seconds(Of(seconds));
        }
    }

    internal static class BootWait
    {
        public static IEnumerator Seconds(float seconds)
        {
            float end = Time.unscaledTime + seconds;
            while (Time.unscaledTime < end)
            {
                yield return null;
            }
        }
    }
}
