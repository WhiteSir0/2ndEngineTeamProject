using System;

namespace SSW.PixelUI
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class PixelAssetAttribute : Attribute
    {
        public const string ArtRoot = "Assets/SSW/Art/";

        public PixelAssetAttribute(string path)
        {
            Path = path;
        }

        public string Path { get; }

        public int Count { get; set; }

        public bool Optional { get; set; }

        public string ResolvePath(int index)
        {
            return ArtRoot + (Count > 0 ? string.Format(Path, index) : Path);
        }
    }
}
