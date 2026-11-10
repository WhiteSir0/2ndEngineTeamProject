using System;

internal static class DesktopWallpaper
{
    internal static byte[] ReadImage()
    {
#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
        return WindowsWallpaper.ReadImage();
#elif UNITY_EDITOR_OSX || (UNITY_STANDALONE_OSX && !UNITY_EDITOR)
        return MacWallpaper.ReadImage();
#else
        throw new PlatformNotSupportedException();
#endif
    }
}
