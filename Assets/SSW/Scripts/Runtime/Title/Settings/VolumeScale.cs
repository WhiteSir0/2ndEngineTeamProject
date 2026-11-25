using UnityEngine;

namespace SSW.Title.Settings
{
    internal enum VolumeChannel
    {
        Master,
        Music,
        Effects
    }

    internal static class VolumeScale
    {
        public const int Steps = 10;

        public static int ToStep(float volume)
        {
            return Mathf.Clamp(Mathf.RoundToInt(volume * Steps), 0, Steps);
        }

        public static float ToVolume(int step)
        {
            return Mathf.Clamp(step, 0, Steps) / (float)Steps;
        }
    }
}
