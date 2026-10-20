#if UNITY_EDITOR_OSX || (UNITY_STANDALONE_OSX && !UNITY_EDITOR)
using System;
using System.Runtime.InteropServices;

internal static class MacWallpaper
{
    private const string ObjectiveCLibrary = "/usr/lib/libobjc.A.dylib";
    private const ulong PngFileType = 4;

    internal static byte[] ReadImage()
    {
        IntPtr pool = Send(GetClass("NSAutoreleasePool"), Selector("new"));
        IntPtr image = IntPtr.Zero;

        try
        {
            IntPtr workspace = Send(GetClass("NSWorkspace"), Selector("sharedWorkspace"));
            IntPtr screen = Send(GetClass("NSScreen"), Selector("mainScreen"));

            IntPtr url = Send(workspace, Selector("desktopImageURLForScreen:"), screen);
            image = Send(GetClass("NSImage"), Selector("alloc"));
            image = Send(image, Selector("initWithContentsOfURL:"), url);
            IntPtr tiff = Send(image, Selector("TIFFRepresentation"));
            IntPtr bitmap = Send(GetClass("NSBitmapImageRep"), Selector("imageRepWithData:"), tiff);
            IntPtr properties = Send(GetClass("NSDictionary"), Selector("dictionary"));
            IntPtr png = Send(bitmap, Selector("representationUsingType:properties:"), PngFileType, properties);
            int length = checked((int)SendUnsigned(png, Selector("length")).ToUInt64());

            byte[] data = new byte[length];
            Marshal.Copy(Send(png, Selector("bytes")), data, 0, data.Length);
            return data;
        }
        finally
        {
            if (image != IntPtr.Zero)
                SendVoid(image, Selector("release"));

            SendVoid(pool, Selector("drain"));
        }
    }

    [DllImport(ObjectiveCLibrary, EntryPoint = "objc_getClass")]
    private static extern IntPtr GetClass(string name);

    [DllImport(ObjectiveCLibrary, EntryPoint = "sel_registerName")]
    private static extern IntPtr Selector(string name);

    [DllImport(ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
    private static extern IntPtr Send(IntPtr receiver, IntPtr selector);

    [DllImport(ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
    private static extern IntPtr Send(IntPtr receiver, IntPtr selector, IntPtr argument);

    [DllImport(ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
    private static extern IntPtr Send(IntPtr receiver, IntPtr selector, ulong type, IntPtr properties);

    [DllImport(ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
    private static extern UIntPtr SendUnsigned(IntPtr receiver, IntPtr selector);

    [DllImport(ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
    private static extern void SendVoid(IntPtr receiver, IntPtr selector);
}
#endif
