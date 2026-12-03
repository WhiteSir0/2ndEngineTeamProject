using System;
using System.IO;
using SSW.Core.Storage;
using UnityEngine;

namespace SSW.Core.Save
{
    public sealed class SaveStore
    {
        public const string FileName = "save.json";
        public const string CorruptFileName = "save.corrupt.json";

        public SaveStore() : this(Application.persistentDataPath)
        {
        }

        public SaveStore(string directory)
        {
            FilePath = Path.Combine(directory, FileName);
            CorruptFilePath = Path.Combine(directory, CorruptFileName);
        }

        public string FilePath { get; }

        public string CorruptFilePath { get; }

        public bool Exists()
        {
            return File.Exists(FilePath);
        }

        public SaveLoadResult Load()
        {
            if (!Exists())
            {
                return SaveLoadResult.Missing();
            }

            string json = ReadSaveFile();
            try
            {
                return SaveLoadResult.FromData(Parse(json));
            }
            catch (Exception exception) when (exception is ArgumentException || exception is InvalidDataException)
            {
                MoveToCorruptFile();
                return SaveLoadResult.FromCorruption(exception.Message, CorruptFilePath);
            }
        }

        public void Save(SaveData data)
        {
            try
            {
                AtomicFile.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            }
            catch (Exception exception) when (IsFileSystemFailure(exception))
            {
                throw new SaveStoreException("The save file could not be written.", FilePath, exception);
            }
        }

        public void Delete()
        {
            try
            {
                File.Delete(FilePath);
            }
            catch (Exception exception) when (IsFileSystemFailure(exception))
            {
                throw new SaveStoreException("The save file could not be deleted.", FilePath, exception);
            }
        }

        private string ReadSaveFile()
        {
            try
            {
                return File.ReadAllText(FilePath);
            }
            catch (Exception exception) when (IsFileSystemFailure(exception))
            {
                throw new SaveStoreException("The save file could not be read.", FilePath, exception);
            }
        }

        private void MoveToCorruptFile()
        {
            try
            {
                File.Delete(CorruptFilePath);
                File.Move(FilePath, CorruptFilePath);
            }
            catch (Exception exception) when (IsFileSystemFailure(exception))
            {
                throw new SaveStoreException("The corrupt save file could not be set aside.", FilePath, exception);
            }
        }

        private static SaveData Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException("The save file is empty.");
            }

            var data = new SaveData();
            JsonUtility.FromJsonOverwrite(json, data);

            if (data.version > SaveData.CurrentVersion)
            {
                throw new InvalidDataException(
                    $"Save version {data.version} is newer than the supported version {SaveData.CurrentVersion}.");
            }

            data.Normalize();
            return data;
        }

        private static bool IsFileSystemFailure(Exception exception)
        {
            return exception is IOException || exception is UnauthorizedAccessException;
        }
    }
}
