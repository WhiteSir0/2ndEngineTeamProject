#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

internal static class WindowsWallpaper
{
    private const uint GetDesktopWallpaper = 0x0073;
    private const int MaximumPathLength = 260;
    private static readonly Guid PngEncoder = new Guid("557cf406-1a04-11d3-9a73-0000f81ef32e");

    internal static byte[] ReadImage()
    {
        var path = new StringBuilder(MaximumPathLength);
        SystemParametersInfoW(GetDesktopWallpaper, (uint)path.Capacity, path, 0);
        var input = new StartupInput { Version = 1 };
        GdiplusStartup(out UIntPtr token, ref input, IntPtr.Zero);
        IntPtr image = IntPtr.Zero;
        IStream stream = null;

        try
        {
            GdipLoadImageFromFile(path.ToString(), out image);
            CreateStreamOnHGlobal(IntPtr.Zero, true, out stream);
            Guid encoder = PngEncoder;
            GdipSaveImageToStream(image, stream, ref encoder, IntPtr.Zero);
            stream.Stat(out STATSTG information, 1);

            byte[] data = new byte[checked((int)information.cbSize)];
            stream.Seek(0, 0, IntPtr.Zero);
            stream.Read(data, data.Length, IntPtr.Zero);
            return data;
        }
        finally
        {
            if (stream != null)
                Marshal.ReleaseComObject(stream);

            if (image != IntPtr.Zero)
                GdipDisposeImage(image);

            GdiplusShutdown(token);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct StartupInput
    {
        internal uint Version;
        internal IntPtr DebugCallback;
        [MarshalAs(UnmanagedType.Bool)] internal bool SuppressBackgroundThread;
        [MarshalAs(UnmanagedType.Bool)] internal bool SuppressExternalCodecs;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfoW(uint action, uint parameter, StringBuilder value, uint flags);

    [DllImport("gdiplus.dll", ExactSpelling = true)]
    private static extern int GdiplusStartup(out UIntPtr token, ref StartupInput input, IntPtr output);

    [DllImport("gdiplus.dll", ExactSpelling = true)]
    private static extern void GdiplusShutdown(UIntPtr token);

    [DllImport("gdiplus.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int GdipLoadImageFromFile(string fileName, out IntPtr image);

    [DllImport("gdiplus.dll", ExactSpelling = true)]
    private static extern int GdipSaveImageToStream(IntPtr image, IStream stream, ref Guid encoder, IntPtr encoderParameters);

    [DllImport("gdiplus.dll", ExactSpelling = true)]
    private static extern int GdipDisposeImage(IntPtr image);

    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern int CreateStreamOnHGlobal(IntPtr memory, [MarshalAs(UnmanagedType.Bool)] bool deleteOnRelease, out IStream stream);
}
#endif
