using System;

namespace SSW.Core.Save
{
    public sealed class SaveStoreException : Exception
    {
        public SaveStoreException(string message, string filePath, Exception innerException)
            : base(message, innerException)
        {
            FilePath = filePath;
        }

        public string FilePath { get; }
    }
}
