using System;
using SSW.Play;
using UnityEngine;

namespace SSW.DevTools
{
    internal static class DebugSession
    {
        public const string Password = "mikutetoneru";
        public const float NormalSpeed = 1f;

        public static bool Unlocked { get; private set; }
        public static PlayCheats Cheats { get; } = new PlayCheats();
        public static float GameSpeed { get; set; } = NormalSpeed;
        public static bool ShowHitboxes { get; set; }
        public static bool ShowFps { get; set; }
        public static int LastTab { get; set; }
        public static bool ReopenConsole { get; set; }

        public static bool Matches(string input)
        {
            return string.Equals(input.Trim(), Password, StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryUnlock(string input)
        {
            if (!Matches(input))
            {
                return false;
            }

            Unlocked = true;
            return true;
        }

        public static void Lock()
        {
            Unlocked = false;
            Cheats.Reset();
            GameSpeed = NormalSpeed;
            ShowHitboxes = false;
            ShowFps = false;
            LastTab = 0;
            ReopenConsole = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlay()
        {
            Lock();
        }
    }
}
