namespace SSW.Core.Save
{
    public sealed class SaveLoadResult
    {
        private SaveLoadResult(SaveLoadStatus status, SaveData data, string error, string corruptFilePath)
        {
            Status = status;
            Data = data;
            Error = error;
            CorruptFilePath = corruptFilePath;
        }

        public SaveLoadStatus Status { get; }

        public SaveData Data { get; }

        public string Error { get; }

        public string CorruptFilePath { get; }

        internal static SaveLoadResult FromData(SaveData data)
        {
            return new SaveLoadResult(SaveLoadStatus.Loaded, data, string.Empty, string.Empty);
        }

        internal static SaveLoadResult Missing()
        {
            return new SaveLoadResult(SaveLoadStatus.NotFound, null, string.Empty, string.Empty);
        }

        internal static SaveLoadResult FromCorruption(string error, string corruptFilePath)
        {
            return new SaveLoadResult(SaveLoadStatus.Corrupted, null, error, corruptFilePath);
        }
    }
}
