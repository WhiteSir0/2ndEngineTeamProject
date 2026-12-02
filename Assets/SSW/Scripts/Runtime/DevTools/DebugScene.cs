using System;
using System.Collections.Generic;
using SSW.Core.Save;
using SSW.Play;

namespace SSW.DevTools
{
    internal readonly struct DebugCommand
    {
        public DebugCommand(string text, Action run)
        {
            Text = text;
            Run = run;
        }

        public string Text { get; }
        public Action Run { get; }
    }

    internal sealed class DebugScene
    {
        private readonly Func<SaveData> editSave;
        private readonly Action<bool> saveEdited;

        public DebugScene(string name, Func<SaveData> editSave, Action<bool> saveEdited, Playfield field = null, IReadOnlyList<DebugCommand> commands = null, bool reloadOnProgress = false)
        {
            Name = name;
            this.editSave = editSave;
            this.saveEdited = saveEdited;
            Field = field;
            Commands = commands ?? Array.Empty<DebugCommand>();
            ReloadOnProgress = reloadOnProgress;
        }

        public string Name { get; }
        public Playfield Field { get; }
        public IReadOnlyList<DebugCommand> Commands { get; }
        public bool ReloadOnProgress { get; }
        public bool HasField => Field != null;

        public static DebugScene ForSaveFile(string name, SaveStore saves, Playfield field = null, IReadOnlyList<DebugCommand> commands = null)
        {
            SaveData loaded = null;
            return new DebugScene(name, () => loaded = LoadOrCreate(saves), _ => saves.Save(loaded), field, commands);
        }

        public SaveData EditSave()
        {
            return editSave();
        }

        public void SaveEdited(bool progressChanged)
        {
            saveEdited(progressChanged);
        }

        private static SaveData LoadOrCreate(SaveStore saves)
        {
            SaveLoadResult result = saves.Load();
            return result.Status == SaveLoadStatus.Loaded ? result.Data : new SaveData();
        }
    }
}
