using System;
using System.IO;
using SSW.Core.Storage;
using UnityEngine;

namespace SSW.Core.Settings
{
    public sealed class SettingsStore
    {
        public const string FileName = "settings.json";

        public SettingsStore() : this(Application.persistentDataPath)
        {
        }

        public SettingsStore(string directory)
        {
            FilePath = Path.Combine(directory, FileName);
        }

        public string FilePath { get; }

        public GameSettings Load()
        {
            if (!File.Exists(FilePath))
            {
                return new GameSettings();
            }

            try
            {
                return Parse(File.ReadAllText(FilePath));
            }
            catch (Exception exception) when (IsUnreadableFile(exception))
            {
                Debug.LogError($"Settings file '{FilePath}' could not be read, defaults are used instead. {exception.Message}");
                return new GameSettings();
            }
        }

        public void Save(GameSettings settings)
        {
            AtomicFile.WriteAllText(FilePath, JsonUtility.ToJson(settings, true));
        }

        private static GameSettings Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException("Settings file is empty.");
            }

            var settings = new GameSettings();
            JsonUtility.FromJsonOverwrite(json, settings);
            settings.Clamp();
            return settings;
        }

        private static bool IsUnreadableFile(Exception exception)
        {
            return exception is ArgumentException
                || exception is InvalidDataException
                || exception is IOException
                || exception is UnauthorizedAccessException;
        }
    }
}
