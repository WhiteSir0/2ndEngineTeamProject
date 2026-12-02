using System;

namespace SSW.Core.Settings
{
    public sealed class SettingsService
    {
        private readonly SettingsStore store;
        private GameSettings committed = new GameSettings();
        private GameSettings active = new GameSettings();

        public SettingsService(SettingsStore store)
        {
            this.store = store;
        }

        public event Action<GameSettings> Changed;

        public GameSettings Current => active.Clone();

        public GameSettings Committed => committed.Clone();

        public bool IsPreviewing => !active.HasSameValues(committed);

        public void Load()
        {
            committed = store.Load();
            active = committed.Clone();
            Changed?.Invoke(active.Clone());
        }

        public void Preview(GameSettings candidate)
        {
            Activate(candidate);
        }

        public void Commit(GameSettings settings)
        {
            Activate(settings);
            committed = active.Clone();
            store.Save(committed);
        }

        public void Revert()
        {
            Activate(committed);
        }

        private void Activate(GameSettings settings)
        {
            GameSettings next = settings.Clone();
            next.Clamp();

            if (next.HasSameValues(active))
            {
                return;
            }

            active = next;
            Changed?.Invoke(active.Clone());
        }
    }
}
